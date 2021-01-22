using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEEmergencyContactListsInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }

		public string EmergencyContactListNameFilter { get; set; }

		public string ContactNumberFilter { get; set; }


		 public string TblHSEEmergencyTypeEmergencyTypeNameFilter { get; set; }

		 		 public string TblHSEEmergencyContactCategoryEmergencyContactCategoryNameFilter { get; set; }

		 
    }
}