# Contratos nativos de API para o MCP

Decisao do operador em 03/12/2026: a Engine deve fornecer os contratos usados
pelo MCP, sem depender da geracao Swagger. Swagger permanece documentacao.

## Correcao

- A Engine gera `BusinessApiContract.Metadata.cs`, com identidade, retorno
  tipado e exclusoes da DSL. Read/ReadQuery usam `State<DataPagination<DTO>>`;
  CRUD, consultas de FK e use cases preservam seus respectivos tipos reais.
- O exportador gerado `--export-api-contract` combina essa definicao com o
  binding HTTP do ASP.NET e a metadata de serializacao .NET dos tipos compilados.
  Inclui endpoints manuais. Nao resolve ISwaggerProvider nem chama uma API.
  Toda introspeccao ocorre no build/export offline, fora do caminho quente.
- O filtro opcional Swagger usa a mesma definicao tipada. A correcao nao muda
  rotas executadas, corpo JSON, permissao ou comportamento de negocio.
- O pacote usa OpenAPI 3.1 como formato estatico de intercambio com o adaptador
  existente; esse formato permite JSON Schema nullable sem depender de Swagger.
  O leitor preserva compatibilidade com os pacotes anteriores OpenAPI 3.0.
- Parametros tipados de rota, como `{fotoId:int}`, viram `{fotoId}` no template
  da URL HTTP. O ID anterior da operacao permanece intacto.
- O preparador usa binarios temporarios separados por aplicativo, preservando
  as versoes de dependencias de cada host e evitando arquivos de uma API local
  em execucao. Valida o pacote antes de descartar os binarios temporarios.

## Inventario

| Aplicativo | Antes | Depois |
| --- | ---: | ---: |
| APS.ADM | 1503 | 1503 |
| Central | 163 | 163 |
| Clinica | 283 | 283 |
| Fiscal | 385 | 385 |
| Memorias | 193 | 193 |
| Presenca | 166 | 166 |
| Total | 2693 | 2693 |

A comparacao por verbo, rota e identificador nao encontrou diferencas. Os
hashes dos contratos finais estao em [inventory-comparison.json](inventory-comparison.json).
O modo de validacao do adaptador real confirmou `Validated 2693 published business operations`.

## Regressao do Read paginado

A tentativa real anterior de `Fiscal.HTTP.POST./yapi/ContingenciaFiscal/ReadContingenciaFiscal`
retornou HTTP 200 com `invalid_destination_response`, correlacao
`6b118004000000003c9de60f5d526673`. Foi solicitada pagina 1, com 5 registros,
sem contagem total. O contrato antigo descrevia uma entidade unica.

O teste integrado `NativeApiContractTests` usa um host sem nenhum servico
Swagger registrado. Exporta o contrato da Engine, executa pelo receiver MCP e
valida a pagina realmente devolvida. Uma resposta incompatível continua sendo
recusada. O mesmo teste exerce um endpoint manual GET com parametro de rota e
query, e confere descoberta multipart. Destinos e dados sao sinteticos.

## Verificacao

- Engine/Studio: compilados; 10 testes de geracao aprovados.
- Central/MCP: 22 testes aprovados, incluindo a regressao nativa, transporte
  HTTP real do host sintetico, contrato, rotas, multipart e validacoes existentes.
- Operational/MCP: 23 aprovados e 2 ignorados preexistentes; o cliente oficial
  validou descoberta, schemas e paginacao nas entradas publica e privada.
- Preparador Python: 6 testes aprovados; 2 testes de Bash/Linux ignorados nesta
  maquina Windows. O fluxo de exportacao nativa e a separacao das dependencias
  por aplicativo foram exercitados.
- Os seis Studios e APIs foram compilados e exportaram seus contratos nativos.
  O pacote final foi validado pelo adaptador da Central, sem banco ou listener.
- `git diff --check` sem erros. Avisos de auditoria NuGet/avisos preexistentes
  de compilacao nao foram transformados em refatoracoes paralelas.

Nenhum deploy foi executado nesta correcao. O Read do Fiscal ainda precisa ser
repetido no MCP de producao apos publicacao autorizada; testes sinteticos e
inventario completo nao equivalem a homologar todas as operacoes de negocio.
