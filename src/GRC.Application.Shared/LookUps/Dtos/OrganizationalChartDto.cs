
using System;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class OrganizationalChartDto : EntityDto
    {
		public long? ParentId { get; set; }


		 public long? UserId { get; set; }

		 
    }
}