using GRC.BCM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.RiskManagement.Dtos;

namespace GRC.Web.Areas.App.Models.BIDepartments
{
    public class CreateOrEditBIDepartmentModalViewModel
    {
        public CreateOrEditBIDepartmentDto BIDepartment { get; set; }
        public List<CreateOrEditBIDepartmentDto> BIDepartments { get; set; }
        public int? RiskActivityId { get; set; }
    

        public string RiskActivityActivity { get; set; }

        public string BusinessImpactTitle { get; set; }

        public List<BIDepartmentBusinessImpactLookupTableDto> BIDepartmentBusinessImpactList { get; set; }

        public bool IsEditMode => BIDepartment.Id.HasValue;
    }
}