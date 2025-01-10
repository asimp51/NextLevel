using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class GetBCCriticalityForEditOutput
    {
        public CreateOrEditBCCriticalityDto BCCriticality { get; set; }
        public List<CreateOrEditBCCriticalityDto> BCCriticalities { get; set; }

    }
}