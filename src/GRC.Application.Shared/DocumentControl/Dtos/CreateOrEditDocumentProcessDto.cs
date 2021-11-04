
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditDocumentProcessDto : EntityDto<int?>
    {

		public string ProcessName { get; set; }
		
		
		public string SectionNo { get; set; }
		
		
		 public int? DocumentManagementId { get; set; }
		 
		 
    }
}