
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditObjectiveHintDto : EntityDto<int?>
    {

		public string Hint { get; set; }
		
		

    }
}