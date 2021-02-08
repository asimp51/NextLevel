using GRC.Inspection.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.IncidentComments
{
    public class CreateOrEditIncidentCommentViewModel
    {
       public CreateOrEditIncidentCommentDto IncidentComment { get; set; }

	   		public string IncidentIncidentName { get; set;}


       public List<IncidentCommentIncidentLookupTableDto> IncidentCommentIncidentList { get; set;}


	   public bool IsEditMode => IncidentComment.Id.HasValue;
    }
}