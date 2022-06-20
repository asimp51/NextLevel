using GRC.Authorization.Users;
using Abp.Organizations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using System.Collections.Generic;

namespace GRC.Analytics
{
	[Table("AnalyticReports")]
    public class AnalyticReport : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string ReportName { get; set; }
		
		public virtual string StartPeriod { get; set; }
		
		public virtual DateTime? From { get; set; }
		
		public virtual DateTime? To { get; set; }
		

		public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
		public virtual long? OrganizationUnitId { get; set; }
		
        [ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }
		public virtual List<AnalyticReportDetail> AnalyticReportDetails { get; set; }


	}
}