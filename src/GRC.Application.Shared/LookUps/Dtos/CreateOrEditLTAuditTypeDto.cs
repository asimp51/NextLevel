
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditLTAuditTypeDto : EntityDto<int?>
    {

		[StringLength(LTAuditTypeConsts.MaxAuditTypeNameLength, MinimumLength = LTAuditTypeConsts.MinAuditTypeNameLength)]
		public string AuditTypeName { get; set; }
		
		

    }
}