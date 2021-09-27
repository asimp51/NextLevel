using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.RequiredResouses
{
    public class CreateOrEditRequiredResouseModalViewModel
    {
       public CreateOrEditRequiredResouseDto RequiredResouse { get; set; }

	   
       
	   public bool IsEditMode => RequiredResouse.Id.HasValue;
    }
}