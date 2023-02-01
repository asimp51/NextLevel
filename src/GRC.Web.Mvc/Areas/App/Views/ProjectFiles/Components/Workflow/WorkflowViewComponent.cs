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

namespace GRC.Web.Areas.App.Views.ProjectFiles.Components.Workflow
{
    public class WorkflowViewComponent : GRCViewComponent
    {
        private readonly IProjectFileWorkflowsAppService _projectFileWorkflowsAppService;
        private readonly IProjectFilesAppService _projectFilesAppService;


        public WorkflowViewComponent(IProjectFilesAppService projectFilesAppService, IProjectFileWorkflowsAppService projectFileWorkflowsAppService)
        {
            _projectFileWorkflowsAppService = projectFileWorkflowsAppService;
            _projectFilesAppService = projectFilesAppService;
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


