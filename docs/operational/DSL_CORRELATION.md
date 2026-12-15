# Correlacao entre DSL, documentacao e fontes

## Contrato

O nome do metodo que preenche textos ajuda a leitura humana. A identidade da
documentacao e sua navegacao pertencem aos dados gerados pela Engine, sem
deduzir entidades ou metodos pelos nomes dos auxiliares ou por semelhanca textual.
O mesmo modelo `Documentacao` continua sendo usado em todos os elementos.

Cada documento recebe automaticamente `element`, com `id`, `application`,
`kind`, `name` e, quando houver, `parent` e `direction`. Tipos: `entity`, `field`,
`operation`, `parameter`. Exemplos de identidades estaveis:

- `Clinica/entity/Sesoes`
- `Clinica/entity/Sesoes/field/PacienteId`
- `Clinica/operation/Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas`
- `Clinica/operation/Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas/input/ModeloConsulta`

Renomear o auxiliar documental nao muda esses IDs. Aplicativos e proprietarios
diferentes nao compartilham identidades apenas por terem um campo com o mesmo nome.

## Relacoes e origem

`relations` distingue propriedade (`contains`/`belongsTo`), chave estrangeira
(`foreignKey`), uso no contrato HTTP (`uses`) e referencia documental explicita
(`references`). O exportador gera as relacoes inversas, mantendo seu tipo.
Uma referencia de negocio nao e registrada como chamada de funcao.

As FKs vem de `FK(entidade, coluna)` na DSL. O piloto liga, por exemplo,
`Sesoes.PacienteId` a `Paciente.Id`, nos dois sentidos. Os parametros da
recorrencia tambem apontam os campos de cadastro e os parametros de saida que
fornecem seus valores. `ModeloConsulta` e `VersaoModeloConsulta` apontam para
`ConsultarServicosAgendamento`, sem inventar uma coluna de versao no cadastro.

`declaration` identifica arquivo relativo ao checkout e linha da associacao na
DSL, informados pelo compilador (`CallerFilePath`/`CallerLineNumber`). Caminhos
fora da raiz de exportacao nao sao publicados como absolutos. O comando oficial
ja executa o Studio na raiz do checkout. `documentationSource` identifica o
metodo estatico que preenche os textos. Os vinculos sobrevivem a consolidacao e
as copias de entidades/colunas. O runner normal nao instancia esses documentos.

`sourceSymbols` usa as mesmas chaves do indice Roslyn existente:
`assembly|XML-documentation-ID`. Classes, propriedades e metodos incluem seu
proprietario; metodos incluem assinatura e parametros, distinguindo sobrecargas.
Os simbolos de entidades/DTOs e receivers sao obtidos dos tipos compilados usados
pela API. Assinatura nao suportada gera aviso, sem substituir outro simbolo.

Elementos internos ou explicitamente excluidos nao entram no registro publico.
Relacoes indisponiveis sao classificadas em `unavailableRelations`; nao sao
transformadas em documentos inventados. O loader rejeita relacoes publicas
penduradas. Isso nao altera autorizacao para executar operacoes de negocio.

## Mesmas ferramentas, nos dois sentidos

A descoberta usual da operação já prepara `sourceCommitSha` e os argumentos de
navegação de `sourceSymbols`, `declaration` e `documentationSource` na própria
ficha. Essa preparação acontece uma vez ao carregar o catálogo. O último campo
leva ao autor dos textos; `sourceSymbols` com papel de implementação leva à regra
de negócio. Não confundir os dois métodos.

Clientes com schema anterior podem transmitir a mesma chave exata em `query`.
Ela é encaminhada literalmente ao resolvedor de `symbolKey`, sem converter XML
em nome CLR. Nesse caso, escolher o `buildId` do mesmo commit da ficha e conferir
o commit retornado. Nomes `Tipo.Metodo` também são candidatos válidos, incluindo
sobrecargas distintas; um prefixo incompleto de nome não resolve outro método.

Snapshots anteriores guardavam, em muitos casos, somente a localização do token
identificador. O leitor amplia esses trechos por linhas e conserva continuações,
sem apresentar a janela como corpo integral. `FUNCTION_SOURCE` encontra arquivos
por referências cujo proprietário é o mesmo símbolo, inclusive a implementação
customizada de um método parcial. Essas referências podem estar em assinaturas;
a classificação não inventa um intervalo de implementação. O cursor usa sua linha
indexada independentemente do limite da lista de referências. Novas exportações
usam o intervalo sintático completo e ambas as partes de métodos parciais.

1. A busca usual `yeshua_business_operations` entrega a ficha existente. Seus
   documentos identificam o elemento a que pertencem.
2. Na mesma ferramenta, `element=<ID retornado>` abre esse documento e suas
   relacoes. `offset`/`limit` paginam as relacoes; `paginationTarget=relations`
   explicita essa semantica. Cada relacao devolve os argumentos da proxima
   consulta, inclusive no sentido inverso. Nao combinar `element` com `query`
   ou `operation`.
3. Os simbolos e a declaracao devolvem argumentos de `yeshua_source_search`.
   `symbolKey` seleciona a identidade exata, sem candidatos pelo mesmo nome;
   `commitSha` exige o mesmo commit completo do catalogo.
4. A pesquisa existente retorna declaracoes, referencias, chamadas e trechos
   limitados. Cada simbolo da cadeia pode ser aprofundado por seus argumentos,
   preservando build e commit.
5. A resposta dos fontes inclui `documentation`: vinculos de volta para as
   fichas do mesmo commit. Um trecho pode ser correlacionado por sua declaracao
   na DSL ou pelos simbolos semanticamente declarados/referenciados naquele
   intervalo. Leituras/escritas, criacoes, chamadas, usos de tipos e referencias
   de metodos conservam suas classificacoes.

O catalogo prepara indices por elemento, simbolo e arquivo/linha ao iniciar.
Descoberta documental nao consulta SQL nem fontes. Ler codigo continua usando
somente o indice de fontes existente; nao cria segundo indice ou nova ferramenta.

## Versao e cobertura

O build grava `YeshuaCommitSha` na assembly; o exportador publica
`x-yeshua-source.commitSha` junto de `x-yeshua-elements`. Sem SHA completo nao
ha navegacao automatica que prometa corresponder ao fonte. Commit ausente do
indice retorna ausencia, sem fallback para latest. Um fonte de outro commit
nao recebe documentacao atual. Continuacoes fixam o build efetivamente usado.
A carga versionada do indexador confere HEAD e checkout limpo antes/depois da
coleta. Um SHA antigo digitado no manifesto nao rotula os fontes atuais como se
fossem daquela versao. Sem commitSha, a carga e explicitamente sem vinculo de
versao e nao ganha navegacao automatica para fichas versionadas.

O indice existente ja guardava campos, instanciacoes e chamadas. Agora a tabela
tecnica `OI_SymbolReferences` acrescenta evidencias Roslyn `TYPE_USE` e
`METHOD_REFERENCE`: assinaturas, aliases, genericos e metodos passados como valor
deixam de depender apenas da busca textual. Uma referencia a metodo nao e uma
invocacao. O publicador e o SQL offline usam a mesma migration idempotente.

`007_source_symbol_references.sql` prepara somente o banco tecnico da
Inteligencia Operacional, pelo executavel de migration existente, antes da API.
Nao acrescenta migration de negocio no Studio nem DDL ao startup da API.
Snapshots novos gravam `CorrelationVersion=2`; os antigos permanecem como versao
1 e recebem aviso de cobertura incompleta. Migration e reindexacao sao etapas
separadas: adicionar tabela nao reconstroi evidencias antigas.

O manifesto de indexacao continua delimitando projetos/diretorios. Ele deve
incluir Studio, fontes gerados e customizados, APIs, dominios e repositorios que
se pretende navegar. O exemplo da Clinica ja inclui esses projetos. O indice
nao prova execucao runtime nem cobre automaticamente codigo fora do manifesto,
reflexao dinamica ou DSL/SQL reconhecido somente como texto. Candidatos textuais
continuam classificados como candidatos; ausencia em resultado limitado nao
prova ausencia no sistema. Nao anunciar cobertura integral sem reindexacao e
verificacao da versao/cobertura publicadas.

## Validacao e publicacao

Testes locais verificam alvo tipado, FK inversa, campos/parametros relacionados,
sobrecargas, origem na DSL, navegacao bidirecional, schemas/paginacao e bloqueio
de outra aplicacao/versao. O coletor Roslyn tem fixtures de aliases, assinaturas
e grupos de metodos; o escritor offline testa transacao e uso do mesmo DDL.
O teste SQL real permanece opt-in para um banco descartavel de testes.

Nenhuma migration, carga de indice ou publicacao no servidor foi executada
nesta implementacao. O indice remoto antigo nao e considerado atualizado por
esses testes. O aceite de navegacao contra o banco real depende de publicacao
autorizada, migration tecnica e reindexacao do commit correspondente.

### Evidencias locais em 15/12/2026

- Engine/documentacao/contratos/configuracoes standard: 22 testes aprovados em Release.
- Adaptador Central/catalogo/projecao/transporte/correlacao: 28 aprovados.
- MCP e exploracao de fontes, navegacao bidirecional e schemas: 14 aprovados.
- Coletor semantico, SQL offline e identidade do snapshot: 4 aprovados.
- Projecao de release: 8 aprovados e 3 ignorados no Windows.
- Build do indexador real, Studio e API Clinica aprovados. Exportacao nativa
  repetida identica byte a byte, projetada pelo script existente.

O pacote real mantem 294 operacoes e acrescenta 768 elementos, 4.756 relacoes
e 623 vinculos de simbolos; nenhuma relacao pendurada/indisponivel nesse pacote.
Seu conteudo UTF-8/LF tem 2.929.770 bytes. A primeira exportacao local desse
pacote foi deliberadamente sem commit (checkout de desenvolvimento), com SHA-256
`3bc0b83afd880d9108001abde7b6696ce3fa9550f64b98e59eadbfbf6388f631`.
O build oficial carimba o commit que esta publicando; nao inferir esse carimbo
a partir de um HEAD que ainda tenha alteracoes locais.

Esses resultados nao comprovam aplicacao de DDL, carga do indice remoto nem
execucao das consultas SQL contra servidor real. O teste SQL existente continua
opt-in; nao foi apontado a banco de producao ou executado nesta mudanca.

O pacote final foi recompilado/carimbado a partir do commit de fontes
`27f16ce4c31de75b25efbe635a325d0e912767f8`, com checkout limpo. A mudanca do
artefato foi somente o carimbo de versao, preservando contratos e correlacoes.
Exportacoes repetidas continuam identicas; SHA-256 nativo final:
`7042c1ec97cb092b8608707e4e28377cab2c761e4a9df70544d392f667d19eca`.
O validador offline real da Central carregou o pacote completo e aprovou suas
2.704 operacoes publicadas. Esse carimbo nao comprova que o indice remoto ja
contem o commit; ausencia continua sendo tratada sem fallback para outra versao.

## Correcao posterior da navegacao e orientacao inicial

A investigacao do indice publicado em `8210871f467e0837b7bf5079ef02bebd92dde080`
identificou tres problemas distintos: clientes com schema antigo nao podiam enviar
`symbolKey`/`commitSha`; nomes `Tipo.Metodo` nao resolviam metodos qualificados;
algumas declaracoes guardavam somente a linha do identificador e omitiam a parte
customizada de metodos parciais. Uma declaracao vazia nao provava ausencia do fonte:
as chamadas do corpo ja guardavam o simbolo proprietario e o arquivo correto.

A correcao aproveita esses vinculos no resolvedor existente, sem criar novas
declaracoes por inferencia, alterar identidades ou carregar outro snapshot.
`FUNCTION_SOURCE` distingue essa evidencia de uma declaracao completa; a leitura
permanece limitada por linhas/caracteres e oferece continuacao. O coletor offline
passa a guardar os spans completos e ambas as partes do metodo nos proximos
snapshots, sem exigir nova tabela ou migration.

A ficha comum tambem recebe os argumentos de navegacao, antes preparados somente
na consulta explicita de elemento. O Explorer existente concentra a orientacao
inicial para um agente novo. Estrategia e ensaio opt-in de leitura em
`MCP_AGENT_GUIDANCE.md`.

Validacao local desta correcao: 23 testes de MCP/fontes/Explorer, 11 de
catalogo/documentacao e 5 do coletor semantico aprovados. O projeto real do
AIContextBuilder tambem compilou. Isso nao publica a correcao nem homologa
execucoes de negocio; o ensaio contra o indice e registrado separadamente.

### Ensaio autorizado de leitura no indice publicado em 15/12/2026

Resultado: **1 teste aprovado**, 14,825 s no total. O processo isolado usou as
bibliotecas candidatas em `/tmp`, lendo o catalogo instalado e o snapshot Clinica
`f2f89f42-2eb1-7756-a710-380ab4bc4e18`, commit
`8210871f467e0837b7bf5079ef02bebd92dde080`. Nao substituiu a API publicada.

Operacao: `Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas`.

| Simbolo resolvido | Trecho observado | Conteudo alcancado |
| --- | --- | --- |
| `PreverRecorrenciaConsultasHandler.ActionAsync` | Receiver gerado, linhas 43–62 | Corpo com chamada assincrona ao hook |
| `PreverRecorrenciaConsultasHandler.CustomActionHookAsync` | Receiver Custon, linhas 10–24 | Implementacao customizada com chamada ao executor existente |
| `M000009.DocumentarMetodoPreverRecorrenciaConsultas` | DSL M000009, linhas 35–74 | Corpo sincrono que preenche a documentacao |

Para os tres simbolos passaram: chave XML exata, a mesma chave em `query`, nome
`Tipo.Metodo`, rejeicao de prefixo incompleto e retorno a ficha do mesmo commit.
O hint do arquivo customizado preservou o simbolo proprietario. Um commit
diferente foi rejeitado, sem fallback. A primeira expectativa do teste exigia
`await` tambem do autor sincrono dos textos; ela foi corrigida para verificar o
conteudo conforme o papel do simbolo, sem modificar a busca para contornar o teste.

Nao foram iniciados hosts, migrations, importacao de fontes ou operacoes de
negocio. O resultado valida a leitura pelo consumidor candidato sobre esse
snapshot existente. Nao comprova publicacao da correcao, todos os metodos dos
aplicativos ou comportamento de um agente novo em um cliente MCP real.
