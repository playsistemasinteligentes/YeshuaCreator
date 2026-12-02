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
    public partial record yDatacenterAccessDTO
    {
    public string id { get; set; } = string.Empty;
    public int centraluserid { get; set; }
    public string permission { get; set; } = string.Empty;
    public string subjectemail { get; set; } = string.Empty;
    public bool enabled { get; set; }
    public DateTime grantedatutc { get; set; }
    public DateTime revokedatutc { get; set; }
    public string changedby { get; set; } = string.Empty;
    public bool deleted { get; set; }
    public DateTime changed { get; set; }
    public int userid { get; set; }
    public string operationalentityid { get; set; } = string.Empty;
    }
}
//Dominio.Schemas.CQRS.SourceCodeAplicationRepositoryInterfacesReadDTOsMigration