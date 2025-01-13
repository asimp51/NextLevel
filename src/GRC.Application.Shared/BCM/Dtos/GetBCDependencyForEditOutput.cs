using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class GetBCDependencyForEditOutput
    {
        public CreateOrEditBCDependencyDto BCDependency { get; set; }

        public string BIProcessTitle { get; set; }

    }
}