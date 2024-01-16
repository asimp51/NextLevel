using Abp.Application.Services.Dto;
using System;

namespace GRC.TrainingManagement.Dtos
{
    public class GetAllSkillSetTrainingsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public int? IsRequiredFilter { get; set; }

        public DateTime? MaxExpiryDateFilter { get; set; }
        public DateTime? MinExpiryDateFilter { get; set; }

        public string SkillSetTitleFilter { get; set; }

        public string TrainingTitleFilter { get; set; }

    }
}