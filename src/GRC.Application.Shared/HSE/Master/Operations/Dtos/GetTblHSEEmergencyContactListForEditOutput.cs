using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetTblHSEEmergencyContactListForEditOutput
    {
		public CreateOrEditTblHSEEmergencyContactListDto TblHSEEmergencyContactList { get; set; }

		public string TblHSEEmergencyTypeEmergencyTypeName { get; set;}

		public string TblHSEEmergencyContactCategoryEmergencyContactCategoryName { get; set;}


    }
}