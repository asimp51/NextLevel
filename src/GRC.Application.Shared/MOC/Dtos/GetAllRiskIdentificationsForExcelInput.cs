using Abp.Application.Services.Dto;
using System;

namespace GRC.MOC.Dtos
{
    public class GetAllRiskIdentificationsForExcelInput
    {
        public string Filter { get; set; }

        public int? MaxControlLimitFilter { get; set; }
        public int? MinControlLimitFilter { get; set; }

        public string RemarksFilter { get; set; }

        public string RiskCategoryTitleFilter { get; set; }

        public string ManagementOfChangeDescriptionFilter { get; set; }

    }
}