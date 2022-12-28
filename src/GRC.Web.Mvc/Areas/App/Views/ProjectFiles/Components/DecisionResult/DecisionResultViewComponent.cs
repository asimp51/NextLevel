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

namespace GRC.Web.Areas.App.Views.ProjectFiles.Components.DecisionResult
{
    public class DecisionResultViewComponent : GRCViewComponent
    {
        private readonly IProjectFileWorkflowsAppService _projectFileWorkflowsAppService;
        private readonly IProjectFilesAppService _projectFilesAppService;


        public DecisionResultViewComponent(IProjectFilesAppService projectFilesAppService,IProjectFileWorkflowsAppService projectFileWorkflowsAppService)
        {
            _projectFileWorkflowsAppService = projectFileWorkflowsAppService;
            _projectFilesAppService = projectFilesAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int id)
        {
            var ProjectWorkflowId = _projectFilesAppService.GetProjectFileWorkflowId(id);

            var getProjectFileWorkflowForViewDto = await _projectFileWorkflowsAppService.GetProjectFileWorkflowForView(ProjectWorkflowId);

            var model = new ProjectFileWorkflowViewModel()
            {
                ProjectFileWorkflow = getProjectFileWorkflowForViewDto.ProjectFileWorkflow
                  ,
                UserName = getProjectFileWorkflowForViewDto.UserName

                  ,
                ProjectFileFileName = getProjectFileWorkflowForViewDto.ProjectFileFileName
                ,
                ProjectFile=getProjectFileWorkflowForViewDto.ProjectFile

            };



            return await Task.FromResult((IViewComponentResult)View(model));
        }

      

    }
}


