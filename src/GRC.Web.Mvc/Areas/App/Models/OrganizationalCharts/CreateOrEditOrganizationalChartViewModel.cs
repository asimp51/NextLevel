using GRC.LookUps.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.OrganizationalCharts
{
    public class CreateOrEditOrganizationalChartViewModel
    {
       public CreateOrEditOrganizationalChartDto OrganizationalChart { get; set; }

	   		public string UserName { get; set;}


       public List<OrganizationalChartUserLookupTableDto> OrganizationalChartUserList { get; set;}


	   public bool IsEditMode => OrganizationalChart.Id.HasValue;
    }
}