
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditDocumentChangeRightDto : EntityDto<int?>
    {

		public int DocumentManagementId { get; set; }
		
		
		public long UserId { get; set; }
		
		

    }
}