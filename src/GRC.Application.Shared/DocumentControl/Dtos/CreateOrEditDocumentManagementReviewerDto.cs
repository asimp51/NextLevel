
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.DocumentControl.Dtos
{
    public class CreateOrEditDocumentManagementReviewerDto : EntityDto<int?>
    {

		public int DocumentManagementId { get; set; }
		
		
		public long ReviewerId { get; set; }

		public bool? IsReviewed { get; set; }


	}
}