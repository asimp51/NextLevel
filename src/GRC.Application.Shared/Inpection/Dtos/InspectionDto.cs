using System;
using Abp.Application.Services.Dto;

namespace GRC.Inpection.Dtos
{
    public class InspectionDto : EntityDto
    {
        public string Title { get; set; }

        public DateTime Date { get; set; }

        public string Purpose { get; set; }

        public int? Status { get; set; }

        public int? ChecklistId { get; set; }

        public string JsonData { get; set; }

        public string Shift { get; set; }

        public string ExternalUser { get; set; }

        public string FilePath { get; set; }

        public string FileExtension { get; set; }

        public string InternalUser { get; set; }

        public string FileName { get; set; }

        public int? FileSize { get; set; }

        public long? OrganizationUnitId { get; set; }

        public int? InspectionTypeId { get; set; }

        public int? InspectionLocationId { get; set; }

    }
}