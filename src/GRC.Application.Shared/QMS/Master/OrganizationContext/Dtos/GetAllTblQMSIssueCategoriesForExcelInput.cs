using Abp.Application.Services.Dto;
using System;

namespace GRC.QMS.Master.OrganizationContext.Dtos
{
    public class GetAllTblQMSIssueCategoriesForExcelInput
    {
		public string Filter { get; set; }

		public string IssueCategoryNameFilter { get; set; }



    }
}