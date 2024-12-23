using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBCMSTermsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TermFilter { get; set; }

        public string AbbreviationFilter { get; set; }

        public string ExplanationFilter { get; set; }

    }
}