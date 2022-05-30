
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.Analytics.Dtos
{
    public class CreateOrEditAnalyticReportDto : EntityDto<int?>
    {

		public string ReportName { get; set; }

        public List<int> MemberedTeam { get; set; }


    }
}