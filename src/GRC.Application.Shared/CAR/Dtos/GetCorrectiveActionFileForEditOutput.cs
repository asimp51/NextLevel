using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CAR.Dtos
{
    public class GetCorrectiveActionFileForEditOutput
    {
		public CreateOrEditCorrectiveActionFileDto CorrectiveActionFile { get; set; }

		public string CorrectiveActionNCSubject { get; set;}


    }
}