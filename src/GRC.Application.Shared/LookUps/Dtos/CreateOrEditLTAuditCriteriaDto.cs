
using System;
using Abp.Application.Services.Dto;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Abp.Localization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.LookUps.Dtos
{
    public class CreateOrEditLTAuditCriteriaDto : EntityDto<int?>
    {

		[StringLength(LTAuditCriteriaConsts.MaxAuditCriteriaNameLength, MinimumLength = LTAuditCriteriaConsts.MinAuditCriteriaNameLength)]
		public string AuditCriteriaName { get; set; }
		
		
		public int LTAuditTypeId { get; set; }


		public List<SelectListItem> AuditTypeList { get; private set; } = new List<SelectListItem>
	{
				new SelectListItem { Value = "1", Text = new LocalizableString("InternalAudit", GRCConsts.LocalizationSourceName).ToString() },
		new SelectListItem { Value = "2", Text =new LocalizableString("OperationalAudit", GRCConsts.LocalizationSourceName).ToString() },
		new SelectListItem { Value = "3", Text = new LocalizableString("FinancialAudit", GRCConsts.LocalizationSourceName).ToString() },
		new SelectListItem { Value = "4", Text = new LocalizableString("ExternalAudit", GRCConsts.LocalizationSourceName).ToString() },
		new SelectListItem { Value = "5", Text = new LocalizableString("CustomerAudit", GRCConsts.LocalizationSourceName).ToString() },
		new SelectListItem { Value = "6", Text = new LocalizableString("SupplyChainAudit", GRCConsts.LocalizationSourceName).ToString() }


	};
		

	}
	
}