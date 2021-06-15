using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RequiredResouses
{
    public class CreateOrEditRequiredResouseViewModel
    {
       public CreateOrEditRequiredResouseDto RequiredResouse { get; set; }

	   
       
	   public bool IsEditMode => RequiredResouse.Id.HasValue;
    }
}