using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using GRC.Authorization.Users.Dto;
using System.Collections.Generic;
using GRC.LookUps.Dtos;

namespace GRC.WorkManagement.Dtos
{
    public class GetProjectForEditOutput
    {
		public CreateOrEditProjectDto Project { get; set; }

        public WeekdayDto[] WorkingDays { get; set; }

    }
}