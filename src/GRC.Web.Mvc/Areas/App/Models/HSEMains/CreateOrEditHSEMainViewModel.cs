using GRC.HSE.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.HSEMains
{
    public class CreateOrEditHSEMainViewModel
    {
       public CreateOrEditHSEMainDto HSEMain { get; set; }

	   		public string HSESiteSiteName { get; set;}

        public List<HSESubDto> HSESubList { get; set; }

        public List<HSEMainHSESiteLookupTableDto> HSEMainHSESiteList { get; set;}


	   public bool IsEditMode => HSEMain.Id.HasValue;
    }
}