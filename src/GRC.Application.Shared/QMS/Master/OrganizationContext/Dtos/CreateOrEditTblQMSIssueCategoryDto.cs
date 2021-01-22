
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.QMS.Master.OrganizationContext.Dtos
{
    public class CreateOrEditTblQMSIssueCategoryDto : EntityDto<int?>
    {

		public string IssueCategoryName { get; set; }
		
		

    }
}