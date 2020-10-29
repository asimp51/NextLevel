using GRC.MRM.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ManagementReviewParticipants
{
    public class CreateOrEditManagementReviewParticipantModalViewModel
    {
       public CreateOrEditManagementReviewParticipantDto ManagementReviewParticipant { get; set; }

	   
       
	   public bool IsEditMode => ManagementReviewParticipant.Id.HasValue;
    }
}