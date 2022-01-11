
using System;
using Abp.Application.Services.Dto;

namespace GRC.LookUps.Dtos
{
    public class LTDesignationDto : EntityDto
    {
		public string DesignationTitle { get; set; }

		public int? ParentId { get; set; }



    }
}