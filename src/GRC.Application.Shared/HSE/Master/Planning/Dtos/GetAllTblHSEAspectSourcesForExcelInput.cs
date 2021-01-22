using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Planning.Dtos
{
    public class GetAllTblHSEAspectSourcesForExcelInput
    {
		public string Filter { get; set; }

		public string AspectSourceNameFilter { get; set; }



    }
}