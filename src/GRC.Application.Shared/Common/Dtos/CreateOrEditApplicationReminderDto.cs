
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class CreateOrEditApplicationReminderDto : EntityDto<int?>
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