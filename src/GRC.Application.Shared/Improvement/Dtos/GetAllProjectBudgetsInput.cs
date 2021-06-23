using Abp.Application.Services.Dto;
using System;

namespace GRC.Improvement.Dtos
{
    public class GetAllProjectBudgetsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string DescriptionFilter { get; set; }

		public decimal? MaxBudgetedAmountFilter { get; set; }
		public decimal? MinBudgetedAmountFilter { get; set; }

		public decimal? MaxActualAmountFilter { get; set; }
		public decimal? MinActualAmountFilter { get; set; }

		public decimal? MaxBalancedAmountFilter { get; set; }
		public decimal? MinBalancedAmountFilter { get; set; }

		public int? MaxCurrencyFilter { get; set; }
		public int? MinCurrencyFilter { get; set; }

		public string CurrencyNameFilter { get; set; }

		public string FilePathFilter { get; set; }

		public string CommentsFilter { get; set; }


		 public string ImprovementProjectTitleFilter { get; set; }

		 
    }
}