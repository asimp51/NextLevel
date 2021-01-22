
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.OrganizationContext.Dtos
{
    public class CreateOrEditTblQMSIssueTypeDto : EntityDto<int?>
    {

		public string IssueTypeName { get; set; }
		
		

    }
}