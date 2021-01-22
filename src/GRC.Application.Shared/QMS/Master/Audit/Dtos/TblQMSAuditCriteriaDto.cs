
using System;
using Abp.Application.Services.Dto;

namespace GRC.QMS.Master.Audit.Dtos
{
    public class TblQMSAuditCriteriaDto : EntityDto
    {
		public string AuditCriteriaName { get; set; }


		 public int AuditTypeId { get; set; }

		 
    }
}