using Abp.Application.Services.Dto;
using System;

namespace GRC.Analytics.Dtos
{
    public class GetAllAnayticsCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string DisplayNameFilter { get; set; }

		public string DescriptionFilter { get; set; }



    }
}