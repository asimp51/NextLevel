using System.Collections.Generic;
using GRC.QMS.App.InternalAudit.Dtos;

namespace GRC.Web.Areas.App.Models.Inspections
{
    public class SelectInspectionChecklistViewModel
    {
        public int InspectionId { get; set; }

        public string InspectionTitle { get; set; }

        public List<GetChecklistDetailForViewDto> AvailableChecklists { get; set; }

        public SelectInspectionChecklistViewModel()
        {
            AvailableChecklists = new List<GetChecklistDetailForViewDto>();
        }
    }
}
