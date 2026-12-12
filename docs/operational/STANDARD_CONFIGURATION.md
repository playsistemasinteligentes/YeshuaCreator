# Configurações padrão do ecossistema

A Engine oferece configurações compartilhadas somente às entidades que declaram
`SharedConfiguration()`. Os registros padrão são dados de migrations; a API não
contém um catálogo alternativo nem cria esses registros ao iniciar.

## Identidade e instalação

`S000011` acrescenta `yTenant.SystemRole`, interno e imutável pelo CRUD. Na Central,
a mesma migration reserva o papel único `configuration.standard` e aloca um ID
positivo pela sequência global existente. Não associa usuário, perfil ou acesso.
O ID não é presumido pelo nome, fixado no código ou armazenado em outro arquivo.

O aplicativo usa a conexão da Central já fornecida ao Studio para obter essa
identidade. `SqlServerSchema(local, application, central)` projeta o mesmo tenant
antes de instalar seus padrões. Conflito com um tenant local interrompe e reverte
a migration; nunca substitui outro tenant. A Central precisa estar migrada antes.

```csharp
AddEntity("Configuracao").SharedConfiguration()
    .AddColumn("Id", "ID").Int().Incremento().Key()
    .AddColumn("Nome", "Nome").Varchar(150).NotNull();
StandardRecord("Configuracao", "principal", new { Nome = "Configuração inicial" });
```

A capacidade exige PK `Id` inteira identity, filtro de tenant e tabela sem cache
global. Acrescenta `StandardKey` interno, índice único filtrado
`(TenantID, StandardKey)` e índice de leitura `(TenantID, Deleted)`. O ID de cada
registro é gerado normalmente pelo banco. Não utiliza `IDENTITY_INSERT`.

Seeds, conversões de dados, FKs e ledger executam na transação de migration já
existente. `StandardRecord` faz upsert parametrizado exclusivamente pelo tenant
standard e sua chave lógica. Para alterar um padrão publicado, declarar a mudança
em **nova migration**. Não editar migrations históricas nem criar seeds no startup.
Não há nova tabela de controle ou worker. `DataMigration` permite conversão
explícita de dados dentro dessa mesma transação.

## Leitura, gravação e cópia

A leitura gerada, busca por FK, existência, leitura por ID e paginação mantêm
`Deleted=0` e incluem somente o tenant do contexto ou o tenant com o papel
standard. A condição fica agrupada no SQL. Os cadastros sem opt-in conservam o
filtro comum por tenant. Não se dá acesso a registros de outros clientes.

Inserções comuns recebem o tenant do contexto e nenhuma `StandardKey`.
Update, delete e atualizações por coluna exigem o próprio tenant e recusam
contexto do tenant standard. A tentativa de transferir tenant também é negada.
FKs para configurações compartilhadas são verificadas no mesmo lote SQL para
aceitar apenas registros disponíveis ao cliente ou padrões. Não há busca prévia
nem roundtrip extra de autorização.

O banco e seus índices fazem essa seleção. Não há um resolvedor remoto ou cache
de identidade em cada request. O custo adicional depende do plano e dos dados;
a validação funcional local não representa um benchmark de produção.

Uma cópia é uma inserção normal, com novo ID positivo e tenant do cliente.
Copiam-se os campos editáveis, sem chave de seed ou ligação que a sobrescreva
quando o padrão evoluir. Aplicativos fornecem sua edição e regras de domínio;
templates de resumo da Clínica são o primeiro uso.

## Validação e limite operacional

`StandardConfigurationTests` cobre geração e preservação do escopo comum.
`StandardTemplatesSqlTests` executa S000011/M000012 e queries geradas em bases
temporárias do SQL Server LocalDB, incluindo isolamento, FKs, cópia e seeds.
Ativação explícita: `YESHUA_TEST_LOCALDB_STANDARD_TEMPLATES=1`. O teste fixa a
instância local e remove apenas suas próprias bases com nomes aleatórios.

Essa implementação não aplica migrations em produção. O deploy exige ordem
explícita e precisa migrar Central antes dos aplicativos que instalem padrões.
