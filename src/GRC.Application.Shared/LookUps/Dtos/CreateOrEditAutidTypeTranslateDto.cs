using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditAutidTypeTranslateDto : EntityDto<int?>
    {

        public string AuditTypeName { get; set; }

        public string LanguageCode { get; set; }

        public string Description { get; set; }

        public int? AuditTypeId { get; set; }

    }
}