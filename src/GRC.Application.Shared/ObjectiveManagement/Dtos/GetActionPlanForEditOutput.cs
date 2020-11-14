using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetActionPlanForEditOutput
    {
		public CreateOrEditActionPlanDto ActionPlan { get; set; }


    }
}