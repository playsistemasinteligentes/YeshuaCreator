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
    public class RecuperarFotosAlbumSagaHandlerResolver : ISagaHandlerResolver
    {
        private readonly ExtrairFotosVideoHandler _ExtrairFotosVideoHandler;
        private readonly AplicarFotosRecuperadasHandler _AplicarFotosRecuperadasHandler;

        public RecuperarFotosAlbumSagaHandlerResolver(ExtrairFotosVideoHandler ExtrairFotosVideoHandler, AplicarFotosRecuperadasHandler AplicarFotosRecuperadasHandler)
        {
            _ExtrairFotosVideoHandler = ExtrairFotosVideoHandler;
            _AplicarFotosRecuperadasHandler = AplicarFotosRecuperadasHandler;
        }

        public Dictionary<string, ISagaStepHandler> GetHandlers()
        {
            return new Dictionary<string, ISagaStepHandler>
            {
                { RecuperarFotosAlbumSaga.STEP_1, _ExtrairFotosVideoHandler },
                { RecuperarFotosAlbumSaga.STEP_2, _AplicarFotosRecuperadasHandler },
            };
        }
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationHandlesAndResolvers