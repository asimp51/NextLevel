//using Abp.Domain.Repositories;
//using ChartJSCore.Helpers;
//using ChartJSCore.Models;
//using GRC.InternalAudit;
//using GRC.QMS.App.InternalAudit;
//using GRC.QMS.InternalAudit.Question;
//using GRC.Web.Areas.App.Models.InternalAuditSchedules;
//using GRC.Web.Views;
//using Microsoft.AspNetCore.Mvc;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using Microsoft.EntityFrameworkCore;
//using GRC.LookUps;
//using Abp.Organizations;
//using GRC.Inspection.Dtos;
//using GRC.Dto;
//using GRC.Authorization.Users;
//using GRC.Authorization.Users.Dto;
//using GRC.Web.Session;
//using System.Dynamic;
//using Microsoft.AspNetCore.Mvc.ViewFeatures;
//using GRC.HSE;
//using GRC.Authorization.Roles;
//using Abp.Authorization.Users;
//using Microsoft.AspNetCore.Mvc.Rendering;

//namespace GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditReport
//{
//    public class OtherCostViewComponent : GRCViewComponent
//    {
//        private readonly IRepository<HSECategory> _hseCategoryRepository;
//        private readonly IRepository<HSESub> _hseSubRepository;
//        private readonly IRepository<HSEMain> _hseMainRepository;
//        private readonly IRepository<HSESite> _hseSiteRepository;

//        private readonly IPerRequestSessionCache _sessionCache;
//        private readonly IRepository<User, long> _userRepository;
//        private readonly IRepository<UserRole, long> _userRoleRepository;
//        private readonly IRepository<Role> _roleRepository;

//        public OtherCostViewComponent(IRepository<HSESite> hseSiteRepository, IRepository<HSEMain> hseMainRepository, IRepository<HSESub> hseSubRepository, IRepository<HSECategory> hseCategoryRepository, IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IPerRequestSessionCache sessionCache, IRepository<User, long> userRepository)
//        {

//            _userRepository = userRepository;
//            _userRoleRepository = userRoleRepository;
//            _roleRepository = roleRepository;
//            _sessionCache = sessionCache;
//            _hseCategoryRepository = hseCategoryRepository;
//            _hseSubRepository = hseSubRepository;
//            _hseMainRepository = hseMainRepository;
//            _hseSiteRepository = hseSiteRepository;
//        }
//        public async Task<IViewComponentResult> InvokeAsync(int? id)
//        {
//            List<CreateOrEditIncidendSubCostDto> SubCost = new List<CreateOrEditIncidendSubCostDto>();
//            List<CreateOrEditIncidentOtherCostDto> OtherCost = new List<CreateOrEditIncidentOtherCostDto>();


//            if (id!=null)
//            {

//            }
//            ViewBag.Id = id;
//            ViewBag.SubCost = SubCost;
//            ViewBag.OtherCost = OtherCost;
//			ViewBag.Wholist = WhoList;
//			ViewBag.HowManyList = HowManyList;


//			return await Task.FromResult((IViewComponentResult)View());
//        }
//		public List<SelectListItem> WhoList { get; private set; } = new List<SelectListItem>
//	{
//		new SelectListItem { Value = "1", Text = "Worker" },
//		new SelectListItem { Value = "2", Text = "Supervisor" },
//		new SelectListItem { Value = "3", Text = "Manager" },
//		new SelectListItem { Value = "4", Text = "Executive Management" },

//	};
//		public List<SelectListItem> HowManyList { get; private set; } = new List<SelectListItem>
//	{
//		new SelectListItem { Value = "1", Text = "1" },
//		new SelectListItem { Value = "2", Text = "2" },
//		new SelectListItem { Value = "3", Text = "3" },
//		new SelectListItem { Value = "4", Text = "4" },
//		new SelectListItem { Value = "5", Text = "5"},

//		new SelectListItem { Value = "1", Text = "6" },
//		new SelectListItem { Value = "2", Text = "7" },
//		new SelectListItem { Value = "3", Text = "8" },
//		new SelectListItem { Value = "4", Text = "9" },
//		new SelectListItem { Value = "5", Text = "10"},

//		new SelectListItem { Value = "1", Text = "11" },
//		new SelectListItem { Value = "2", Text = "12" },
//		new SelectListItem { Value = "3", Text = "13" },
//		new SelectListItem { Value = "4", Text = "14" },
//		new SelectListItem { Value = "5", Text = "15"},

//		new SelectListItem { Value = "1", Text = "16" },
//		new SelectListItem { Value = "2", Text = "17" },
//		new SelectListItem { Value = "3", Text = "18" },
//		new SelectListItem { Value = "4", Text = "19" },
//		new SelectListItem { Value = "5", Text = "20"},

//		new SelectListItem { Value = "1", Text = "21" },
//		new SelectListItem { Value = "2", Text = "22" },
//		new SelectListItem { Value = "3", Text = "23" },
//		new SelectListItem { Value = "4", Text = "24" },
//		new SelectListItem { Value = "5", Text = "25"},

//		new SelectListItem { Value = "1", Text = "26" },
//		new SelectListItem { Value = "2", Text = "27" },
//		new SelectListItem { Value = "3", Text = "28" },
//		new SelectListItem { Value = "4", Text = "29" },
//		new SelectListItem { Value = "5", Text = "30"},

//		new SelectListItem { Value = "1", Text = "31" },
//		new SelectListItem { Value = "2", Text = "32" },
//		new SelectListItem { Value = "3", Text = "33" },
//		new SelectListItem { Value = "4", Text = "34" },
//		new SelectListItem { Value = "5", Text = "35"},

//		new SelectListItem { Value = "1", Text = "36" },
//		new SelectListItem { Value = "2", Text = "37" },
//		new SelectListItem { Value = "3", Text = "38" },
//		new SelectListItem { Value = "4", Text = "39" },
//		new SelectListItem { Value = "5", Text = "40"},

//		new SelectListItem { Value = "1", Text = "41" },
//		new SelectListItem { Value = "2", Text = "42" },
//		new SelectListItem { Value = "3", Text = "43" },
//		new SelectListItem { Value = "4", Text = "44" },
//		new SelectListItem { Value = "5", Text = "45"},

//		new SelectListItem { Value = "1", Text = "46" },
//		new SelectListItem { Value = "2", Text = "47" },
//		new SelectListItem { Value = "3", Text = "48" },
//		new SelectListItem { Value = "4", Text = "49" },
//		new SelectListItem { Value = "5", Text = "50"},

//	};

//	}


   
//}
