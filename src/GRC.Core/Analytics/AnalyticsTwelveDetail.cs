using GRC.Analytics;
using GRC.Analytics;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Analytics
{
	[Table("AnalyticsTwelveDetails")]
    public class AnalyticsTwelveDetail : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual decimal? Count { get; set; }
		
		public virtual string Value { get; set; }
		

		public virtual int? AnalyticsTwelveId { get; set; }
		
        [ForeignKey("AnalyticsTwelveId")]
		public AnalyticsTwelve AnalyticsTwelveFk { get; set; }
		
		public virtual int? AnayticsCategoryId { get; set; }
		
        [ForeignKey("AnayticsCategoryId")]
		public AnayticsCategory AnayticsCategoryFk { get; set; }
		
    }
}