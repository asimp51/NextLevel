using Abp.Application.Services.Dto;
using System;

namespace GRC.RiskManagement.Dtos
{
    public class GetAllRiskMatrixesForExcelInput
    {
		public string Filter { get; set; }

		public string NameFilter { get; set; }

		public string IsDefaultFilter { get; set; }



    }
}