
using System;
using Abp.Application.Services.Dto;
using GRC.Authorization.Users.Dto;

namespace GRC.MRM.Dtos
{
    public class TodolistDto : AuditedEntityDto
    {
		public string Title { get; set; }
        public  string AutoCode { get; set; }

        public string Description { get; set; }

		public DateTime? DueDate { get; set; }

		public int ModuleId { get; set; }
		public int MasterRecordId { get; set; }
		public virtual int? Priority { get; set; }


		public int? Progress { get; set; }
		public int? Status { get; set; }

		public bool IsCompleted { get; set; }


		 public long? AssignedTo { get; set; }

		public virtual string FilePath { get; set; }

		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }
		public virtual string Color { get; set; }

		public UserEditDto AssignedToFk { get; set; }

	}
}