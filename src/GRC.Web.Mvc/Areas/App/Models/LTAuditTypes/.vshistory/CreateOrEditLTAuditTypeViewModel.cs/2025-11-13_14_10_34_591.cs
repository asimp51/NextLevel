using GRC.LookUps.Dtos;
using Abp.Extensions;
using System.Collections.Generic;
using Abp.Localization;

namespace GRC.Web.Areas.App.Models.LTAuditTypes
{
    public class CreateOrEditLTAuditTypeViewModel
    {
       public CreateOrEditLTAuditTypeDto LTAuditType { get; set; }

	   public List<LanguageInfo> Languages { get; set; }

	   public bool IsEditMode => LTAuditType.Id.HasValue;
    }
}