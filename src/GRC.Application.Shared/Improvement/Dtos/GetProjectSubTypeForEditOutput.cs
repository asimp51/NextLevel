using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Improvement.Dtos
{
    public class GetProjectSubTypeForEditOutput
    {
		public CreateOrEditProjectSubTypeDto ProjectSubType { get; set; }

		public string ProjectTypeName { get; set;}


    }
}