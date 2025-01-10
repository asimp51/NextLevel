using GRC.BCM.Dtos;

using Abp.Extensions;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.BCResources
{
    public class CreateOrEditBCResourceModalViewModel
    {
        public CreateOrEditBCResourceDto BCResource { get; set; }
        public List<CreateOrEditBCResourceDto> BCResources { get; set; }
        public string[] BCSubResources { get; set; }

        public bool IsEditMode => BCResource.Id.HasValue;
    }
}