using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Abp.Domain.Entities.Auditing;
using Abp.Domain.Entities;
using GRC.Authorization.Users;

namespace GRC.TrainingManagement
{
    [Table("SkillSetResults")]
    public class SkillSetResult : FullAuditedEntity, IMayHaveTenant
    {
        public int? TenantId { get; set; }

        public virtual long? UserId { get; set; }

        [ForeignKey("UserId")]
        public User UserFk { get; set; }

		public virtual long? ManagerId { get; set; }

		public virtual int SkillSetId { get; set; }

		[ForeignKey("SkillSetId")]
		public SkillSet SkillSetFk { get; set; }
		public virtual DateTime? NextAssessmentDate { get; set; }

		public virtual DateTime? SelfValidateDate { get; set; }
		public virtual DateTime? ManagerValidateDate { get; set; }
		public virtual int? ParentId { get; set; }

		public virtual string SelfNotes { get; set; }

        public virtual string ManagerNotes { get; set; }

        public virtual int? SelfAssessmentId { get; set; }

        public virtual int? ManagerAssessmentId { get; set; }

        public virtual byte[] SBytes { get; set; }

        public virtual string SFilePath { get; set; }

        public virtual string SContentType { get; set; }
        public virtual int? SFileSize { get; set; }

        public virtual string SFileExtension { get; set; }

        public virtual string SFileName { get; set; }
        public virtual byte[] MBytes { get; set; }
        public virtual string MFilePath { get; set; }

        public virtual string MContentType { get; set; }

        public virtual string MFileExtension { get; set; }
        public virtual int? MFileSize { get; set; }

        public virtual string MFileName { get; set; }

    }
}