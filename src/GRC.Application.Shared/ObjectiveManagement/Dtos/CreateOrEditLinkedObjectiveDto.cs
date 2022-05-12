
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class CreateOrEditLinkedObjectiveDto : EntityDto<int?>
    {

		public int LinkedObjectiveId { get; set; }
		
		
		 public int? ObjectiveId { get; set; }
		 
		 
    }
}