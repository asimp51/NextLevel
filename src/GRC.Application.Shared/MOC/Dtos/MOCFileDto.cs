using System;
using Abp.Application.Services.Dto;

namespace GRC.MOC.Dtos
{
    public class MOCFileDto : EntityDto
    {
        public string FilePath { get; set; }
        public string FileExtension { get; set; }
        public string URL { get; set; }
        public string FileName { get; set; }
        public decimal FileSize { get; set; }
        public string ContentType { get; set; }
        public int? ManagementOfChangeId { get; set; }
    }
}
