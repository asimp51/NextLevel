using GRC.BCM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BIDepartments
{
    public class CreateOrEditBIDepartmentModalViewModel
    {
        public CreateOrEditBIDepartmentDto BIDepartment { get; set; }

        public string BusinessImpactTitle { get; set; }

        public List<BIDepartmentBusinessImpactLookupTableDto> BIDepartmentBusinessImpactList { get; set; }

        public bool IsEditMode => BIDepartment.Id.HasValue;
    }
}