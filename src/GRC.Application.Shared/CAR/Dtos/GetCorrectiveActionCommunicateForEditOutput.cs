using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CAR.Dtos
{
    public class GetCorrectiveActionCommunicateForEditOutput
    {
		public CreateOrEditCorrectiveActionCommunicateDto CorrectiveActionCommunicate { get; set; }

		public string UserName { get; set;}

		public string CorrectiveActionNCDescription { get; set;}


    }
}