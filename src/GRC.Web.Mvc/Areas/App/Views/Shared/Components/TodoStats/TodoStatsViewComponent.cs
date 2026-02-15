using Abp.Domain.Repositories;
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
using GRC.MRM;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats.AuditStatsViewComponent;

namespace GRC.Web.Areas.App.Views.Shared.Components.TodoStats
{
    public class TodoStatsViewComponent : GRCViewComponent
    {
        private readonly ITodolistsAppService _todolistsAppService;

        private readonly IPerRequestSessionCache _sessionCache;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<UserRole, long> _userRoleRepository;
        private readonly IRepository<Role> _roleRepository;

        public TodoStatsViewComponent(ITodolistsAppService todolistsAppService, IRepository<Role> roleRepository, IRepository<UserRole, long> userRoleRepository, IPerRequestSessionCache sessionCache, IRepository<User, long> userRepository)
        {

            _userRepository = userRepository;
            _userRoleRepository = userRoleRepository;
            _roleRepository = roleRepository;
            _sessionCache = sessionCache;
            _todolistsAppService = todolistsAppService;
        }
        public async Task<IViewComponentResult> InvokeAsync(int RiskId, bool IsFavorite = false)
        {

            ViewBag.IsFavorite = IsFavorite;
            ViewBag.Open = 0;
            ViewBag.Closed = 0;
            ViewBag.OnHold = 0;
            ViewBag.New = 0;
            ViewBag.InProgress = 0;
            ViewBag.Overdue = 0;
            //   IEnumerable<dynamic> Classification = await _internalAuditSchedulesAppService.ByAuditFindingClassification();
            if (IsFavorite)
            {
                IEnumerable<dynamic> Status = await _todolistsAppService.TodoRiskCountbyStatus(RiskId);

                if (Status != null && Status.Count() != 0)
                {
                    ViewBag.Open = Status.Where(c => c.TodoStatusName != "Completed").Sum(c => c.Count);
                    ViewBag.Closed = Status.Where(c => c.TodoStatusName == "Completed").Sum(c => c.Count);
                    ViewBag.OnHold = Status.Where(c => c.TodoStatusName == "On Hold").Sum(c => c.Count);
                    ViewBag.InProgress = Status.Where(c => c.TodoStatusName == "In Progress").Sum(c => c.Count);
                    ViewBag.Overdue = Status.Where(c => c.TodoStatusName == "Overdue").Sum(c => c.Count);
                    ViewBag.New = Status.Where(c => c.TodoStatusName == "New").Sum(c => c.Count);

                    ViewBag.ByTodoCountField = JsonConvert.SerializeObject(Status.Select(c => c.TodoStatusName).ToArray());
                    ViewBag.ByTodoCount = JsonConvert.SerializeObject(Status.Select(c => c.Count).ToArray());

                }


                IEnumerable<dynamic> TodoUserStatus = await _todolistsAppService.TodoRiskUserStatus(RiskId);

                if (TodoUserStatus != null && TodoUserStatus.Count() != 0)
                {
                    var series = new List<Serie>();

                    foreach (var itm in TodoUserStatus)
                    {
                        foreach (var ser in itm)
                        {
                            if (ser.Key != "FullName")
                            {
                                var serie = new Serie();
                                serie.Name = ser.Key;
                                serie.Data = ChartDataYTD(TodoUserStatus, ser.Key);
                                // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                                series.Add(serie);

                            }
                        }
                        break;
                    }
                    ViewBag.TodoUserStatus = JsonConvert.SerializeObject(series);
                    ViewBag.TodoUserStatusField = JsonConvert.SerializeObject(TodoUserStatus.Select(c => c.FullName).ToArray());


                }
            }
            else
            {
                IEnumerable<dynamic> Status = await _todolistsAppService.TodoCountbyStatus();

                if (Status != null && Status.Count() != 0)
                {
                    ViewBag.Open = Status.Where(c => c.TodoStatusName != "Completed").Sum(c => c.Count);
                    ViewBag.Closed = Status.Where(c => c.TodoStatusName == "Completed").Sum(c => c.Count);
                    ViewBag.OnHold = Status.Where(c => c.TodoStatusName == "On Hold").Sum(c => c.Count);
                    ViewBag.InProgress = Status.Where(c => c.TodoStatusName == "In Progress").Sum(c => c.Count);
                    ViewBag.Overdue = Status.Where(c => c.TodoStatusName == "Overdue").Sum(c => c.Count);
                    ViewBag.New = Status.Where(c => c.TodoStatusName == "New").Sum(c => c.Count);

                    ViewBag.ByTodoCountField = JsonConvert.SerializeObject(Status.Select(c => c.TodoStatusName).ToArray());
                    ViewBag.ByTodoCount = JsonConvert.SerializeObject(Status.Select(c => c.Count).ToArray());

                }


                IEnumerable<dynamic> TodoUserStatus = await _todolistsAppService.TodoUserStatus();

                if (TodoUserStatus != null && TodoUserStatus.Count() != 0)
                {
                    var series = new List<Serie>();

                    foreach (var itm in TodoUserStatus)
                    {
                        foreach (var ser in itm)
                        {
                            if (ser.Key != "FullName")
                            {
                                var serie = new Serie();
                                serie.Name = ser.Key;
                                serie.Data = ChartDataYTD(TodoUserStatus, ser.Key);
                                // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                                series.Add(serie);

                            }
                        }
                        break;
                    }
                    ViewBag.TodoUserStatus = JsonConvert.SerializeObject(series);
                    ViewBag.TodoUserStatusField = JsonConvert.SerializeObject(TodoUserStatus.Select(c => c.FullName).ToArray());


                }
            }


            return await Task.FromResult((IViewComponentResult)View());
        }

        public static object[] ChartDataYTD(dynamic chartdata, string Key)
        {

            object[] array = new object[chartdata.Count];
            int k = 0;
            foreach (var item in chartdata)
            {
                foreach (var itm in item)
                {
                    if (itm.Key == Key)
                    {
                        array[k] = itm.Value;
                        k++;
                    }

                }
            }

            return array;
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
                array[i] = array1;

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
                array[j] = array1;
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
                array[i] = array1;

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
                array[j] = array1;
                j++;

            }



            return array;
        }

    }

}


