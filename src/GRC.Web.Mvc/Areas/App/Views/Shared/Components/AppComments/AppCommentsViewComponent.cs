using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.MRM;
using GRC.Web.Areas.App.Models.ApplicationCommentses;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace GRC.Web.Areas.App.Views.Shared.Components.AppComments
{
    public class AppCommentsViewComponent : GRCViewComponent
    {
        private readonly IRepository<ApplicationComments> _applicationCommentsRepository;
        private readonly IAbpSession _abpSession;
        private readonly IRepository<User, long> _lookup_userRepository;
        private readonly IHostEnvironment _env;
        private readonly IRepository<AgendaTask> _agendaTaskRepository;

        public AppCommentsViewComponent(IHostEnvironment env, IRepository<User, long> lookup_userRepository, IAbpSession abpSession, IRepository<ApplicationComments> applicationCommentsRepository)
        {
            _applicationCommentsRepository = applicationCommentsRepository;
            _abpSession = abpSession;
            _lookup_userRepository = lookup_userRepository;
            _env = env;

        }
        public  Task<IViewComponentResult> InvokeAsync(int MasterRecordId, int ModuleId)
        {
            var UserComment = from o in _applicationCommentsRepository.GetAll()
                              join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                              from o1 in j1.DefaultIfEmpty()
                              where o.MasterRecordId == MasterRecordId && o.ModuleId == ModuleId

                              select new GetApplicationCommentsForViewDto()
                              {
                                  ApplicationComments = new ApplicationCommentsDto
                                  {
                                      UserId = o.UserId,
                                      Comment = o.Comment,
                                      Id = o.Id,
                                      ParentId = o.ParentId,
                                      Coordinates = o.Coordinates,
                                      FilePath = Path.Combine(_env.ContentRootPath + o.FilePath),
                                      FileName = Path.GetFileName(Path.Combine(_env.ContentRootPath + o.FilePath)),
                                      FileExt = Path.GetExtension(Path.Combine(_env.ContentRootPath + o.FilePath)),
                                      Latitude = o.Latitude,
                                      Longitude = o.Longitude,
                                      CreationTime = o.CreationTime,
                                      MasterRecordId = o.MasterRecordId,

                                  },
                                  UserName = o1 == null || o1.FullName == null ? "" : o1.FullName.ToString()
                              };

            return Task.FromResult(View(UserComment) as IViewComponentResult);
        }
    }
}
