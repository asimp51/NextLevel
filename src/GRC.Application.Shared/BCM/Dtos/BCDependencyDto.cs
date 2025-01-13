using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BCDependencyDto : EntityDto
    {
        public string DependencyType { get; set; }

        public string Description { get; set; }

        public string Comments { get; set; }

        public string Processes { get; set; }

        public string Activity { get; set; }

        public string Vendors { get; set; }

        public string Departments { get; set; }

        public int? BIProcessId { get; set; }

    }
}