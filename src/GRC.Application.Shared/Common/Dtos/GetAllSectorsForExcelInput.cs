using Abp.Application.Services.Dto;
using System;

namespace GRC.Common.Dtos
{
    public class GetAllSectorsForExcelInput
    {
        public string Filter { get; set; }

        public string TitleFilter { get; set; }

        public string DescriptionFilter { get; set; }

    }
}