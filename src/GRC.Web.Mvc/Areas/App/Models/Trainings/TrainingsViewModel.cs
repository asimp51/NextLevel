using GRC.DocumentControl.Dtos;
using GRC.Sessions.Dto;
using GRC.TrainingManagement.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Models.Trainings
{
    public class TrainingsViewModel
    {
        public string FilterText { get; set; }
        public bool IsSelf { get; set; }

        public List<SkillSetDto>  SkillSetData { get; set; }
          public List<FormBuilderOrganizationUnitLookupTableDto> OrganizationUnitList { get; set; }
        public List<DocumentManagementOrganizationUnitLookupTableDto> OrganizationUnits { get; set; }

        public List<FormBuilderOrganizationUnitLookupTableDto> SkillSetList{ get; set; }
        public List<FormBuilderOrganizationUnitLookupTableDto> TrainingList { get; set; }

        public IEnumerable<SelectListItem> UserList { get; set; }

        public GetCurrentLoginInformationsOutput LoginInformations { get; set; }

        public string GetLogoUrl(string appPath, string logoSkin)
        {
            if (LoginInformations?.Tenant?.LogoId == null)
            {
                return appPath + $"Common/Images/thinkproxlogo.png";
            }

            //id parameter is used to prevent caching only.
            return appPath + "TenantCustomization/GetLogo?tenantId=" + LoginInformations?.Tenant?.Id;
        }

    }
}