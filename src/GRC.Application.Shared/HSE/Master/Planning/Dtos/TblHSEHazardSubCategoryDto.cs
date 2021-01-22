
using System;
using Abp.Application.Services.Dto;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class TblHSEHazardSubCategoryDto : EntityDto
    {
		public string HazardSubCategoryName { get; set; }


		 public int HazardCategoryId { get; set; }

		 
    }
}