
using System;
using Abp.Application.Services.Dto;

namespace GRC.CAR.Dtos
{
    public class CorrectiveActionFileDto : EntityDto
    {
        public virtual byte[] Bytes { get; set; }

        public virtual string ContentType { get; set; }

        public virtual string FilePath { get; set; }
        public virtual string FileExtension { get; set; }

        public virtual string FileName { get; set; }

        public virtual long? FileSize { get; set; }

        public virtual int? Status { get; set; }

        public virtual string StatusName { get; set; }

        public int? CorrectiveActionId { get; set; }

		 
    }
}