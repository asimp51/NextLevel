using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllAutidTypeTranslatesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string AuditTypeNameFilter { get; set; }

        public string LanguageCodeFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public string LTAuditTypeAuditTypeNameFilter { get; set; }

    }
}