using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.Common.Dtos
{
    public class CreateOrEditReportDto : EntityDto<int?>
    {

        public byte[] ReportLayout { get; set; }

        public string Title { get; set; }

        public long? UserId { get; set; }

    }
}