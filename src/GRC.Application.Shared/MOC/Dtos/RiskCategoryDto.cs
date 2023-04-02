using System;
using Abp.Application.Services.Dto;

namespace GRC.MOC.Dtos
{
    public class RiskCategoryDto : EntityDto
    {
        public string Title { get; set; }

        public string Description { get; set; }

    }
}