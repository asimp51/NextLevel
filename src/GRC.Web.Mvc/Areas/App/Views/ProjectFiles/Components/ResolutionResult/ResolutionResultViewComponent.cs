using Abp.Domain.Repositories;
using ChartJSCore.Helpers;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GRC.LookUps;
using Abp.Organizations;
using GRC.Dto;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Web.Session;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Abp.Authorization.Users;
using GRC.Authorization.Roles;
using Newtonsoft.Json;
using System.Data;
using GRC.DocumentControl;
using GRC.WorkManagement;
using GRC.Web.Areas.App.Models.ProjectFileWorkflows;
using GRC.Web.Areas.App.Models.ProjectFiles;

namespace GRC.Web.Areas.App.Views.ProjectFiles.Components.ResolutionResult
{
    public class ResolutionResultViewComponent : GRCViewComponent
    {
        private readonly IProjectFilesAppService _projectFilesAppService;
        private readonly IProjectFileWorkflowsAppService _projectFileWorkflowsAppService;


        public ResolutionResultViewComponent(IProjectFilesAppService projectFilesAppService, IProjectFileWorkflowsAppService projectFileWorkflowsAppService)
        {
            _projectFilesAppService = projectFilesAppService;
            _projectFileWorkflowsAppService = projectFileWorkflowsAppService;

        }
        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            var getProjectFileForViewDto = await _projectFilesAppService.GetProjectFileForView(id,false);

            var model = new ProjectFileViewModel()
            {
                ProjectFile = getProjectFileForViewDto.ProjectFile,
                ProjectName = getProjectFileForViewDto.ProjectName

            };



            return await Task.FromResult((IViewComponentResult)View(model));
        }



    }
}


