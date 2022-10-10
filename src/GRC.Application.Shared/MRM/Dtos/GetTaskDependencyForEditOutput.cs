using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class GetTaskDependencyForEditOutput
    {
		public CreateOrEditTaskDependencyDto TaskDependency { get; set; }

		public string TodolistTitle { get; set;}


    }
}