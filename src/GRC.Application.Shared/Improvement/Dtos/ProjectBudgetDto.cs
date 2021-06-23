
using System;
using Abp.Application.Services.Dto;

namespace GRC.Improvement.Dtos
{
    public class ProjectBudgetDto : EntityDto
    {
		public string Description { get; set; }

		public decimal BudgetedAmount { get; set; }

		public decimal? ActualAmount { get; set; }

		public decimal? BalancedAmount { get; set; }

		public int Currency { get; set; }

		public string CurrencyName { get; set; }

		public string FilePath { get; set; }

		public string Comments { get; set; }


		 public int? ImprovementProjectId { get; set; }

		 
    }
}