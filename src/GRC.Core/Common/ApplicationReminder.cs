using GRC.LookUps;
using GRC.Authorization.Users;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using Abp.Auditing;

namespace GRC.Common
{
	[Table("ApplicationReminders")]
    [Audited]
    public class ApplicationReminder : FullAuditedEntity , IMayHaveTenant
    {
			public int? TenantId { get; set; }

        public virtual DateTime ReminderDate { get; set; }

		public virtual string Message { get; set; }

		/// <summary>
		/// 1 = Individual, 0 = Team
		/// </summary>
		public virtual int? IsSingle { get; set; }

		public virtual int? RecordId { get; set; }

		public virtual int? ModuleId { get; set; }

		public virtual string Email { get; set; }

		/// <summary>
		/// User ID for individual reminder (when IsSingle = 1)
		/// </summary>
		public virtual long? UserId { get; set; }

		[ForeignKey("UserId")]
		public User UserFk { get; set; }

		public virtual int? TblTeamId { get; set; }

        [ForeignKey("TblTeamId")]
		public TblTeam TblTeamFk { get; set; }

    }
}