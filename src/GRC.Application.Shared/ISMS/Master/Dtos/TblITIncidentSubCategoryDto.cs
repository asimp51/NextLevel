
using System;
using Abp.Application.Services.Dto;

namespace GRC.ISMS.Master.Dtos
{
    public class TblITIncidentSubCategoryDto : EntityDto
    {
		public string IncidentSubCategory { get; set; }


		 public int IncidentCategoryId { get; set; }

		 
    }
}