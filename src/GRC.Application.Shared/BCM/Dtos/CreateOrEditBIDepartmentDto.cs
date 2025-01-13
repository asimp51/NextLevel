using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBIDepartmentDto : EntityDto<int?>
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