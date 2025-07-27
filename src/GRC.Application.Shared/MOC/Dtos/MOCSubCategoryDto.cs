using System;
using Abp.Application.Services.Dto;

namespace GRC.MOC.Dtos
{
    public class MOCSubCategoryDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public int? MOCCategoryId { get; set; }

    }
}