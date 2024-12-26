using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBIDepartmentsInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string DepartmentFilter { get; set; }

        public string BusinessImpactTitleFilter { get; set; }

    }
}