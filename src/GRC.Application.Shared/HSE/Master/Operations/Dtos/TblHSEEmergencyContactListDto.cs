
using System;
using Abp.Application.Services.Dto;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class TblHSEEmergencyContactListDto : EntityDto
    {
		public string EmergencyContactListName { get; set; }

		public string ContactNumber { get; set; }


		 public int EmergencyTypeId { get; set; }

		 		 public int? EmergencyContactCategoryId { get; set; }

		 
    }
}