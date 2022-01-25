using GRC.Inspection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentVehicleDamages
{
    public class CreateOrEditIncidentVehicleDamageViewModel
    {
       public CreateOrEditIncidentVehicleDamageDto IncidentVehicleDamage { get; set; }

	   		public string IncidentVehicleVehicleModel { get; set;}


       public List<IncidentVehicleDamageIncidentVehicleLookupTableDto> IncidentVehicleDamageIncidentVehicleList { get; set;}


	   public bool IsEditMode => IncidentVehicleDamage.Id.HasValue;
    }
}