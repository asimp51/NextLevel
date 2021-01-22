using Abp.Application.Services.Dto;
using System;

namespace GRC.HSE.Master.Operations.Dtos
{
    public class GetAllTblHSEMSDSTypesForExcelInput
    {
		public string Filter { get; set; }

		public string MSDSTypeNameFilter { get; set; }



    }
}