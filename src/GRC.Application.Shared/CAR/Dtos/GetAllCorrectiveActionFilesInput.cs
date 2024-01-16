using Abp.Application.Services.Dto;
using System;

namespace GRC.CAR.Dtos
{
    public class GetAllCorrectiveActionFilesInput : PagedAndSortedResultRequestDto
    {
		public string Filter { get; set; }
        public int? Id { get; set; }

        public string FilePathFilter { get; set; }

		public int? MaxStatusFilter { get; set; }
		public int? MinStatusFilter { get; set; }


		 public string CorrectiveActionNCSubjectFilter { get; set; }

		 
    }
}