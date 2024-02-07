using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.TrainingManagement.Dtos
{
    public class GetTrainingRequiredForEditOutput
    {
        public CreateOrEditTrainingRequiredDto TrainingRequired { get; set; }

        public string UserName { get; set; }

    }
}