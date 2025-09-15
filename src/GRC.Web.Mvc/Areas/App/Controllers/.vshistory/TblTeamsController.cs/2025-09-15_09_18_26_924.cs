using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.TblTeams;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.LookUps;
using GRC.LookUps.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Domain.Repositories;
using GRC.Authorization.Users;
using System.Collections.Generic;
using GRC.Lookups;
using System.Linq;
using System.Linq.Dynamic.Core;
using GRC.Authorization.Users.Dto;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    public class TblTeamsController : GRCControllerBase
    {
        private readonly ITblTeamsAppService _tblTeamsAppService;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<TblTeamMember> _tblTeamMemberRepository;
        private readonly IUserAppService _userAppService;

        public TblTeamsController(IRepository<User, long> userRepository, IRepository<TblTeamMember> tblTeamMemberRepository, ITblTeamsAppService tblTeamsAppService, IUserAppService userAppService)
        {
            _tblTeamsAppService = tblTeamsAppService;
            _tblTeamMemberRepository = tblTeamMemberRepository;
            _userRepository = userRepository;
            _userAppService = userAppService;
        }

        public ActionResult Index()
        {
            var model = new TblTeamsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       

			public async Task<PartialViewResult> CreateOrEditModal(int? id)
			{
				GetTblTeamForEditOutput getTblTeamForEditOutput;
            List<long> MemberedTeam = null;
          //  List<User> User= _userRepository.GetAllList();

            if (id.HasValue){
					getTblTeamForEditOutput = await _tblTeamsAppService.GetTblTeamForEdit(new EntityDto { Id = (int) id });
                MemberedTeam = (from o in _tblTeamMemberRepository.GetAll()
                                     where o.TblTeamId == id
                                     select (long)o.UserId).ToList();
            }
				else {
					getTblTeamForEditOutput = new GetTblTeamForEditOutput{
						TblTeam = new CreateOrEditTblTeamDto()
					};
				}

				var viewModel = new CreateOrEditTblTeamModalViewModel()
				{
					TblTeam = getTblTeamForEditOutput.TblTeam,
                    MemberedTeam= MemberedTeam,
                    User=User,
                    Manager = await _userAppService.UserListWithDepartment()
                };

				return PartialView("_CreateOrEditModal", viewModel);
			}
			

        public async Task<PartialViewResult> ViewTblTeamModal(int id)
        {
			var getTblTeamForViewDto = await _tblTeamsAppService.GetTblTeamForView(id);

            var model = new TblTeamViewModel()
            {
                TblTeam = getTblTeamForViewDto.TblTeam
            };

            return PartialView("_ViewTblTeamModal", model);
        }


        public async Task<object> GetTeam()
        {
            var getTblTeamForViewDto = await _tblTeamsAppService.GetTeams();

           

            return getTblTeamForViewDto;
        }

       
       

    }
}