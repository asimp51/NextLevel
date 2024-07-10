using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllFormBuildersInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public int? NameFilter { get; set; }

        public string Description { get; set; }

        public DateTime? From { get; set; }
        public DateTime? To { get; set; }

        public int? IsCreated { get; set; }
        public int? RecordGroup { get; set; }

        public int? Department { get; set; }

    }
}