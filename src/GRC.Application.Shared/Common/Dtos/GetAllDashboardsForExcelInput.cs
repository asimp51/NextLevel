using Abp.Application.Services.Dto;
using System;

namespace GRC.Common.Dtos
{
    public class GetAllDashboardsForExcelInput
    {
        public string Filter { get; set; }

        public string NameFilter { get; set; }

    }
}