
using System;
using Abp.Application.Services.Dto;

namespace GRC.Inspection.Dtos
{
    public class IncidentFileDto : EntityDto
    {
		public string FilePath { get; set; }

		public int Status { get; set; }

		public string FileExtension { get; set; }
        public string URL { get; set; }

        public string FileName { get; set; }

		public decimal FileSize { get; set; }

       
        public string ContentType { get; set; }
        public byte[] Bytes { get; set; }
        public int? IncidentId { get; set; }

		 
    }
}