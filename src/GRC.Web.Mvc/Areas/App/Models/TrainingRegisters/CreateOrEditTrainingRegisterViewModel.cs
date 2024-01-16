using GRC.TrainingManagement.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TrainingRegisters
{
    public class CreateOrEditTrainingRegisterModalViewModel
    {
        public CreateOrEditTrainingRegisterDto TrainingRegister { get; set; }

        public string TrainingTitle { get; set; }

        public List<TrainingRegisterTrainingLookupTableDto> TrainingRegisterTrainingList { get; set; }

        public bool IsEditMode => TrainingRegister.Id.HasValue;
    }
}