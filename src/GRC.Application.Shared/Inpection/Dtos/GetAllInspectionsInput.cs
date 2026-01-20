using Abp.Application.Services.Dto;
using System;

namespace GRC.Inpection.Dtos
{
    public class GetAllInspectionsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public DateTime? MaxDateFilter { get; set; }
        public DateTime? MinDateFilter { get; set; }

        public string PurposeFilter { get; set; }

        public int? MaxStatusFilter { get; set; }
        public int? MinStatusFilter { get; set; }

        public int? MaxChecklistIdFilter { get; set; }
        public int? MinChecklistIdFilter { get; set; }

        public string ShiftFilter { get; set; }

        public string ExternalUserFilter { get; set; }

        public string FilePathFilter { get; set; }

        public string FileExtensionFilter { get; set; }

        public string InternalUserFilter { get; set; }

        public string FileNameFilter { get; set; }

        public int? MaxFileSizeFilter { get; set; }
        public int? MinFileSizeFilter { get; set; }

        public string OrganizationUnitDisplayNameFilter { get; set; }

    }
}