using GRC.BCM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BIProcesses
{
    public class CreateOrEditBIProcessModalViewModel
    {
        public CreateOrEditBIProcessDto BIProcess { get; set; }

        public bool IsEditMode => BIProcess.Id.HasValue;
    }
}