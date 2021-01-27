
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.App.InternalAudit.Dtos
{
    public class CreateOrEditChecklistDetailDto : EntityDto<int?>
    {

		[Required]
		public string ChecklistName { get; set; }
		
		
		[Required]
		public string Description { get; set; }
		
		

    }
}