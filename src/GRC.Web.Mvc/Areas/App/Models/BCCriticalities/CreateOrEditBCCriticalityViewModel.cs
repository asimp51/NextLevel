using GRC.BCM.Dtos;

using Abp.Extensions;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.BCCriticalities
{
    public class CreateOrEditBCCriticalityModalViewModel
    {
        public CreateOrEditBCCriticalityDto BCCriticality { get; set; }
        public List<CreateOrEditBCCriticalityDto> BCCriticalities { get; set; }

        public bool IsEditMode => BCCriticality.Id.HasValue;
    }
}