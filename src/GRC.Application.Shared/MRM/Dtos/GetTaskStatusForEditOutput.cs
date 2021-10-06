using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class GetTaskStatusForEditOutput
    {
		public CreateOrEditTaskStatusDto TaskStatus { get; set; }


    }
}