using GRC.RiskManagement.Dtos;
using System.Collections.Generic;


using Abp.Extensions;
using GRC.Authorization.Users;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;

namespace GRC.Web.Areas.App.Models.RiskHazards
{
    public class CreateOrEditRiskHazardModalViewModel
    {
       public CreateOrEditRiskHazardDto RiskHazard { get; set; }
        public List<CreateOrEditRiskHazardDto> RiskHazards { get; set; }
        public IEnumerable<Employee> Participant { get; set; }
        //public List<User> Participant { get; set; }
        public List<EstimatedLossValueDto> ELVList { get; set; }
        public string RiskImpactTitle { get; set; }

        public string Currency { get; set; }
        public int? RiskActivityId { get; set; }
        public int? RiskTypeId { get; set; }

        public string RiskTypeTitle { get; set;}

		public string RiskActivityActivity { get; set;}

        public long? OrganizationUnitId { get; set; }


                    public List<RiskHazardRiskImpactLookupTableDto> EstimatedLossValueList { get; set; }

        public List<RiskHazardRiskImpactLookupTableDto> RiskHazardRiskImpactList { get; set;}

public List<RiskHazardRiskTypeLookupTableDto> RiskHazardRiskTypeList { get; set;}

public List<RiskHazardRiskActivityLookupTableDto> RiskHazardRiskActivityList { get; set;}
        public List<SelectListItem> MitigationControlList { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Elimination" },
        new SelectListItem { Value = "2", Text = "Substitution" },
         new SelectListItem { Value = "3", Text = "Engineering/ Maint. Controls" },
        new SelectListItem { Value = "4", Text = "Administrative Controls" },
         new SelectListItem { Value = "5", Text = "PPE's" },
                  new SelectListItem { Value = "6", Text = "Risk Sharing" }


    };

        public bool IsEditMode => RiskHazard == null ? false : RiskHazard.Id.HasValue;
    }
}