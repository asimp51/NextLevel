using Abp.Application.Services.Dto;
using System;

namespace GRC.FSMS.Master.PRP.Monitoring.Dtos
{
    public class GetAllTblPreOperationalChecksForExcelInput
    {
		public string Filter { get; set; }

		public string ItemnameFilter { get; set; }



    }
}