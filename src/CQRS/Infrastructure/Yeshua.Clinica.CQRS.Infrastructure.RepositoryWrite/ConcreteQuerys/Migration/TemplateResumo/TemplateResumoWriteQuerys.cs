// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryWriteMigration
// </yeshua>

using Dominio.Entitys;
using Shered.DB;
using Command.Write;
using IQuery.Write;
using Aplication.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Query.Write
{
    public class TemplateResumoQueryWrite : QueryBase, ITemplateResumoQueryWrite
    {
        protected readonly IExecutionContext _executionContext;
        public TemplateResumoQueryWrite(IExecutionContext executionContext)
        {
            _executionContext = executionContext;
        }
        public QueryModel InserirTemplateResumoQuery(ITemplateResumoEntity TemplateResumo)
        {
            if (_executionContext.TenantID <= 0) throw new InvalidOperationException("Tenant inválido.");
            this.Query = $@" INSERT INTO [TemplateResumo] ([StandardKey], [Nome], [ConfiguracaoJson], [Ativo], [LegacyId], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId]) OUTPUT INSERTED.[Id] VALUES(@StandardKey, @Nome, @ConfiguracaoJson, @Ativo, @LegacyId, @TenantID, @Deleted, @Changed, @UserId, @OperationalEntityId) ";
            this.Query = "IF EXISTS(SELECT 1 FROM yTenant WHERE Id=@TenantID AND SystemRole='configuration.standard') THROW 51000, 'Padrões só podem ser alterados por migration.', 1; " + this.Query;
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                StandardKey = (string)null,
                Nome = TemplateResumo.Nome,
                ConfiguracaoJson = TemplateResumo.ConfiguracaoJson,
                Ativo = TemplateResumo.Ativo,
                LegacyId = (string)null,
                TenantID = _executionContext.TenantID,
                Deleted = 0,
                Changed = DateTime.Now,
                UserId = _executionContext.UserId,
                OperationalEntityId = TemplateResumo.OperationalEntityId,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateTemplateResumoQuery(ITemplateResumoEntity TemplateResumo)
        {
            this.Query = $@" UPDATE [TemplateResumo] SET [Nome] = @Nome, [ConfiguracaoJson] = @ConfiguracaoJson, [Ativo] = @Ativo, [Changed] = @Changed, [UserId] = @UserId WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                Nome = TemplateResumo.Nome,
                ConfiguracaoJson = TemplateResumo.ConfiguracaoJson,
                Ativo = TemplateResumo.Ativo,
                Changed = TemplateResumo.Changed,
                UserId = _executionContext.UserId,
                Id = TemplateResumo.Id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateNome(int id, string value)
        {
            this.Query = $@" UPDATE [TemplateResumo] SET [Nome] = @Nome WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                Nome = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateConfiguracaoJson(int id, string value)
        {
            this.Query = $@" UPDATE [TemplateResumo] SET [ConfiguracaoJson] = @ConfiguracaoJson WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                ConfiguracaoJson = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateAtivo(int id, bool value)
        {
            this.Query = $@" UPDATE [TemplateResumo] SET [Ativo] = @Ativo WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                Ativo = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateTenantID(int id, int value)
        {
            this.Query = $@" UPDATE [TemplateResumo] SET [TenantID] = @TenantID WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') AND @TenantID=@__OwnerTenant ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                TenantID = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateDeleted(int id, bool value)
        {
            this.Query = $@" UPDATE [TemplateResumo] SET [Deleted] = @Deleted WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                Deleted = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateChanged(int id, DateTime value)
        {
            this.Query = $@" UPDATE [TemplateResumo] SET [Changed] = @Changed WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                Changed = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateUserId(int id, int value)
        {
            this.Query = $@" UPDATE [TemplateResumo] SET [UserId] = @UserId WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                UserId = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateOperationalEntityId(int id, string value)
        {
            this.Query = $@" UPDATE [TemplateResumo] SET [OperationalEntityId] = @OperationalEntityId WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                OperationalEntityId = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel DeleteTemplateResumoQuery(ITemplateResumoEntity TemplateResumo)
        {
            this.Query = $@" DELETE FROM [TemplateResumo] WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                Id = TemplateResumo.Id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
    }
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryWriteMigration