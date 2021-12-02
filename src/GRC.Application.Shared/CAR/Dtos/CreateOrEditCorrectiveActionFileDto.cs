
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.CAR.Dtos
{
    public class CreateOrEditCorrectiveActionFileDto : EntityDto<int?>
    {

		public string FilePath { get; set; }
		public virtual string FileExtension { get; set; }

		public virtual string FileName { get; set; }

		public virtual int? FileSize { get; set; }

		public int? Status { get; set; }
					public string StatusName { get; set; }

		public int? CorrectiveActionId { get; set; }
		 
		 
    }
}