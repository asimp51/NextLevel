using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.Audit.Dtos
{
    public class GetTblQMSAuditTypeForEditOutput
    {
		public CreateOrEditTblQMSAuditTypeDto TblQMSAuditType { get; set; }


    }
}