using GRC.BCM.Dtos;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.BusinessImpacts
{
    public class BusinessImpactsViewModel
    {
        public string FilterText { get; set; }
        public List<CreateOrEditBIDepartmentDto> BIDepartments { get; set; }

    }
}