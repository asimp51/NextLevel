using Abp.Application.Services.Dto;
using System;

namespace GRC.TrainingManagement.Dtos
{
    public class GetAllTrainingsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }
        public int? UserId { get; set; }
        public long?[] CompanyFilter { get; set; }


        public string DescriptionFilter { get; set; }

    }
}