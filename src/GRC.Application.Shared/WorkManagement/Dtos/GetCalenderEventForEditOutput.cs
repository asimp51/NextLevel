using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.WorkManagement.Dtos
{
    public class GetCalenderEventForEditOutput
    {
		public CreateOrEditCalenderEventDto CalenderEvent { get; set; }

		public string ProjectName { get; set;}


    }
}