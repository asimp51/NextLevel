
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Web.Mvc;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditLTAuditCriteriaDto : EntityDto<int?>
    {

		[StringLength(LTAuditCriteriaConsts.MaxAuditCriteriaNameLength, MinimumLength = LTAuditCriteriaConsts.MinAuditCriteriaNameLength)]
		public string AuditCriteriaName { get; set; }
		
		
		public int LTAuditTypeId { get; set; }


		public List<SelectListItem> AuditTypeList { get; private set; } = new List<SelectListItem>
	{
		new SelectListItem { Value = "1", Text = "Internal Audit" },
		new SelectListItem { Value = "2", Text = "Operational Audit"},
		new SelectListItem { Value = "3", Text = "Financial Audit" },
		new SelectListItem { Value = "4", Text = "External Audit" },
		new SelectListItem { Value = "5", Text = "Customer Audit" },
		new SelectListItem { Value = "6", Text = "Supply Chain Audit" }


	};


	}
}