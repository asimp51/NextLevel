using System;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesVisitServiceDto : EntityDto
    {
        public bool IsDiscussed { get; set; }

        public string Notes { get; set; }

        public int? SalesVisitId { get; set; }

        public int? SalesServiceId { get; set; }

    }
}