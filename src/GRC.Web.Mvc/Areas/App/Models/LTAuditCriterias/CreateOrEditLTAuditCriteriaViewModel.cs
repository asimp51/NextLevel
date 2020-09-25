using GRC.LookUps.Dtos;
using System.Collections.Generic;

using Abp.Extensions;

namespace GRC.Web.Areas.App.Models.LTAuditCriterias
{
    public class CreateOrEditLTAuditCriteriaViewModel
    {
       public CreateOrEditLTAuditCriteriaDto LTAuditCriteria { get; set; }


       public List<LTAuditCriteriaLTAuditTypeLookupTableDto> LTAuditCriteriaLTAuditTypeList { get; set;}


	   public bool IsEditMode => LTAuditCriteria.Id.HasValue;
    }
}