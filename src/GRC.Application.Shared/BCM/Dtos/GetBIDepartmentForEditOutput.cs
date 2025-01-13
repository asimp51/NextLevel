using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class GetBIDepartmentForEditOutput
    {
        public CreateOrEditBIDepartmentDto BIDepartment { get; set; }

        public string BusinessImpactTitle { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

        public string UserName { get; set; }

        public string UserName2 { get; set; }

    }
}