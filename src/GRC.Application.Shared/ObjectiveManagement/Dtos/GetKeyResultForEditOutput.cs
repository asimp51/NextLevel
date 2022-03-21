using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetKeyResultForEditOutput
    {
		public CreateOrEditKeyResultDto KeyResult { get; set; }

		public string UserName { get; set;}

		public string ObjectiveDescription { get; set;}


    }
}