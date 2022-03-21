
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditCorporateObjectiveDto : EntityDto<int?>
    {

		public string Objective { get; set; }
		
		

    }
}