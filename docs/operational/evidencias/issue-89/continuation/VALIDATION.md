# Retomada integral da issue #89 — 04/12/2026

Refs #89 e Refs #38. **Entrega integral ainda não comprovada.** Nenhum merge,
deploy, migration, escrita SQL de negócio, publicação em broker ou acesso a áudio
privado foi executado. A branch e o trabalho anterior foram reaproveitados.

A declaração anterior de que os quinze critérios estavam implementados e cobertos
não comprovava seu aceite integral. Esta matriz substitui essa interpretação.
A fase enriquecida recebeu implementação nesta retomada; os impedimentos de
homologação real continuam explícitos. A resposta de esclarecimento de hoje foi
considerada: a interrupção anterior foi prematura, sem autorização para reduzir
escopo, e o bloqueio da #38 não impedia desenvolver a #89.

## Fonte, branch e publicação

- Texto integral remoto relido: `issue-89-remote.json`; atualização remota
  2026-12-02T15:45:29Z, sem comentários na consulta.
- Branch preservada: `codex/task-f8731e06221442f4849a652323d7c4b5`.
- HEAD inicial local/remoto: `6ecbcccfbbe9999419d890ad9812193fc44cfdb9`.
- PR #105 confirmado aberto/draft, sem merge; sem reviews/check-runs/statuses
  publicados na leitura. `remote-check.json` e `remote-check-final.json` são os
  recibos; ausência de checks não é aprovação de CI.
- As alterações desta retomada estão no workspace. Seu novo SHA e sua publicação
  posterior pelo aplicativo não foram verificados. Não usar palavras de encerramento automático.

## Matriz dos quinze critérios originais

“Local” abaixo significa código e testes do cenário indicado, não homologação da
implantação. “Pendente real” não foi convertido em aceite com base em mocks.

| # | Critério original | Implementação / evidência executada | Aceite operacional pendente |
|---|---|---|---|
| 1 | Demonstração só após prontidão real | Workflow exige Ready recente; Front confirma storage e exclusão de aba; teste de camada ausente e navegador sem Web Locks | API/Worker da revisão e pipeline entregando captura da sessão real |
| 2 | API aplica D2 imediatamente | Single-flight, cache, concessão e borda HTTP; Kestrel com receiver/logger reais nos testes Shared | Aplicativo real, autoridade, configuração OTLP e schema disponíveis |
| 3 | Worker atualiza sob demanda | Propagação/renovação em registros e teste de concorrência/isolamento; confirmação assinada de revisão | Worker e registro persistido reais no escopo aprovado |
| 4 | Polling inalterado | Padrão 30 s/mínimo 5 s preservado, testes de geração/reconciliação | Nenhuma alteração operacional efetuada |
| 5 | Sem nova rede nas operações normais | Caminho sem sessão retorna antes do cache/captura; teste de Promise/rede e alocação; novos TraceIds só em sessão já autorizada | Cobertura local aprovada; não é benchmark da produção |
| 6 | Sessão acompanha a mesma aba | SPA/reload, outra aba e popup com sessionStorage clonado exercitados; Web Locks impede reutilização concorrente | Homologação nos navegadores do operador; contexto seguro e Web Locks são requisito de prontidão |
| 7 | Ação, HTTP e erro correlacionados | CausationEventId, HttpStarted/RequestEventId e tupla causal; erro sem texto bruto; navegador e workflow | Fluxo autenticado real com os serviços da revisão |
| 8 | DiagnosticSessionId em logs/traces, fora de labels | Logger de transições inclui TraceId em sessão autorizada; publisher/metrics/propagação testados | Ingestão/retenção seletiva de uma sessão real; consulta vazia não comprova entrega |
| 9 | Assíncrono continua correlacionado na drenagem | Contexto persistido/transportado, concessão limitada e recusa de novas cadeias; janela termina antes da consolidação | SQL/broker/Worker reais numa mesma cadeia; testes de infraestrutura estão skipped |
| 10 | Encerrar não fecha chamado | Stop, consolidação e revisão tardia não abrem/fecham chamado; testes de idempotência | Sem alteração do estado de chamado real nesta execução |
| 11 | Referências Loki/Tempo sem cópia integral | Cliente concreto com deadlines de corpo/total e teto de bytes; revalida app/sessão/revisão/tenant/ator; verifica spans e tuplas; cobertura por chamada; consulta somente de leitura aos backends reais passou | Produção de evidência da revisão, indexação, spans retidos e continuação real; não foi inserida telemetria sintética nos serviços reais |
| 12 | NeverCapture excluído | Sem valores/headers/query/payload/erro bruto; snapshots estruturais; imagem derivada com revisão, bytes versionados, hash e prazo; testes de segredo sentinela e acesso cruzado | Fluxo real completo de narração/transcrição e inspeção autorizada de seus artefatos; nenhum áudio privado foi lido |
| 13 | Captura não muda resultado principal | Falhas de contexto, rede, política e pipeline preservam resultado; servidor HTTP que trava após headers termina no deadline; controle do Front com prazo e retirada de Ready; consolida Partial | Falhas reais da implantação não foram induzidas; não interromper serviços para testar |
| 14 | Concorrência, prazo, limite, tenant e falha segura | Suites Shared/Central e regressões executadas; provas de quotas e isolamento | Concorrência/locks SQL e transporte real ainda sem execução autorizada |
| 15 | HTTP 200 com resultado visual oculto | Chromium demonstra ação → HTTP 200 → resultado oculto, snapshot, revisão de imagem e navegação causal | Cenário local aprovado; não declara reprodução do chamado original em produção |

## Fase enriquecida

| Item | O que funciona localmente | Limite / prova ainda necessária |
|---|---|---|
| Narração e transcrição | Fluxo existente de gravação/revisão; referência privada atualizada mesmo após EvidenceReady; envio da aba solicita atualização; link abre relato pelo Command existente | Sem nova cópia ou hash de áudio. Original/chunks e transcrição real não foram inspecionados; processamento real depende da implantação/escopo |
| Snapshot sanitizado | Estrutura, tipo de vista e visibilidade, com campos declarados seguros; cinco snapshots, trinta campos; ligação ao resultado visual | Não contém DOM, valores ou pixels originais. Classificação desconhecida é excluída. Páginas customizadas usam provedor explícito |
| Imagem opcional revisada | Prévia de SVG derivada do snapshot, consentimento explícito, três imagens, hash/tamanho, auditoria, leitura privada e prazo de sete dias; prévia e servidor com mesmo hash canônico | Não aceita SVG/URL/pixels arbitrários do navegador. Bytes são reconstruídos de metadata imutável; não há cópia persistida de imagem |
| Resumo/classificação | VisualMismatch exige mesma causa e HTTP 2xx; FrontErrorObserved/HttpFailureObserved/CaptureIncomplete/Undetermined; IDs dos eventos justificam a classe | É classificação de observação, sem afirmar causa raiz ou sucesso funcional |
| Navegação assistida | Chamado → lista de até vinte coletas → pacote → evento → HTTP/cobertura → consultas Loki/Tempo e IDs; acesso ao relato e imagem privados | Sem acesso automático ao Grafana/backend. A referência não concede autorização; dados reais ainda não homologados |

## Completude e custo

- Encontrar um trace não prova cobertura. Cada HTTP concluído precisa da admissão,
  tupla completa, D2 confirmado, log e span correspondentes. HTTP admitido sem fim
  é lacuna. Tuplas adicionais em Loki/Tempo sem contraparte também são lacunas.
- O recibo de encerramento declara IDs pendentes e perda local; lacunas de envio
  apos o Stop nao desaparecem da classificacao de completude.
- Transições assíncronas sem identidade ou sem encerramento observado produzem
  lacuna; a execução de negócio pode continuar após a janela. Não inferir que
  ausência de evento terminal significa falha do negócio.
- Complete limita-se às admissões e identidades conhecidas, dentro dos limites e
  sem lacunas. Não prova eventos nunca recebidos nem estado funcional correto.
  V1 Complete é reclassificado Partial na leitura, sem fabricar nova evidência.
- Até 1.000 linhas e vinte traces; respostas até 2 MB, deadline de cinco segundos
  incluindo corpo e total de quinze segundos. A margem de ingestão de quinze
  segundos usa a mesma saga, sem alongar D2 nem reduzir polling.
- Sem sessão: nenhuma nova rede, Activity, captura ou conversão de TraceId nas
  transições alteradas. Métricas preservam labels agregados.

## Testes e resultados

Rodada final: **178 testes .NET aprovados, zero falhas, dois skips de infraestrutura;
30 testes Node e 19 verificacoes diagnosticas Chromium aprovados**. Os tres builds
Central (API/Worker/Front) passaram. Browser live nao foi executado.

Resultados executados e comandos em `verification.json`/`front-verification.json`,
com TRX e logs por suite. `result-summary.json` consolida a rodada atual. As
provas reais e sintéticas são separadas ali.

- .NET: Central (workflow, novos Commands, cliente concreto), Shared (incluindo
  Kestrel, single-flight, propagação, publisher e métricas), aplicação e Engine.
- Builds: Central API, Worker e Front; geração Central somente --codegen-only.
- Exportação nativa `--export-api-contract`: três novos Commands autenticados,
  sem Swagger/SQL/serviço em execução, ver `api-contract-check.json`.
- Front: 30 testes Node; Chromium com 19 verificações diagnósticas; regressões
  Ajuda em cinco aplicativos, áudio/revisão simulados, troca Central/Clínica e
  cache/reload. Não gravou áudio privado nem screenshots de dados reais.
- SQL e broker: dois testes opt-in compilados, **não executados** por falta de
  configuração/escopo aprovado. Browser live: **não executado**, com motivo
  registrado; exit 0 da guarda de skip não é prova de integração.
- Loki/Tempo reais: GETs de consultas limitadas e filtradas por sessão aleatória,
  via cliente concreto, sem inserir logs/spans ou consultar conteúdo de contas.
  Respostas vazias com sintaxe/protocolo válidos não comprovam ingestão da revisão.

Houve falhas intermediárias reais, corrigidas: namespace da nova DSL; fixture de
Front importando duas versões do módulo; inserção de TraceId no construtor errado;
expectativa de estado Expired quando a coleta encerrada já era Consolidating; e
assert de MIME sobre JSON escapado no teste dos novos adapters. Registros em
`initial-*.txt`/`initial-*.trx`. Não ocultar essas falhas; usar a rodada final para
resultado atual. O runner foi ajustado para não reaproveitar contadores de TRX
antigo quando um build falha.

## Impedimentos reais e próxima prova

1. `central-schema-readonly.json` e `central-schema-readonly-final.json`: em 20:43 e 21:30 UTC o alias Central apontava para
   YESHUA_CENTRAL com VIEW DEFINITION=1. As duas tabelas diagnósticas não existiam
   e nenhuma das novas colunas standard estava visível nos quatro internos.
   Sem esse schema a cadeia da revisão não pode operar nesse banco. Nenhum DDL
   ou migration foi executado; a consulta leu somente metadados do sistema.
2. Não foram fornecidos escopo SQL exato de teste, tenant/ator/chamado/cliente,
   cenário de fila e credenciais de teste para a reprodução integrada. A pergunta
   enviada ao operador permanece pendente; ausência de resposta não é aprovação.
3. Acesso aos backends de telemetria e MCP health funcionou. Isso não confirma
   a revisão executando na API/Worker, seu exportador OTLP ou as migrations.
4. Para a cadeia SQL/broker/Front, identificar um caso de uso com transporte
   assíncrono declarado na DSL. Detalhar um CRUD não exercita RabbitMQ. Os probes
   de broker/SQL e o browser live são complementares; não são uma prova única já
   executada. A execução do caso integrado e a correção de eventuais falhas reais
   continuam pendentes após disponibilização/autorizações necessárias.
5. Testes preparados não criam banco, tabelas, filas ou topologia, nem fazem
   migration/deploy. O teste de broker requer fila existente isolada aprovada e
   publica/consome um envelope sintético. Nunca apontar uma suite destrutiva para
   a base existente nem usar um perfil de outro tenant para desbloquear.
6. #38 segue pendente de acesso autorizado a originais/chunks 5/6; evidências
   anteriores foram preservadas, sem nova tentativa de contornar permissões.

A retomada não se encerra por prazo. O checkpoint registra trabalho e provas
locais e o impedimento para as etapas operacionais dependentes. Não declarar
aceite integral, publicação do incremento, merge ou deploy com base neste texto.
