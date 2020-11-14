
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditActionPlanResposibilityDto : EntityDto<int?>
    {

		public int ActionPlanId { get; set; }
		
		
		public long UserId { get; set; }
		
		

    }
}