using GRC.Inspection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentVehicles
{
    public class CreateOrEditIncidentVehicleViewModel
    {
       public CreateOrEditIncidentVehicleDto IncidentVehicle { get; set; }
        public List<CreateOrEditIncidentVehicleDto> IncidentVehicles { get; set; }

        public string IncidentIncidentName { get; set;}


       public List<IncidentVehicleIncidentLookupTableDto> IncidentVehicleIncidentList { get; set;}


	   public bool IsEditMode => IncidentVehicle.Id.HasValue;
    }
}