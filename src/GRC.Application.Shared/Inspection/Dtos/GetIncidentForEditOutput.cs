using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentForEditOutput
    {
		public CreateOrEditIncidentDto Incident { get; set; }

		public string UserName { get; set;}

		public string IncidentCategoryCategoryName { get; set;}

		public string IncidentSubCategoryName { get; set;}

		public string UserName2 { get; set;}

		public string UserName3 { get; set;}

		public string IncidentAnalysisName { get; set;}

		public string IncidentTreatmentName { get; set;}


    }
}