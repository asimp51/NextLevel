using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.Organizations;
using Abp.Runtime.Session;
using DevExpress.DashboardWeb;
using DevExpress.XtraReports.UI;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.LookUps;
using GRC.MRM;
using GRC.MRM.Dtos;
using GRC.Sessions.Dto;
using GRC.Web.Areas.App.Models.ManagementReviews;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using OpenXmlPowerTools;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Mail;
using System.Threading;
using System.Threading.Tasks;
using static Abp.Zero.Configuration.AbpZeroSettingNames;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats.AuditStatsViewComponent;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ManagementReviews)]
    public class ManagementReviewsController : GRCControllerBase
    {
        private readonly IManagementReviewsAppService _managementReviewsAppService;
        private readonly IRepository<ManagementReview> _managementReviewRepository;

        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<ManagementReviewParticipant> _managementReviewParticipantRepository;
        private readonly IRepository<MeetingAgendas> _meetingAgendaRepository;
        private readonly IRepository<ManagementReviewAgenda> _managementReviewAgendaRepository;
        private readonly IRepository<MeetingAttendee> _meetingAttendeeRepository;
        private readonly IRepository<AgendaMinute> _agendaMinuteRepository;
        private readonly IRepository<AgendaTask> _agendaTaskRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;
        private readonly IRepository<LTMeetingType> _ltMeetingTypeRepository;
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<LTDesignation> _ltdesignationRepository;

        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IAbpSession _session;


        public ManagementReviewsController(IAbpSession session, IHttpContextAccessor contextAccessor, IRepository<Todolist> todolistRepository, IRepository<LTMeetingType> ltMeetingTypeRepository, IRepository<OrganizationUnit, long> organizationUnitRepository, IRepository<AgendaTask> agendaTaskRepository, IRepository<ManagementReview> managementReviewRepository, IRepository<AgendaMinute> agendaMinuteRepository, IRepository<MeetingAttendee> meetingAttendeeRepository, IRepository<ManagementReviewAgenda> managementReviewAgendaRepository, IRepository<MeetingAgendas> meetingAgendaRepository, IRepository<ManagementReviewParticipant> managementReviewParticipantRepository, IRepository<User, long> userRepository, IManagementReviewsAppService managementReviewsAppService, IRepository<LTDesignation> ltdesignationRepository)
        {
            _managementReviewsAppService = managementReviewsAppService;
            _todolistRepository = todolistRepository;
            _userRepository = userRepository;
            _contextAccessor = contextAccessor;
            _session = session;
            _managementReviewParticipantRepository = managementReviewParticipantRepository;
            _meetingAgendaRepository = meetingAgendaRepository;
            _managementReviewAgendaRepository = managementReviewAgendaRepository;
            _meetingAttendeeRepository = meetingAttendeeRepository;
            _agendaMinuteRepository = agendaMinuteRepository;
            _managementReviewRepository = managementReviewRepository;
            _agendaTaskRepository = agendaTaskRepository;
            _organizationUnitRepository = organizationUnitRepository;
            _ltMeetingTypeRepository = ltMeetingTypeRepository;
            _ltdesignationRepository = ltdesignationRepository;
        }


        public ActionResult Index()
        {
            var model = new ManagementReviewsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }


        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "Meeting");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;
            var dataSourceStorage = new CustomDataSourceStorage(_contextAccessor, _session);
            // Reinitialize or update your data source here  
            DashboardConfigurator.Default.SetDataSourceStorage(dataSourceStorage);
            return View(workingMode);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ManagementReviews_Create, AppPermissions.Pages_ManagementReviews_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id, bool IsMeeting = false)
        {
            GetManagementReviewForEditOutput getManagementReviewForEditOutput;
            long?[] Attendees = null;
            long?[] Participants = null;
            long?[] combinedArray = null;
            if (id.HasValue)
            {
                getManagementReviewForEditOutput = await _managementReviewsAppService.GetManagementReviewForEdit(new EntityDto { Id = (int)id });
                getManagementReviewForEditOutput.ManagementReview.IsMeeting = IsMeeting;
                Attendees = (from o in _meetingAttendeeRepository.GetAll()
                             where o.ManagementReviewId == id
                             select o.UserId).ToArray();
                Participants = (from o in _managementReviewParticipantRepository.GetAll()
                             where o.ManagementReviewId == id
                             select (long?)o.ParticipantId).ToArray();
                combinedArray = (Attendees ?? new long?[] { }).Concat(Participants).ToArray();
            }
            else
            {
                getManagementReviewForEditOutput = new GetManagementReviewForEditOutput
                {
                    ManagementReview = new CreateOrEditManagementReviewDto()
                };
                getManagementReviewForEditOutput.ManagementReview.StartTime = DateTime.UtcNow;
                getManagementReviewForEditOutput.ManagementReview.EndTime = DateTime.UtcNow;
                getManagementReviewForEditOutput.ManagementReview.IsMeeting = true;


            }

            var viewModel = new CreateOrEditManagementReviewViewModel()
            {
                ManagementReview = getManagementReviewForEditOutput.ManagementReview,
                LTMeetingTypeMeetingTypeName = getManagementReviewForEditOutput.LTMeetingTypeMeetingTypeName,
                OrganizationUnitDisplayName = getManagementReviewForEditOutput.OrganizationUnitDisplayName,
                //	LTMonitoringFrequencyFrequencyName = getManagementReviewForEditOutput.LTMonitoringFrequencyFrequencyName,
                ManagementReviewLTMeetingTypeList = await _managementReviewsAppService.GetAllLTMeetingTypeForTableDropdown(),
                ManagementReviewOrganizationUnitList = await _managementReviewsAppService.GetAllOrganizationUnitForTableDropdown(),
                ManagementReviewLTMonitoringFrequencyList = await _managementReviewsAppService.GetAllLTMonitoringFrequencyForTableDropdown(),
                Attendees = combinedArray,
                Participant = await _managementReviewsAppService.UserListWithDepartment(),

            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetAgenda(int? meetingtypeId, int? id, bool isEdit = false, bool IsDraft=false)
        {


            return ViewComponent("MeetingAgenda", new { meetingtypeId = meetingtypeId, isEdit = isEdit, IsDraft= IsDraft, id = id });
        }

        public async Task<ActionResult> ViewManagementReview(int? id)
        {
            {
                GetManagementReviewForEditOutput getManagementReviewForEditOutput;
                long?[] Attendees = null;

                if (id.HasValue)
                {
                    getManagementReviewForEditOutput = await _managementReviewsAppService.GetManagementReviewForEdit(new EntityDto { Id = (int)id });

                    Attendees = (from o in _meetingAttendeeRepository.GetAll()
                                 where o.ManagementReviewId == id
                                 select o.UserId).ToArray();

                }
                else
                {
                    getManagementReviewForEditOutput = new GetManagementReviewForEditOutput
                    {
                        ManagementReview = new CreateOrEditManagementReviewDto()
                    };
                    getManagementReviewForEditOutput.ManagementReview.StartTime = DateTime.Now;
                    getManagementReviewForEditOutput.ManagementReview.EndTime = DateTime.Now;

                }

                var viewModel = new CreateOrEditManagementReviewViewModel()
                {
                    ManagementReview = getManagementReviewForEditOutput.ManagementReview,
                    LTMeetingTypeMeetingTypeName = getManagementReviewForEditOutput.LTMeetingTypeMeetingTypeName,
                    OrganizationUnitDisplayName = getManagementReviewForEditOutput.OrganizationUnitDisplayName,
                    //	LTMonitoringFrequencyFrequencyName = getManagementReviewForEditOutput.LTMonitoringFrequencyFrequencyName,
                    ManagementReviewLTMeetingTypeList = await _managementReviewsAppService.GetAllLTMeetingTypeForTableDropdown(),
                    ManagementReviewOrganizationUnitList = await _managementReviewsAppService.GetAllOrganizationUnitForTableDropdown(),
                    ManagementReviewLTMonitoringFrequencyList = await _managementReviewsAppService.GetAllLTMonitoringFrequencyForTableDropdown(),
                    Attendees = Attendees,
                    Participant = await _managementReviewsAppService.UserListWithDepartment(),

                };

                return View(viewModel);
            }
        }

        public ActionResult Setup()
        {

            var model = new ManagementReviewsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }
        public async Task<PartialViewResult> MeetingMinutes(int id)
        {
            //var getAgendaTaskForViewDto = await _agendaTasksAppService.GetAgendaTaskForView(id);

            //var model = new AgendaTaskViewModel()
            //{
            //    AgendaTask = getAgendaTaskForViewDto.AgendaTask
            //    ,
            //    UserName = getAgendaTaskForViewDto.UserName

            //};

            return PartialView("MinutesOfMeeting");
        }

        public async Task<PartialViewResult> GetReport(CreateOrEditManagementReviewDto obj)
        {
            //  obj.StartTime = DateTime.ParseExact(obj.StartTimeS, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            //  obj.EndTime = DateTime.ParseExact(obj.EndTimeS, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
            obj.TenantId = AbpSession.TenantId.Value;
            obj.StartTime = DateTime.ParseExact(obj.StartTimeS, "dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture);
            obj.EndTime = DateTime.ParseExact(obj.EndTimeS, "dd/MM/yyyy hh:mm tt", CultureInfo.InvariantCulture);
            ViewBag.NoFooter = false;

            return PartialView("_Report", obj);
        }
        public async Task<PartialViewResult> GetAgendaReport(int id)
        {
            var viewModel = (from o in _managementReviewRepository.GetAll()
                             let Agenda = from a in _managementReviewAgendaRepository.GetAll()
                                          where a.ManagementReviewId == o.Id
                                          select a
                             let Participant = from o1 in _managementReviewParticipantRepository.GetAll()
                                               join o2 in _userRepository.GetAll() on o1.ParticipantId equals o2.Id
                                               where o1.ParticipantId == o2.Id && o1.ManagementReviewId == o.Id
                                               select o2
                             where o.Id == id
                             select new CreateOrEditManagementReviewDto()
                             {

                                 Objective = o.Objective,
                                 StartTime = o.StartTime,
                                 EndTime = o.EndTime,
                                 MeetingLocation = o.MeetingLocation,
                                 MeetingTypeName = (from o1 in _ltMeetingTypeRepository.GetAll() where o1.Id == o.MeetingTypeId select o1.MeetingTypeName).FirstOrDefault(),
                                 DepartmentName = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o.OrganizationUnitId select o1.DisplayName).FirstOrDefault(),
                                 Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(Agenda),
                                 Participants = ObjectMapper.Map<List<UserLoginInfoDto>>(Participant),
                             }).FirstOrDefault();
            ViewBag.NoFooter = true;

            return PartialView("_Report", viewModel);
        }

        public async Task<PartialViewResult> SendEmail()
        {
            ViewBag.UserList = await _managementReviewsAppService.UserListWithDepartment();
          
            return PartialView("_SendEmail");

        }

        public async Task<PartialViewResult> GetMinutes(int id, bool isCreate = false, bool NoFooter = true)
        {
            ViewBag.isCreate = isCreate;
            ViewBag.NoFooter = NoFooter;
            if (isCreate)
            {
                var viewModel = (from o in _managementReviewRepository.GetAll()
                                 let Agenda = from a in _managementReviewAgendaRepository.GetAll()
                                              where a.ManagementReviewId == o.Id
                                              select a
                                 let Invitees = from o1 in _meetingAttendeeRepository.GetAll()
                                                join o2 in _userRepository.GetAll() on o1.UserId equals o2.Id
                                                where o1.ManagementReviewId == o.Id //o1.UserId == o2.Id &&
                                                select o2
                                                //let Minutes = from a in _managementReviewAgendaRepository.GetAll()
                                                //              join m in _agendaMinuteRepository.GetAll() on a.Id equals m.AgendaId
                                                //              where a.ManagementReviewId == o.Id //&& a.Id==m.AgendaId
                                                //              select m
                                                //let Task = from a in _agendaMinuteRepository.GetAll()
                                                //           join m in _agendaTaskRepository.GetAll() on a.Id equals m.MasterRecordId
                                                //           where m.ModuleId == 1
                                                //           select m

                                 where o.Id == id
                                 select new GetManagementReviewForViewDto()
                                 {
                                     ManagementReview = new ManagementReviewDto
                                     {
                                         Objective = o.Objective,
                                         StartTime = o.StartTime,
                                         EndTime = o.EndTime,
                                         TenantId = o.TenantId,
                                         MeetingLocation = o.MeetingLocation,
                                         MeetingType = (from o1 in _ltMeetingTypeRepository.GetAll() where o1.Id == o.MeetingTypeId select o1.MeetingTypeName).FirstOrDefault(),
                                         OrganizationUnit = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o.OrganizationUnitId select o1.DisplayName).FirstOrDefault(),
                                     },
                                     Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(Agenda),
                                     Invitee = ObjectMapper.Map<List<UserLoginInfoDto>>(Invitees),
                                     //   Minutes = ObjectMapper.Map<List<AgendaMinuteDto>>(Minutes),
                                     //Task= ObjectMapper.Map<List<AgendaTaskDto>>(Task)

                                 }).ToList();

                return PartialView("GetMinutes", viewModel.ToList());

            }
            else
            {
                var viewModel = (from o in _managementReviewRepository.GetAll()
                                     //  join o1 in _managementReviewAgendaRepository.GetAll() on o.Id equals o1.ManagementReviewId

                                 let Agenda = from a in _managementReviewAgendaRepository.GetAll()
                                              where a.ManagementReviewId == o.Id
                                              select a
                                 let Participant = from o1 in _managementReviewParticipantRepository.GetAll()
                                                   join o2 in _userRepository.GetAll() on o1.ParticipantId equals o2.Id
                                                   where o1.ManagementReviewId == o.Id //o1.UserId == o2.Id &&
                                                   select o2
                                                   //let Minutes = from a in _managementReviewAgendaRepository.GetAll()
                                                   //              join m in _agendaMinuteRepository.GetAll() on a.Id equals m.AgendaId
                                                   //              where a.ManagementReviewId == o.Id //&& a.Id==m.AgendaId
                                                   //              select m
                                 let Task = (from a in _managementReviewAgendaRepository.GetAll()
                                             join m in _todolistRepository.GetAll().Include(t => t.TodoAssignees).ThenInclude(c => c.UserFk)
                                             on a.Id equals m.MasterRecordId
                                             where m.ModuleId == 1 && m.MasterRecordId == a.Id && a.ManagementReviewId==o.Id
                                             select new TodolistDto
                                             {
                                                 Id = m.Id,
                                                 Title = m.Title,
                                                 Description = m.Description,
                                                 Status = m.Status,
                                                 Priority = m.Priority,
                                                 DueDate = m.DueDate,
                                                 CreationTime = m.CreationTime,
                                                 CreatorUserId = m.CreatorUserId,
                                                 Assignees = ObjectMapper.Map<List<UserListDto>>(m.TodoAssignees.Select(c => c.UserFk)),
                                                 AssigneeName = string.Join(", ", m.TodoAssignees.Select(c => c.UserFk.FullName))
                                             }).ToList()

                                 where o.Id == id
                                 select new GetManagementReviewForViewDto()
                                 {
                                     ManagementReview = new ManagementReviewDto
                                     {
                                         Objective = o.Objective,
                                         StartTime = o.StartTime,
                                         EndTime = o.EndTime,
                                         MeetingLocation = o.MeetingLocation,
                                         TenantId = o.TenantId,
                                         MeetingType = (from o1 in _ltMeetingTypeRepository.GetAll() where o1.Id == o.MeetingTypeId select o1.MeetingTypeName).FirstOrDefault(),
                                         OrganizationUnit = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o.OrganizationUnitId select o1.DisplayName).FirstOrDefault(),
                                     },
                                     Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(Agenda),
                                     Participant = ObjectMapper.Map<List<UserLoginInfoDto>>(Participant),
                                   //  Minutes = ObjectMapper.Map<List<AgendaMinuteDto>>(Minutes),
                                     Task = ObjectMapper.Map<List<TodolistDto>>(Task)

                                 }).ToList();

                return PartialView("GetMinutes", viewModel.ToList());

            }

        }

        [HttpPost]
        [AbpAllowAnonymous]
        public async Task<ActionResult> GetPercentage(int? id)
        {
            var viewModel = ObjectMapper.Map<List<MeetingAgendaDto>>(from o in await _managementReviewAgendaRepository.GetAllListAsync()
                                                                     where o.ManagementReviewId == id
                                                                     select o).ToList();
            var meetingAgendaCount = viewModel.Count();
            int TotalMin = 0;
            decimal percentage;
            foreach (var itm in viewModel)
            {
                int data = (from o in await _agendaMinuteRepository.GetAllListAsync()
                            where o.AgendaId == itm.Id
                            select o).Count();
                TotalMin = TotalMin + data;
            }
            percentage = (TotalMin / meetingAgendaCount) * 100;
            return Json(percentage);
        }

        [HttpPost]
        public async Task<ActionResult> MRMByDepartmentChart()
        {
            IEnumerable<dynamic> MRMByDepartmentChart = await _managementReviewsAppService.MRMByDepartmentChart();

            if (MRMByDepartmentChart.Count() != 0)
            {
                var series = new List<Serie>();

                foreach (var itm in MRMByDepartmentChart)
                {
                    foreach (var ser in itm)
                    {
                        if (ser.Key != "DepartmentName")
                        {
                            var serie = new Serie();
                            serie.Name = ser.Key;
                            serie.Data = ChartDataYTD(MRMByDepartmentChart, ser.Key);
                            // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                            series.Add(serie);

                        }
                    }
                    break;
                }
                ViewBag.MRMDepartmentData = JsonConvert.SerializeObject(series);
                ViewBag.MRMDepartmentField = JsonConvert.SerializeObject(MRMByDepartmentChart.Select(c => c.DepartmentName).ToArray());


            }


            return PartialView("_MRMByDepartmentChart");
        }

        [HttpPost]
        public async Task<ActionResult> MRMByMeetingTypeChart()
        {
            IEnumerable<dynamic> ByMeetingTypeCount = await _managementReviewsAppService.ByMeetingTypeCount();


            if (ByMeetingTypeCount.Count() != 0)
            {

                ViewBag.ByMeetingTypeCountField = JsonConvert.SerializeObject(ByMeetingTypeCount.Select(c => c.MeetingTypeName).ToArray());
                ViewBag.ByMeetingTypeCount = JsonConvert.SerializeObject(ByMeetingTypeCount.Select(c => c.Series).ToArray());


            }
            return PartialView("_MRMByMeetingTypeChart");
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC()
        {

            return ViewComponent("MeetingStats");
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

        public async Task<IActionResult> MeetingReport(int? id)
        {
            //var viewModel = _managementReviewRepository.GetAll()
            //                 .Include(c => c.ManagementReviewParticipants)
            //                 .Include(c => c.ManagementReviewAgendas)
            //                 .ThenInclude(e => e.AgendaMinutes).Where(c => c.Id == id).ToList();


            var ViewModel = (from o in _managementReviewRepository.GetAll()
                                 // join o1 in _managementReviewAgendaRepository.GetAll() on o.Id equals o1.ManagementReviewId

                             let Agenda = from a in _managementReviewAgendaRepository.GetAll()
                                          where a.ManagementReviewId == o.Id
                                          select a
                                          //let Participant = from o1 in _managementReviewParticipantRepository.GetAll()
                                          //                  join o2 in _userRepository.GetAll() on o1.ParticipantId equals o2.Id
                                          //                  where o1.ManagementReviewId == o.Id //o1.UserId == o2.Id &&
                                          //                  select o2
                             let Participant = from o1 in _managementReviewParticipantRepository.GetAll()
                                               join o2 in _userRepository.GetAll() on o1.ParticipantId equals o2.Id 
                                               join o3 in _ltdesignationRepository.GetAll() on o2.DesignationId equals o3.Id 
                                               join o4 in _organizationUnitRepository.GetAll() on o2.OrganizationUnitId equals o4.Id
                                               where o1.ManagementReviewId == o.Id
                                               select new UserLoginInfoDto
                                               {
                                                 Name = o2.Name,
                                                 Surname = o2.Surname,
                                                 UserName = o2.UserName, 
                                                 EmailAddress = o2.EmailAddress,
                                                 ActivateLogin = o2.ActivateLogin, 
                                                 DesignationTitle = o3.DesignationTitle, // Assuming 'Title' is the property name for DesignationTitle in LtDesignation
                                                 DisplayName = o4.DisplayName
                                                }           

            //let Minutes = from a in _managementReviewAgendaRepository.GetAll()
            //              join m in _agendaMinuteRepository.GetAll() on a.Id equals m.AgendaId
            //              where a.ManagementReviewId == o.Id //&& a.Id==m.AgendaId
            //              select m
            let Task = (from a in _managementReviewAgendaRepository.GetAll()
                                         join m in _todolistRepository.GetAll().Include(t => t.TodoAssignees).ThenInclude(c => c.UserFk)
                                         on a.Id equals m.MasterRecordId
                        where m.ModuleId == 1 && m.MasterRecordId == a.Id && a.ManagementReviewId == o.Id

                        select new TodolistDto
                                         {
                                             Id = m.Id,
                                             Title = m.Title,
                                             Description = m.Description,
                                             Status = m.Status,
                                             Priority = m.Priority,
                                             DueDate=m.DueDate,
                                             CreationTime = m.CreationTime,
                                             CreatorUserId = m.CreatorUserId,
                                             Assignees = ObjectMapper.Map<List<UserListDto>>(m.TodoAssignees.Select(c => c.UserFk)),
                                             AssigneeName = string.Join(", ", m.TodoAssignees.Select(c => c.UserFk.FullName))
                                         }).ToList()

                             where o.Id == id
                             select new GetManagementReviewForViewDto()
                             {
                                 ManagementReview = new ManagementReviewDto
                                 {
                                     AutoCode = o.AutoCode,
                                     Objective = o.Objective,
                                     StartTime = o.StartTime,
                                     EndTime = o.EndTime,
                                     MeetingLocation = o.MeetingLocation,
                                     TenantId = o.TenantId,
                                     CompanyName = (from cm1 in  _organizationUnitRepository.GetAll() where cm1.ParentId==null && cm1.TenantId == o.TenantId  select cm1.DisplayName).FirstOrDefault(),
                                     MeetingType = (from o1 in _ltMeetingTypeRepository.GetAll() where o1.Id == o.MeetingTypeId select o1.MeetingTypeName).FirstOrDefault(),
                                     OrganizationUnit = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o.OrganizationUnitId select o1.DisplayName).FirstOrDefault(),
                                 },
                                 Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(Agenda),
                                 Participant = ObjectMapper.Map<List<UserLoginInfoDto>>(Participant),
                                 Task = ObjectMapper.Map<List<TodolistDto>>(Task),
                                 TenantId = o.TenantId,
                                 UserId = AbpSession.UserId
                             }).ToList();
            var requestCulture = HttpContext.Features.Get<Microsoft.AspNetCore.Localization.IRequestCultureFeature>();
            var culture = requestCulture?.RequestCulture.Culture.Name;         // e.g. "ar"
            var uiCulture = requestCulture?.RequestCulture.UICulture.Name;
            var report = new MeetingReport();
            report.DataSource = ViewModel;
            if (uiCulture == "ar")
            {
                report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
                Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
                report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
                report.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
                var pageInfo = report.Bands.SelectMany(b => b.Controls.OfType<XRPageInfo>()).FirstOrDefault();
                if (pageInfo != null)
                {
                    pageInfo.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                    // Use custom text format with Arabic words and digits
                    //pageInfo.TextFormatString = "صفحة {0} من {1}";
                    // Convert numbers to Arabic digits (٠١٢٣٤٥٦٧٨٩)
                    pageInfo.BeforePrint += (sender, e) =>
                    {
                        var info = sender as XRPageInfo;
                        if (info != null)
                        {
                            string ConvertToArabicDigits(string input)
                            {
                                return input.Replace('0', '٠')
                                            .Replace('1', '١')
                                            .Replace('2', '٢')
                                            .Replace('3', '٣')
                                            .Replace('4', '٤')
                                            .Replace('5', '٥')
                                            .Replace('6', '٦')
                                            .Replace('7', '٧')
                                            .Replace('8', '٨')
                                            .Replace('9', '٩');
                            }
                            info.Text = ConvertToArabicDigits(info.Text);
                        }
                    };
                }
                return View(report);
            }
                return View(report);
        }
        public async Task<IActionResult> MeetingNotificationReport(int? id)
        {
            var viewModel = (from o in _managementReviewRepository.GetAll()
                             let Agenda = from a in _managementReviewAgendaRepository.GetAll()
                                          where a.ManagementReviewId == o.Id
                                          select a
                             let Invitees = from o1 in _meetingAttendeeRepository.GetAll()
                                            join o2 in _userRepository.GetAll() on o1.UserId equals o2.Id
                                            join o3 in _ltdesignationRepository.GetAll() on o2.DesignationId equals o3.Id
                                            join o4 in _organizationUnitRepository.GetAll() on o2.OrganizationUnitId equals o4.Id
                                            where o1.ManagementReviewId == o.Id //o1.UserId == o2.Id &&
                                            select new UserLoginInfoDto
                                            {
                                                Name = o2.Name,
                                                Surname = o2.Surname,
                                                UserName = o2.UserName,
                                                EmailAddress = o2.EmailAddress,
                                                ActivateLogin = o2.ActivateLogin,
                                                DesignationTitle = o3.DesignationTitle, // Assuming 'Title' is the property name for DesignationTitle in LtDesignation
                                                DisplayName = o4.DisplayName
                                            }
                             where o.Id == id
                             select new GetManagementReviewForViewDto()
                             {
                                 ManagementReview = new ManagementReviewDto
                                 {
                                     AutoCode = o.AutoCode,
                                     Objective = o.Objective,
                                     StartTime = o.StartTime,
                                     EndTime = o.EndTime,
                                     TenantId = o.TenantId,
                                     MeetingLocation = o.MeetingLocation,
                                     CompanyName = (from cm1 in _organizationUnitRepository.GetAll() where cm1.ParentId == null && cm1.TenantId == o.TenantId select cm1.DisplayName).FirstOrDefault(),
                                     MeetingType = (from o1 in _ltMeetingTypeRepository.GetAll() where o1.Id == o.MeetingTypeId select o1.MeetingTypeName).FirstOrDefault(),
                                     OrganizationUnit = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o.OrganizationUnitId select o1.DisplayName).FirstOrDefault(),
                                 },
                                 Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(Agenda),
                                 Invitee = ObjectMapper.Map<List<UserLoginInfoDto>>(Invitees),
                                 TenantId = o.TenantId,
                                 UserId = AbpSession.UserId,
                             }).ToList();
            var report = new MeetingNotificationReport();
            report.DataSource = viewModel;
            var requestCulture = HttpContext.Features.Get<Microsoft.AspNetCore.Localization.IRequestCultureFeature>();
            var culture = requestCulture?.RequestCulture.Culture.Name;         // e.g. "ar"
            var uiCulture = requestCulture?.RequestCulture.UICulture.Name;
            if (uiCulture == "ar")
            {
                report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
                Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
                report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);

                // Page Info localization
                var pageInfo = report.Bands.SelectMany(b => b.Controls.OfType<XRPageInfo>()).FirstOrDefault();
                if (pageInfo != null)
                {
                    pageInfo.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                    // Use custom text format with Arabic words and digits
                    //pageInfo.TextFormatString = "صفحة {0} من {1}";
                    // Convert numbers to Arabic digits (٠١٢٣٤٥٦٧٨٩)
                    pageInfo.BeforePrint += (sender, e) =>
                    {
                        var info = sender as XRPageInfo;
                        if (info != null)
                        {
                            string ConvertToArabicDigits(string input)
                            {
                                return input.Replace('0', '٠')
                                            .Replace('1', '١')
                                            .Replace('2', '٢')
                                            .Replace('3', '٣')
                                            .Replace('4', '٤')
                                            .Replace('5', '٥')
                                            .Replace('6', '٦')
                                            .Replace('7', '٧')
                                            .Replace('8', '٨')
                                            .Replace('9', '٩');
                            }
                            info.Text = ConvertToArabicDigits(info.Text);
                        }
                    };
                }
                return View(report);
            }


            return View(report);
        }
         
        public IActionResult ReportViewerp()
        {
            return View();
        }
        public IActionResult GetManagementReview()
        {
            var managementReviews = _managementReviewRepository.GetAll().ToListAsync();
            return Json(managementReviews);
        }
    }
}