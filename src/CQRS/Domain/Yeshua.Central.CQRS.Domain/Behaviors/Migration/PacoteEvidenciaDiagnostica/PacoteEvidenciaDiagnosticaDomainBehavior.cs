// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeDomainBehaviorMigration
// </yeshua>

using Dominio.Entitys;
using Dominio.Patterns.Domain;
using System.Collections.Generic;

namespace Dominio.Behaviors
{
    public static partial class PacoteEvidenciaDiagnosticaDomainBehavior
    {
        public static DomainBehaviorResult Apply(IPacoteEvidenciaDiagnosticaEntity pacoteevidenciadiagnostica, DomainOperationContext context)
        {
            PrepareCustom(pacoteevidenciadiagnostica, context);

            var result = new DomainBehaviorResult();
            ValidateGenerated(pacoteevidenciadiagnostica, context, result.Errors);
            ValidateCustom(pacoteevidenciadiagnostica, context, result.Errors);

            if (result.IsValid)
            {
                CollectEventsCustom(pacoteevidenciadiagnostica, context, result.Events);
            }

            return result;
        }

        private static void ValidateGenerated(IPacoteEvidenciaDiagnosticaEntity pacoteevidenciadiagnostica, DomainOperationContext context, List<string> errors)
        {
            var isValid = context.Operation switch
            {
                DomainOperation.Registro => pacoteevidenciadiagnostica.isValidInsert(),
                DomainOperation.Alteracao => pacoteevidenciadiagnostica.isValidUpdate(),
                DomainOperation.Remocao => pacoteevidenciadiagnostica.isValidDelete(),
                _ => true
            };

            if (!isValid)
            {
                errors.AddRange(pacoteevidenciadiagnostica.getErroMensagens());
            }
        }

        static partial void PrepareCustom(IPacoteEvidenciaDiagnosticaEntity pacoteevidenciadiagnostica, DomainOperationContext context);
        static partial void ValidateCustom(IPacoteEvidenciaDiagnosticaEntity pacoteevidenciadiagnostica, DomainOperationContext context, List<string> errors);
        static partial void CollectEventsCustom(IPacoteEvidenciaDiagnosticaEntity pacoteevidenciadiagnostica, DomainOperationContext context, List<IDomainEvent> events);
    }
}
//Dominio.Schemas.CQRS.SourceCodeDomainBehaviorMigration