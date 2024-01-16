using System;
using Abp.Application.Services.Dto;

namespace GRC.Common.Dtos
{
    public class ReportDto : EntityDto
    {
        public byte[] ReportLayout { get; set; }

        public string Title { get; set; }

        public long? UserId { get; set; }

    }
}