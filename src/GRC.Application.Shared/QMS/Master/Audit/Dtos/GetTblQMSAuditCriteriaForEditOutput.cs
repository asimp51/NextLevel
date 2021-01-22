using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.Audit.Dtos
{
    public class GetTblQMSAuditCriteriaForEditOutput
    {
		public CreateOrEditTblQMSAuditCriteriaDto TblQMSAuditCriteria { get; set; }

		public string LTAuditTypeAuditTypeName { get; set;}


    }
}