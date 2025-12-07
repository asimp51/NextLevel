using GRC.LookUps.Dtos;
using System.Collections.Generic;
using System.Linq;
using Abp.Extensions;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.LTAuditCriterias
{
    public class CreateOrEditLTAuditCriteriaViewModel
    {
       public CreateOrEditLTAuditCriteriaDto LTAuditCriteria { get; set; }


       public List<LTAuditCriteriaLTAuditTypeLookupTableDto> LTAuditCriteriaLTAuditTypeList { get; set;}

		// Dynamic Audit Type list - populated from database via controller
		public List<SelectListItem> AuditType
		{
			get
			{
				if (LTAuditCriteriaLTAuditTypeList == null || !LTAuditCriteriaLTAuditTypeList.Any())
				{
					return new List<SelectListItem>();
				}

				return LTAuditCriteriaLTAuditTypeList.Select(x => new SelectListItem
				{
					Value = x.Id.ToString(),
					Text = x.DisplayName
				}).ToList();
			}
		}

		public bool IsEditMode => LTAuditCriteria.Id.HasValue;
    }
}