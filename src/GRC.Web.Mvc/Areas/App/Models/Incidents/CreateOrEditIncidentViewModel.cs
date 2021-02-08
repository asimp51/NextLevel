using GRC.Inspection.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.Incidents
{
    public class CreateOrEditIncidentViewModel
    {
       public CreateOrEditIncidentDto Incident { get; set; }

	   		public string UserName { get; set;}

		public string IncidentCategoryCategoryName { get; set;}


       public List<IncidentUserLookupTableDto> IncidentUserList { get; set;}

public List<IncidentIncidentCategoryLookupTableDto> IncidentIncidentCategoryList { get; set;}


	   public bool IsEditMode => Incident.Id.HasValue;
    }
}