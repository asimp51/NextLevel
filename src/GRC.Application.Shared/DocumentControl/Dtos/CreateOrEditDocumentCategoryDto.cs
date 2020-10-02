
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditDocumentCategoryDto : EntityDto<int?>
    {

		public string DocumentCategoryName { get; set; }
		
		

    }
}