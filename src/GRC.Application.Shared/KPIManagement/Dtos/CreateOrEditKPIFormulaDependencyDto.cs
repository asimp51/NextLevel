using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.KPIManagement.Dtos
{
    public class CreateOrEditKPIFormulaDependencyDto : EntityDto<int?>
    {

        public int? ParentKPIId { get; set; }

        public int? DependentKPIId { get; set; }

    }
}