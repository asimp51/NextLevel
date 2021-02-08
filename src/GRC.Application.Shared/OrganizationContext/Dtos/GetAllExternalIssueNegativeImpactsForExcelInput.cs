using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllExternalIssueNegativeImpactsForExcelInput
    {
		public string Filter { get; set; }

		public int? MaxExternalIssueIdFilter { get; set; }
		public int? MinExternalIssueIdFilter { get; set; }

		public string NegativeImpactFilter { get; set; }



    }
}