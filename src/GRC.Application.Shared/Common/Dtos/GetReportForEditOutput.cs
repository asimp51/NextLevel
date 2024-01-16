using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class GetReportForEditOutput
    {
        public CreateOrEditReportDto Report { get; set; }

        public string UserName { get; set; }

    }
}