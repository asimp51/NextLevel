using GRC.BCM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BIProcesses
{
    public class CreateOrEditBIProcessModalViewModel
    {
        public CreateOrEditBIProcessDto BIProcess { get; set; }

        public string BIDepartmentDepartment { get; set; }

        public List<BIProcessBIDepartmentLookupTableDto> BIProcessBIDepartmentList { get; set; }

        public bool IsEditMode => BIProcess.Id.HasValue;
    }
}