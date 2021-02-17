using GRC.MRM.Dtos;

using Abp.Extensions;
using GRC.Dto;
using GRC.LookUps.Dtos;
using System.Collections.Generic;
using GRC.Authorization.Users;

namespace GRC.Web.Areas.App.Models.ManagementReviews
{
    public class CreateOrEditManagementReviewViewModel
    {
       public CreateOrEditManagementReviewDto ManagementReview { get; set; }
        public List<OrganizationUnitDto> Department { get; set; }
        public List<LTMonitoringFrequencyDto> MonitoringFrequency { get; set; }

        public List<LTMeetingTypeDto> MeetingType { get; set; }
        public List<User> Participant { get; set; }
        public List<long> MemberedParticipant { get; set; }
        public List<ManagementReviewAgendaDto> Agenda { get; set; }
        //public List<int> DepartmentMeetingType { get; set; }

        //public List<int> MemberedAuditCriteria { get; set; }


        public bool IsEditMode => ManagementReview.Id.HasValue;
    }
}