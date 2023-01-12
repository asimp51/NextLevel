using GRC.Common.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ApplicationReminders
{
    public class CreateOrEditApplicationReminderModalViewModel
    {
       public CreateOrEditApplicationReminderDto ApplicationReminder { get; set; }

	   		public string TblTeamTeamName { get; set;}


       public List<ApplicationReminderTblTeamLookupTableDto> ApplicationReminderTblTeamList { get; set;}


	   public bool IsEditMode => ApplicationReminder.Id.HasValue;
    }
}