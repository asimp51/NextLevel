using GRC.MRM.Dtos;
using System.Collections.Generic;
using Abp.Extensions;
using GRC.Authorization.Users;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.ManagementReviews
{
    public class CreateOrEditManagementReviewViewModel
    {
       public CreateOrEditManagementReviewDto ManagementReview { get; set; }

	   		public string LTMeetingTypeMeetingTypeName { get; set;}

        public string OrganizationUnitDisplayName { get; set;}

		public string LTMonitoringFrequencyFrequencyName { get; set;}

        public IEnumerable<SelectListItem> Participant { get; set; }
        public long?[] MemberedParticipant { get; set; }
        public long?[] Attendees { get; set; }

        public List<int> Minutes { get; set; }

        public List<long> MemberedAttendee { get; set; }

        public List<ManagementReviewAgendaDto> Agenda { get; set; }
        public List<ManagementReviewLTMeetingTypeLookupTableDto> ManagementReviewLTMeetingTypeList { get; set;}

public List<ManagementReviewOrganizationUnitLookupTableDto> ManagementReviewOrganizationUnitList { get; set;}

public List<ManagementReviewLTMonitoringFrequencyLookupTableDto> ManagementReviewLTMonitoringFrequencyList { get; set;}


	   public bool IsEditMode => ManagementReview.Id.HasValue;
    }
}