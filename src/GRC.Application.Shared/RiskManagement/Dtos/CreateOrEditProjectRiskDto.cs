using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.RiskManagement.Dtos
{
    public class CreateOrEditProjectRiskDto : EntityDto<int?>
    {

        public string Title { get; set; }

        public string Description { get; set; }

        public int? ProjectSubTypeId { get; set; }

    }
}