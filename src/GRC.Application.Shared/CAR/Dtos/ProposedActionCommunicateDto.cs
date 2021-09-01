
using System;
using Abp.Application.Services.Dto;

namespace GRC.CAR.Dtos
{
    public class ProposedActionCommunicateDto : EntityDto
    {

		 public int? CorrectiveActionId { get; set; }

		 		 public long? UserId { get; set; }

		 
    }
}