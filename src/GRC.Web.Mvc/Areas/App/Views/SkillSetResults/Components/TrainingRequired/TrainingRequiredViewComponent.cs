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
using GRC.Web.Areas.App.Models.SkillSetResults;
using GRC.Web.Areas.App.Models.TrainingRequireds;

namespace GRC.Web.Areas.App.Views.SkillSetResults.Components.TrainingRequired
{
    public class TrainingRequiredViewComponent : GRCViewComponent
    {
        private readonly ITrainingRequiredsAppService _trainingRequiredsAppService;


        public TrainingRequiredViewComponent(ITrainingRequiredsAppService trainingRequiredsAppService)
        {
            _trainingRequiredsAppService = trainingRequiredsAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int? SkillSetResultId,int? SkillSetId, long? UserId)
        {
            GetTrainingRequiredForViewDto getTrainingRequiredForViewDto;
            ViewBag.Id = SkillSetId;
            ViewBag.Id = SkillSetResultId;
            ViewBag.UserId = UserId;

            getTrainingRequiredForViewDto = await _trainingRequiredsAppService.GetTrainingRequired(SkillSetResultId);

            var model = new TrainingRequiredViewModel()
            {
                TrainingRequireds = getTrainingRequiredForViewDto.TrainingRequireds,


            };
            return View(model);
        }
        public static string StripHTML(string input)
        {
            return Regex.Replace(input, "<.*?>", string.Empty);
        }
        public class Parent
        {

            public string name { get; set; }
            public List<Parent> children { get; set; }

        }
    }
}
