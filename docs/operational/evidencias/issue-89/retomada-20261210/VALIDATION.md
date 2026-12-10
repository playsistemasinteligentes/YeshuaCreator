# Issue #89 — retomada após atualização Shared, 10/12/2026

O operador informou que `deploy-shared-studio-sql-20261209-02` terminou em
09/12 às 23:36 UTC, SHA `6f3d69430e2fe93d826edba393084107740ea540`. Esta é
uma informação fornecida pelo operador, não uma verificação independente do
deploy. Não houve deploy ou merge nesta retomada.

## Destino, histórico e pré-condições

O operador confirmou anteriormente `YESHUA_CENTRAL` em `29f1f197bc1d` como
destino pretendido. A autorização anterior exclui aplicar migrations em
produção ou ambiente incerto; não houve ainda confirmação expressa de que esse
banco é de homologação. O deploy informado é do Shared de produção, mas isso
por si só não identifica a natureza do banco consultado. A confirmação foi
solicitada. A identidade do alvo fornecido ao Studio e a conexão eventualmente
separada da projeção de autorização continuam sem verificação.

`preflight.json` registra consultas SELECT exclusivamente de metadados pelo
alias MCP Central às 01:24 UTC. Elas confirmam banco e servidor acima, 13
registros no ledger, com extremidades `S000009` e `M000005`, e ausência de
`S000010`, `M000006` e `M000007`. As tabelas
`SessaoDiagnosticaChamado` e `PacoteEvidenciaDiagnostica` e as 12 colunas
diagnósticas das quatro tabelas standard permanecem ausentes. Não foram lidos
registros de negócio; o MCP aceita somente SELECT.

O Studio `--database-only` pode criar a base se ela não existir e também
projeta autorização, potencialmente por outra conexão. A Engine determina
migrations pendentes pelos extremos do ledger, com transações individuais;
projeção de autorização tem transações próprias. Revisão do SQL gerado e
evidência anterior em `../homologacao-20261209/VALIDATION.md`. Não se pode
concluir que toda a execução é uma operação sem efeitos apenas porque o ledger
estaria atualizado; a projeção também requer revisão e destino confirmado.

## Lançador instalado e execução

Comando de diagnóstico sanitizado:

```sh
python3 /opt/yeshua-private/credentials.py studio --help
```

Resultado real: código 2, `Permission denied` ao abrir o arquivo do lançador.
`id` indica usuário `agent` (uid 1655); o arquivo está em modo `0600`,
pertence a `nobody:nogroup` e não é legível por esse usuário. A variável privada
de conexão está presente; seu valor e as conexões não foram impressos ou
gravados. O acesso precisa ser disponibilizado pelo mecanismo operacional
apropriado; não foram alteradas permissões nem usado outro usuário para contornar.

O comando pretendido, ainda **não executado**, após solucionar esses bloqueios:

```sh
python3 /opt/yeshua-private/credentials.py studio --target Central --studio-mode database
```

Nenhuma migration ou projeção foi iniciada, não há resultado pós-migration.
O comando acima só poderá ser executado após verificar ambiente, destino de
schema e da projeção, idempotência e os efeitos pendentes do caminho completo.
Se o banco for de produção, a restrição anterior impede aplicação de migrations
pendentes. Não se force reaplicação, não se altere permissões nem se execute SQL
manual para contornar o fluxo.

## Verificação de componentes e limites

Comando:

```sh
YESHUA_DIAGNOSTIC_READONLY_PIPELINE=1 dotnet test tests/CQRS/Yeshua.Central.CQRS.Tests.Integration.Api.Smoke/Yeshua.Central.CQRS.Tests.Integration.Api.Smoke.csproj --no-build --filter 'Category=ReadOnlyPipeline' --logger 'console;verbosity=normal'
```

Resultado: um teste aprovado, com consultas GET reais a Loki/Tempo usando
sessão aleatória, sem inserção. O SDK emitiu aviso de verificação de workloads;
o comando retornou zero. Isso não comprova ingestão, correlação de sessão,
SQL, broker, Worker ou Front integrados. Os testes reais dependem do schema e
de aplicativo, tenant, ator, chamado e fluxo assíncrono explicitamente
autorizados; não foram criados dados presumidos. Critérios e matriz anteriores
em `../continuation/VALIDATION.md` e `../homologacao-20261209/VALIDATION.md`
seguem parciais.

O PR #105 foi consultado: aberto, draft, sem merge, head remoto
`b46a6c0de3a26ea45e59fe628233d4dcdaaaa941`, igual ao HEAD local no início da
retomada. Zero check runs e zero statuses, status agregado `pending`. A
publicação das alterações deste checkpoint pelo aplicativo não foi verificada.
#38 permanece pendente de acesso autorizado a originais e chunks.
