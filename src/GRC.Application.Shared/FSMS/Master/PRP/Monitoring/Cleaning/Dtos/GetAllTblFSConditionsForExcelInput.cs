using Abp.Application.Services.Dto;
using System;

namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos
{
    public class GetAllTblFSConditionsForExcelInput
    {
		public string Filter { get; set; }

		public string ConditionFilter { get; set; }



    }
}