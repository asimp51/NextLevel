using GRC.Inspection.Dtos;
using System.Collections.Generic;


using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.IncidentAssaults
{
    public class CreateOrEditIncidentAssaultViewModel
    {
       public CreateOrEditIncidentAssaultDto IncidentAssault { get; set; }
        public List<CreateOrEditIncidentAssaultDto> IncidentAssaults { get; set; }

        public string UserName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string IncidentIncidentName { get; set;}


        public IEnumerable<Employee>  IncidentAssaultUserList { get; set;}

public IEnumerable<SelectListItem> IncidentAssaultOrganizationUnitList { get; set;}

public List<IncidentAssaultIncidentLookupTableDto> IncidentAssaultIncidentList { get; set;}


	   public bool IsEditMode => IncidentAssault.Id.HasValue;
    }
}