using GRC.Common.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.ApplicationCommentses
{
    public class CreateOrEditApplicationCommentsViewModel
    {
       public CreateOrEditApplicationCommentsDto ApplicationComments { get; set; }

	   		public string UserName { get; set;}

		public string UserName2 { get; set;}


       public List<ApplicationCommentsUserLookupTableDto> ApplicationCommentsUserList { get; set;}


	   public bool IsEditMode => ApplicationComments.Id.HasValue;
    }
}