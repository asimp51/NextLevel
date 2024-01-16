using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.TrainingManagement.Dtos
{
    public class GetTrainingRegisterForEditOutput
    {
        public CreateOrEditTrainingRegisterDto TrainingRegister { get; set; }

        public string TrainingTitle { get; set; }

    }
}