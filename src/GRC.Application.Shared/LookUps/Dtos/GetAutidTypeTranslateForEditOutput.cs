using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class GetAutidTypeTranslateForEditOutput
    {
        public CreateOrEditAutidTypeTranslateDto AutidTypeTranslate { get; set; }

        public string LTAuditTypeAuditTypeName { get; set; }

    }
}