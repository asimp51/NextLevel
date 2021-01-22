
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEEmergencyContactListDto : EntityDto<int?>
    {

		[Required]
		public string EmergencyContactListName { get; set; }
		
		
		[Required]
		public string ContactNumber { get; set; }
		
		
		 public int EmergencyTypeId { get; set; }
		 
		 		 public int? EmergencyContactCategoryId { get; set; }
		 
		 
    }
}