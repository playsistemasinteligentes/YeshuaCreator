> Checkpoint historico. Retomada integral na mesma branch/PR #105 registrada em
> [continuation/CHECKPOINT.md](continuation/CHECKPOINT.md), com matriz corrigida.

# Checkpoint de desenvolvimento — 04/12/2026

Refs #38 e Refs #89; sem merge/deploy ou Git de escrita pelo terminal.

Branch preparada/reaproveitada: `codex/task-f8731e06221442f4849a652323d7c4b5`.
HEAD/base: `786a1f0c4e4011b5db4bd58c6e6a5bc587f80d5e`.
`workspace-check.json` preserva branches/worktree e últimos commits; main contém
PR #99. `publication-check.json` registra a última consulta pública, sem PR desta
branch. Publicação posterior pelo aplicativo não está verificada; não presumir
falha e não apresentar um SHA base como commit das alterações novas.

#38 foi investigada primeiro: originais 5/6 e pending_merge continuam com
PermissionError, errno 13, pelos dois caminhos privados. Existência/integridade/
duração/fala desconhecidas. Comparação SQL parametrizada e sanitizada pelo MCP
apenas nos registros autorizados está em `../issue-38/database-comparison.json`.
Não houve cópia, áudio divulgado, limpeza, mudança de permissões ou correção
especulativa. Evidência e continuidade em `../issue-38/VALIDATION.md`.

#89 implementa localmente os quinze critérios iniciais: DSL M000006, standard
S000010, contratos tipados/source-gen, workflow/Command/saga e repositories,
política HMAC e single-flight, borda HTTP, prontidão por revisão com exportação
OTLP, contexto/propagação e drenagem, Front e manifesto limitado. Ver matriz em
`VALIDATION.md` e decisões/limites em `../../SUPPORT_DIAGNOSTIC_SESSION.md`.
Fase enriquecida de imagens/snapshot/classificação automática permanece futura;
narração revisada reutiliza referência privada do chamado. Não declarar testes
sintéticos como implantação/integração real de SQL/broker/Loki/Tempo.

Comandos e contadores finais em `verification.json`, `front-verification.json`
e `result-summary.json`. Houve falhas intermediárias reais, documentadas em
`VALIDATION.md`/`initial-failures`; usar a rodada final para resultado atual.
Não alterar HOME, ACL, credenciais, sandbox ou fixtures para superar permissões.

Geração: seis Studios com `--codegen-only`; Presenca exige a raiz do repositório
como argumento posicional, os demais usam `MYCONFIG__SOURCE`. Nunca executar
migration/banco para regenerar. Hashes de 12.184 Custon preexistentes permaneceram
iguais durante a geração; modificações intencionais de adapters estão no diff.
Restaurar os Program.cs preexistentes e hunks não relacionados de EndPoints.cs
se regenerar: o gerador atual sobrescreve customizações antigas fora de Custon,
inclusive OAuth/MCP. `generation-scope.json` registra essa preservação. Manter
somente novos vínculos diagnósticos e a metadata paginada vigente. Restaurar o
dicionário bootstrap da Engine, acrescentando só os três campos standard nas
quatro entidades; não deixar o dicionário de outro Studio na Engine. Não aplicar
a DSL de outro app ao APS.Cadastros inativo. Nenhum mecanismo de geração paralelo
foi adicionado ao produto.

Dependências browser estão em `.artifacts/issue-89` (ignorado): Playwright 1.56.1,
Chromium, bibliotecas extraídas/verificadas, sem instalação no sistema. Se esse
cache não sobreviver à retomada, reinstalar no workspace conforme relatório,
sem contornar proteções. Variáveis: NODE_PATH, PLAYWRIGHT_BROWSERS_PATH,
LD_LIBRARY_PATH apontando para essas pastas; regressões usam
PLAYWRIGHT_CHANNEL=default. Arquivos de teste reais permanecem em tests/Front.

A publicação está preparada para o mecanismo do aplicativo. Texto revisável em
`PR_DRAFT.md`; preferir PRs separadas quando o publicador permitir. Não repetir
trabalho nem publicar outra branch sem inspecionar novamente o estado remoto.
