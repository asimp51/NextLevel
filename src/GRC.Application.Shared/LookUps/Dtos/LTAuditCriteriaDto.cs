
using System;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class LTAuditCriteriaDto : EntityDto
    {
		public string AuditCriteriaName { get; set; }

		public int LTAuditTypeId { get; set; }


		 
    }
}