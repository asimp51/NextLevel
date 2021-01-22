
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.Audit.Dtos
{
    public class CreateOrEditTblQMSAuditCriteriaDto : EntityDto<int?>
    {

		[StringLength(TblQMSAuditCriteriaConsts.MaxAuditCriteriaNameLength, MinimumLength = TblQMSAuditCriteriaConsts.MinAuditCriteriaNameLength)]
		public string AuditCriteriaName { get; set; }
		
		
		 public int AuditTypeId { get; set; }
		 
		 
    }
}