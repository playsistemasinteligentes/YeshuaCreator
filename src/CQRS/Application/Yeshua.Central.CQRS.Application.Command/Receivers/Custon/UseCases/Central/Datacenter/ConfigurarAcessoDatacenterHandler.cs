// <yeshua>
// artifact: DSL_SEEDED_CUSTOM_OWNED_BY_DEV
// createdBy: DSL
// ownership: IA_DEV
// editable: true
// regeneration: NEVER_OVERWRITE
// sourceOfTruth: THIS_FILE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationHandlesAndResolvers
// </yeshua>

using Dominio.Interfaces;
using Aplication.Interfaces.Services;
using RepositoryInterfaces.Patterns.Command;
using RepositoryInterfaces.Security.Central;
using Dominio.Security.Central;
using IRepository.Read;
using Command.UseCase;

namespace Command.Receivers.UseCase
{
    public partial class ConfigurarAcessoDatacenterHandler
    {
        private readonly IyUserReadRepository _users;
        private readonly IDatacenterAccessReadRepository _read;
        private readonly IDatacenterAccessWriteRepository _write;
        public ConfigurarAcessoDatacenterHandler(ILogger logger, IExecutionContext context,
            IyUserReadRepository users, IDatacenterAccessReadRepository read, IDatacenterAccessWriteRepository write)
            : this(logger, context)
        {
            _users = users; _read = read; _write = write;
        }
        protected partial Task<State<ConfigurarAcessoDatacenterOutputCommand>> CustomActionHookAsync(
            State<ConfigurarAcessoDatacenterOutputCommand> state, ConfigurarAcessoDatacenterInputCommand comand,
            CancellationToken cancellationToken)
        {
            if (comand.Operacao is not ("grant" or "revoke" or "inspect"))
                throw new ArgumentException("Operacao de datacenter invalida.");
            var user = _users.FirstByEmail(comand.Email.Trim(), true);
            if (user is null || user.deleted)
                throw new ArgumentException("Conta da Central nao encontrada. Cadastre a conta antes de conceder acesso ao datacenter.");
            var changed = comand.Operacao != "inspect" && _write.Configure(user.id, user.email,
                comand.Operacao != "revoke");
            return Task.FromResult(Success("Acesso ao datacenter consultado.", new ConfigurarAcessoDatacenterOutputCommand
            {
                CentralUserId = user.id, Changed = changed,
                Enabled = _read.ReadPermissions(user.id).Contains(DatacenterPermissions.Administer, StringComparer.Ordinal)
            }));
        }
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationHandlesAndResolvers
