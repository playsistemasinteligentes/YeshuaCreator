using Dominio;
namespace AppClinicas;
public sealed partial class M000009
{
    private static void DocumentarParametroOcorrenciasDeRecorrenciaOutput(Documentacao d) => d.Descricao("Ocorrências previstas ou escolhas revisadas do mesmo plano; preserve a ordem.");
    private static void DocumentarParametroOcorrenciasAgendarDeRecorrenciaOutput(Documentacao d) => d.Descricao("Decisão revisada de manter a ocorrência.");

    private static void VincularParametrosDePreverRecorrenciaConsultas(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("PacienteId").Documentacao(DocumentarParametroPacienteId);
        commands.ParametroEntrada("ServicoId").Documentacao(DocumentarParametroServicoId);
        commands.ParametroEntrada("ModeloConsulta").Documentacao(DocumentarParametroModeloConsulta);
        commands.ParametroEntrada("VersaoModeloConsulta").Documentacao(DocumentarParametroVersaoModeloConsulta);
        commands.ParametroEntrada("DataInicio").Documentacao(DocumentarParametroDataInicio);
        commands.ParametroEntrada("DataFim").Documentacao(DocumentarParametroDataFim);
        commands.ParametroEntrada("IntervaloDias").Documentacao(DocumentarParametroIntervaloDias);
        commands.ParametroEntrada("DataFinal").Documentacao(DocumentarParametroDataFinal);
        commands.ParametroEntrada("SessaoId").Documentacao(DocumentarParametroSessaoIdDeRecorrenciaInput);
        commands.ParametroEntrada("SerieFutura").Documentacao(DocumentarParametroSerieFutura);
        commands.ParametroSaida("PlanoId").Documentacao(DocumentarParametroPlanoId);
        commands.ParametroSaida("Confirmado").Documentacao(DocumentarParametroConfirmado);
        commands.ParametroSaida("Ocorrencias").Documentacao(DocumentarParametroOcorrenciasDeRecorrenciaOutput);
        commands.ParametroSaida("Ocorrencias.Ordem").Documentacao(DocumentarParametroOcorrenciasOrdem);
        commands.ParametroSaida("Ocorrencias.SessaoId").Documentacao(DocumentarParametroOcorrenciasSessaoIdDeRecorrenciaOutput);
        commands.ParametroSaida("Ocorrencias.DataInicio").Documentacao(DocumentarParametroDataInicio);
        commands.ParametroSaida("Ocorrencias.DataFim").Documentacao(DocumentarParametroDataFim);
        commands.ParametroSaida("Ocorrencias.Agendar").Documentacao(DocumentarParametroOcorrenciasAgendarDeRecorrenciaOutput);
        commands.ParametroSaida("Ocorrencias.Conflito").Documentacao(DocumentarParametroOcorrenciasConflito);
    }
    private static void VincularParametrosDeConfirmarRecorrenciaConsultas(Dominio.UseCaseGroup commands)
    {
        commands.ParametroEntrada("PlanoId").Documentacao(DocumentarParametroPlanoId);
        commands.ParametroEntrada("Revisado").Documentacao(DocumentarParametroRevisado);
        commands.ParametroEntrada("Ocorrencias").Documentacao(DocumentarParametroOcorrencias);
        commands.ParametroEntrada("Ocorrencias.Ordem").Documentacao(DocumentarParametroOcorrenciasOrdem);
        commands.ParametroEntrada("Ocorrencias.DataInicio").Documentacao(DocumentarParametroDataInicio);
        commands.ParametroEntrada("Ocorrencias.DataFim").Documentacao(DocumentarParametroDataFim);
        commands.ParametroEntrada("Ocorrencias.Agendar").Documentacao(DocumentarParametroOcorrenciasAgendar);
        commands.ParametroSaida("PlanoId").Documentacao(DocumentarParametroPlanoId);
        commands.ParametroSaida("Confirmado").Documentacao(DocumentarParametroConfirmado);
        commands.ParametroSaida("Ocorrencias").Documentacao(DocumentarParametroOcorrenciasDeRecorrenciaOutput);
        commands.ParametroSaida("Ocorrencias.Ordem").Documentacao(DocumentarParametroOcorrenciasOrdem);
        commands.ParametroSaida("Ocorrencias.SessaoId").Documentacao(DocumentarParametroOcorrenciasSessaoIdDeRecorrenciaOutput);
        commands.ParametroSaida("Ocorrencias.DataInicio").Documentacao(DocumentarParametroDataInicio);
        commands.ParametroSaida("Ocorrencias.DataFim").Documentacao(DocumentarParametroDataFim);
        commands.ParametroSaida("Ocorrencias.Agendar").Documentacao(DocumentarParametroOcorrenciasAgendarDeRecorrenciaOutput);
        commands.ParametroSaida("Ocorrencias.Conflito").Documentacao(DocumentarParametroOcorrenciasConflito);
    }
}
