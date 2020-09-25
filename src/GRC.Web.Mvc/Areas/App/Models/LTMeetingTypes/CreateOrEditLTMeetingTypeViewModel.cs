using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.LTMeetingTypes
{
    public class CreateOrEditLTMeetingTypeViewModel
    {
       public CreateOrEditLTMeetingTypeDto LTMeetingType { get; set; }

	   
       
	   public bool IsEditMode => LTMeetingType.Id.HasValue;
    }
}