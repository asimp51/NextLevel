using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using Abp.Application.Services.Dto;
using System.Text;

namespace GRC.TrainingManagement.Dtos
{
    public class SkillSetCompanyWiseDto:EntityDto
    {
        public IEnumerable<SelectListItem> SkillSetUserListByDesignation { get; set; }
        public IEnumerable<SelectListItem> SkillSetUserList { get; set; }


    }
}
