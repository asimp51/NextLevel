using GRC.BCM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BCMSTerms
{
    public class CreateOrEditBCMSTermModalViewModel
    {
        public CreateOrEditBCMSTermDto BCMSTerm { get; set; }

        public bool IsEditMode => BCMSTerm.Id.HasValue;
    }
}