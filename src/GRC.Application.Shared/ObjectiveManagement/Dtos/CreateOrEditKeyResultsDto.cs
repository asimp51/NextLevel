
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditKeyResultsDto : EntityDto<int?>
    {

		[Required]
		public string Title { get; set; }
		
		
		[Required]
		public int Status { get; set; }
		
		
		public string Score { get; set; }
		
		
		[Required]
		public DateTime DueDate { get; set; }
		
		
		[Required]
		public int ResultType { get; set; }
		
		
		public string ResultTypeName { get; set; }
		
		
		public string StartValue { get; set; }
		
		
		public string TargetValue { get; set; }
		
		
		[Required]
		public int Progress { get; set; }
		
		

    }
}