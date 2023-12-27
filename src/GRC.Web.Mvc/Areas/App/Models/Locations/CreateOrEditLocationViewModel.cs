using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Locations
{
    public class CreateOrEditLocationModalViewModel
    {
        public CreateOrEditLocationDto Location { get; set; }

        public bool IsEditMode => Location.Id.HasValue;
    }
}