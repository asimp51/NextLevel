using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllManagementReviewParticipantsForExcelInput
    {
		public string Filter { get; set; }

		public int? MaxManagementReviewIdFilter { get; set; }
		public int? MinManagementReviewIdFilter { get; set; }

		public int? MaxParticipantIdFilter { get; set; }
		public int? MinParticipantIdFilter { get; set; }



    }
}