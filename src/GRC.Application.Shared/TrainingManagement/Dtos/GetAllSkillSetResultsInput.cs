using Abp.Application.Services.Dto;
using System;

namespace GRC.TrainingManagement.Dtos
{
    public class GetAllSkillSetResultsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string SelfNotesFilter { get; set; }

        public string ManagerNotesFilter { get; set; }

        public int? MaxSelfAssessmentIdFilter { get; set; }
        public int? MinSelfAssessmentIdFilter { get; set; }

        public int? MaxManagerAssessmentIdFilter { get; set; }
        public int? MinManagerAssessmentIdFilter { get; set; }

    }
}