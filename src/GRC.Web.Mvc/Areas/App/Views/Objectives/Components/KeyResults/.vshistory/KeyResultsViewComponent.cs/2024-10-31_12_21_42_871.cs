using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.MRM.Dtos;
using GRC.MRM;
using GRC.Web.Areas.App.Models.ApplicationCommentses;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using GRC.Web.Areas.App.Models.Todolists;
using GRC.ObjectiveManagement;
using GRC.ObjectiveManagement.Dtos;
using GRC.Web.Areas.App.Models.KeyResults;
using Nito.AsyncEx;
using GRC.Web.Areas.App.Models.Objectives;

namespace GRC.Web.Areas.App.Views.Shared.Components.KeyResults
{
    public class KeyResultsViewComponent : GRCViewComponent
    {
        private readonly IRepository<KeyResult> _keyResultRepository;
        private readonly ITodolistsAppService _todolistsAppService;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IKeyResultsAppService _keyResultsAppService;
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<Objective> _objectiveRepository;


        public KeyResultsViewComponent(IRepository<Objective> objectiveRepository,IRepository<Todolist> todolistRepository,IKeyResultsAppService keyResultsAppService,IRepository<KeyResult> keyResultRepository,IRepository<User, long> lookup_userRepository,ITodolistsAppService todolistsAppService)
        {
            _keyResultRepository = keyResultRepository;
            _todolistsAppService = todolistsAppService;
            _lookup_userRepository = lookup_userRepository;
            _keyResultsAppService = keyResultsAppService;
            _todolistRepository = todolistRepository;
            _objectiveRepository = objectiveRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync(int MasterRecordId)
        {
            var KR = (from o in await _objectiveRepository.GetAllListAsync()
                              join o1 in await _lookup_userRepository.GetAllListAsync() on o.UserId equals o1.Id into j1
                              from s1 in j1.DefaultIfEmpty()
                              where o.ParentId == MasterRecordId 

                              select new GetObjectiveForViewDto()
                              {
                                  Objective = new ObjectiveDto
                                  {
                                     
                                      Description = o.Description,
                                      ParentId = o.ParentId,
                                      ResultType = o.ResultType,
                                      ResultTypeName = o.ResultTypeName,
                                      StartValue = o.StartValue,
                                      TargetValue = o.TargetValue,
                                      Id = o.Id,
                                      Progress=o.Progress,
                                      UserId = o.UserId,
                                      CreationTime = o.CreationTime,
                                      CreatorUserId=o.CreatorUserId,
                                      LastModificationTime= o.LastModificationTime,
                                      LastModifierUserId=o.LastModifierUserId
                                  },
                                  UserName = s1 == null || s1.FullName == null ? "" : s1.FullName.ToString(),
                              });
            ViewBag.MasterRecordId = MasterRecordId;
            var viewModel = new CreateOrEditObjectiveViewModel()
            {
                Objective = new CreateOrEditObjectiveDto(),
                KeyResultUserList = await _keyResultsAppService.UserListWithDepartment(),
                KeyResults = KR.ToList(),
            };
           

            return View(viewModel);
        }
    }
}
