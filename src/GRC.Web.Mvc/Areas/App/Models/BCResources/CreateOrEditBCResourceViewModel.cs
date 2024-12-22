using GRC.BCM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BCResources
{
    public class CreateOrEditBCResourceModalViewModel
    {
        public CreateOrEditBCResourceDto BCResource { get; set; }

        public bool IsEditMode => BCResource.Id.HasValue;
    }
}