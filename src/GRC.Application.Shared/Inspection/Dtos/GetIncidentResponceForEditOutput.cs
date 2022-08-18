using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentResponceForEditOutput
    {
		public CreateOrEditIncidentResponceDto IncidentResponce { get; set; }

		public string UserName { get; set;}

		public string IncidentIncidentCode { get; set;}


    }
}