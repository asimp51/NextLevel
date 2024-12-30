using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;

namespace GRC.BCM.Dtos
{
    public class BIDepartmentDto : EntityDto
    {
        public string Department { get; set; }

        public int BusinessImpactId { get; set; }
        public List<BIProcessDto> BIProcesses { get; set; }

    }
}