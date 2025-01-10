using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBIProcessDto : EntityDto<int?>
    {
        public List<CreateOrEditBIProcessDto> BIProcesses { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public int? OrganizationUnitId { get; set; }
        public int? BusinessImpactId { get; set; }
       


    }
}