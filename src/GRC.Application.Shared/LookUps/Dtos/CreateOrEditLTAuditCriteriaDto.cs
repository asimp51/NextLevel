
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditLTAuditCriteriaDto : EntityDto<int?>
    {

		[StringLength(LTAuditCriteriaConsts.MaxAuditCriteriaNameLength, MinimumLength = LTAuditCriteriaConsts.MinAuditCriteriaNameLength)]
		public string AuditCriteriaName { get; set; }
		
		
		public int LTAuditTypeId { get; set; }
		
		
		 
		 
    }
}