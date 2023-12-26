using GRC.Common.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Sectors
{
    public class CreateOrEditSectorModalViewModel
    {
        public CreateOrEditSectorDto Sector { get; set; }

        public bool IsEditMode => Sector.Id.HasValue;
    }
}