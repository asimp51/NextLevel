
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class CreateOrEditIncidentCommentDto : EntityDto<int?>
    {

		[Required]
		public string Comments { get; set; }
		
		
		 public int IncidentId { get; set; }
		 
		 
    }
}