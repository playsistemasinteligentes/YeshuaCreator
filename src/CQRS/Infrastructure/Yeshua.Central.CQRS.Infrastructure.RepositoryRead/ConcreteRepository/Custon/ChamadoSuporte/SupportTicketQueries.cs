using IRepository.Read;

namespace Read.Repository;

public partial class ChamadoSuporteReadRepository
{
    public int ContarAbertosDoUsuario()
        => _unitOfWork.ExecuteScalar<int>(@"SELECT COUNT(*) FROM ChamadoSuporte
            WHERE TenantID=@TenantID AND UserId=@UserId AND Status=1 AND Deleted=0;",
            new { TenantID = _executionContext.TenantID, UserId = _executionContext.UserId });

    public IReadOnlyList<SupportTicketSummary> ListarAbertosDoUsuario(int pagina, int tamanhoPagina)
        => _unitOfWork.Query<SupportTicketSummary>(@"
            WITH pagina AS (
                SELECT Id,Assunto,Aplicativo,TituloTela,AbertoEmUtc FROM ChamadoSuporte
                WHERE TenantID=@TenantID AND UserId=@UserId AND Status=1 AND Deleted=0
                ORDER BY AbertoEmUtc DESC,Id DESC OFFSET @Offset ROWS FETCH NEXT @Size ROWS ONLY
            )
            SELECT t.Id AS ChamadoId,t.Assunto,t.Aplicativo,t.TituloTela,t.AbertoEmUtc,
                d.Id AS ColetaId,CASE WHEN s.Status=3 THEN 'Failed'
                    ELSE JSON_VALUE(d.EstadoJson,'$.status') END AS ColetaEstado,
                JSON_VALUE(b.ManifestoJson,'$.completeness') AS ColetaCompletude
            FROM pagina t
            OUTER APPLY (SELECT TOP(1) Id,EstadoJson FROM SessaoDiagnosticaChamado
                WHERE ChamadoId=t.Id AND TenantID=@TenantID AND UserId=@UserId AND Deleted=0
                ORDER BY TRY_CONVERT(datetimeoffset,JSON_VALUE(EstadoJson,'$.startedAtUtc')) DESC,Id DESC) d
            OUTER APPLY (SELECT TOP(1) Status FROM ySaga
                WHERE EntityType='SessaoDiagnosticaChamado' AND EntityId=d.Id
                    AND Type='ConsolidarEvidenciaDiagnosticaSaga' AND TenantID=@TenantID AND UserId=@UserId
                    AND ProcessingScope=@Scope AND Deleted=0 ORDER BY Id DESC) s
            LEFT JOIN PacoteEvidenciaDiagnostica b ON b.Id=d.Id
                AND b.TenantID=@TenantID AND b.UserId=@UserId AND b.Deleted=0
            ORDER BY t.AbertoEmUtc DESC,t.Id DESC;",
            new { TenantID = _executionContext.TenantID, UserId = _executionContext.UserId,
                Offset = checked((pagina - 1) * tamanhoPagina), Size = tamanhoPagina,
                Scope = _executionContext.ProcessingScope }).ToArray();

    public SupportTicketData? BuscarDoUsuario(string id)
        => _unitOfWork.Query<SupportTicketData>(@"
            SELECT t.Id,t.Aplicativo,t.Modulo,t.Tela,t.TituloTela,t.Rota,t.Caminho,t.Versao,
                t.FusoHorario,t.MomentoClienteUtc,t.Assunto,t.Descricao,t.Status,
                u.Id AS UploadId,u.Status AS UploadStatus,s.Id AS SagaId,s.Status AS SagaStatus,
                step.Status AS StepStatus,step.Payload AS TranscriptPayload
            FROM ChamadoSuporte t
            OUTER APPLY (SELECT TOP(1) f.Id,f.Status,f.OperationalEntityId FROM yFileUpload f
                WHERE f.EntityType='ChamadoSuporte' AND f.EntityId=t.Id
                  AND f.TenantID=@TenantID AND f.UserId=@UserId AND f.Deleted=0 ORDER BY f.Id DESC) u
            LEFT JOIN ySaga s ON s.EntityType='ChamadoSuporte' AND s.EntityId=t.Id
                AND REPLACE(s.CorrelationId,'-','')=REPLACE(u.OperationalEntityId,'-','')
                AND s.TenantID=@TenantID AND s.ProcessingScope=@Scope AND s.Deleted=0
            LEFT JOIN ySagaStep step ON step.SagaId=s.Id AND step.Deleted=0
            WHERE t.Id=@Id AND t.TenantID=@TenantID AND t.UserId=@UserId AND t.Deleted=0;",
            new { Id = id, TenantID = _executionContext.TenantID, UserId = _executionContext.UserId, Scope = _executionContext.ProcessingScope }).FirstOrDefault();
}
