# Documentação funcional do Memórias

A fonte oficial está em `src/Studio/Yeshua.Studio.Memorias/Migrations`. As
migrations existentes recebem associações documentais; os textos constantes
ficam nos arquivos parciais `Mxxxxxx.Documentacao.cs`. Não há migration numerada
nova, tabela documental, endpoint, worker ou caminho adicional de consulta.

O mesmo modelo `Documentacao` declara descrição, objetivo, contexto, regras,
termos de pesquisa e referências tipadas. A Engine avalia os métodos estáticos
nomeados somente na exportação. O catálogo publicado continua alimentando o
MCP existente; uma consulta ao catálogo não executa negócios ou autoriza acessos.

## Escopo e cobertura

- Guia do aplicativo e do percurso de álbum, upload, apresentação, destino,
  publicação assíncrona, acompanhamento e retomada.
- Quatro entidades públicas de domínio e 45 campos declarados.
- Onze operações públicas de negócio e 83 caminhos de entrada/saída.
- Outras 35 operações compartilhadas, rotas manuais e CRUD contextualizados,
  em um contrato nativo de 194 operações. As demais
  fichas de infraestrutura, FK e metadata conservam a projeção técnica da Engine.
- A entidade global `CanalStandard`, seus sete campos e o command de reserva
  também são documentados na DSL, mantendo sua condição interna e sem endpoint.

O relatório diferencia autoria da DSL e projeção técnica. Não conta metadados
calculados com `readOnly=true` como campos preenchíveis de entrada, nem campos
`writeOnly=true` como retorno. Esses metadados continuam nos schemas reais;
nenhum parâmetro foi removido da API para satisfazer a cobertura.

## Contratos e navegação

As relações ligam operações, entidades, FKs e parâmetros de saída que fornecem
IDs. Exemplos de pesquisa são “gerar vídeo”, “rotacionar imagem”, “listar canais”
e “continuar publicação”. O catálogo usa os termos declarados e preserva os
nomes, tipos, opções, formatos e transportes reais da API.

O upload recebe multipart e a leitura de fotos/músicas retorna bytes. A
documentação explica esses contratos; não transforma arquivos em JSON nem
declara suporte a execução binária que o cliente não oferece.

`PublicacaoAlbum.Status` conserva as opções 1–6 da DSL que geram as telas. A
ficha expõe em `returnedValues` os estados 10, 20, 30, 40, 45, 50, 60 e 90
usados pela saga. Como as opções do cadastro não descrevem todos os números
retornados, o exportador mantém o campo como inteiro e não gera um `enum`
a partir da lista antiga. Isso evita rejeitar a leitura de registros da saga
ou de registros legados. `Album.Status` pertence ao cadastro do álbum.

## Preparação e validação

O fluxo existente `project-business-catalog.py --build-all --application Memorias`
exporta e compila as fichas em diretório temporário, sem SQL. Para um pacote
versionado de fichas e fontes, usar `prepare-knowledge.py --application Memorias`
com checkout limpo e saída fora dele. A cobertura agora valida autoria de
operações de negócio pelo aplicativo, usando `missingDomainAuthoring`; o nome
legado `missingClinicalAuthoring` é preservado para os relatórios da Clínica.

Os testes de preparação verificam autoria e cobertura de parâmetros reais.
`MemoriasKnowledgeTests` usa o catálogo nativo informado explicitamente em
`YESHUA_MEMORIAS_CATALOG` e a raiz em `YESHUA_KNOWLEDGE_REPOSITORY`: confere
descoberta pelo vocabulário do usuário, relações navegáveis, exclusão dos
elementos internos, preservação das opções legadas e correspondência dos valores
retornados aos códigos da saga. Também valida a leitura de ambos como inteiros.
Não faz login, upload, publicação no YouTube ou alteração no banco.

Catálogo e índice de fontes devem ser publicados no mesmo SHA para navegação.
A preparação local não publica esta documentação e não reindexa o servidor.

Validação histórica da primeira versão da documentação em 15/12/2026, commit
`2eccf4c4db97baab17a62e24153559a33c1921e9`: pacote completo preparado,
1.761 arquivos e 24.354 símbolos coletados. As 923 chaves de fonte distintas
referenciadas pelas fichas foram encontradas sem ausência ou ambiguidade;
os 150 autores documentais possuem spans completos. Hashes do pacote e dos
conteúdos GZIP foram conferidos. Oito testes de preparação e um ensaio do
catálogo nativo passaram. Resultado detalhado:
[validation.json](../evidencias/memorias-documentation-20261215/validation.json).
