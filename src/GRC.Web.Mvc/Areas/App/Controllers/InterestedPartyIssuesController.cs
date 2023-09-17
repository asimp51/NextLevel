using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.InterestedPartyIssues;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.OrganizationContext;
using GRC.OrganizationContext.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Abp.Domain.Repositories;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class InterestedPartyIssuesController : GRCControllerBase
    {
        private readonly IInterestedPartyIssuesAppService _interestedPartyIssuesAppService;
        private readonly IRepository<InterestedPartyIssue> _interestedPartyIssueRepository;


        public InterestedPartyIssuesController(IRepository<InterestedPartyIssue> interestedPartyIssueRepository,IInterestedPartyIssuesAppService interestedPartyIssuesAppService)
        {
            _interestedPartyIssuesAppService = interestedPartyIssuesAppService;
            _interestedPartyIssueRepository = interestedPartyIssueRepository;
        }

        public async Task<ActionResult> Index()
        {

            var InterestedPartyIssue = new List<CreateOrEditInterestedPartyIssueDto>();
            InterestedPartyIssue = ObjectMapper.Map<List<CreateOrEditInterestedPartyIssueDto>>(await _interestedPartyIssueRepository.GetAllListAsync());


            var viewModel = new CreateOrEditInterestedPartyIssueViewModel()
            {
                InterestedPartyIssue = InterestedPartyIssue,
                InterestedPartyIssueInterestedPartyList = await _interestedPartyIssuesAppService.GetAllInterestedPartyForTableDropdown(),
            };

            return View(viewModel);
        }

			public async Task<ActionResult> CreateOrEdit()
			{

           var  InterestedPartyIssue = new List<CreateOrEditInterestedPartyIssueDto>();
               InterestedPartyIssue = ObjectMapper.Map<List<CreateOrEditInterestedPartyIssueDto>>(await _interestedPartyIssueRepository.GetAllListAsync());
                                                                  
				
				var viewModel = new CreateOrEditInterestedPartyIssueViewModel()
				{
					InterestedPartyIssue = InterestedPartyIssue,
					InterestedPartyIssueInterestedPartyList = await _interestedPartyIssuesAppService.GetAllInterestedPartyForTableDropdown(),                
				};

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewInterestedPartyIssue(int id)
        {
			var getInterestedPartyIssueForViewDto = await _interestedPartyIssuesAppService.GetInterestedPartyIssueForView(id);

            var model = new InterestedPartyIssueViewModel()
            {
                InterestedPartyIssue = getInterestedPartyIssueForViewDto.InterestedPartyIssue
                , InterestedPartyInterestedPartyName = getInterestedPartyIssueForViewDto.InterestedPartyInterestedPartyName 

            };

            return View(model);
        }


    }
}