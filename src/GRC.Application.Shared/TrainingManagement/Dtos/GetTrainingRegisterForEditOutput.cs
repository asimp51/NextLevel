using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.TrainingManagement.Dtos
{
    public class GetTrainingRegisterForEditOutput
    {
        public CreateOrEditTrainingRegisterDto TrainingRegister { get; set; }
		public List<TrainingRegisterDto> MyFiles { get; set; } = new List<TrainingRegisterDto>();

		public string TrainingTitle { get; set; }

    }
}