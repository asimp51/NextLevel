using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CAR.Dtos
{
    public class GetProposedActionCommunicateForEditOutput
    {
		public CreateOrEditProposedActionCommunicateDto ProposedActionCommunicate { get; set; }

		public string CorrectiveActionNCDescription { get; set;}

		public string UserName { get; set;}


    }
}