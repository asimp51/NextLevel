using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MOC.Dtos
{
    public class GetMOCSubCategoryForEditOutput
    {
        public CreateOrEditMOCSubCategoryDto MOCSubCategory { get; set; }

        public string MOCCategoryTitle { get; set; }

    }
}