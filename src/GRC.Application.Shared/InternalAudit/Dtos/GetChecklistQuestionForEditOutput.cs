using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.InternalAudit.Dtos
{
    public class GetChecklistQuestionForEditOutput
    {
		public CreateOrEditChecklistQuestionDto ChecklistQuestion { get; set; }


    }
}