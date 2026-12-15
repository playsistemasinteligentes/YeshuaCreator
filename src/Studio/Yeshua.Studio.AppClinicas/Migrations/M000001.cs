using Dominio;
using Dominio.Migration;
using Yeshua.Studio.AppClinicas.Domain.Entities;
using MyApp.QueryBuilder;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using static Migration.Dominio.Migration.S000002;

namespace AppClinicas
{

    [Migration(000001)]
    public partial class M000001 : MigrationBase
    {
        public override void Up()
        {
            this.Aplicativo().Documentacao(DocumentarAplicativoClinica);
            VincularDocumentacaoDeOperacoesCompartilhadas();
            AddModule("PSI", "Clinica Psicologia");


            AddEntity("Clinica").Documentacao(DocumentarEntidadeClinica).AddModule("PSI")
            .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeClinica).Int().Incremento().Key()
            .AddColumn("Nome", "Nome da Clínica").Campo("Nome").Documentacao(DocumentarCampoNomeDaEntidadeClinica).Varchar(150, false).NotNull()
            .AddColumn("Endereco", "Endereço da Clínica").Campo("Endereco").Documentacao(DocumentarCampoEnderecoDaEntidadeClinica).Varchar(250, false).NotNull()
            .AddColumn("Telefone", "Telefone de Contato").Campo("Telefone").Documentacao(DocumentarCampoTelefoneDaEntidadeClinica).Varchar(20, false).NotNull();
        }
    }

}
