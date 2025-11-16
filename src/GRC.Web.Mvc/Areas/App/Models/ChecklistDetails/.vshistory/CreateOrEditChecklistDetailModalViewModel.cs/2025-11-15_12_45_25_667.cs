using GRC.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit.Dtos;

namespace GRC.Web.Areas.App.Models.ChecklistDetails
{
    public class CreateOrEditChecklistDetailModalViewModel
    {
        public CreateOrEditChecklistDetailDto ChecklistDetail { get; set; }

        public bool IsEditMode => ChecklistDetail?.Id != null;
    }
}
