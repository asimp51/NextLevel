using Abp.Domain.Repositories;
using ChartJSCore.Helpers;
using ChartJSCore.Models;
using GRC.InternalAudit;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.InternalAudit.Question;
using GRC.Web.Areas.App.Models.InternalAuditSchedules;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using GRC.LookUps;
using Abp.Organizations;
using GRC.InternalAudit.Dtos;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Web.Session;
using System.Dynamic;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Abp.Authorization.Users;
using GRC.Authorization.Roles;
using GRC.HSE;

namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditReport
{
    public class HSEStatsViewComponent : GRCViewComponent
    {
        private readonly IRepository<HSECategory> _hseCategoryRepository;
        private readonly IRepository<HSESub> _hseSubRepository;
        private readonly IRepository<HSEMain> _hseMainRepository;
        private readonly IRepository<HSESite> _hseSiteRepository;

        private readonly IPerRequestSessionCache _sessionCache;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;

        public HSEStatsViewComponent(IRepository<HSESite> hseSiteRepository,IRepository<HSEMain> hseMainRepository,IRepository<HSESub> hseSubRepository,IRepository<HSECategory> hseCategoryRepository,IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IPerRequestSessionCache sessionCache, IRepository<User, long> userRepository)
        {
            
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            _sessionCache = sessionCache;
            _hseCategoryRepository = hseCategoryRepository;
            _hseSubRepository = hseSubRepository;
            _hseMainRepository = hseMainRepository;
            _hseSiteRepository = hseSiteRepository;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
           
            Chart chart = new Chart();
            Data datalist = new Data();
            Chart chart1 = new Chart();
            Data datalist1 = new Data();
           
            Random r = new Random();
            
            var labels = new List<KeyValuePair<long, string>>();




            var HSEData = (from acl in await _hseSubRepository.GetAllListAsync()
                           join ind in await _hseCategoryRepository.GetAllListAsync() on acl.HSECategoryId equals ind.Id into ps4
                           from ind in ps4.DefaultIfEmpty()
                           group new { acl, ind } by new { Type = (ind.Type == 1 ? "Leading" : "Lagging"), Name = ind.Name } into bGroup
                           // where acl.CreationTime <= DateTime.Now && acl.CreationTime > DateTime.Now.AddYears(-1)
                           //    orderby bGroup.Key
                           select new
                           {
                               Count = bGroup.Count(),
                               Type = bGroup.Key.Type,
                               Name = bGroup.Key.Name,
                               Unit = bGroup.Sum(c => c.acl.Unit)
                           }).AsEnumerable().Select(c => c.ToExpando());

            ViewBag.Data = HSEData;

            ViewData["BarChart"] = chart;
            ViewData["BarChart1"] = chart1;

            return await Task.FromResult((IViewComponentResult)View());
        }
       

    }
}


