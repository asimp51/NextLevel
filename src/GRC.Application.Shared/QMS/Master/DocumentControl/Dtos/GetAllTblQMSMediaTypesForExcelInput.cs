using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.DocumentControl.Dtos
{
    public class GetAllTblQMSMediaTypesForExcelInput
    {
		public string Filter { get; set; }

		public string MediaTypeNameFilter { get; set; }



    }
}