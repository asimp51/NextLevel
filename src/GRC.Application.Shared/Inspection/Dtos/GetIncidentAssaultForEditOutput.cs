using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentAssaultForEditOutput
    {
		public CreateOrEditIncidentAssaultDto IncidentAssault { get; set; }

		public string UserName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}

		public string IncidentIncidentName { get; set;}


    }
}