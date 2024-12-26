using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.BCM.Dtos
{
    public class CreateOrEditBIDepartmentDto : EntityDto<int?>
    {

        public string Department { get; set; }

        public int BusinessImpactId { get; set; }

    }
}