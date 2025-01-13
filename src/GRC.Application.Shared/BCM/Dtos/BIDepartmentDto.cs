using System;
using Abp.Application.Services.Dto;

namespace GRC.BCM.Dtos
{
    public class BIDepartmentDto : EntityDto
    {
        public string Description { get; set; }

        public string Location { get; set; }

        public int? StaffCount { get; set; }

        public int BusinessImpactId { get; set; }

        public long? OrganizationUnitId { get; set; }

        public long? PrimaryUserId { get; set; }

        public long? SecondaryUserId { get; set; }

    }
}