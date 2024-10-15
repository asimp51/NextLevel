using GRC.Inspection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.IncidentResponces
{
    public class CreateOrEditIncidentResponceModalViewModel
    {
       public CreateOrEditIncidentResponceDto IncidentResponce { get; set; }

	   		public string UserName { get; set;}

		public string IncidentIncidentCode { get; set;}


       public IEnumerable<Employee> IncidentResponceUserList { get; set;}

public List<IncidentResponceIncidentLookupTableDto> IncidentResponceIncidentList { get; set;}


	   public bool IsEditMode => IncidentResponce.Id.HasValue;
    }
}