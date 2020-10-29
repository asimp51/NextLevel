
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class CreateOrEditManagementReviewParticipantDto : EntityDto<int?>
    {

		public int ManagementReviewId { get; set; }
		
		
		public int ParticipantId { get; set; }
		
		

    }
}