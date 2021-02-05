using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetObjectiveResponsibilityForEditOutput
    {
		public CreateOrEditObjectiveResponsibilityDto ObjectiveResponsibility { get; set; }

		public string ObjectiveDescription { get; set;}

		public string UserName { get; set;}


    }
}