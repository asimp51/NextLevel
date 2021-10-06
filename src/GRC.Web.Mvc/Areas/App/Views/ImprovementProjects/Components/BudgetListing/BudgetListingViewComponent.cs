using Abp.Domain.Repositories;
using GRC.ObjectiveManagement;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using GRC.LookUps;
using GRC.Web.Areas.App.Models.Todolists;
using GRC.MRM.Dtos;
using GRC.Web.Areas.App.Models.ProjectBudgets;
using GRC.MRM;
using GRC.Improvement;
using GRC.Improvement.Dtos;

namespace GRC.Web.Areas.App.Views.ImprovementProjects.Components.BudgetListing
{
    public class BudgetListingViewComponent : GRCViewComponent
    {
        private readonly IRepository<ProjectBudget> _projectBudgetRepository;
        private readonly ITodolistsAppService _todolistsAppService;

        public BudgetListingViewComponent(ITodolistsAppService todolistsAppService, IRepository<ProjectBudget> projectBudgetRepository)
		{
            _projectBudgetRepository = projectBudgetRepository;
            _todolistsAppService = todolistsAppService;

        }


		public async Task<IViewComponentResult> InvokeAsync(int MasterRecordId)
        {
            var ProjectBudget = ObjectMapper.Map<List<CreateOrEditProjectBudgetDto>>(from pb in await _projectBudgetRepository.GetAllListAsync()
                                where pb.ImprovementProjectId == MasterRecordId 
                                select pb).ToList();

            var TodoList = new CreateOrEditTodolistViewModel()
            {
                Todolist = new CreateOrEditTodolistDto(),
                TodolistUserList = await _todolistsAppService.GetAllUserForTableDropdown(),
            };
            var viewModel = new CreateOrEditProjectBudgetModalViewModel()
            {
                ProjectBudgets = ProjectBudget,
                Todo = TodoList
            };
            return View(viewModel);
            

        }
    }
}
