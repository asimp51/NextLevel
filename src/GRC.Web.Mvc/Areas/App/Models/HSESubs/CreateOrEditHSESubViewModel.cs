using GRC.HSE.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.HSESubs
{
    public class CreateOrEditHSESubViewModel
    {
       public CreateOrEditHSESubDto HSESub { get; set; }

	   		public string HSECategoryName { get; set;}


       public List<HSESubHSECategoryLookupTableDto> HSESubHSECategoryList { get; set;}


	   public bool IsEditMode => HSESub.Id.HasValue;
    }
}