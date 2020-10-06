using GRC.LookUps.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ManagementSystemTypes
{
    public class CreateOrEditManagementSystemTypeModalViewModel
    {
       public CreateOrEditManagementSystemTypeDto ManagementSystemType { get; set; }

	   
       
	   public bool IsEditMode => ManagementSystemType.Id.HasValue;
    }
}