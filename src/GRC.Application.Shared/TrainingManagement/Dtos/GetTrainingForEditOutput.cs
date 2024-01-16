using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.TrainingManagement.Dtos
{
    public class GetTrainingForEditOutput
    {
        public CreateOrEditTrainingDto Training { get; set; }

    }
}