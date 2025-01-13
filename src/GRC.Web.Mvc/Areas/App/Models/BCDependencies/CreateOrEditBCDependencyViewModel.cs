using GRC.BCM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BCDependencies
{
    public class CreateOrEditBCDependencyModalViewModel
    {
        public CreateOrEditBCDependencyDto BCDependency { get; set; }

        public string BIProcessTitle { get; set; }

        public List<BCDependencyBIProcessLookupTableDto> BCDependencyBIProcessList { get; set; }

        public bool IsEditMode => BCDependency.Id.HasValue;
    }
}