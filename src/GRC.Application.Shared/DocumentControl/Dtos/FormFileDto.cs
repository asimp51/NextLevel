using System;
using Abp.Application.Services.Dto;

namespace GRC.DocumentControl.Dtos
{
    public class FormFileDto : EntityDto
    {
        public string FileExtension { get; set; }

        public string FileName { get; set; }

        public long FileSize { get; set; }

        public byte[] Bytes { get; set; }

        public string ContentType { get; set; }

        public int? FormEntryId { get; set; }

    }
}