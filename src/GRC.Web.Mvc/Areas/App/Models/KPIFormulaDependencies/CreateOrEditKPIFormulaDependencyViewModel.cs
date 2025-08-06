using GRC.KPIManagement.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.KPIFormulaDependencies
{
    public class CreateOrEditKPIFormulaDependencyModalViewModel
    {
        public CreateOrEditKPIFormulaDependencyDto KPIFormulaDependency { get; set; }

        public string KPIKPIName { get; set; }

        public string KPIKPIName2 { get; set; }

        public List<KPIFormulaDependencyKPILookupTableDto> KPIFormulaDependencyKPIList { get; set; }

        public bool IsEditMode => KPIFormulaDependency.Id.HasValue;
    }
}