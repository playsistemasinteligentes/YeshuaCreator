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
    public class ServicoQueryWrite : QueryBase, IServicoQueryWrite
    {
        protected readonly IExecutionContext _executionContext;
        public ServicoQueryWrite(IExecutionContext executionContext)
        {
            _executionContext = executionContext;
        }
        public QueryModel InserirServicoQuery(IServicoEntity Servico)
        {
            if (_executionContext.TenantID <= 0) throw new InvalidOperationException("Tenant inválido.");
            this.Query = $@" INSERT INTO [Servico] ([GrupoServicoId], [Nome], [Valor], [TenantID], [Deleted], [Changed], [UserId], [OperationalEntityId], [ModeloConsulta], [ModeloResumoId], [TemplateResumoId]) OUTPUT INSERTED.[Id] VALUES(@GrupoServicoId, @Nome, @Valor, @TenantID, @Deleted, @Changed, @UserId, @OperationalEntityId, @ModeloConsulta, @ModeloResumoId, @TemplateResumoId) ";
            this.Query = "IF EXISTS(SELECT 1 FROM yTenant WHERE Id=@TenantID AND SystemRole='configuration.standard') THROW 51000, 'Padrões só podem ser alterados por migration.', 1; " + this.Query;
            this.Query = "IF @TemplateResumoId IS NOT NULL AND NOT EXISTS(SELECT 1 FROM [TemplateResumo] r WHERE r.[Id]=@TemplateResumoId AND r.Deleted=0 AND (r.TenantID = @__OwnerTenant OR r.TenantID = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))) THROW 51000, 'Referência indisponível para este tenant.', 1; " + this.Query;
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                GrupoServicoId = Servico.GrupoServicoId,
                Nome = Servico.Nome,
                Valor = Servico.Valor,
                TenantID = _executionContext.TenantID,
                Deleted = 0,
                Changed = DateTime.Now,
                UserId = _executionContext.UserId,
                OperationalEntityId = Servico.OperationalEntityId,
                ModeloConsulta = Servico.ModeloConsulta,
                ModeloResumoId = (string)null,
                TemplateResumoId = Servico.TemplateResumoId,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateServicoQuery(IServicoEntity Servico)
        {
            this.Query = $@" UPDATE [Servico] SET [GrupoServicoId] = @GrupoServicoId, [Nome] = @Nome, [Valor] = @Valor, [Changed] = @Changed, [UserId] = @UserId, [ModeloConsulta] = @ModeloConsulta, [TemplateResumoId] = @TemplateResumoId WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query = "IF @TemplateResumoId IS NOT NULL AND NOT EXISTS(SELECT 1 FROM [TemplateResumo] r WHERE r.[Id]=@TemplateResumoId AND r.Deleted=0 AND (r.TenantID = @__OwnerTenant OR r.TenantID = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))) THROW 51000, 'Referência indisponível para este tenant.', 1; " + this.Query;
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                GrupoServicoId = Servico.GrupoServicoId,
                Nome = Servico.Nome,
                Valor = Servico.Valor,
                Changed = Servico.Changed,
                UserId = _executionContext.UserId,
                ModeloConsulta = Servico.ModeloConsulta,
                TemplateResumoId = Servico.TemplateResumoId,
                Id = Servico.Id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateGrupoServicoId(int id, int value)
        {
            this.Query = $@" UPDATE [Servico] SET [GrupoServicoId] = @GrupoServicoId WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                GrupoServicoId = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateNome(int id, string value)
        {
            this.Query = $@" UPDATE [Servico] SET [Nome] = @Nome WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                Nome = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateValor(int id, Decimal value)
        {
            this.Query = $@" UPDATE [Servico] SET [Valor] = @Valor WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                Valor = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateTenantID(int id, int value)
        {
            this.Query = $@" UPDATE [Servico] SET [TenantID] = @TenantID WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') AND @TenantID=@__OwnerTenant ";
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
            this.Query = $@" UPDATE [Servico] SET [Deleted] = @Deleted WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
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
            this.Query = $@" UPDATE [Servico] SET [Changed] = @Changed WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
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
            this.Query = $@" UPDATE [Servico] SET [UserId] = @UserId WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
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
            this.Query = $@" UPDATE [Servico] SET [OperationalEntityId] = @OperationalEntityId WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                OperationalEntityId = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateModeloConsulta(int id, int value)
        {
            this.Query = $@" UPDATE [Servico] SET [ModeloConsulta] = @ModeloConsulta WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                ModeloConsulta = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateTemplateResumoId(int id, int value)
        {
            this.Query = $@" UPDATE [Servico] SET [TemplateResumoId] = @TemplateResumoId WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query = "IF @TemplateResumoId IS NOT NULL AND NOT EXISTS(SELECT 1 FROM [TemplateResumo] r WHERE r.[Id]=@TemplateResumoId AND r.Deleted=0 AND (r.TenantID = @__OwnerTenant OR r.TenantID = (SELECT Id FROM yTenant WHERE SystemRole='configuration.standard' AND Deleted=0))) THROW 51000, 'Referência indisponível para este tenant.', 1; " + this.Query;
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                TemplateResumoId = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel DeleteServicoQuery(IServicoEntity Servico)
        {
            this.Query = $@" DELETE FROM [Servico] WHERE [Id] = @Id AND TenantID = @__OwnerTenant AND NOT EXISTS (SELECT 1 FROM yTenant WHERE Id=@__OwnerTenant AND SystemRole='configuration.standard') ";
            this.Query += "; IF @@ROWCOUNT=0 THROW 51000, 'Registro indisponível para alteração neste tenant.', 1;";
            this.Parameters = new
            {
                __OwnerTenant = _executionContext.TenantID,
                Id = Servico.Id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
    }
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryWriteMigration