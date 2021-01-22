using GRC.CalibrationManagement.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Equipments
{
    public class CreateOrEditEquipmentViewModel
    {
       public CreateOrEditEquipmentDto Equipment { get; set; }

	   
       
	   public bool IsEditMode => Equipment.Id.HasValue;
    }
}