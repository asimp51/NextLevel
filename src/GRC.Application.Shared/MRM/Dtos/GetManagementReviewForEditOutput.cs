using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MRM.Dtos
{
    public class GetManagementReviewForEditOutput
    {
		public CreateOrEditManagementReviewDto ManagementReview { get; set; }

		public string LTMonitoringFrequencyFrequencyName { get; set;}

		public string LTMeetingTypeMeetingTypeName { get; set;}

		public string OrganizationUnitDisplayName { get; set;}


    }
}