
using System;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;

namespace GRC.WorkManagement.Dtos
{
    public class ProjectFileWorkflowDto : AuditedEntityDto
    {
		public string Comment { get; set; }

		public int? Status { get; set; }


		 public long? UserId { get; set; }

		 		 public int? ProjectFileId { get; set; }

		public UserListDto UserFk { get; set; }
		public byte[] Bytes { get; set; }

		public string ContentType { get; set; }

		public string FileExtension { get; set; }
        public string FileName { get; set; }

        public string FilePath { get; set; }

		public long? FileSize { get; set; }
		public bool ActivateFlow { get; set; }

		public int? StageNumber { get; set; }
		public int? StepOrder { get; set; }

	}
}