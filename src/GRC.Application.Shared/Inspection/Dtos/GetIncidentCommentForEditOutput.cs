using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentCommentForEditOutput
    {
		public CreateOrEditIncidentCommentDto IncidentComment { get; set; }

		public string IncidentIncidentName { get; set;}


    }
}