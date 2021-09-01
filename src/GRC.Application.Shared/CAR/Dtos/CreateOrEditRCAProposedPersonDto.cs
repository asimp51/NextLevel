
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CAR.Dtos
{
    public class CreateOrEditRCAProposedPersonDto : EntityDto<int?>
    {

		 public int? CorrectiveActionId { get; set; }
		 
		 		 public long? UserId { get; set; }
		 
		 
    }
}