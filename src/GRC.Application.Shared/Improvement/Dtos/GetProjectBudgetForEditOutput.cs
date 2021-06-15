using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Improvement.Dtos
{
    public class GetProjectBudgetForEditOutput
    {
		public CreateOrEditProjectBudgetDto ProjectBudget { get; set; }

		public string ImprovementProjectTitle { get; set;}


    }
}