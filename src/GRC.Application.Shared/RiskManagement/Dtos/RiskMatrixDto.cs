
using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskMatrixDto : EntityDto
    {
		public string Name { get; set; }

		public bool IsDefault { get; set; }



    }
}