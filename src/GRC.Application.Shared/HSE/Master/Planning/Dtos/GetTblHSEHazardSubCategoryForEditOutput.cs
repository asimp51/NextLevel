using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetTblHSEHazardSubCategoryForEditOutput
    {
		public CreateOrEditTblHSEHazardSubCategoryDto TblHSEHazardSubCategory { get; set; }

		public string TblHSEHazardCategoryHazardCategoryName { get; set;}


    }
}