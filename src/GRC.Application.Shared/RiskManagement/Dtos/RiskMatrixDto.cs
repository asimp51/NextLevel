
using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class RiskMatrixDto : AuditedEntityDto
    {
		public string Name { get; set; }

		public bool IsDefault { get; set; }

        public int? Type { get; set; }


    }
}