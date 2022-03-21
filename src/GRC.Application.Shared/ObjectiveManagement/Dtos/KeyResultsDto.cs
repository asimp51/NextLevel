
using System;
using Abp.Application.Services.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class KeyResultsDto : EntityDto
    {
		public string Title { get; set; }

		public int Status { get; set; }

		public string Score { get; set; }

		public DateTime DueDate { get; set; }

		public int ResultType { get; set; }

		public string ResultTypeName { get; set; }

		public string StartValue { get; set; }

		public string TargetValue { get; set; }

		public int Progress { get; set; }



    }
}