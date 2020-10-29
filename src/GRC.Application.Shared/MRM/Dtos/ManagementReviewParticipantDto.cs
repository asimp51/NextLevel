
using System;
using Abp.Application.Services.Dto;

namespace GRC.MRM.Dtos
{
    public class ManagementReviewParticipantDto : EntityDto
    {
		public int ManagementReviewId { get; set; }

		public int ParticipantId { get; set; }



    }
}