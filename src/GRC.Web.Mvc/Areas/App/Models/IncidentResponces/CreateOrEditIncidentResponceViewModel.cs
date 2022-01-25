using GRC.Inspection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentResponces
{
    public class CreateOrEditIncidentResponceViewModel
    {
       public CreateOrEditIncidentResponceDto IncidentResponce { get; set; }

	   		public string UserName { get; set;}


       public List<IncidentResponceUserLookupTableDto> IncidentResponceUserList { get; set;}


	   public bool IsEditMode => IncidentResponce.Id.HasValue;
    }
}