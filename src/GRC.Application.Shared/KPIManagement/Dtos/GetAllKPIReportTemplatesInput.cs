using Abp.Application.Services.Dto;
using System;

namespace GRC.KPIManagement.Dtos
{
    public class GetAllKPIReportTemplatesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string NameFilter { get; set; }

        public string ConfigJsonFilter { get; set; }

        public int? IsSharedFilter { get; set; }

        public string UserNameFilter { get; set; }

    }
}