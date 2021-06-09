
using System;
using Abp.Application.Services.Dto;

namespace GRC.Common.Dtos
{
    public class ApplicationCommentsDto : EntityDto
    {
		public string Comment { get; set; }

		public int MasterRecordId { get; set; }

		public string ModuleName { get; set; }

		public string ModuleId { get; set; }

		public string Username { get; set; }

		public string UserId { get; set; }

		public string FilePath { get; set; }

		public int ParentId { get; set; }



    }
}