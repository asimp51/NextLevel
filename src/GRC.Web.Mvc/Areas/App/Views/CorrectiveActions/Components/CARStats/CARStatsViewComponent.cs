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
using GRC.MRM.Dtos;
using Newtonsoft.Json;
using GRC.CAR;

namespace GRC.Web.Areas.App.Views.CorrectiveActions.Components.CARStats
{
    public class CARStatsViewComponent : GRCViewComponent
    {
        private readonly ICorrectiveActionsAppService _correctiveActionsAppService;

        private readonly IPerRequestSessionCache _sessionCache;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;

        public CARStatsViewComponent(ICorrectiveActionsAppService correctiveActionsAppService,IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IPerRequestSessionCache sessionCache, IRepository<User, long> userRepository)
        {
            
            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            _sessionCache = sessionCache;
            _correctiveActionsAppService = correctiveActionsAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(bool IsFavorite = false)
        {
               
            ViewBag.Favorite = IsFavorite;
            ViewBag.Open = 0;
            ViewBag.Closed = 0;
            ViewBag.InProcess = 0;
            ViewBag.Internal = 0;
            ViewBag.Overdue = 0;
            ViewBag.External = 0;
            //   IEnumerable<dynamic> Classification = await _internalAuditSchedulesAppService.ByAuditFindingClassification();
            IEnumerable<dynamic> Status = await _correctiveActionsAppService.CARCountByStatus();

            if (Status.Count() != 0)
            {
                ViewBag.Open = Status.Where(c => c.byStatus=="Open").Sum(c => c.StatusCount);
                ViewBag.Closed = Status.Where(c => c.byStatus == "Closed").Sum(c => c.StatusCount);
                ViewBag.InProcess = Status.Where(c => c.byStatus == "In Process").Sum(c => c.StatusCount);

            }
            IEnumerable<dynamic> Source = await _correctiveActionsAppService.ByCARCountBySource();

            if (Source.Count() != 0)
            {
                ViewBag.Internal = Source.Where(c => c.bySource == "Internal").Sum(c => c.SourceCount);
                ViewBag.External = Source.Where(c => c.bySource == "External").Sum(c => c.SourceCount);

            }

            IEnumerable<dynamic> CategoryData = await _correctiveActionsAppService.ByCARCategoryChart();

            if (CategoryData.Count() != 0)
            {

                ViewBag.CategoryData = CategoryData;
				ViewBag.CategoryDataField = Convert(CategoryData);

			}

            if (Source.Count() != 0)
            {

                ViewBag.SourceData = Source;
				ViewBag.SourceDataField = Convert(Source);

			}

			IEnumerable<dynamic> DepartmentData = await _correctiveActionsAppService.CARByDepartmentChart();

            if (DepartmentData.Count() != 0)
            {

                ViewBag.DepartmentData = DepartmentData;
				ViewBag.DepartmentDataField = Convert(DepartmentData);

			}
			return await Task.FromResult((IViewComponentResult)View());
        }

        public static object[] ChartDataYTD(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count + 1];

            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count - 1];
                int k = -1;

                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Key;
                    }
                    // array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

                    k++;
                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count - 1];

                int k = -1;
                foreach (var item in anonymousDictionary)
                {
                    if (k != -1)
                    {
                        array1[k] = item.Value;
                    }

                    k++;

                }
                array[j] = (array1);
                j++;
            }



            return array;
        }


        public static object[] ChartData(dynamic chartdata)
        {

            object[] array = new object[chartdata.Count + 1];
            for (int i = 0; i < 1; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {

                    array1[k] = item.Key;

                    k++;

                }
                array[i] = (array1);

            }
            int j = 1;
            for (int i = 0; i < chartdata.Count; i++)
            {
                IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(chartdata[i]);
                object[] array1 = new object[anonymousDictionary.Count];

                int k = 0;
                foreach (var item in anonymousDictionary)
                {

                    array1[k] = item.Value;

                    k++;

                }
                array[j] = (array1);
                j++;

            }



            return array;
        }


		public static object[] ConvertYTD(dynamic data)
		{

			IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(data[0]);
			object[] array = new object[anonymousDictionary.Count - 1];
			int k = -1;

			foreach (var item in anonymousDictionary)
			{
				if (k != -1)
				{
					array[k] = item.Key;
				}
				// array1[k] = item.Key == "1" ? "January" : item.Key == "2" ? "February" : item.Key == "3" ? "March" : item.Key == "4" ? "April" : item.Key == "5" ? "May" : item.Key == "6" ? "June" : item.Key == "7" ? "July" : item.Key == "8" ? "August" : item.Key == "9" ? "September" : item.Key == "10" ? "October" : item.Key == "11" ? "November" : item.Key == "12" ? "December" : item.Key;

				k++;
			}
			return array;
		}

		public static object[] Convert(dynamic data)
		{

			IDictionary<string, object> anonymousDictionary = HtmlHelper.AnonymousObjectToHtmlAttributes(data[0]);
			object[] array = new object[anonymousDictionary.Count];
			int k = 0;

			foreach (var item in anonymousDictionary)
			{
				array[k] = item.Key;

				k++;
			}
			return array;
		}
	}

}


