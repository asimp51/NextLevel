using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditFormFileDto : EntityDto<int?>
    {

        public string FileExtension { get; set; }

        public string FileName { get; set; }

        public long FileSize { get; set; }

        public byte Bytes { get; set; }

        public string ContentType { get; set; }

        public int? FormEntryId { get; set; }

    }
}