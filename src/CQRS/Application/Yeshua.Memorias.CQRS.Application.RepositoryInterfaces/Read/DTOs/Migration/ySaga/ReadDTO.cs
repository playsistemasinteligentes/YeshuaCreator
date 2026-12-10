// <yeshua>
// artifact: GENERATED_REGENERABLE
// createdBy: DSL
// ownership: ENGINE
// editable: false
// regeneration: REPLACE
// sourceOfTruth: DSL_OR_ENGINE_TEMPLATE
// generator: Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesReadDTOsMigration
// </yeshua>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositorio.Outputs
{
    public partial record ySagaDTO
    {
    public int id { get; set; }
    public string correlationid { get; set; } = string.Empty;
    public string type { get; set; } = string.Empty;
    public int status { get; set; }
    public string keycurrentstep { get; set; } = string.Empty;
    public DateTime createdat { get; set; }
    public DateTime completedat { get; set; }
    public string entitytype { get; set; } = string.Empty;
    public string entityid { get; set; } = string.Empty;
    public DateTime nextexecutionat { get; set; }
    public DateTime lockedat { get; set; }
    public string lockedby { get; set; } = string.Empty;
    public string rootoperationid { get; set; } = string.Empty;
    public string operationid { get; set; } = string.Empty;
    public string executionid { get; set; } = string.Empty;
    public string causationid { get; set; } = string.Empty;
    public string processingscope { get; set; } = string.Empty;
    public int tenantid { get; set; }
    public bool deleted { get; set; }
    public DateTime changed { get; set; }
    public int userid { get; set; }
    public string operationalentityid { get; set; } = string.Empty;
    public string diagnosticsessionid { get; set; } = string.Empty;
    public string diagnosticpolicyrevision { get; set; } = string.Empty;
    public DateTime diagnosticstartedatutc { get; set; }
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesReadDTOsMigration