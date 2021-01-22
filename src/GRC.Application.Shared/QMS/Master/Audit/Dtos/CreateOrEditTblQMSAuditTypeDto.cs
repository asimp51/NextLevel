
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.Audit.Dtos
{
    public class CreateOrEditTblQMSAuditTypeDto : EntityDto<int?>
    {

		[StringLength(TblQMSAuditTypeConsts.MaxAuditTypeNameLength, MinimumLength = TblQMSAuditTypeConsts.MinAuditTypeNameLength)]
		public string AuditTypeName { get; set; }
		
		

    }
}