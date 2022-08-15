using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetSuggestedChangeForEditOutput
    {
		public CreateOrEditSuggestedChangeDto SuggestedChange { get; set; }

		public string IncidentIncidentName { get; set;}


    }
}