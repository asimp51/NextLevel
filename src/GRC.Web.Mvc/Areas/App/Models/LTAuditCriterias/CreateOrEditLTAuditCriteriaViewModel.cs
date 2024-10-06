using GRC.LookUps.Dtos;
using System.Collections.Generic;

using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.LTAuditCriterias
{
    public class CreateOrEditLTAuditCriteriaViewModel
    {
       public CreateOrEditLTAuditCriteriaDto LTAuditCriteria { get; set; }


       public List<LTAuditCriteriaLTAuditTypeLookupTableDto> LTAuditCriteriaLTAuditTypeList { get; set;}
		public List<SelectListItem> AuditType { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Internal Audit" },
		new SelectListItem { Value = "2", Text = "Operational Audit" },
		new SelectListItem { Value = "3", Text = "Financial Audit" },
		new SelectListItem { Value = "4", Text = "Supplier Audit" },
		new SelectListItem { Value = "5", Text = "Customer Audit"},
		new SelectListItem { Value = "6", Text = "External Audit"},

	};

		public bool IsEditMode => LTAuditCriteria.Id.HasValue;
    }
}