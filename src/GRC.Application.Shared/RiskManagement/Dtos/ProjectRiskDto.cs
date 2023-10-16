using System;
using Abp.Application.Services.Dto;

namespace GRC.RiskManagement.Dtos
{
    public class ProjectRiskDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public int? ProjectSubTypeId { get; set; }

    }
}