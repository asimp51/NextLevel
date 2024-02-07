using Abp.Application.Services.Dto;
using System;

namespace GRC.TrainingManagement.Dtos
{
    public class GetAllTrainingRequiredsForExcelInput
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public string UserNameFilter { get; set; }

    }
}