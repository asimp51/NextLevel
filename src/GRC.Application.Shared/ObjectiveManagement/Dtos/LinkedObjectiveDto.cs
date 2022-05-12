
using System;
using Abp.Application.Services.Dto;

namespace GRC.ObjectiveManagement.Dtos
{
    public class LinkedObjectiveDto : EntityDto
    {
		public int LinkedObjectiveId { get; set; }


		 public int? ObjectiveId { get; set; }

		 
    }
}