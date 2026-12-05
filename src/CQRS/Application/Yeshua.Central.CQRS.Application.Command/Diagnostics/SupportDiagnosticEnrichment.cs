// <operational-spec>
// standard: OPERATIONAL_SUPPORT_ADOPTION_STANDARD
// gates: G7
// depths: D2
// severities: Information,Warning,Error
// modes: notApplicable
// dataClassification: SafeMetadata,IdentifierOnly,NeverCapture
// identities: Application,TenantId,UserId,DiagnosticSessionId,PolicyRevision,TraceId,RootOperationId,OperationId,ExecutionId
// technicalOutcomes: Success,Failure
// businessOutcomes: notApplicable
// evidence: docs/operational/evidencias/issue-89/VALIDATION.md
// </operational-spec>

using RepositoryInterfaces.Diagnostics;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Command.Diagnostics;

public sealed partial class SupportDiagnosticWorkflow
{
    public IReadOnlyList<DiagnosticSessionReference> ListByTicket(string chamadoId, int tenant, int user)
    {
        ValidateId(chamadoId);
        if (tenant <= 0 || user <= 0 || tickets.BuscarDoUsuario(chamadoId) is null) throw new ArgumentException("Chamado nao encontrado.");
        return store.ListByTicket(chamadoId, tenant, user);
    }

    public SupportDiagnosticSession Enrich(string id, int tenant, int user, string snapshotJson, bool imageReviewed)
    {
        if (snapshotJson is null || snapshotJson.Length > 16384) throw new ArgumentException("Snapshot extenso.");
        var snapshot = JsonSerializer.Deserialize(snapshotJson, SupportDiagnosticJson.Default.DiagnosticScreenSnapshot)
            ?? throw new ArgumentException("Snapshot invalido.");
        var result = Change(id, tenant, user, current =>
        {
            current = Required(current); ValidateSnapshot(snapshot, current);
            var existing = current.Snapshots.SingleOrDefault(s => s.Id == snapshot.Id);
            if (existing is not null && JsonSerializer.Serialize(existing, SupportDiagnosticJson.Default.DiagnosticScreenSnapshot) != snapshotJson)
            {
                var normalized = JsonSerializer.Serialize(snapshot, SupportDiagnosticJson.Default.DiagnosticScreenSnapshot);
                if (JsonSerializer.Serialize(existing, SupportDiagnosticJson.Default.DiagnosticScreenSnapshot) != normalized)
                    throw new ArgumentException("Snapshot imutavel.");
            }
            if (existing is null && current.Snapshots.Count >= 5) throw new ArgumentException("Limite de cinco snapshots atingido.");
            if (current.Status is not ("Recording" or "Draining" or "Consolidating" or "EvidenceReady"))
                throw new ArgumentException("Inicie a demonstracao antes de registrar evidencias.");
            if (snapshot.Timestamp > (current.StoppedAtUtc ?? current.ExpiresAtUtc)) throw new ArgumentException("Snapshot fora da demonstracao.");
            if (existing is null)
            {
                current.Snapshots.Add(snapshot);
                current.Audit.Add(new("SnapshotRecorded", clock.GetUtcNow(), user));
            }
            if (imageReviewed && !current.Artifacts.Any(a => a.SnapshotId == snapshot.Id))
            {
                if (current.Artifacts.Count >= 3) throw new ArgumentException("Limite de tres imagens atingido.");
                var content = RenderSnapshotImage(snapshot);
                current.Artifacts.Add(new(snapshot.Id, "Image", "UserApproved", "image/svg+xml",
                    clock.GetUtcNow(), clock.GetUtcNow().AddDays(7), Encoding.UTF8.GetByteCount(content),
                    Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content))).ToLowerInvariant(), user, snapshot.Id));
                current.Audit.Add(new("ImageReviewedAndApproved", clock.GetUtcNow(), user));
            }
            return current;
        });
        RefreshEvidence(id, tenant, user);
        return result;
    }

    public DiagnosticArtifactContent ReadArtifact(string sessionId, string artifactId, int tenant, int user)
    {
        ValidateId(artifactId);
        var session = Read(sessionId, tenant, user);
        var artifact = session.Artifacts.SingleOrDefault(a => a.Id == artifactId && a.ApprovedBy == user && a.ExpiresAtUtc > clock.GetUtcNow())
            ?? throw new ArgumentException("Artefato indisponivel ou expirado.");
        var snapshot = session.Snapshots.Single(s => s.Id == artifact.SnapshotId);
        var content = RenderSnapshotImage(snapshot);
        if (artifact.Sha256 != Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(content))).ToLowerInvariant())
            throw new ArgumentException("Integridade do artefato nao confirmada.");
        return new(artifact, content);
    }

    // Image is reconstructed from the reviewed immutable structural snapshot. No source pixels, SVG,
    // file name, remote image URL or attachment body from the browser ever reaches storage/telemetry.
    // The image access expires in seven days; no image copy exists to survive that deadline.
    public static string RenderSnapshotImage(DiagnosticScreenSnapshot snapshot)
    {
        static string Escape(string value) => System.Security.SecurityElement.Escape(value) ?? "";
        var rows = new List<string> { "Yeshua - snapshot sanitizado v1", snapshot.Application + " / " + snapshot.Screen,
            snapshot.View + " | visible=" + snapshot.Visible.ToString().ToLowerInvariant() };
        rows.AddRange(snapshot.Fields.Select(f => f.Name + " | " + f.Classification + " | visible=" +
            f.Visible.ToString().ToLowerInvariant() + " | enabled=" + f.Enabled.ToString().ToLowerInvariant()));
        var svg = new StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"800\" height=\"")
            .Append((rows.Count * 24 + 32).ToString(CultureInfo.InvariantCulture)).Append("\" role=\"img\" aria-label=\"Snapshot sanitizado\"><rect width=\"100%\" height=\"100%\" fill=\"white\"/>");
        for (var i = 0; i < rows.Count; i++) svg.Append("<text x=\"16\" y=\"").Append((i * 24 + 24).ToString(CultureInfo.InvariantCulture))
            .Append("\" fill=\"black\" font-family=\"monospace\" font-size=\"14\">").Append(Escape(rows[i])).Append("</text>");
        return svg.Append("</svg>").ToString();
    }

    private void ValidateSnapshot(DiagnosticScreenSnapshot snapshot, SupportDiagnosticSession session)
    {
        ValidateId(snapshot.Id);
        if (snapshot.Application != session.Application || !Token(snapshot.Screen, 100) ||
            snapshot.View is not ("Form" or "List" or "Dialog" or "Custom" or "Dashboard") ||
            snapshot.Timestamp < (session.RecordingAtUtc ?? session.StartedAtUtc) || snapshot.Timestamp > clock.GetUtcNow().AddSeconds(30) ||
            snapshot.Fields is null || snapshot.Fields.Count > 30 || snapshot.Fields.Any(f => f is null || !Token(f.Name, 60) ||
                f.Classification is not ("SafeMetadata" or "IdentifierOnly") || SensitiveName(f.Name)) ||
            snapshot.Fields.Select(f => f.Name).Distinct().Count() != snapshot.Fields.Count ||
            snapshot.CausationEventId is not null && !session.Timeline.Any(e => e.Id == snapshot.CausationEventId &&
                e.Kind == "Visual" && e.Screen == snapshot.Screen && e.Visible == snapshot.Visible))
            throw new ArgumentException("Snapshot invalido. Conteudo de campos e NeverCapture sao proibidos.");
    }
    private static bool SensitiveName(string name) => new[] { "password", "senha", "token", "secret", "segredo", "prontuario", "clinical", "clinico", "document", "transcript", "descricao", "conteudo" }
        .Any(term => name.Contains(term, StringComparison.OrdinalIgnoreCase));

    private static DiagnosticClassification[] Classify(SupportDiagnosticSession session, IReadOnlyList<string> gaps)
    {
        var result = new List<DiagnosticClassification>();
        var errors = session.Timeline.Where(e => e.Kind == "Error").Select(e => e.Id).ToArray();
        if (errors.Length > 0) result.Add(new("FrontErrorObserved", "Observed", errors, "Erro de Front observado; a causa exige investigacao."));
        var failures = session.Timeline.Where(e => e.Kind == "Http" && (e.Status >= 400 || e.ErrorCode == "NetworkError")).Select(e => e.Id).ToArray();
        if (failures.Length > 0) result.Add(new("HttpFailureObserved", "Observed", failures, "Falha HTTP observada; nao determina responsabilidade ou causa."));
        var visual = session.Timeline.Where(e => e.Kind == "Visual" && e.Visible == false && e.CausationEventId is not null &&
            session.Timeline.Any(h => h.Kind == "Http" && h.Status is >= 200 and < 300 && h.CausationEventId == e.CausationEventId))
            .Select(e => e.Id).ToArray();
        if (visual.Length > 0) result.Add(new("VisualMismatch", "Observed", visual,
            "Resposta HTTP bem-sucedida correlacionada a resultado sem visibilidade. Verificar a interface; HTTP 200 nao comprova sucesso visual."));
        if (gaps.Count > 0) result.Add(new("CaptureIncomplete", "Observed", [], "Lacunas de captura impedem afirmar cobertura integral."));
        if (result.Count == 0) result.Add(new("Undetermined", "Unknown", [], "Nenhum padrao de falha demonstrado. Evidencia tecnica nao comprova correcao funcional."));
        return result.ToArray();
    }
}
