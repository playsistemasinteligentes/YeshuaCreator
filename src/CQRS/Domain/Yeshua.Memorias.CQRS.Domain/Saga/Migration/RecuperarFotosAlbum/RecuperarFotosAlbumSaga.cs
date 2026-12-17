// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationHandlesAndResolvers
// </yeshua>

using Dominio.Patterns.Saga;

namespace Dominio.Saga
{
    public class RecuperarFotosAlbumSaga : SagaBase
    {
        public const string STEP_1 = "ExtrairFotosVideo";
        public const string STEP_2 = "AplicarFotosRecuperadas";

        public RecuperarFotosAlbumSaga()
        {
            AddStep(new RecuperarFotosAlbumStep(STEP_1, 1));
            AddStep(new RecuperarFotosAlbumStep(STEP_2, 2));
        }
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationHandlesAndResolvers