using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllExternalIssuePositiveImpactsForExcelInput
    {
		public string Filter { get; set; }

		public int? MaxExternalIssueIdFilter { get; set; }
		public int? MinExternalIssueIdFilter { get; set; }

		public string PositiveImpactFilter { get; set; }



    }
}