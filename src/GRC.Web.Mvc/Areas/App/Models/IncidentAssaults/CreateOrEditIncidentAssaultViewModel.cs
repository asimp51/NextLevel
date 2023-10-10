using GRC.Inspection.Dtos;
using System.Collections.Generic;


using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.IncidentAssaults
{
    public class CreateOrEditIncidentAssaultViewModel
    {
       public CreateOrEditIncidentAssaultDto IncidentAssault { get; set; }

	   		public string UserName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string IncidentIncidentName { get; set;}


       public IEnumerable<SelectListItem> IncidentAssaultUserList { get; set;}

public List<IncidentAssaultOrganizationUnitLookupTableDto> IncidentAssaultOrganizationUnitList { get; set;}

public List<IncidentAssaultIncidentLookupTableDto> IncidentAssaultIncidentList { get; set;}


	   public bool IsEditMode => IncidentAssault.Id.HasValue;
    }
}