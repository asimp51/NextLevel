using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;

namespace GRC.MOC.Dtos
{
    public class CreateOrEditMOCSubCategoryDto : EntityDto<int?>
    {

        public string Title { get; set; }

        public string Description { get; set; }

        public int? MOCCategoryId { get; set; }

    }
}