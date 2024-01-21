using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.OrganizationContext;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.RiskActivities;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GRC.Web.Areas.App.Models.Risks;
using GRC.ObjectiveManagement;
using System.Text.RegularExpressions;
using System;
using GRC.Improvement;
using GRC.TrainingManagement;
using GRC.TrainingManagement.Dtos;
using GRC.Web.Areas.App.Models.SkillSetTrainings;

namespace GRC.Web.Areas.App.Views.SkillSets.Components.SkillSetTraining
{
    public class SkillSetTrainingViewComponent : GRCViewComponent
    {
        private readonly ISkillSetTrainingsAppService _skillSetTrainingsAppService;


        public SkillSetTrainingViewComponent(ISkillSetTrainingsAppService skillSetTrainingsAppService)
        {
            _skillSetTrainingsAppService = skillSetTrainingsAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int? SkillSetId)
        {
            GetSkillSetTrainingForViewDto getSkillSetTrainingForViewDto;
            ViewBag.Id = SkillSetId;
            getSkillSetTrainingForViewDto = await _skillSetTrainingsAppService.GetSkillSetTraining(SkillSetId);
            
            var model = new SkillSetTrainingViewModel()
            {
                SkillSetTrainings = getSkillSetTrainingForViewDto.SkillSetTrainings,
                TrainingList = await _skillSetTrainingsAppService.GetAllTrainingForTableDropdown(),


            };
            return View(model);
        }
        public static string StripHTML(string input)
        {
            return Regex.Replace(input, "<.*?>", String.Empty);
        }
        public class Parent
        {

            public string name { get; set; }
            public List<Parent> children { get; set; }

        }
    }
}
