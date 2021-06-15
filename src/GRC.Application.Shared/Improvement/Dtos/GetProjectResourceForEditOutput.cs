using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Improvement.Dtos
{
    public class GetProjectResourceForEditOutput
    {
		public CreateOrEditProjectResourceDto ProjectResource { get; set; }


    }
}