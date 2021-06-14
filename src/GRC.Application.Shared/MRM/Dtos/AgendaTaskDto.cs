
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using GRC.Common.Dtos;

namespace GRC.MRM.Dtos
{
    public class AgendaTaskDto : EntityDto
    {
		public int TaskStatus { get; set; }

		public string TaskDetail { get; set; }

		public int TaskPriority { get; set; }

		public string FilePath { get; set; }
		public string FileName { get; set; }
		public string FileExt { get; set; }


		public string TaskTitle { get; set; }

		public int ModuleId { get; set; }

		public int Progress { get; set; }

		public int MasterRecordId { get; set; }

		public string Score { get; set; }

		public int ResultType { get; set; }

		public string ResultTypeName { get; set; }

		public string StartValue { get; set; }

		public string TargetValue { get; set; }


		 public long? AssignedTo { get; set; }

		public GetApplicationCommentsForViewDto Comments { get; set; }
}



	public class AgendaCommentsDto : EntityDto
	{

		public IList<AgendaTaskDto> Agenda { get; set; }

		public IList<GetApplicationCommentsForViewDto> Comments { get; set; }
	}

}