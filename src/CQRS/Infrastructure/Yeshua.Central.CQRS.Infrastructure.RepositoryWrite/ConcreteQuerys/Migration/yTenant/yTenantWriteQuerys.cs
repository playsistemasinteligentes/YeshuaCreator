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
    public class yTenantQueryWrite : QueryBase, IyTenantQueryWrite
    {
        protected readonly IExecutionContext _executionContext;
        public yTenantQueryWrite(IExecutionContext executionContext)
        {
            _executionContext = executionContext;
        }
        public QueryModel InseriryTenantQuery(IyTenantEntity yTenant)
        {
            this.Query = $@" INSERT INTO [yTenant] ([SystemRole], [Id], [OperationalEntityId], [CnpjCpf], [Nome], [UserId], [Deleted], [Changed]) VALUES(@SystemRole, @Id, @OperationalEntityId, @CnpjCpf, @Nome, @UserId, @Deleted, @Changed) ";
            this.Parameters = new
            {
                SystemRole = (string)null,
                Id = yTenant.Id,
                OperationalEntityId = yTenant.OperationalEntityId,
                CnpjCpf = yTenant.CnpjCpf,
                Nome = yTenant.Nome,
                UserId = yTenant.UserId,
                Deleted = 0,
                Changed = DateTime.Now,
            };
            return new QueryModel(this.Query, this.Parameters);
        }

        public QueryModel NextGlobalIdQuery()
        {
            return new QueryModel("SELECT NEXT VALUE FOR [yTenantIdGlobalSequence];", null);
        }
        public QueryModel UpdateyTenantQuery(IyTenantEntity yTenant)
        {
            this.Query = $@" UPDATE [yTenant] SET [CnpjCpf] = @CnpjCpf, [Nome] = @Nome, [UserId] = @UserId, [Changed] = @Changed WHERE [Id] = @Id ";
            this.Parameters = new
            {
                CnpjCpf = yTenant.CnpjCpf,
                Nome = yTenant.Nome,
                UserId = _executionContext.UserId,
                Changed = yTenant.Changed,
                Id = yTenant.Id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateOperationalEntityId(int id, string value)
        {
            this.Query = $@" UPDATE [yTenant] SET [OperationalEntityId] = @OperationalEntityId WHERE [Id] = @Id ";
            this.Parameters = new
            {
                OperationalEntityId = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateCnpjCpf(int id, string value)
        {
            this.Query = $@" UPDATE [yTenant] SET [CnpjCpf] = @CnpjCpf WHERE [Id] = @Id ";
            this.Parameters = new
            {
                CnpjCpf = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateNome(int id, string value)
        {
            this.Query = $@" UPDATE [yTenant] SET [Nome] = @Nome WHERE [Id] = @Id ";
            this.Parameters = new
            {
                Nome = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateUserId(int id, int value)
        {
            this.Query = $@" UPDATE [yTenant] SET [UserId] = @UserId WHERE [Id] = @Id ";
            this.Parameters = new
            {
                UserId = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateDeleted(int id, bool value)
        {
            this.Query = $@" UPDATE [yTenant] SET [Deleted] = @Deleted WHERE [Id] = @Id ";
            this.Parameters = new
            {
                Deleted = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel UpdateChanged(int id, DateTime value)
        {
            this.Query = $@" UPDATE [yTenant] SET [Changed] = @Changed WHERE [Id] = @Id ";
            this.Parameters = new
            {
                Changed = value,
                Id = id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
        public QueryModel DeleteyTenantQuery(IyTenantEntity yTenant)
        {
            this.Query = $@" DELETE FROM [yTenant] WHERE [Id] = @Id ";
            this.Parameters = new
            {
                Id = yTenant.Id,
            };
            return new QueryModel(this.Query, this.Parameters);
        }
    }
}
//Dominio.Schemas.CQRS.SourceCodeInfraestructureQueryWriteMigration