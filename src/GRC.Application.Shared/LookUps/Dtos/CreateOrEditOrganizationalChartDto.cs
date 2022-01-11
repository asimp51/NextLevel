
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditOrganizationalChartDto : EntityDto<int?>
    {

		public int? ParentId { get; set; }
		
		
		 public long? UserId { get; set; }
		 
		 
    }
}