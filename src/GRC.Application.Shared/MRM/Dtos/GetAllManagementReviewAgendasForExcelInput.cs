using Abp.Application.Services.Dto;
using System;

namespace GRC.MRM.Dtos
{
    public class GetAllManagementReviewAgendasForExcelInput
    {
		public string Filter { get; set; }

		public int? MaxManagementReviewIdFilter { get; set; }
		public int? MinManagementReviewIdFilter { get; set; }

		public string MeetingAgendaFilter { get; set; }

		public int? MaxProgressFilter { get; set; }
		public int? MinProgressFilter { get; set; }



    }
}