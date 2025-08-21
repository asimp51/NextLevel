using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class GetBIProcessForEditOutput
    {
        public CreateOrEditBIProcessDto BIProcess { get; set; }
        public virtual BIGeneralDto BIGenerals { get; set; }

        public List<CreateOrEditBIProcessDto> BIProcesses { get; set; }
        public List<BIProcessDto> Processes { get; set; }

        public string OrganizationUnitDisplayName { get; set; }
        public string BusinessImpactTitle { get; set; }
    }
}