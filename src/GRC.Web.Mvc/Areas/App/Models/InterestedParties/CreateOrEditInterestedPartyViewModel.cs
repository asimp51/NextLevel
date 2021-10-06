using GRC.OrganizationContext.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.InterestedParties
{
    public class CreateOrEditInterestedPartyModalViewModel
    {
       public CreateOrEditInterestedPartyDto InterestedParty { get; set; }

	   
       
	   public bool IsEditMode => InterestedParty.Id.HasValue;
    }
}