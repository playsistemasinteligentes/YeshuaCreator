using Dominio;
using Dominio.Migration;

namespace Dominio.Schemas;

public partial class SqlServerSchema
{
    internal const string InstallStandardTenantSql = """
        DECLARE @lock int;
        EXEC @lock=sys.sp_getapplock @Resource='yeshua:configuration-standard-tenant', @LockMode='Exclusive', @LockOwner='Transaction';
        IF @lock < 0 THROW 51000, 'Não foi possível reservar o tenant standard.', 1;
        IF NOT EXISTS(SELECT 1 FROM yTenant WHERE SystemRole=@Role)
        BEGIN
            DECLARE @id int = NEXT VALUE FOR yTenantIdGlobalSequence;
            WHILE EXISTS(SELECT 1 FROM yTenant WHERE Id=@id) SET @id=NEXT VALUE FOR yTenantIdGlobalSequence;
            INSERT yTenant(Id,OperationalEntityId,CnpjCpf,Nome,UserId,Deleted,Changed,SystemRole)
            VALUES(@id,REPLACE(CONVERT(varchar(36),NEWID()),'-',''),'','Configurações padrão do ecossistema',NULL,0,SYSUTCDATETIME(),@Role);
        END;
        """;
    internal const string ProjectStandardTenantSql = """
        IF EXISTS(SELECT 1 FROM yTenant WHERE (Id=@Id AND ISNULL(SystemRole,'')<>@Role) OR (SystemRole=@Role AND Id<>@Id))
            THROW 51000, 'Conflito na identidade do tenant standard. Nenhum tenant será substituído.', 1;
        IF NOT EXISTS(SELECT 1 FROM yTenant WHERE Id=@Id)
            INSERT yTenant(Id,OperationalEntityId,CnpjCpf,Nome,UserId,Deleted,Changed,SystemRole)
            VALUES(@Id,@OperationalEntityId,@CnpjCpf,@Nome,NULL,0,SYSUTCDATETIME(),@Role);
        """;

    public static MigrationQuery BuildStandardRecord(StandardRecord record, int tenantId)
    {
        var table = StandardConfiguration.Identifier(record.Entity);
        var values = new Dictionary<string, object?>(record.Values) { ["StandardTenant"] = tenantId, ["StandardKey"] = record.Key };
        var columns = string.Join(",", record.Values.Keys.Select(StandardConfiguration.Identifier));
        var parameters = string.Join(",", record.Values.Keys.Select(k => "@" + k));
        var assignments = string.Join(",", record.Values.Keys.Select(k => StandardConfiguration.Identifier(k) + "=@" + k));
        return new MigrationQuery($"""
            UPDATE {table} WITH(UPDLOCK,SERIALIZABLE) SET {assignments},Deleted=0,Changed=SYSUTCDATETIME()
            WHERE TenantID=@StandardTenant AND StandardKey=@StandardKey;
            IF @@ROWCOUNT=0
                INSERT {table}({columns},TenantID,StandardKey,UserId,Deleted,Changed,OperationalEntityId)
                VALUES({parameters},@StandardTenant,@StandardKey,NULL,0,SYSUTCDATETIME(),REPLACE(CONVERT(varchar(36),NEWID()),'-',''));
            """, values);
    }

    private sealed class StandardTenantRow
    {
        public int Id { get; set; }
        public string OperationalEntityId { get; set; } = "";
        public string CnpjCpf { get; set; } = "";
        public string Nome { get; set; } = "";
    }
}
