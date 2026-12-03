# Issue 96 — descoberta e execucao dos contratos HTTP

Evidencia coletada em 03/12/2026, sem alteracao de registros de producao.
Esta entrega corrige o contrato de descoberta; nao altera login, permissao,
troca de tokens, regras dos aplicativos ou infraestrutura de observabilidade.

## Inventario independente

O inventario foi obtido pelo Swagger HTTP de cada API em execucao, dentro da
rede existente dos containers. Ele foi comparado por aplicativo, verbo e rota
com TODAS as paginas do MCP publico real. A comparacao de parametros, tipos
referenciados e formatos de entrada tambem usou o pacote OpenAPI do repositorio.
Nao houve chamada de negocio para obter esse inventario.

| Aplicativo | Rotas da API | Operacoes MCP | Protocolo fora do catalogo de negocio | Execucoes reais nesta rodada |
| --- | ---: | ---: | ---: | ---: |
| APS.ADM | 1503 | 1503 | 0 | 2 |
| Central | 170 | 163 | 7 | 2 |
| Clinica | 283 | 283 | 0 | 2 |
| Fiscal | 385 | 385 | 0 | 1 |
| Memorias | 193 | 193 | 0 | 2 |
| Presenca | 166 | 166 | 0 | 2 |
| Total | 2700 | 2693 | 7 | 11 |

Resultado: nenhuma omissao acidental, duplicacao, rota exclusiva do MCP ou
divergencia de contrato de entrada encontrada nas 2693 operacoes de negocio.
[matrix.csv](matrix.csv) registra individualmente as 2700 rotas, estado da
descoberta, estado da execucao, evidencia, motivo e correcao necessaria.
[report.json](report.json) guarda totais, hashes dos snapshots, correlacoes e
limites da validacao, sem payloads de registros, tokens ou credenciais.

As sete rotas adicionais da Central pertencem a OAuth, consentimento e gestao
da sessao: GET do protected-resource, GET/POST de /oauth/authorize, POST de
/oauth/token e POST /yapi/agents/execute, GET /yapi/agents/grants e POST
/yapi/agents/revoke. O catalogo de negocio e gerado com OAuth desativado; essas
rotas sao a infraestrutura que autentica/encaminha o proprio executor. Nao sao
Commands de aplicativo ausentes nem exclusoes adicionadas na DSL nesta entrega.

## Falhas reproduzidas e correcao

1. O schema carregado nesta conversa do ChatGPT aceita apenas `application`,
   embora `tools/list` direto do MCP publico anuncie tambem `query`, `operation`,
   `offset` e `limit`. O cliente recusa esses argumentos antes de chamar o
   servidor. O adaptador de compatibilidade da Central ainda tinha esse contrato
   antigo no codigo; ele passou a compartilhar o contrato e a pagina real.
2. O schema de SAIDA do MCP unificado rejeitava metadados que o proprio servidor
   devolvia (`method` foi o primeiro campo rejeitado), alem da paginacao. Foram
   registradas 69 respostas com essa incompatibilidade no inventario ao vivo.
   A correcao descreve os onze campos reais de cada operacao e total, offset,
   limit e next, com o mesmo contrato de entrada para next.arguments.
3. A continuacao omite query/operation quando nao informados. Entradas nullable
   antigas permanecem compativeis. O validador existente passou a compreender
   a forma JSON Schema `type: ["string", "null"]`.

Nao foi criada outra ferramenta, outra API, filtro de acesso ou catalogo manual.

## Execucoes e testes

As seis APIs responderam HTTP 200/completed pelo executor generico para a
operacao GET /yapi/health/live. Tambem responderam HTTP 200/completed:

- APS.ADM: ListarLentesPlanejamentoTransporte.
- Central: ConsultarFinanceiro.
- Clinica: ConsultarServicosAgendamento.
- Memorias: ConsultarModelosVideo.
- Presenca: ConsultarIdentidades.

Os handlers dessas consultas foram inspecionados antes da chamada; as evidencias
guardam somente operacao, outcome, status e correlacao. Saude de API nao comprova
as demais regras de negocio. Nao foi feito cadastro, exclusao, upload ou mudanca
de dados de producao.

- Central: 21 testes aprovados, incluindo cliente MCP oficial, continuacao e
  destinos sinteticos para verbos, parametros de rota/query, PUT/DELETE,
  multipart, respostas e erros de contrato antes do envio.
- Operational: 23 aprovados, 2 ignorados preexistentes. O novo teste pagina o
  catalogo real embutido pelo cliente oficial nas entradas publica e privada,
  valida cada resposta com JSON Schema e testa pesquisa/identificador exato.
- Node: 9 aprovados; inventario distingue omissao real/protocolo/exclusao
  explicita, detecta schema divergente, duplicacao e continuacao invalida.

## Limites e retomada

O MCP publico direto foi percorrido integralmente, com pesquisa e identificador
exato nos seis aplicativos. A conexao gerenciada do ChatGPT ainda apresenta o
schema antigo nesta sessao. Atualizar essa conexao e repetir no cliente externo
continua pendente: nao existe ferramenta de refresh nesta sessao e a automacao
visual do navegador estava indisponivel. Nao foi apagado/recriado plugin.

A correcao candidata passou nos testes locais. Este inventario nao executou
deploy; o schema novo de saida ainda precisa ser conferido no servidor depois
da publicacao autorizada. Nao declarar o cliente do celular homologado.

A consulta fiscal de contingencia precisa de entradaFiscalContingenciaId valido;
nao foi inventado um ID. BuscarContextoPlanejamentoTransporte precisa de datas e
plantaId autorizados. Os demais metodos nao executados ficam `not_tested`, nao
indisponiveis. Escritas foram verificadas somente em destinos sinteticos, sem
homologacao integral de todas as operacoes de negocio.

Para repetir a parte de descoberta, capture novamente o Swagger HTTP das APIs
em execucao no mesmo formato do snapshot e use o cliente existente:

```sh
node scripts/operational/audit-business-catalog.mjs --api-inventory <snapshot.json> --output <diretorio-de-evidencias>
```

Esse comando nao chama business_execute. Ele produz matrix.csv, report.json e
o snapshot dos contratos MCP, registrando incompatibilidades de schema sem
confundi-las com erro de execucao de negocio.
