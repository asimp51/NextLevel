using System;
using Abp.Application.Services.Dto;

namespace GRC.KPIManagement.Dtos
{
    public class KPIFormulaDependencyDto : EntityDto
    {

        public int? ParentKPIId { get; set; }

        public int? DependentKPIId { get; set; }

    }
}