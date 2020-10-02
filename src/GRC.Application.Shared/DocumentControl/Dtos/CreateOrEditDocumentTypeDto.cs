
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditDocumentTypeDto : EntityDto<int?>
    {

		public string DocumentTypeName { get; set; }
		
		

    }
}