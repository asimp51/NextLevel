using System;
using Abp.Application.Services.Dto;

namespace GRC.DocumentManagement.Dtos
{
    public class FormBuilderDto : EntityDto
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string JsonData { get; set; }

        public int? IsApproved { get; set; }

        public long? OrganizationUnitId { get; set; }

    }
}