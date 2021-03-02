using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.InternalAudit.Question.Dtos
{
    public class GetAuditQuestionForEditOutput
    {
		public CreateOrEditAuditQuestionDto AuditQuestion { get; set; }


    }
}