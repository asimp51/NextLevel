using Abp.Application.Services.Dto;
using System;

namespace GRC.WorkManagement.Dtos
{
    public class GetAllProjectDependenciesForExcelInput
    {
		public string Filter { get; set; }

		public int? MaxTypeFilter { get; set; }
		public int? MinTypeFilter { get; set; }

		public string DependencyFilter { get; set; }


		 public string ProjectNameFilter { get; set; }

		 
    }
}