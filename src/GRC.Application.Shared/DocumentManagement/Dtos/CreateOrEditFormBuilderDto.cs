using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentManagement.Dtos
{
    public class CreateOrEditFormBuilderDto : EntityDto<int?>
    {

        public string Name { get; set; }

        public string Description { get; set; }

        public string JsonData { get; set; }

        public int? IsApproved { get; set; }

        public long? OrganizationUnitId { get; set; }

    }
}