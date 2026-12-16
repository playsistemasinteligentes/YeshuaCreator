using Dominio.Migration;
using Yeshua.Studio.AppClinicas.Domain.Entities;
using Dominio;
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

    [Migration(000002)]
    public partial class M000002 : MigrationBase
    {
        private static void DocumentarEntidadeServico(Documentacao d) => d.Descricao("Serviço prestado pela clínica, selecionado para um agendamento.")
            .FuncionamentoERegras("Para agendar, consulte ConsultarServicosAgendamento e use o ID, modelo e versão devolvidos no mesmo item.")
            .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarServicosAgendamento");
        private static void DocumentarEntidadePaciente(Documentacao d) => d.Descricao("Paciente da clínica a quem pertencem as consultas.")
            .FuncionamentoERegras("Selecione um paciente existente antes de agendar ou cadastre-o se necessário. Os IDs são obtidos das consultas de cadastro ou da agenda; não são inferidos pelo nome.")
            .RelacionarOperacao("Clinica.Clinica.Atendimentos.ConsultarAtendimentos");
        private static void DocumentarEntidadeSesoes(Documentacao d) => d.Descricao("Consulta agendada ou atendimento de um paciente com o profissional.")
            .FuncionamentoERegras("A agenda inicia o fluxo. Uma série é preparada por PreverRecorrenciaConsultas e confirmada após revisão; RecorrenciaId vincula suas ocorrências. Somente consultas futuras e editáveis podem ser alteradas pelo fluxo de recorrência.")
            .DerivacaoDeTermos("sessão", "consulta", "consulta agendada", "atendimento agendado", "agendamento")
            .TermosRelacionados("agenda")
            .RelacionarOperacao("Clinica.Clinica.Atendimentos.PreverRecorrenciaConsultas");

        public override void Up()
        {
            AddEntity("Especialidade").Documentacao(DocumentarEntidadeEspecialidade).AddModule("PSI")
                    .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeEspecialidade).Int().Incremento().Key()
                    .AddColumn("Descricao", "Descrição da Especialidade").Campo("Descricao").Documentacao(DocumentarCampoDescricaoDaEntidadeEspecialidade).Varchar(100, false).NotNull();

            AddEntity("Profissional").Documentacao(DocumentarEntidadeProfissional).AddModule("PSI")
                 .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeProfissional).Int().Incremento().Key()
                 .AddColumn("Nome", "Nome do Profissional").Campo("Nome").Documentacao(DocumentarCampoNomeDaEntidadeProfissional).Varchar(150, false).NotNull()
                 .AddColumn("EspecialidadeId", "Especialidade do Profissional").Campo("EspecialidadeId").Documentacao(DocumentarCampoEspecialidadeIdDaEntidadeProfissional).FK("Especialidade", "Id").Int()
                 .AddColumn("Telefone", "Telefone do Profissional").Campo("Telefone").Documentacao(DocumentarCampoTelefoneDaEntidadeProfissional).Varchar(20, false).NotNull();

            AddEntity("DisponibilidadeAgenda").Documentacao(DocumentarEntidadeDisponibilidadeAgenda).AddModule("PSI")
                .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeDisponibilidadeAgenda).Int().Incremento().Key()
                .AddColumn("ProfissionalId", "Profissional").Campo("ProfissionalId").Documentacao(DocumentarCampoProfissionalIdDaEntidadeDisponibilidadeAgenda).FK("Profissional", "Id").Int()
                .AddColumn("DataHora", "Horário Disponível").Campo("DataHora").Documentacao(DocumentarCampoDataHoraDaEntidadeDisponibilidadeAgenda).DateTime().NotNull();

            // recursos 
            AddEntity("GrupoServico").Documentacao(DocumentarEntidadeGrupoServico).AddModule("PSI")
                .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeGrupoServico).Int().Incremento().Key()
                .AddColumn("Descricao", "Descrição do Grupo de Serviços").Campo("Descricao").Documentacao(DocumentarCampoDescricaoDaEntidadeGrupoServico).Varchar(150, false).NotNull();

            AddEntity("Servico").Documentacao(DocumentarEntidadeServico).AddModule("PSI")
                .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeServico).Int().Incremento().Key()
                .AddColumn("GrupoServicoId", "Grupo de Serviço").Campo("GrupoServicoId").Documentacao(DocumentarCampoGrupoServicoIdDaEntidadeServico).FK("GrupoServico", "Id").Int()
                .AddColumn("Nome", "Nome do Serviço").Campo("Nome").Documentacao(DocumentarCampoNomeDaEntidadeServico).Varchar(150, false).NotNull()
                .AddColumn("Valor", "Valor do Serviço").Campo("Valor").Documentacao(DocumentarCampoValorDaEntidadeServico).Decimal(10, 2).NotNull();

            AddEntity("Paciente").Documentacao(DocumentarEntidadePaciente).AddModule("PSI")
                .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadePaciente).Int().Incremento().Key()
                .AddColumn("Nome", "Nome do Paciente").Campo("Nome").Documentacao(DocumentarCampoNomeDaEntidadePaciente).Varchar(150, false).NotNull()
                .AddColumn("Telefone", "Telefone de Contato").Campo("Telefone").Documentacao(DocumentarCampoTelefoneDaEntidadePaciente).Varchar(20, false).NotNull()
                .AddColumn("DataNascimento", "Data Nascimento").Campo("DataNascimento").Documentacao(DocumentarCampoDataNascimentoDaEntidadePaciente).DateTime()
                .AddColumn("Genero", "Gênero").Campo("Genero").Documentacao(DocumentarCampoGeneroDaEntidadePaciente).Int()
                    .Enumerable(1, "Mascolino")
                    .Enumerable(2, "Feminino")
                    .Enumerable(3, "Outros")
                .AddColumn("Escolaridade", "Escolaridade").Campo("Escolaridade").Documentacao(DocumentarCampoEscolaridadeDaEntidadePaciente).Varchar(60, false)
                .AddColumn("Profissao", "Profissão").Campo("Profissao").Documentacao(DocumentarCampoProfissaoDaEntidadePaciente).Varchar(60, false)
                .AddColumn("Endereco", "Endereço").Campo("Endereco").Documentacao(DocumentarCampoEnderecoDaEntidadePaciente).Varchar(250, false)
                .AddColumn("NomeResponsavel", "Nome Responsavel").Campo("NomeResponsavel").Documentacao(DocumentarCampoNomeResponsavelDaEntidadePaciente).Varchar(250, false)
                .AddColumn("TelefoneResponsavel", "Telefone Responsavel").Campo("TelefoneResponsavel").Documentacao(DocumentarCampoTelefoneResponsavelDaEntidadePaciente).Varchar(15, false)
                .AddColumn("Observacao", "Observacao").Campo("Observacao").Documentacao(DocumentarCampoObservacaoDaEntidadePaciente).Varchar(2000, false);

//            AddQuery<Paciente>("Standard", q => q
//             .WhereContext("Mes", s => s.Nome == "")
//             .Where("Geral", s => s.Nome == "")
//             .Select(s => new { s.Id, s.Nome }));

            AddEntity("MovimentacaoFinanceira").Documentacao(DocumentarEntidadeMovimentacaoFinanceira).AddModule("PSI")
                .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeMovimentacaoFinanceira).Int().Incremento().Key()
                .AddColumn("PacienteId", "Paciente").Campo("PacienteId").Documentacao(DocumentarCampoPacienteIdDaEntidadeMovimentacaoFinanceira).FK("Paciente", "Id").Int()
                .AddColumn("ServicoId", "Serviço").Campo("ServicoId").Documentacao(DocumentarCampoServicoIdDaEntidadeMovimentacaoFinanceira).FK("Servico", "Id").Int()
                .AddColumn("Valor", "Valor da Transação").Campo("Valor").Documentacao(DocumentarCampoValorDaEntidadeMovimentacaoFinanceira).Decimal(10, 2).NotNull()
                .AddColumn("TipoMovimentacao", "Tipo de Movimentação").Campo("TipoMovimentacao").Documentacao(DocumentarCampoTipoMovimentacaoDaEntidadeMovimentacaoFinanceira).Int().NotNull()
                    .Enumerable(1, "Recebimento")
                    .Enumerable(2, "Pagamento")
                .AddColumn("DataMovimentacao", "Data da Movimentação").Campo("DataMovimentacao").Documentacao(DocumentarCampoDataMovimentacaoDaEntidadeMovimentacaoFinanceira).DateTime().NotNull()
                .AddColumn("SaldoAtual", "Saldo Atual").Campo("SaldoAtual").Documentacao(DocumentarCampoSaldoAtualDaEntidadeMovimentacaoFinanceira).Decimal(10, 2).NotNull();


            AddEntity("Sesoes").Documentacao(DocumentarEntidadeSesoes).AddModule("PSI")

                .AddColumn("PacienteId", "Paciente").Campo("PacienteId").Documentacao(DocumentarCampoPacienteIdDaEntidadeSesoes).FK("Paciente", "Id").Int().Group("Agenda")
                .AddColumn("DataInicio", "Data Inicio").Campo("DataInicio").Documentacao(DocumentarCampoDataInicioDaEntidadeSesoes).DateTime().NotNull().Group("Agenda")
                .AddColumn("DataFim", "Data Fim").Campo("DataFim").Documentacao(DocumentarCampoDataFimDaEntidadeSesoes).DateTime().NotNull().Group("Agenda")
                .AddColumn("StatusAgendamento", "Status do Agendamento").Campo("StatusAgendamento").Documentacao(DocumentarCampoStatusAgendamentoDaEntidadeSesoes).Int().Group("Agenda")

                .Enumerable(0, "EmConciliacaoDeHorarios")
                .Enumerable(1, "Confirmada")
                .Enumerable(2, "Realizada")
                .Enumerable(3, "Cancelada")

                .AddColumn("StatusProntuario", "Status Prontuario").Campo("StatusProntuario").Documentacao(DocumentarCampoStatusProntuarioDaEntidadeSesoes).Int().Group("Agenda")
                .Enumerable(0, "Cancelou")
                .Enumerable(1, "Nao Compareceu")
                .Enumerable(2, "Pendente")
                .Enumerable(3, "Concluido")

                .AddColumn("Prontuario", "Prontuario").Campo("Prontuario").Documentacao(DocumentarCampoProntuarioDaEntidadeSesoes).Varchar(8000, true).Group("Atendimento")
                .AddColumn("QueixaPrincipal", "Queixa Principal").Campo("QueixaPrincipal").Documentacao(DocumentarCampoQueixaPrincipalDaEntidadeSesoes).Varchar(1000, true).Group("Atendimento")
                .AddColumn("RegistroDocumental", "Registro Documental").Campo("RegistroDocumental").Documentacao(DocumentarCampoRegistroDocumentalDaEntidadeSesoes).Varchar(8000, true).Group("Atendimento")
                // prontuario CRP
                // RegistroDocumental CRP
                // Anaminese 

                //3. Queixa Principal e Evolução
                .AddColumn("SintomasRelatados", "Sintomas relatados").Campo("SintomasRelatados").Documentacao(DocumentarCampoSintomasRelatadosDaEntidadeSesoes).Varchar(1000, true).Group("Atendimento")
                .AddColumn("MudancasDesdeUltimaSessaao", "Mudanças desde a última sessão").Campo("MudancasDesdeUltimaSessaao").Documentacao(DocumentarCampoMudancasDesdeUltimaSessaaoDaEntidadeSesoes).Int().Group("Atendimento")
                .Enumerable(1, "Menteve")
                .Enumerable(2, "Melhora")
                .Enumerable(3, "Piora")
                .Enumerable(4, "Eventos novos")

                //4. Observações Clínicas
                .AddColumn("ComportamentoObservado", "Comportamento observado durante a sessão").Campo("ComportamentoObservado").Documentacao(DocumentarCampoComportamentoObservadoDaEntidadeSesoes).Varchar(1000, true).Group("Observações Clínicas")
                .AddColumn("EstadoEmocionalGeral", "Estado emocional geral", "(exemplo: ansioso, deprimido, irritado, estável)").Campo("EstadoEmocionalGeral").Documentacao(DocumentarCampoEstadoEmocionalGeralDaEntidadeSesoes).Varchar(1000, true).Group("Observações Clínicas")
                .AddColumn("DiscursoPensamentos", "Discurso e pensamentos", "(lógicos, acelerados, confusos, obsessivos)").Campo("DiscursoPensamentos").Documentacao(DocumentarCampoDiscursoPensamentosDaEntidadeSesoes).Varchar(1000, true).Group("Observações Clínicas")
                .AddColumn("UsoMedicacao", "Uso de Medicação", "(Medicamentos utilizados)").Campo("UsoMedicacao").Documentacao(DocumentarCampoUsoMedicacaoDaEntidadeSesoes).Varchar(1000, true).Group("Observações Clínicas")

                //5. Estratégias e Intervenções na Sessão
                .AddColumn("TecnicasUtilizadas", "Técnicas utilizadas").Campo("TecnicasUtilizadas").Documentacao(DocumentarCampoTecnicasUtilizadasDaEntidadeSesoes).Varchar(1000, true).Group("Estratégias")
                .AddColumn("QuestionamentosReflexoesAbordadas", "Questionamentos e reflexões abordadas").Campo("QuestionamentosReflexoesAbordadas").Documentacao(DocumentarCampoQuestionamentosReflexoesAbordadasDaEntidadeSesoes).Varchar(1000, true).Group("Estratégias")
                .AddColumn("ExerciciosTarefasSugeridas", "Exercícios ou tarefas de casa sugeridas").Campo("ExerciciosTarefasSugeridas").Documentacao(DocumentarCampoExerciciosTarefasSugeridasDaEntidadeSesoes).Varchar(1000, true).Group("Estratégias")

                //6. Diagnóstico ou Hipótese Diagnóstica (se aplicável)
                .AddColumn("DiagnoosticoHipoteseDiagnoostica", "Diagnóstico ou Hipótese Diagnóstica").Campo("DiagnoosticoHipoteseDiagnoostica").Documentacao(DocumentarCampoDiagnoosticoHipoteseDiagnoosticaDaEntidadeSesoes).Varchar(1000, true).UserEncryptedField().Group("Diagnóstico")

                //7. Plano Terapêutico e Encaminhamentos
                .AddColumn("ObjetivosCurtoPrazo", "Objetivos a curto prazo").Campo("ObjetivosCurtoPrazo").Documentacao(DocumentarCampoObjetivosCurtoPrazoDaEntidadeSesoes).Varchar(1000, true).Group("Plano Terapêutico")
                .AddColumn("ObjetivosLongoPrazo", "Objetivos a longo prazo").Campo("ObjetivosLongoPrazo").Documentacao(DocumentarCampoObjetivosLongoPrazoDaEntidadeSesoes).Varchar(1000, true).Group("Plano Terapêutico")
                .AddColumn("FrequenciaSugeridaSessooes", "Frequência sugerida das sessões").Campo("FrequenciaSugeridaSessooes").Documentacao(DocumentarCampoFrequenciaSugeridaSessooesDaEntidadeSesoes).Varchar(1000, true).Group("Plano Terapêutico")
                .AddColumn("EncaminhamentoOutrosProfissionais", "Encaminhamento para outros profissionais").Campo("EncaminhamentoOutrosProfissionais").Documentacao(DocumentarCampoEncaminhamentoOutrosProfissionaisDaEntidadeSesoes).Varchar(1000, true).Group("Plano Terapêutico")

                //8. Anotações Extras
                .AddColumn("InformacoesRelevantesFuturasConsultas", "Informações relevantes que podem ser úteis em futuras consultas").Campo("InformacoesRelevantesFuturasConsultas").Documentacao(DocumentarCampoInformacoesRelevantesFuturasConsultasDaEntidadeSesoes).Varchar(1000, true).Group("Anotações Extras")
                .AddColumn("FeedbackPacienteSobreProcessoTerapeeutico", "Feedback do paciente sobre o processo terapêutico").Campo("FeedbackPacienteSobreProcessoTerapeeutico").Documentacao(DocumentarCampoFeedbackPacienteSobreProcessoTerapeeuticoDaEntidadeSesoes).Varchar(1000, true).Group("Anotações Extras")

                .AddColumn("Id", "ID").Campo("Id").Documentacao(DocumentarCampoIdDaEntidadeSesoes).Int().Incremento().Key().Group("IDs")
                .AddColumn("ServicoId", "Serviço").Campo("ServicoId").Documentacao(DocumentarCampoServicoIdDaEntidadeSesoes).FK("Servico", "Id").Int().Group("IDs")
                .AddColumn("MovimentacaoFinanceiraId", "Financeiro").Campo("MovimentacaoFinanceiraId").Documentacao(DocumentarCampoMovimentacaoFinanceiraIdDaEntidadeSesoes).FK("MovimentacaoFinanceira", "Id").Int().Group("IDs")
                .AddColumn("ProfissionalId", "Profissional").Campo("ProfissionalId").Documentacao(DocumentarCampoProfissionalIdDaEntidadeSesoes).FK("Profissional", "Id").Int().Group("IDs");

            //var cmd = Sesoes.Query()
            //.Where(s => s.DataInicio == DateTime.Today && s.Paciente.Nome == "Angelo")
            //.Select(s => new { s.Id, s.DataInicio, s.Paciente.Nome, s.Profissional.Especialidade.Descricao })
            //.ToCommand();

 //           AddQuery<Sesoes>("Standard", q => q
 //           .WhereContext("Hoje", s => s.DataInicio >= DateTime.Today && s.DataInicio < DateTime.Today.AddDays(1))
 //            .WhereContext("Semana", s => s.DataInicio >= DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek) && s.DataInicio < DateTime.Today.AddDays(7 - (int)DateTime.Today.DayOfWeek))
 //           .WhereContext("D30", s => s.DataInicio >= DateTime.Today && s.DataInicio < DateTime.Today.AddDays(30))
 //            .Where("Geral", s => s.DataInicio >= DateTime.Today && s.DataFim <= DateTime.Today && s.StatusAgendamento == 0 && s.StatusProntuario == 0)
 //
 //            .Select(s => new { s.Id, s.DataInicio, s.Paciente.Nome, s.StatusAgendamento, s.StatusProntuario }));

            /*
            saga eventos S001 sesao e financeiro 
                => sesão concluida 0001
                => movFinanceiro concluido 0002
                => estornar ???

                contrato de pacotes ??

            */






            // Agente para interação de agendamento de pacientes via WhatsApp
            AddUsecaseGroup("ClinicaPaciente")
                .AddAgents("Agente de Agendamento de Paciente")
                    .AddMenu("Menu de Agendamento")
                    .AddMenuOption(1, "Consultar agendamentos existentes")
                    .AddMenuOption(2, "Cancelar agendamento")
                    .AddSubMenu("Agendar novo atendimento")
                    .AddSubMenuOption(1, "Lista de dadas")
                    .AddSubMenuOption(2, "Sugerir uma data")

                .AddAgents("Agente Financeiro de Paciente")
                    .AddAgentMetod("Interagir com paciente para controle financeiro via WhatsApp", "")
                    .AddMenu("Menu Financeiro")
                    .AddMenuOption(1, "Verificar saldo")
                    .AddMenuOption(2, "Histórico de transações")
                    .AddMenuOption(3, "Realizar pagamento de serviço")
                .AddAgents("Agente de Agendamento para Administrador")
                    .AddAgentMetod("Interagir com administrador para controle de agendamentos", "")
                    .AddMenu("Menu Administrativo de Agendamentos")
                    .AddMenuOption(1, "Verificar agendamentos do dia")
                    .AddMenuOption(2, "Agendar atendimento para paciente")
                    .AddMenuOption(3, "Cancelar agendamento de paciente")

                .AddAgents("Agente Financeiro para Administrador")
                    .AddAgentMetod("Interagir com administrador para controle financeiro", "")
                    .AddMenu("Menu Administrativo Financeiro")
                    .AddMenuOption(1, "Verificar saldo total da clínica")
                    .AddMenuOption(2, "Verificar transações financeiras")
                    .AddMenuOption(3, "Emitir relatório financeiro")
                .AddAgents("createConta");
        }
    }



}
