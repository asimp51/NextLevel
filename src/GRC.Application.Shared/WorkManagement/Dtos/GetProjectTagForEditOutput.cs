using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class GetProjectTagForEditOutput
    {
		public CreateOrEditProjectTagDto ProjectTag { get; set; }

		public string ProjectName { get; set;}


    }
}