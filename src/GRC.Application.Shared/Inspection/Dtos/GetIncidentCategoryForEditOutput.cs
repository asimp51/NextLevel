using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentCategoryForEditOutput
    {
		public CreateOrEditIncidentCategoryDto IncidentCategory { get; set; }


    }
}