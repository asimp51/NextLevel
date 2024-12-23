using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BCDependencyDto : EntityDto
    {
        public string DependencyType { get; set; }

        public string Description { get; set; }

    }
}