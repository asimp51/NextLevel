
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CAR.Dtos
{
    public class CreateOrEditRCAProposedDto : EntityDto<int?>
    {

		 public long? UserId { get; set; }
		 
		 		 public int? CorrectiveActionId { get; set; }
		 
		 
    }
}