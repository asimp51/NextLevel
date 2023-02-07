
using System;
using Abp.Application.Services.Dto;

namespace GRC.Common.Dtos
{
    public class ApplicationReminderDto : EntityDto
    {
		public DateTime ReminderDate { get; set; }

		public string Message { get; set; }

		public int? IsSingle { get; set; }

		public int? RecordId { get; set; }

		public int? ModuleId { get; set; }

		public string Email { get; set; }


		 public int? TblTeamId { get; set; }

		 
    }
}