using GRC.HSE.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.HSESites
{
    public class CreateOrEditHSESiteModalViewModel
    {
       public CreateOrEditHSESiteDto HSESite { get; set; }

	   
       
	   public bool IsEditMode => HSESite.Id.HasValue;
    }
}