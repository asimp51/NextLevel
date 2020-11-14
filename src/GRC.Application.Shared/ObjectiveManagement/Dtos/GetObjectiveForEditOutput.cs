using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.ObjectiveManagement.Dtos
{
    public class GetObjectiveForEditOutput
    {
		public CreateOrEditObjectiveDto Objective { get; set; }


    }
}