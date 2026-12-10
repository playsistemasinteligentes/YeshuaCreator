# Checkpoint da retomada integral — 04/12/2026

Branch/worktree originais preservados. HEAD inicial local/remoto do PR #105:
`6ecbcccfbbe9999419d890ad9812193fc44cfdb9`. Nenhum Git de escrita pelo terminal.
O incremento deste checkpoint ainda depende da publicação posterior pelo app;
não confundir esse HEAD com SHA das alterações novas. Refs #89 e Refs #38.

Correções/implementação locais:

- Cliente concreto com deadline de corpo/headers e total, teto de bytes, validação
  app/sessão/revisão/tenant/ator, consultas por IDs e comparação de tuplas causais.
- Admissão HttpStarted e conclusão RequestEventId, recibo final de IDs pendentes; lacunas de HTTP sem fim, de
  contraparte e de continuidade assíncrona; manifesto v2 e v1 reclassificado.
- TraceId ativo nas transições D2 Saga/Inbox/Outbox, preservando baseline.
- Narração revisada depois do pacote atualiza referência idempotente na consulta.
- Snapshot estrutural, imagem derivada revisada com hash/tamanho/prazo e acesso
  privado, classificação baseada em evidência e navegação chamado/coleta/evento.
- Web Locks em contexto seguro só para a coleta; protege popup com storage copiado
  e reload, sem criar rede no caminho normal. Troca de ator elimina UI privada.
- DSL M000007 com três Commands; geração Central apenas --codegen-only. Program.cs,
  comportamento normal e bootstrap da Engine preservados; sem migration real.
- Grace de ingestão de 15 s após a drenagem, na mesma saga, sem alongar D2/polling.

Rodada final: 178 testes .NET aprovados, dois skips SQL/broker; 30 Node e 19
verificacoes Chromium aprovados, com tres builds Central aprovados. O controle
HTTP do Front tem deadline de 10 s e nao preserva Ready apos verificacao falha.

Testes e contadores finais: verification.json, front-verification.json,
result-summary.json, TRX/logs. Falhas intermediárias preservadas em initial-*.
A matriz completa e as limitações são VALIDATION.md; não presumir aceite integral.

Impedimentos reais:

- Metadata SQL read-only do alias Central confirmou YESHUA_CENTRAL, VIEW DEFINITION
  =1 e ausência das duas tabelas diagnósticas e das novas colunas standard.
- Não existe aprovação para migration/deploy nesta ordem. Nenhuma escrita de
  negócio SQL ou broker foi realizada. Não criar infraestrutura para contornar.
- Tenant/ator/chamado/cenário de transporte e acessos de teste seguem pendentes.
  Probes SQL/broker estão compilados e skipped; browser live ficou sem executar.
  Broker probe requer fila existente isolada expressamente aprovada; não cria
  fila/topologia. Browser Detail não exercita fila; escolher fluxo DSL assíncrono.
- MCP health e GETs limitados do cliente concreto em Loki/Tempo reais passaram,
  com sessão aleatória vazia. Não validam entrega/retencão de uma sessão real.
- #38 mantém o bloqueio privado anterior, sem acesso/contorno/cópia de áudio.

Continuidade quando houver escopo/ativação autorizados: verificar novamente
schema/identidade da revisão, executar fluxo com SQL/Worker/broker/Front/Loki/Tempo,
comparar tuplas e retenção reais, investigar falhas observadas, atualizar matriz
e PR. Não fechar #89 nem usar Closes enquanto o aceite integral faltar. Sem merge
ou deploy. A execução não parou por prazo; as próximas etapas dependem do escopo e
da ativação que esta ordem não autoriza presumir.
