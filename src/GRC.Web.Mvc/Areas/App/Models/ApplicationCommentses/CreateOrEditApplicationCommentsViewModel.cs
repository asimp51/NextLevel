using GRC.Common.Dtos;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ApplicationCommentses
{
    public class CreateOrEditApplicationCommentsViewModel
    {
       public CreateOrEditApplicationCommentsDto ApplicationComments { get; set; }

	   
       
	   public bool IsEditMode => ApplicationComments.Id.HasValue;
    }
}