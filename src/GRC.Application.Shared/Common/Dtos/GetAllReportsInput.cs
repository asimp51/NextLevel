using Abp.Application.Services.Dto;
using System;

namespace GRC.Common.Dtos
{
    public class GetAllReportsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public byte? MaxReportLayoutFilter { get; set; }
        public byte? MinReportLayoutFilter { get; set; }

        public string TitleFilter { get; set; }

        public string UserNameFilter { get; set; }

    }
}