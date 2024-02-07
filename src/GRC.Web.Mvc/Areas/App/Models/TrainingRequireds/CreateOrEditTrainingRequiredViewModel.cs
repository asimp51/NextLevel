using GRC.TrainingManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TrainingRequireds
{
    public class CreateOrEditTrainingRequiredModalViewModel
    {
        public CreateOrEditTrainingRequiredDto TrainingRequired { get; set; }

        public string UserName { get; set; }

        public List<TrainingRequiredUserLookupTableDto> TrainingRequiredUserList { get; set; }

        public bool IsEditMode => TrainingRequired.Id.HasValue;
    }
}