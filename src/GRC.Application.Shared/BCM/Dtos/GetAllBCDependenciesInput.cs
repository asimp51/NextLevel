using Abp.Application.Services.Dto;
using System;

namespace GRC.BCM.Dtos
{
    public class GetAllBCDependenciesInput : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }

        public string DependencyTypeFilter { get; set; }

        public string DescriptionFilter { get; set; }

        public string CommentsFilter { get; set; }

        public string ProcessesFilter { get; set; }

        public string ActivityFilter { get; set; }

        public string VendorsFilter { get; set; }

        public string DepartmentsFilter { get; set; }

        public string BIProcessTitleFilter { get; set; }

    }
}