using GRC.Common.Dtos;
using GRC.MRM.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ApplicationReminders
{
    public class CreateOrEditApplicationReminderModalViewModel
    {
       public CreateOrEditApplicationReminderDto ApplicationReminder { get; set; }

	   public string TblTeamTeamName { get; set;}

       public List<ApplicationReminderTblTeamLookupTableDto> ApplicationReminderTblTeamList { get; set;}

	   /// <summary>
	   /// User list with department hierarchy for dropdown tree
	   /// </summary>
	   public IEnumerable<Employee> UserList { get; set; }

	   public bool IsEditMode => ApplicationReminder.Id.HasValue;
    }
}