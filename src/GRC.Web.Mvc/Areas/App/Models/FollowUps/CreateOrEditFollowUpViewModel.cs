using GRC.ObjectiveManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.FollowUps
{
    public class CreateOrEditFollowUpViewModel
    {
       public CreateOrEditFollowUpDto FollowUp { get; set; }

	   
       
	   public bool IsEditMode => FollowUp.Id.HasValue;
    }
}