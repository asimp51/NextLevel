
using System;
using Abp.Application.Services.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class ActionPlanResposibilityDto : EntityDto
    {
		public int ActionPlanId { get; set; }

		public long UserId { get; set; }



    }
}