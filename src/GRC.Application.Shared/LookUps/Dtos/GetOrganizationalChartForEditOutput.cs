using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class GetOrganizationalChartForEditOutput
    {
		public CreateOrEditOrganizationalChartDto OrganizationalChart { get; set; }

		public string UserName { get; set;}


    }
}