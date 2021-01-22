using Abp.Application.Services.Dto;
using System;

namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos
{
    public class GetAllTblFSItemsForExcelInput
    {
		public string Filter { get; set; }

		public string ItemFilter { get; set; }



    }
}