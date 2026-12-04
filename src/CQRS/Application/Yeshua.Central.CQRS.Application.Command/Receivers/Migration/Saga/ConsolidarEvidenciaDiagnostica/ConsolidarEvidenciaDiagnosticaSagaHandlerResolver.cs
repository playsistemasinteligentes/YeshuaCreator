// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationHandlesAndResolvers
// </yeshua>

using RepositoryInterfaces.Patterns.Saga;
using Dominio.Saga;
using System;
using System.Collections.Generic;

namespace Command.Receivers
{
    public class ConsolidarEvidenciaDiagnosticaSagaHandlerResolver : ISagaHandlerResolver
    {
        private readonly ConsolidarEvidenciaChamadoHandler _ConsolidarEvidenciaChamadoHandler;

        public ConsolidarEvidenciaDiagnosticaSagaHandlerResolver(ConsolidarEvidenciaChamadoHandler ConsolidarEvidenciaChamadoHandler)
        {
            _ConsolidarEvidenciaChamadoHandler = ConsolidarEvidenciaChamadoHandler;
        }

        public Dictionary<string, ISagaStepHandler> GetHandlers()
        {
            return new Dictionary<string, ISagaStepHandler>
            {
                { ConsolidarEvidenciaDiagnosticaSaga.STEP_1, _ConsolidarEvidenciaChamadoHandler },
            };
        }
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationHandlesAndResolvers