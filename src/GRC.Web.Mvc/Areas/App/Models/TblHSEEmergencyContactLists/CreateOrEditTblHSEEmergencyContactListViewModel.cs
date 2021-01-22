using GRC.HSE.Master.Operations.Dtos;
using System.Collections.Generic;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.TblHSEEmergencyContactLists
{
    public class CreateOrEditTblHSEEmergencyContactListViewModel
    {
       public CreateOrEditTblHSEEmergencyContactListDto TblHSEEmergencyContactList { get; set; }

	   		public string TblHSEEmergencyTypeEmergencyTypeName { get; set;}

		public string TblHSEEmergencyContactCategoryEmergencyContactCategoryName { get; set;}


       public List<TblHSEEmergencyContactListTblHSEEmergencyTypeLookupTableDto> TblHSEEmergencyContactListTblHSEEmergencyTypeList { get; set;}

public List<TblHSEEmergencyContactListTblHSEEmergencyContactCategoryLookupTableDto> TblHSEEmergencyContactListTblHSEEmergencyContactCategoryList { get; set;}


	   public bool IsEditMode => TblHSEEmergencyContactList.Id.HasValue;
    }
}