
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditDocumentFlowLineDto : EntityDto<int?>
    {

		public string Comment { get; set; }
		
		
		public long ReviewerApproverId { get; set; }
		
		
		public string AttachedFile { get; set; }
		
		
		public int DocumentManagementId { get; set; }
		
		

    }
}