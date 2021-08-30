
using System;
using Abp.Application.Services.Dto;

namespace GRC.CAR.Dtos
{
    public class RCAProposedDto : EntityDto
    {

		 public long? UserId { get; set; }

		 		 public int? CorrectiveActionId { get; set; }

		 
    }
}