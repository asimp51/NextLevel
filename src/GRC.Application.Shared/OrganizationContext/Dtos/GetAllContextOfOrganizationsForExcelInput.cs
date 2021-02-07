using Abp.Application.Services.Dto;
using System;

namespace GRC.OrganizationContext.Dtos
{
    public class GetAllContextOfOrganizationsForExcelInput
    {
		public string Filter { get; set; }

		public string QuestionFilter { get; set; }

		public string AnswerFilter { get; set; }



    }
}