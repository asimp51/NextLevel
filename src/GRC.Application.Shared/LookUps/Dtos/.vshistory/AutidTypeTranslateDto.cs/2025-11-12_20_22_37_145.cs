using System;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class AutidTypeTranslateDto : EntityDto
    {
        public string AuditTypeName { get; set; }

        public string LanguageCode { get; set; }

        public string Description { get; set; }

        public int? AuditTypeId { get; set; }

    }
}