
using System;
using Abp.Application.Services.Dto;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class TblHSEEmergencyResponseTeamDto : EntityDto
    {
		public string Name { get; set; }

		public string ContactNumber { get; set; }

		public string AssignedResponsibilities { get; set; }


		 public int EmergencyTypeId { get; set; }

		 
    }
}