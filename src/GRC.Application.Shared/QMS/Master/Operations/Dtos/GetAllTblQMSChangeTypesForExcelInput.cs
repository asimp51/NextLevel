using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.Operations.Dtos
{
    public class GetAllTblQMSChangeTypesForExcelInput
    {
		public string Filter { get; set; }

		public string ChangeTypeNameFilter { get; set; }



    }
}