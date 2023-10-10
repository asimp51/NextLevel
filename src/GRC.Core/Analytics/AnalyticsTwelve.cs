using GRC.Authorization.Users;
using Abp.Organizations;
using GRC.HSE;
using GRC.Analytics;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;

namespace GRC.Analytics
{
	[Table("AnalyticsTwelves")]
    public class AnalyticsTwelve : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }
			

		public virtual string Title { get; set; }
		
		public virtual string Description { get; set; }
        public virtual string DVCode { get; set; }


        public virtual DateTime? StartDate { get; set; }
		
		public virtual DateTime EndDate { get; set; }
		
		public virtual string Period { get; set; }
		

		public virtual long? UserId { get; set; }
		
        [ForeignKey("UserId")]
		public User UserFk { get; set; }
		
		public virtual long? OrganizationUnitId { get; set; }
		
        [ForeignKey("OrganizationUnitId")]
		public OrganizationUnit OrganizationUnitFk { get; set; }
		
		public virtual int? HSESiteId { get; set; }
		
        [ForeignKey("HSESiteId")]
		public HSESite HSESiteFk { get; set; }
		
		public virtual int? AnalyticReportId { get; set; }
		
        [ForeignKey("AnalyticReportId")]
		public AnalyticReport AnalyticReportFk { get; set; }
        public virtual int? MasterRecordId { get; set; }

        public virtual string ModuleName { get; set; }

        public virtual int? ModuleId { get; set; }

    }
}