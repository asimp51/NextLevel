using GRC.LookUps.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.UserDesignations
{
    public class CreateOrEditUserDesignationViewModel
    {
       public CreateOrEditUserDesignationDto UserDesignation { get; set; }

	   		public string LTDesignationDesignationTitle { get; set;}

		public string UserName { get; set;}


       public List<UserDesignationLTDesignationLookupTableDto> UserDesignationLTDesignationList { get; set;}

public List<UserDesignationUserLookupTableDto> UserDesignationUserList { get; set;}


	   public bool IsEditMode => UserDesignation.Id.HasValue;
    }
}