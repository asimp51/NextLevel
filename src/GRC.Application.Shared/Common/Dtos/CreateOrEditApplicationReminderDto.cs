
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class CreateOrEditApplicationReminderDto : EntityDto<int?>
    {

		public DateTime ReminderDate { get; set; }

		public string Message { get; set; }

		/// <summary>
		/// 1 = Individual, 0 = Team
		/// </summary>
		public int? IsSingle { get; set; }

		public int? RecordId { get; set; }

		public int? ModuleId { get; set; }

		public string Email { get; set; }

		/// <summary>
		/// User ID for individual reminder (when IsSingle = 1)
		/// </summary>
		public long? UserId { get; set; }

		public int? TblTeamId { get; set; }

    }
}