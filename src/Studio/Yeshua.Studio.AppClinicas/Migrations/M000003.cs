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


    [Migration(000003)]
    public partial class M000003 : MigrationBase
    {
        public override void Up()
        {
            AddModule("FIN", "Financeiro");

            // Plano de Contas (hierárquico)
            AddEntity("PlanoConta").Documentacao(DocumentarEntidadePlanoConta).AddModule("FIN")
                .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadePlanoConta).Int().Incremento().Key()
                .AddColumn("Codigo", "Código da Conta").Campo("Codigo").Documentacao(DocumentarCampoCodigoDaEntidadePlanoConta).Varchar(20, false).NotNull() // ex: 1.1.1, 4.1.2
                .AddColumn("Nome", "Nome da Conta").Campo("Nome").Documentacao(DocumentarCampoNomeDaEntidadePlanoConta).Varchar(150, false).NotNull()
                .AddColumn("Tipo", "Tipo da Conta").Campo("Tipo").Documentacao(DocumentarCampoTipoDaEntidadePlanoConta).Int().NotNull()
                    .Enumerable(1, "Ativo")
                    .Enumerable(2, "Passivo")
                    .Enumerable(3, "Receita")
                    .Enumerable(4, "Despesa");
            //.AddColumn("ContaPaiId", "Conta Pai").FK("PlanoConta", "Id").Int(); pendencia

            // Movimentações financeiras
            AddEntity("MovimentoFinanceiro").Documentacao(DocumentarEntidadeMovimentoFinanceiro).AddModule("FIN")
                .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeMovimentoFinanceiro).Int().Incremento().Key()
                .AddColumn("IdOrigem", "Identificador de Origem").Campo("IdOrigem").Documentacao(DocumentarCampoIdOrigemDaEntidadeMovimentoFinanceiro).Varchar(100, false).NotNull()
                .AddColumn("ContaDebitoId", "Conta Débito").Campo("ContaDebitoId").Documentacao(DocumentarCampoContaDebitoIdDaEntidadeMovimentoFinanceiro).FK("PlanoConta", "Id").Int().NotNull()
                //.AddColumn("ContaCreditoId", "Conta Crédito").FK("PlanoConta", "Id").Int().NotNull() pendencia estoura nomes duplicados
                .AddColumn("Valor", "Valor do Movimento").Campo("Valor").Documentacao(DocumentarCampoValorDaEntidadeMovimentoFinanceiro).Decimal(10, 2).NotNull()
                .AddColumn("DataMovimento", "Data do Movimento").Campo("DataMovimento").Documentacao(DocumentarCampoDataMovimentoDaEntidadeMovimentoFinanceiro).DateTime().NotNull()
                .AddColumn("DataVencimento", "Data de Vencimento").Campo("DataVencimento").Documentacao(DocumentarCampoDataVencimentoDaEntidadeMovimentoFinanceiro).DateTime()
                .AddColumn("Status", "Status do Movimento").Campo("Status").Documentacao(DocumentarCampoStatusDaEntidadeMovimentoFinanceiro).Int().NotNull()
                    .Enumerable(1, "Pendente")   // Título ainda não liquidado
                    .Enumerable(2, "Liquidado")  // Já compensado
                    .Enumerable(3, "Estornado"); // Estornado

            // Query para fluxo de caixa (consolidado por data)
            //AddQuery<MovimentoFinanceiro>("FluxoCaixa", q => q
            //    .Where("Pendentes", s => s.Status == 1)
            //    .Where("Liquidado", s => s.Status == 2)
            //    .Select(s => new { s.Id, s.IdOrigem, s.DataMovimento, s.DataVencimento, s.Valor, s.Status })
            //);

            //// Query para saldos por conta
            //AddQuery<MovimentoFinanceiro>("SaldoPorConta", q => q
            //    .GroupBy(s => s.ContaDebitoId, g => new { Conta = g.ContaDebitoId, TotalDebitos = g.Sum(x => x.Valor) })
            //    .GroupBy(s => s.ContaCreditoId, g => new { Conta = g.ContaCreditoId, TotalCreditos = g.Sum(x => x.Valor) })
            //);




        }
    }


}
