using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.LTMeetingTypes
{
    public class CreateOrEditLTMeetingTypeModalViewModel
    {
       public CreateOrEditLTMeetingTypeDto LTMeetingType { get; set; }

	   
       
	   public bool IsEditMode => LTMeetingType.Id.HasValue;
    }
}