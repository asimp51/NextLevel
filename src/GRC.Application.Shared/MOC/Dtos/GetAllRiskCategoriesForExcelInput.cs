using Abp.Application.Services.Dto;
using System;

namespace GRC.MOC.Dtos
{
    public class GetAllRiskCategoriesForExcelInput
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public string DescriptionFilter { get; set; }

    }
}