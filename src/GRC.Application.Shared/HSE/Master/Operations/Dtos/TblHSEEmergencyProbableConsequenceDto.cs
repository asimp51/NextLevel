
using System;
using Abp.Application.Services.Dto;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class TblHSEEmergencyProbableConsequenceDto : EntityDto
    {
		public string EmergencyProbableConsequenceName { get; set; }

		public bool IsActive { get; set; }



    }
}