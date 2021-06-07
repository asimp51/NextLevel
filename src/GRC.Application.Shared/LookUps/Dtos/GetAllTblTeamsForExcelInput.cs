using Abp.Application.Services.Dto;
using System;

namespace GRC.LookUps.Dtos
{
    public class GetAllTblTeamsForExcelInput
    {
		public string Filter { get; set; }

		public string TeamNameFilter { get; set; }



    }
}