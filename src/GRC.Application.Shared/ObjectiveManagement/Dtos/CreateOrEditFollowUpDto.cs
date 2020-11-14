
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditFollowUpDto : EntityDto<int?>
    {

		public int ObjectiveId { get; set; }
		
		
		public string Comments { get; set; }
		
		
		public string FilePath { get; set; }
		
		
		public DateTime NextFollowUpDate { get; set; }
		
		
		public long CommentedBy { get; set; }
		
		
		public int Progress { get; set; }
		
		

    }
}