using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class GetApplicationReminderForEditOutput
    {
		public CreateOrEditApplicationReminderDto ApplicationReminder { get; set; }

		public string TblTeamTeamName { get; set;}


    }
}