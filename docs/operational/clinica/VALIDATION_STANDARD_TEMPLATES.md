# Validação — templates no tenant standard (12/12/2026)

## Resultado

- Engine: 84 testes aprovados.
- Clínica: 142 aprovados e quatro testes de infraestrutura/provedor ignorados.
- Após os ajustes finais: 22 testes focados aprovados, incluindo SQL real,
  rollback, snapshot e retentativas da saga.
- Front/gravação/recorrência: 40 aprovados. Inclui a escolha explícita de outro
  template em áudio pendente, mantendo o estado da consulta.
- Editor em Edge/Chromium: desktop 1280×900 e celular 390×844, seleção e cópia
  de padrão, preenchimento do dataset de FK utilizado pelo CRUD real e rodapé
  de salvar visível.
- Builds: Engine, Studio Clínica e Central (codegen-only), API/Worker Clínica
  e API Central. Warnings legados permanecem; sem erros nos builds finais.
- Exportador nativo e projeção do catálogo: 294 operações, ID inteiro no cadastro
  de template, CRUD incluído e seleção antiga excluída. Não consultou Swagger.

## SQL realmente exercitado

`YESHUA_TEST_LOCALDB_STANDARD_TEMPLATES=1` executou StandardTemplatesSqlTests no
SQL Server 2019 LocalDB instalado neste computador. Criou duas bases aleatórias
com prefixo YeshuaStandardTest_, executou os scripts reais S000011/M000012 com
transações e removeu somente essas bases ao terminar.

Foram conferidos: identidade da Central projetada no aplicativo sem presumir
número; colisão com IDs já existentes; três padrões com 3/6/9 campos; conversão
aditiva do cadastro anterior e FK do serviço; leitura de próprios+padrões e
bloqueio de terceiro tenant; cópia com nova identity; insert/update/delete sem
permissão para alterar padrões; tentativa de mover tenant; FK de terceiro tenant
recusada; padrão alterado por migration preservando sua identidade e a cópia do
cliente; upsert repetido sem duplicação; rollback após falha sem mudança parcial.
As consultas de leitura, escrita e FK usadas nessa prova são as geradas para a
Clínica, não uma implementação alternativa.

## Reprodução

- `dotnet test tests/Engine/Yeshua.Engine.Tests -p:NuGetAudit=false -m:1 -nr:false`
- Com a variável opt-in acima: `dotnet test tests/CQRS/Yeshua.Clinica.CQRS.Tests.Integration.Api.Smoke -c Release -p:NuGetAudit=false -m:1 -nr:false`
- `node --test tests/Front/clinica-modelos-resumo.test.mjs tests/Front/clinica-session-recorder.test.mjs tests/Front/clinica-recorrencia-consultas.test.mjs`

Logs/TRX, projeção nativa e screenshots da execução estão em
`.artifacts/standard-templates/` (artefatos locais ignorados pelo Git).

## Limites

Não houve SQL, migration, deploy, alteração de credenciais ou reinício em produção.
O cenário SQL parte de pais mínimos compatíveis com o schema anterior; não é uma
reconstrução integral de toda a base da Clínica. Não houve chamada paga ao provedor
ou gravação de paciente real. Os quatro skips não foram contabilizados como
homologação. Não há Docker daemon neste computador para construir a imagem;
o Dockerfile contém a normalização de permissões e a validação de import como
agent a ser executada na próxima construção autorizada.

A publicação permanece interrompida. O fluxo oficial `all` já migra Central antes
da Clínica. Para publicação por alvo, preparar Central antes da primeira M000012.

## Regressão do executor em 13/12/2026

O deploy completo parou na S000011 da Central porque AplyQuerys descartava
MigrationQuery.Parameters. O teste SQL acima passou a usar o mesmo AplyQuerys
do deploy, com transação e MigrationVersion, em vez de um loop de execução
próprio da fixture. Reproduziu a ausência de @Role antes da correção e passou
após repassar os parâmetros ao UnitOfWork. O cenário confirmou também a M000012,
os três padrões, as cópias, os filtros/FKs por tenant e o rollback do ledger.

Evidências dessa regressão: `.artifacts/migration-parameters/before.trx` e
`after.trx`. As bases desse teste continuam sendo temporárias do LocalDB;
esse resultado não comprova execução das migrations no servidor.
