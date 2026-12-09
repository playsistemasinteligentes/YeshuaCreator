# Issue #89 — revisão para homologação em 09/12/2026

## Continuidade após confirmação do destino — 15:41 UTC

O operador confirmou expressamente `YESHUA_CENTRAL` no servidor
`29f1f197bc1d` como destino pretendido para a migration. A confirmação não
especificou se o ambiente é de homologação; essa identificação permanece
necessária conforme a autorização anterior, que exclui produção e ambiente
incerto. Foi solicitada a confirmação, sem pedir nova autorização da migration.

`destino-confirmado-preflight.json` registra consultas exclusivamente de
metadados: identidade coincidente, 13 registros no ledger completo, tabelas
diagnósticas ausentes, nenhuma das 12 colunas diagnósticas presentes e presença
das tabelas standard e de referência. O ledger inclui S000007, não listado na
seleção parcial anterior. A ferramenta MCP aceita somente SELECT; o resultado
`CanAlter=1` descreve a credencial interna do MCP, não disponibiliza conexão de
escrita ao Studio. Nenhum dado de negócio foi consultado ou alterado.

As variáveis de conexão do Studio estão ausentes, o appsettings não configura
as três conexões e `/root/YeshuaPrivate/production/credentials.json` retornou
`PermissionError`. Não foi alterada permissão ou tentado contorno. É necessário
um mecanismo autorizado que disponibilize a conexão ao Studio e permita
conferir os destinos de schema e de projeção de autorização. Nenhuma migration
foi executada; sem ela não há schema pós-aplicação ou teste integrado real de
SQL/broker/Worker/Front com ingestão e correlação Loki/Tempo. Também não foram
informados aplicativo, tenant, ator, chamado e fluxo de teste autorizados; não
foram criados dados presumidos. A matriz abaixo continua válida.

O PR #105 foi novamente consultado: aberto, draft e sem merge; head remoto
`8d50ba246eaafa30bbb96d7c9cffa66d99ac1bec` igual ao HEAD local no início desta
continuidade, zero check runs e zero statuses, status agregado `pending`.
A descrição remota ainda menciona `6ecbcccf`; a publicação deste checkpoint
pelo aplicativo ainda não foi verificada. Sem deploy ou merge.

As seções seguintes descrevem o checkpoint anterior; sua afirmação de que o
destino pretendido não havia sido informado foi superada pela confirmação acima.

Refs #89 e Refs #38. O operador autorizou compilar a solução e executar as
migrations **no banco Central de homologação**, após confirmar o destino e o
ambiente. Não autorizou aplicação em produção ou ambiente de identidade incerta,
merge ou deploy. Esta autorização substitui a restrição histórica de migration
registrada no checkpoint de 04/12 somente para o destino de homologação confirmado.

A aplicação **não foi executada**: o destino de homologação, sua identidade
independente, credencial/perfil de escrita e escopo da sessão de teste ainda não
foram informados nem identificados. A ausência dessas informações não é recusa
da autorização de homologação e não autoriza presumir que o alias abaixo é teste.

## Destino observado, somente leitura

`central-alias-readonly.json` mostra que o alias MCP Central respondeu em
09/12/2026 às 09:51 UTC com `DB_NAME()=YESHUA_CENTRAL` e
`SERVERPROPERTY('ServerName')=29f1f197bc1d`, além de VIEW DEFINITION=1. Essas
identidades não estabelecem se esse ambiente é homologação. As tabelas de sessão
e pacote são ausentes e existem zero das 12 colunas diagnósticas nas quatro
tabelas standard. A consulta não leu registros de negócio nem executou DDL.

`central-ledger-readonly.json` mostra S000001–S000005, S000008–S000009 e
M000001–M000005 conforme registrados no alias; S000010 e M000006/M000007 ainda
não constam da seleção. Isso descreve apenas o alias observado, não o destino
futuro de homologação ou sua autorização. O MCP disponível para banco é SELECT,
não oferece uma conexão de escrita para aplicar migrations.

## Revisão da migration e preservação

`sql-dsl-gerado-revisao.sql` contém o SQL gerado **offline para revisão** pelas
migrations e pelos campos standard. O teste `support-migration-review.trx` passou:
M000006 gera duas tabelas com campos standard e quatro FKs para tenant/usuário;
S000010 acrescenta três colunas anuláveis em cada uma de ySaga, ySagaStep,
yInbox e yOutbox; M000007 declara Commands e não gera SQL de schema. O teste
rejeita DROP, DELETE, TRUNCATE, UPDATE, MERGE e ALTER COLUMN nesse SQL. Isso não
é revisão de outras migrations eventualmente pendentes na base alvo.

O caminho oficial `--database-only` lê ReadConectionString antes de
WriteConectionString. O Studio instancia UnitOfWork com `checkAndCreateDatabase`
e pode criar a base se ela não existir. Também projeta autorizações e pode usar
uma conexão CentralAuthorizationConectionString diferente. A seleção do histórico
pela Engine usa mínimo/máximo do ledger, não uma prova de que não há lacunas.
Cada migration SQL e sua inserção no ledger usam transação própria; a projeção de
autorização tem transações próprias, não uma transação global da execução.

Antes da execução futura é necessário identificar exatamente servidor/base e
ambiente de homologação por configuração e evidência independente, confirmar que
a base existe, conferir acesso de escrita autorizado, ledger completo e schema,
conexão da projeção de autorização, migrations anteriores e efeitos sobre dados.
Qualquer migração fora do escopo ou identidade divergente impede a execução.
Não usar um servidor/base inferido do alias, não criar banco e não aplicar SQL
manualmente para contornar o Studio. A autorização de staging não autoriza deploy.

## Matriz atual de aceite

A matriz dos 15 critérios e da fase enriquecida continua em
`../continuation/VALIDATION.md`. Nenhum critério dependente de ambiente real foi
promovido a aceite integral nesta rodada.

| Item | Evidência desta rodada | Resultado e limite |
|---|---|---|
| Migration e preservação | Build do Studio e teste do SQL gerado offline | Passaram; nenhuma migration executada, sem validação do schema pós-aplicação |
| Prontidão, política, isolamento e falha segura | 38 testes Central aprovados; 3 skips de testes opt-in | Componentes/fixtures locais; SQL/broker/ingestão reais não comprovados |
| Worker | Nova composição resolve handler e registry reais do Worker sem iniciar hosted services | Passou com SQL/storage sintéticos; não demonstra execução de saga/worker real |
| Loki/Tempo | Cliente concreto fez consulta GET de sessão aleatória vazia | Passou em backends acessíveis; sem ingestão ou correlação de uma sessão real |
| Front | 30 testes Node e 19 verificações Chromium diagnósticas | Passaram com API simulada; sem navegador contra o ambiente real |
| Engine | 38 testes de regressão selecionados, incluindo o teste novo do SQL gerado | Todos passaram; não acessam banco |
| Privacidade e fase enriquecida | Testes anteriores e atuais de limites, isolamento e Front | Nenhum áudio privado foi lido; homologação integrada continua pendente |

Rodada final: 38 testes Central aprovados e 3 skips opt-in; 38 testes Engine
aprovados; 1 consulta GET real Loki/Tempo aprovada; 30 testes Node e 19
verificações diagnósticas em Chromium aprovados. O teste Worker está incluído
na contagem Central. Builds Studio/API/Worker/Front passaram.

O teste de composição Worker falhou duas vezes inicialmente por configurações
obrigatórias ausentes na fixture (`YeshuaProcessing:Scope`, depois provider Disk).
A fixture recebeu valores sintéticos explícitos e o teste final passou; os dois
TRX/logs de falha estão preservados. Essas falhas não foram falhas de produção.

Testes opt-in para SQL/broker/live continuam não executados. A prova real precisa
usar um caso de uso assíncrono declarado na DSL, executar API/Worker da revisão,
criar a sessão autorizada, verificar persistência e drenagem, e observar ingestão
e correlação dos mesmos IDs em Loki/Tempo. Uma consulta vazia não prova isso.

## PR e publicação

`pr-105-readonly.json`: [PR #105](https://github.com/playsistemasinteligentes/YeshuaCreator/pull/105)
aberto/draft, sem merge, head remoto `bed9d769b4812b4dd34b675fad1f4bcb38be44e6`
igual ao head local na consulta de 09/12 às 09:51 UTC; mergeable/clean naquele
momento. Zero check runs, zero statuses e zero reviews; status agregado pending.
Isso não equivale a CI aprovado. A descrição remota ainda descreve o head anterior
`6ecbcccf...` e afirma que a fase enriquecida está pendente; o texto local
`../PR_DRAFT.md` prepara a atualização. Publicação das alterações desta rodada
pelo aplicativo após o turno ainda não foi verificada.

#38 segue inconclusiva por acesso autorizado ausente aos arquivos originais e
chunks, sem divulgação de áudio, mudança de permissões ou correção especulativa.
