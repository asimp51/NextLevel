using GRC.Inspection.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.BodyParts
{
    public class CreateOrEditBodyPartModalViewModel
    {
       public CreateOrEditBodyPartDto BodyPart { get; set; }

	   
       
	   public bool IsEditMode => BodyPart.Id.HasValue;
    }
}