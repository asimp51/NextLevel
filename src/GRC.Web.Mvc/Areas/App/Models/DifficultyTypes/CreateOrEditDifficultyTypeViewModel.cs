using GRC.BCN.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.DifficultyTypes
{
    public class CreateOrEditDifficultyTypeModalViewModel
    {
        public CreateOrEditDifficultyTypeDto DifficultyType { get; set; }

        public bool IsEditMode => DifficultyType.Id.HasValue;
    }
}