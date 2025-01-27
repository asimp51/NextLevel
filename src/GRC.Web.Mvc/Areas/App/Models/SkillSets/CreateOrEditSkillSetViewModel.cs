using GRC.TrainingManagement.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.Analytics.Dtos;
using GRC.DocumentControl.Dtos;

namespace GRC.Web.Areas.App.Models.SkillSets
{
    public class CreateOrEditSkillSetModalViewModel
    {
        public List<long?> Users { get; set; }
        public List<string> Roles { get; set; }

        public CreateOrEditSkillSetDto SkillSet { get; set; }
        public IEnumerable<SelectListItem> SkillSetUserListByRole { get; set; }
        public IEnumerable<SelectListItem> SkillSetUserListByDesignation { get; set; }
        public IEnumerable<SelectListItem> SkillSetUserList{ get; set; }
        public List<AnalyticsTwelveHSESiteLookupTableDto> SkillCategoryList { get; set; }
        public List<AnalyticsTwelveHSESiteLookupTableDto> SkillSetList { get; set; }


        public List<SelectListItem> SkillLevel { get; private set; } = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Exempt from skill" },
         new SelectListItem { Value = "2", Text = "Not yet capable, but required to be skilled" },
         new SelectListItem { Value = "3", Text = "Some capability" },
        new SelectListItem { Value = "4", Text = "Capable" },
        new SelectListItem { Value = "5", Text = "Expert, can train others" },

    };
        public bool IsEditMode => SkillSet.Id.HasValue;
        public List<DocumentManagementOrganizationUnitLookupTableDto> OrganizationUnitList { get; set; }
        public string[] CompaniesList { get; set; }

    }
}