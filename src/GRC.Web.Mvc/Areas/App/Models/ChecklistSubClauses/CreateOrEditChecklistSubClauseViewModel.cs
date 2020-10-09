using GRC.InternalAudit.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ChecklistSubClauses
{
    public class CreateOrEditChecklistSubClauseViewModel
    {
       public CreateOrEditChecklistSubClauseDto ChecklistSubClause { get; set; }

	   
       
	   public bool IsEditMode => ChecklistSubClause.Id.HasValue;
    }
}