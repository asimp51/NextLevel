using GRC.DocumentControl.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.MediaTypes
{
    public class CreateOrEditMediaTypeViewModel
    {
       public CreateOrEditMediaTypeDto MediaType { get; set; }

	   
       
	   public bool IsEditMode => MediaType.Id.HasValue;
    }
}