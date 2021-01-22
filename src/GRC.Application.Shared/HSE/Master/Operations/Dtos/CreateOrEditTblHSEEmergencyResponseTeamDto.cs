
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class CreateOrEditTblHSEEmergencyResponseTeamDto : EntityDto<int?>
    {

		[Required]
		public string Name { get; set; }
		
		
		[Required]
		public string ContactNumber { get; set; }
		
		
		[Required]
		public string AssignedResponsibilities { get; set; }
		
		
		 public int EmergencyTypeId { get; set; }
		 
		 
    }
}