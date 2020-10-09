
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace GRC.InternalAudit.Dtos
{
    public class CreateOrEditChecklistMasterDto : EntityDto<int?>
    {

		public string MainClauseTitle { get; set; }
		
		
		public int ManagementSystemTypeId { get; set; }


		public List<ChecklistMasterDto> ChecklistMasterList { get; set; }


	}

}
