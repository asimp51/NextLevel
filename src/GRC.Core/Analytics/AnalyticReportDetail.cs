using GRC.Analytics;
using GRC.Analytics;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Analytics
{
	[Table("AnalyticReportDetails")]
    public class AnalyticReportDetail : CreationAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			


		public virtual int? AnalyticReportId { get; set; }
		
        [ForeignKey("AnalyticReportId")]
		public AnalyticReport AnalyticReportFk { get; set; }
		
		public virtual int? AnayticsCategoryId { get; set; }
		
        [ForeignKey("AnayticsCategoryId")]
		public AnayticsCategory AnayticsCategoryFk { get; set; }
		
    }
}