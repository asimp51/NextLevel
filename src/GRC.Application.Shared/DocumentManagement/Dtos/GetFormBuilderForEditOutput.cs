using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentManagement.Dtos
{
    public class GetFormBuilderForEditOutput
    {
        public CreateOrEditFormBuilderDto FormBuilder { get; set; }

        public string OrganizationUnitDisplayName { get; set; }

    }
}