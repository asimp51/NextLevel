using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Inspection.Dtos
{
    public class GetIncidentSubCategoryForEditOutput
    {
		public CreateOrEditIncidentSubCategoryDto IncidentSubCategory { get; set; }

		public string IncidentCategoryCategoryName { get; set;}


    }
}