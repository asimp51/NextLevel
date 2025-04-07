using Abp.Application.Services.Dto;
using System;

namespace GRC.TrainingManagement.Dtos
{
    public class GetAllSkillSetsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }
        public int? UserId { get; set; }
        public string categoryName { get; set; }
        public long?[] CompanyFilter { get; set; }

        public int? MaxTargetFilter { get; set; }
        public int? MinTargetFilter { get; set; }

        public int? MaxTrainToFilter { get; set; }
        public int? MinTrainToFilter { get; set; }

    }
}