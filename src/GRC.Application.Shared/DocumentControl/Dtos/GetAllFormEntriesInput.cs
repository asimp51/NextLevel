using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllFormEntriesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string JsonDataFilter { get; set; }
        public int FormBuilderId { get; set; }
        public string FormBuilderFormNameFilter { get; set; }

    }
}