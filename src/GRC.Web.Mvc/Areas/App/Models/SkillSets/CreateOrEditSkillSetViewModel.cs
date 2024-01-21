using GRC.TrainingManagement.Dtos;

using Abp.Extensions;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.Web.Areas.App.Models.SkillSets
{
    public class CreateOrEditSkillSetModalViewModel
    {
        public List<long?> Users { get; set; }

        public CreateOrEditSkillSetDto SkillSet { get; set; }
        public IEnumerable<SelectListItem> SkillSetUserListByRole { get; set; }
        public IEnumerable<SelectListItem> SkillSetUserListByDesignation { get; set; }
        public IEnumerable<SelectListItem> SkillSetUserList{ get; set; }

        public bool IsEditMode => SkillSet.Id.HasValue;
    }
}