using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentCollaborationForEditOutput
    {
		public CreateOrEditIncidentCollaborationDto IncidentCollaboration { get; set; }

		public string IncidentIncidentName { get; set;}

		public string UserName { get; set;}


    }
}