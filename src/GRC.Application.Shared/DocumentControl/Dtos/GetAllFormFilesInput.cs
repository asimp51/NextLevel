using Abp.Application.Services.Dto;
using System;

namespace GRC.DocumentControl.Dtos
{
    public class GetAllFormFilesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string FileExtensionFilter { get; set; }

        public string FileNameFilter { get; set; }

        public long? MaxFileSizeFilter { get; set; }
        public long? MinFileSizeFilter { get; set; }

        public byte? MaxBytesFilter { get; set; }
        public byte? MinBytesFilter { get; set; }

        public string ContentTypeFilter { get; set; }

        public string FormEntryFormNameFilter { get; set; }

    }
}