using GRC.Inspection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.IncidentFiles
{
    public class CreateOrEditIncidentFileViewModel
    {
       public CreateOrEditIncidentFileDto IncidentFile { get; set; }

	   		public string IncidentIncidentName { get; set;}

        public int? FiveId { get; set; }

        public List<IncidentFileIncidentLookupTableDto> IncidentFileIncidentList { get; set;}

        public IEnumerable<Employee> IncidentUserList { get; set; }

        public List<IncidentInjuryDto> IncidentInjury { get; set; }

        public bool IsEditMode => IncidentFile.Id.HasValue;
    }
}