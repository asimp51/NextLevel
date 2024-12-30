using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.BCM.Dtos
{
    public class GetBIDepartmentForEditOutput
    {
        public CreateOrEditBIDepartmentDto BIDepartment { get; set; }
        public List<CreateOrEditBIDepartmentDto> BIDepartments { get; set; }

        public string BusinessImpactTitle { get; set; }

    }
}