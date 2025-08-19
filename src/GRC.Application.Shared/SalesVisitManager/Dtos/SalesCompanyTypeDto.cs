using System;
using Abp.Application.Services.Dto;

namespace GRC.SalesVisitManager.Dtos
{
    public class SalesCompanyTypeDto : EntityDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public bool IsActive { get; set; }

    }
}