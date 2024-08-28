using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Projects;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Newtonsoft.Json;
using GRC.MRM.Dtos;
using System.Linq;
using Abp.UI;
using Abp.IO.Extensions;
using Abp.Domain.Repositories;
using System.IO;
using Microsoft.AspNetCore.Http;
using System.IO.Compression;
using System.Text;
using GRC.LookUps.Dtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.RiskManagement;
using GRC.RiskManagement.Dtos;
using GRC.Web.Areas.App.Models.Risks;
using GRC.Web.Areas.App.Models.AnalyticsTwelves;
using GRC.Analytics.Dtos;
using GRC.Analytics;
using Devsense.PHP.Syntax.Ast;
using DocumentFormat.OpenXml.Office2010.Excel;
using GRC.Authorization.Users.Dto;
using OpenXmlPowerTools;
using GRC.Web.Areas.App.Models.ProjectFileWorkflows;
using Abp.Runtime.Security;
using DevExpress.DashboardWeb;
using Abp.Application.Features;
using GRC.Features;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Projects)]
    [RequiresFeature(AppFeatures.WorkManagement)]
    public class ProjectsController : GRCControllerBase
    {
        private readonly IProjectsAppService _projectsAppService;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IRepository<ProjectAssignee> _projectAssigneeRepository;
        private readonly IRisksAppService _risksAppService;
        private readonly IRiskHazardsAppService _riskHazardsAppService;
        private readonly IAnalyticsTwelvesAppService _analyticsTwelvesAppService;

        public ProjectsController(IAnalyticsTwelvesAppService analyticsTwelvesAppService,IRiskHazardsAppService riskHazardsAppService,IRisksAppService risksAppService,IRepository<ProjectAssignee> projectAssigneeRepository,IRepository<ProjectFile> projectFileRepository,IProjectsAppService projectsAppService)
        {
            _projectsAppService = projectsAppService;
            _projectFileRepository = projectFileRepository;
            _projectAssigneeRepository = projectAssigneeRepository;
            _risksAppService = risksAppService;
            _riskHazardsAppService = riskHazardsAppService;
            _analyticsTwelvesAppService = analyticsTwelvesAppService;
        }

        public ActionResult Index()
        {
            var model = new ProjectsViewModel
			{
				FilterText = ""
			};

            return View(model);
        }

		public ActionResult Setup()
		{
			var model = new ProjectsViewModel
			{
				FilterText = ""
			};

			return View(model);
		}

        public ActionResult Setup2()
        {
            ViewBag.dataSource = GanttData.EditingData();
            ViewBag.projectResources = GanttData.EditingResources();

            return View();
        }


        [AbpMvcAuthorize(AppPermissions.Pages_Projects_Create, AppPermissions.Pages_Projects_Edit)]
			public async Task<PartialViewResult> CreateOrEditModal(int? id,int? type,int? ParentId)
			{
				GetProjectForEditOutput getProjectForEditOutput;
                WeekdayDto[] WeekDays = null;

                if (id.HasValue)
				{
					getProjectForEditOutput = await _projectsAppService.GetProjectForEdit(new EntityDto { Id = (int)id });
                //if (getProjectForEditOutput.Project.ParentId != null)
                //{
                //    var ParentType = await _projectsAppService.GetProjectForEdit(new EntityDto { Id = (int)getProjectForEditOutput.Project.ParentId });
                //    ViewBag.ParentType = ParentType.Project.Type;
                //}
            }
				else
				{
                 WeekDays = await _projectsAppService.GetWeekDays(ParentId);

                getProjectForEditOutput = new GetProjectForEditOutput
					{
						Project = new CreateOrEditProjectDto(),
                        WorkingDays= WeekDays
                };
					getProjectForEditOutput.Project.Startdate = DateTime.Now;
					getProjectForEditOutput.Project.Enddate = DateTime.Now;
					getProjectForEditOutput.Project.Type = type;
					getProjectForEditOutput.Project.ParentId = ParentId;
                //if (ParentId != null)
                //{
                //    var ParentType = await _projectsAppService.GetProjectForEdit(new EntityDto { Id = (int)ParentId });
                //    ViewBag.ParentType = ParentType.Project.Type;
                //}
            }
				


			
			var viewModel = new CreateOrEditProjectModalViewModel()
				{
					Project = getProjectForEditOutput.Project,
                    WorkingDays= getProjectForEditOutput.WorkingDays,
                    ProjectUserList = await _projectsAppService.UserListWithDepartment(id.HasValue ? id : ParentId,id.HasValue ? getProjectForEditOutput.Project.Type : type),
				    SelectedAssigneesId =   await _projectsAppService.GetSelectedUser(id),//ParentId==null ? : await _projectsAppService.GetSelectedUser(ParentId),
                    Statuses =  await _projectsAppService.GetStatuses(getProjectForEditOutput.Project.ParentId),
                    Priorities = await _projectsAppService.GetPriorities(),

            };

            return PartialView("_CreateOrEditModal", viewModel);
			}


        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "WorkManagement");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;

            return View(workingMode);
        }
        public async Task<ActionResult> CreateOrEditRiskModal(int? id)
        {
            GetRiskForEditOutput getRiskForEditOutput=null;

            if (id.HasValue)
            {
                getRiskForEditOutput = await _risksAppService.GetProjectRiskForEdit(new EntityDto { Id = (int)id });
                if(getRiskForEditOutput.Risk==null)
                {
                    getRiskForEditOutput = new GetRiskForEditOutput
                    {
                        Risk = new CreateOrEditRiskDto()
                    };
                    getRiskForEditOutput.Risk.DueDate = DateTime.Now;
                    getRiskForEditOutput.Risk.MasterRecordId = id;

                }

            }

            var viewModel = new CreateOrEditRiskViewModel()
            {
                Risk = getRiskForEditOutput.Risk,
                OrganizationUnitDisplayName = getRiskForEditOutput.OrganizationUnitDisplayName,
                RiskOrganizationUnitList = await _risksAppService.GetAllOrganizationUnitForTableDropdown(),
                ContextIssueIssueTypeList = await _risksAppService.GetAllIssueTypeForTableDropdown(),
                ContextIssueIssueCategoryList = await _risksAppService.GetAllIssueCategoryForTableDropdown(),
                RiskMatrixList = await _riskHazardsAppService.GetAllMatrixDropdown(),
                RiskOwner = await _risksAppService.UserListWithDepartment()
            };

            return PartialView("_CreateOrEditRiskModal", viewModel);
        }

        public ActionResult DataVisualization(int? id)
        {
            var model = new AnalyticsTwelvesViewModel
            {
                FilterText = "",
                Id=(int)id
            };

            return PartialView("_DataVisualization", model);
        }

        public async Task<ActionResult> CreateOrEditDataVisualizationModal(int? id)
        {
            GetAnalyticsTwelveForEditOutput getAnalyticsTwelveForEditOutput=null;

            if (id.HasValue)
            {
                getAnalyticsTwelveForEditOutput = await _analyticsTwelvesAppService.GetAnalyticsTwelveForEdit(new EntityDto { Id = (int)id });
                ViewBag.data = JsonConvert.DeserializeObject<object>(getAnalyticsTwelveForEditOutput.AnalyticsTwelve.Period);
                // getAnalyticsTwelveForEditOutput.AnalyticsTwelve.Period = JsonConvert.SerializeObject(getAnalyticsTwelveForEditOutput.AnalyticsTwelve.Period);

                if (id.HasValue)
                {
                    getAnalyticsTwelveForEditOutput = await _analyticsTwelvesAppService.GetAnalyticsTwelveForEdit(new EntityDto { Id = (int)id });
                    ViewBag.data = JsonConvert.DeserializeObject<object>(getAnalyticsTwelveForEditOutput.AnalyticsTwelve.Period);
                    getAnalyticsTwelveForEditOutput.AnalyticsTwelve.MasterRecordId = id;
                }
                else
                {
                    getAnalyticsTwelveForEditOutput = new GetAnalyticsTwelveForEditOutput
                    {
                        AnalyticsTwelve = new CreateOrEditAnalyticsTwelveDto()
                    };
                    getAnalyticsTwelveForEditOutput.AnalyticsTwelve.StartDate = DateTime.Now;
                    getAnalyticsTwelveForEditOutput.AnalyticsTwelve.EndDate = DateTime.Now;
                    getAnalyticsTwelveForEditOutput.AnalyticsTwelve.MasterRecordId = id;

                }

               

            }
           

            var viewModel = new CreateOrEditAnalyticsTwelveViewModel()
            {
                AnalyticsTwelve = getAnalyticsTwelveForEditOutput.AnalyticsTwelve,
                UserName = getAnalyticsTwelveForEditOutput.UserName,
                OrganizationUnitDisplayName = getAnalyticsTwelveForEditOutput.OrganizationUnitDisplayName,
                HSESiteSiteName = getAnalyticsTwelveForEditOutput.HSESiteSiteName,
                AnalyticReportReportName = getAnalyticsTwelveForEditOutput.AnalyticReportReportName,
                AnalyticsTwelveUserList = await _analyticsTwelvesAppService.UserListWithDepartment(),
                AnalyticsTwelveOrganizationUnitList = await _analyticsTwelvesAppService.GetAllOrganizationUnitForTableDropdown(),
                AnalyticsTwelveHSESiteList = await _analyticsTwelvesAppService.GetAllHSESiteForTableDropdown(),
                AnalyticsTwelveAnalyticReportList = await _analyticsTwelvesAppService.GetAllAnalyticReportForTableDropdown(),
            };

            return PartialView("_CreateOrEditDataVisualizationModal", viewModel);
        }


        public async Task<PartialViewResult> WorkManagement(int? id,bool isShared=false)
		{
			GetProjectForEditOutput getProjectForEditOutput;
            ViewBag.SpaceInfo = null;

            if (id.HasValue)
			{
                getProjectForEditOutput = await _projectsAppService.GetProjectForEdit(new EntityDto { Id = (int)id });

                if (isShared)
                {

                    ViewBag.SpaceInfo = await _projectsAppService.GetSpaceId(id);
                              

                }

            }
			else
			{
				getProjectForEditOutput = new GetProjectForEditOutput
				{
					Project = new CreateOrEditProjectDto()
				};
				getProjectForEditOutput.Project.Startdate = DateTime.Now;
				getProjectForEditOutput.Project.Enddate = DateTime.Now;
			}
            if (isShared)
            {
                var viewModel = new CreateOrEditProjectModalViewModel()
                {
                    Project = getProjectForEditOutput.Project,
                    WorkingDays = getProjectForEditOutput.WorkingDays,
                    ProjectUserList = await _projectsAppService.UserListWithDepartment(ViewBag.SpaceInfo.Project.Id, ViewBag.SpaceInfo.Project.Type),
                    Assignees = await _projectsAppService.GetProjectUsers(ViewBag.SpaceInfo.Project.Id)

                };
                return PartialView("_WorkManagement", viewModel);

            }
            else
            {
                var viewModel = new CreateOrEditProjectModalViewModel()
                {
                    Project = getProjectForEditOutput.Project,
                    WorkingDays = getProjectForEditOutput.WorkingDays,
                    ProjectUserList = await _projectsAppService.UserListWithDepartment(id, getProjectForEditOutput.Project.Type),
                    Assignees = await _projectsAppService.GetProjectUsers(id.Value)

                };
                return PartialView("_WorkManagement", viewModel);

            }

        }




		[HttpPost]
        public async Task<PartialViewResult> SelectIcon()
        {

            return PartialView("_SelectIcon");
        }

        public async Task<PartialViewResult> ViewProjectModal(int id)
        {
			var getProjectForViewDto = await _projectsAppService.GetProjectForView(id);

            var model = new ProjectViewModel()
            {
                Project = getProjectForViewDto.Project
            };

            return PartialView("_ViewProjectModal", model);
        }
		public async Task<PartialViewResult> SpaceTableView(int? id,int? action)
		{
			var getProjectForViewDto = await _projectsAppService.GetProjectChilds((int)id, (int)action,0);
			ViewBag.action = action;
        //  var br= await _projectsAppService.GetBreadcrumb(id);
            //var model = new ProjectViewModel()
            //{
            //	Projects = getProjectForViewDto.Projects
            //};
            return PartialView("_SpaceTableView", getProjectForViewDto);
		}

        public async Task<PartialViewResult> GanttView(int id, int type)
        {
            var ProjectUserList = await _projectsAppService.UserListWithDepartment(id, 4); //await _projectsAppService.UserListWithDepartment();
            List<GanttResources> GanttResourcesCollection = new List<GanttResources>();
            List<GanttData> GanttDataCollection = new List<GanttData>();
            GetProjectForViewDto projectParent = new GetProjectForViewDto();
            foreach (var itm in ProjectUserList)
             {
                GanttResources Record = new GanttResources()
                {
                    ResourceId = Convert.ToInt64(itm.Value),
                    ResourceName = itm.Text
                };
                GanttResourcesCollection.Add(Record);

            }
            if (type == 2)
            {
                 projectParent = await _projectsAppService.GetProjectForView(id);

                ViewBag.Startdate = projectParent.Project.Startdate.Value.ToString("MM/dd/yyyy");
                ViewBag.Enddate = projectParent.Project.Enddate.Value.ToString("MM/dd/yyyy");
            }
            else
            {
                 projectParent = await _projectsAppService.GetProjectParent(id);

                ViewBag.Startdate = projectParent.Project.Startdate.Value.ToString("MM/dd/yyyy");
                ViewBag.Enddate = projectParent.Project.Enddate.Value.ToString("MM/dd/yyyy");

            }
            var getProjectForViewDto = await _projectsAppService.GetProjectChilds(projectParent.Project.Id, 1, 0);
            foreach (var itm in getProjectForViewDto)
            {
               var Resources = new List<GanttResources>();
                if (itm.Project.Type != 3)
                {
                    foreach (var itm1 in itm.Assignees)
                    {
                        var Resource = new GanttResources { ResourceId = itm1.Id, ResourceName = itm1.FullName };
                        Resources.Add(Resource);
                    }
                    GanttData Record = new GanttData()
                    {
                        Id = itm.Project.Id,
                        Name = itm.Project.Name,
                        StartDate = itm.Project.Startdate,
                        EndDate = itm.Project.Enddate,
                        Duration = itm.Project.Duration,
                        Progress = itm.Project.Progress,
                        ParentId = itm.Project.ParentId,
                        Type = itm.Project.Type,
                        Predecessor=itm.Project.Predecessor,
                        Resources = Resources
                    };

                    GanttDataCollection.Add(Record);
                }
                
            }
            ViewBag.dataSource = GanttDataCollection;
            ViewBag.projectResources = GanttResourcesCollection;
            ViewBag.workWeek = await _projectsAppService.WorkingDays(id);

            return PartialView("_GanttView");
        }


        public async Task<PartialViewResult> UploadFiles(int id)
        {
            ViewBag.Id = id;
            return PartialView("_UploadFiles");
        }
        public async Task<PartialViewResult> UploadFile(int id)
        {
            ViewBag.Id = id;

            return PartialView("_UploadFile");
        }
       
        public async Task<PartialViewResult> TransferFile(int id,int Type)
        {
            var getProjectForViewDto = await _projectsAppService.GetProjectChilds(id, Type, 0);
            ViewBag.Type = Type;
            return PartialView("_TransferFile", getProjectForViewDto.Where(c => c.Project.Type != 4).ToList());
        }

        public async Task<PartialViewResult> TransferFileSub(int id, int Type,int? direction)
        {
            var getProjectForViewDto = await _projectsAppService.GetProjectChilds(id, Type,direction);
            ViewBag.Type = Type;
            return PartialView("_TransferFileSub", getProjectForViewDto.Where(c => c.Project.Type != 4).ToList());
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC(int id)
        {

            return ViewComponent("ProjectStats", new { Id = id });
        }

        [HttpPost]
        public async Task<ViewComponentResult> Breadcrumbs(int Id)
        {

            return ViewComponent("Breadcrumbs", new { Id = Id });
        }

        [HttpPost]
        public async Task<ActionResult> AddFile(IFormCollection form)
        {
            var Id = Convert.ToInt32(form["Id"]);

            if (Request.Form.Files.Count > 0)
                {

                for (int i = 0; i < Request.Form.Files.Count; i++)
                {
                    var file = Request.Form.Files[i];

                    //Check input
                    if (file == null)
                    {
                        throw new UserFriendlyException(L("File_Empty_Error"));
                    }

                    if (file.Length > 10000000) //10MB
                    {
                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    }

                    //byte[] fileBytes; 
                    //using (var stream = file.OpenReadStream())
                    //{
                    //    fileBytes = stream.GetAllBytes();
                    //    //long fileSizeibKbs = fileSizeibBytes / 1024;
                    //    //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                    //}
                    ProjectFile Pf = new ProjectFile();
                    var URL = await _projectsAppService.UploadDocument(file, "ProjectManagement/" + Id);

                    Pf.FileExtension = Path.GetExtension(file.FileName);
                    Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL);
                    Pf.ContentType = file.ContentType;
                    Pf.FileName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.DocumentName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.FileSize = file.Length;
                    Pf.RecordId = Convert.ToInt32(form["id"]);
                    Pf.ProjectId = Convert.ToInt32(form["id"]);
                    Pf.OldProjectId = Convert.ToInt32(form["id"]);
                    Pf.ActiveFile = true;
                    Pf.ResolutionStatus = 4;
                   Pf.RetentionType = 1;
                    Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Project;
                    if (AbpSession.TenantId != null)
                    {
                        Pf.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _projectFileRepository.InsertAsync(Pf);
                    await CurrentUnitOfWork.SaveChangesAsync();
                    }
                }
            
            
            return Json(true);
        }

        public async Task<PartialViewResult> SharedWith(int? id)
        {
            ViewBag.UserList = await _projectsAppService.UserListWithDepartment(id, 4);
            ViewBag.Selected = await _projectsAppService.GetSharedWith(id);//ParentId==null ? : await _projectsAppService.GetSelectedUser(ParentId),

            Selected Selected = new Selected();

            Selected.SelectedIds = new List<long?>();
          
            ViewBag.val = null;
            ViewBag.Id = id;

            if (ViewBag.Selected.Count == 0)
            {
                
                var MemberedReviewer = (from o in _projectAssigneeRepository.GetAllList()
                                            where o.ProjectId == id
                                            select o.UserId).ToList();
                if (MemberedReviewer.Count != 0)
                {
                Selected.SelectedIds.AddRange(MemberedReviewer);
                }
            }
         
     //       if (ViewBag.val == null)
     //       {
              //  ViewBag.Users = ViewBag.UserList;
            //}
            //else
            //{
            //    ViewBag.Users = (IEnumerable<SelectListItem>)ViewBag.UserList;

            //}

            return PartialView("_SharedWith", Selected);

        }

        public async Task<PartialViewResult> SharedWithPanel(int? id,long?[] UserIds)
        {
            ViewBag.UserList = await _projectsAppService.UserListWithDepartment(id, 4);
            ViewBag.Selected = UserIds;//await _projectsAppService.GetSharedWith(id);//ParentId==null ? : await _projectsAppService.GetSelectedUser(ParentId),



            //ViewBag.val = null;
            //ViewBag.Id = id;

            //if (ViewBag.Selected.Count == 0)
            //{

            //    ViewBag.MemberedReviewer = (from o in _projectAssigneeRepository.GetAllList()
            //                                where o.ProjectId == id
            //                                select o.UserId).ToList();
            //    if (ViewBag.MemberedReviewer.Count != 0)
            //    {
            //        ViewBag.val = new[] { string.Join(",", ViewBag.MemberedReviewer) };
            //    }
            //}

            //if (ViewBag.val == null)
            //{
                //ViewBag.Users = new MultiSelectList(ViewBag.UserList, "Id", "FullName", "Department");
            //}
            //else
            //{
            //    ViewBag.Users = new MultiSelectList(ViewBag.UserList, "Id", "FullName", "Department", ViewBag.val[0]);

            //}

            return PartialView("_SharedWithPanel");

        }


        [HttpPost]
        public async Task<ActionResult> AddSingleFile(IFormCollection form)
        {
            int Id=0;
            var filedata = await _projectFileRepository.GetAsync(Convert.ToInt32(form["id"]));
            if(filedata.ParentId==null)
            {
                filedata.ActiveFile = false;
                await _projectFileRepository.UpdateAsync(filedata);
            }
            var allRelatedFiles =  _projectFileRepository.GetAll().Where(c => c.DocumentName == filedata.DocumentName && c.ParentId== filedata.Id).ToList();
            foreach(var itm in allRelatedFiles)
            {
                var data = await _projectFileRepository.GetAsync(itm.Id);
                data.ActiveFile = false;
               await _projectFileRepository.UpdateAsync(data);
            }
            if (filedata.ResolutionStatus == 3)
            {
                if (Request.Form.Files.Count > 0)
                {


                    var file = Request.Form.Files[0];

                    //Check input
                    if (file == null)
                    {
                        throw new UserFriendlyException(L("File_Empty_Error"));
                    }

                    if (file.Length > 10000000) //10MB
                    {
                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    }

                    //byte[] fileBytes;
                    //using (var stream = file.OpenReadStream())
                    //{
                    //    fileBytes = stream.GetAllBytes();
                    //    //long fileSizeibKbs = fileSizeibBytes / 1024;
                    //    //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                    //}
                    var URL = await _projectsAppService.UploadDocument(file, "ProjectManagement/" + Id);

                    filedata.FileExtension = Path.GetExtension(file.FileName);
                    filedata.ContentType = file.ContentType;
                    filedata.FilePath = SimpleStringCipher.Instance.Encrypt(URL);
                    filedata.FileName = Path.GetFileNameWithoutExtension(file.FileName);
                    filedata.FileSize = file.Length;
                    filedata.ResolutionStatus = 1;
                    filedata.ActiveFile = true;

                    Id = await _projectFileRepository.InsertOrUpdateAndGetIdAsync(filedata);
                    await CurrentUnitOfWork.SaveChangesAsync();

                }

            }
            else
            {
                if (Request.Form.Files.Count > 0)
                {


                    var file = Request.Form.Files[0];

                    //Check input
                    if (file == null)
                    {
                        throw new UserFriendlyException(L("File_Empty_Error"));
                    }

                    if (file.Length > 10000000) //10MB
                    {
                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    }

                    //byte[] fileBytes;
                    //using (var stream = file.OpenReadStream())
                    //{
                    //    fileBytes = stream.GetAllBytes();
                    //    //long fileSizeibKbs = fileSizeibBytes / 1024;
                    //    //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                    //}
                    var URL = await _projectsAppService.UploadDocument(file, "ProjectManagement" + Id);

                    ProjectFile Pf = new ProjectFile();
                    Pf.FileExtension = Path.GetExtension(file.FileName);
                    Pf.ContentType = file.ContentType;
                    Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL);
                    Pf.FileName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.DocumentName = filedata.DocumentName;
                    Pf.FileSize = file.Length;
                    Pf.RecordId = filedata.ProjectId;

                    Pf.ProjectId = filedata.ProjectId;
                    Pf.ParentId = filedata.Id;
                    Pf.ProjectId = filedata.OldProjectId;
                    Pf.ResolutionStatus = 4;

                    Pf.ActiveFile = true;
                    Pf.RetentionType = 1;
                    Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Project;
                    if (AbpSession.TenantId != null)
                    {
                        Pf.TenantId = (int?)AbpSession.TenantId;
                    }
                    Id = await _projectFileRepository.InsertAndGetIdAsync(Pf);
                    await CurrentUnitOfWork.SaveChangesAsync();

                }

            }


            return Json(Id);
        }
        public async Task<PartialViewResult> FileExplorer(int id)
        {
            var ProjectUserList = await _projectsAppService.GetProjectUsers(id); //await _projectsAppService.UserListWithDepartment();

            var getProjectForViewDto = await _projectsAppService.GetProjectChilds(id, 1,0);
            if (getProjectForViewDto.Count == 0)
            {
               
                var ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(from p in _projectFileRepository.GetAll()
                                                                          where p.ProjectId == id &&
                                                                          p.ActiveFile == true
                                                                          select new ProjectFileDto
                                                                          {
                                                                              Id = p.Id,
                                                                              Bytes = p.Bytes,
                                                                              ContentType = p.ContentType,
                                                                              CreationTime = p.CreationTime,
                                                                              CreatorUserId = p.CreatorUserId,
                                                                              DocumentNo = p.DocumentNo,
                                                                              FileExtension = p.FileExtension,
                                                                              FileName = p.FileName,
                                                                              FileSize = p.FileSize,
                                                                              LastModificationTime = p.LastModificationTime,
                                                                              ResolutionStatus = p.ResolutionStatus,
                                                                              DocumentName = p.DocumentName,
                                                                              ProjectFiles = ObjectMapper.Map<List<ProjectFileDto>>(_projectFileRepository.GetAll().Where(c => c.DocumentName == p.DocumentName && p.ProjectId== id).ToList())
                                                                          }).ToList();
                var model = new GetProjectForViewDto()
                {
                    ProjectFiles = ProjectFiles
                };
                getProjectForViewDto = new List<GetProjectForViewDto>();
                getProjectForViewDto.Add(model);

            }
            return PartialView("_FileExplorer", getProjectForViewDto);

        }
        public async Task<JsonResult> ViewProjectTree(int? Id)
        {
         
            var fw = await _projectsAppService.GetProjectTreeForView(Id);//await _organizationalChartsAppService.GetAllList();
          
            return Json(fw);


        }

        [HttpPost]
        public async Task<ActionResult> GetBoard(GetAllProjectsInput input)
        {
			var getProjectForViewDto = await _projectsAppService.GetBoard(input);

            var data = getProjectForViewDto.Where(c => c.Project.Type == 4).ToList().GroupBy(x =>  x.Project.Status);
            var Datakanban = new List<TaskKanban>();
            var Status = await _projectsAppService.GetStatus(input.Id);
            foreach (var itm in Status)
            {
                var kanban = new TaskKanban();
                string content="<div class='kanban-title-content'>"+
                    "<h6 class='title'>" + itm.TaskName + "</h6>" +
                    "<span class='badge rounded-pill bg-outline-light text-dark'>"+ getProjectForViewDto.Where(c=>c.Project.Status==itm.Id).Count() + "</span>"+
                "</div>"+
                "<div class='kanban-title-content'>" +
                    "<div class='drodown'>"+
                       " <a href='#' class='btn rounded-circle btn-icon waves-effect waves-themed' data-toggle='dropdown' aria-expanded='false'><em class='icon mi ni-more-h'></em></a>" +
                        "<div class='dropdown-menu dropdown-sm'>" +
                            "<a class='dropdown-item editboard' data-name='" + itm.TaskName + "' id='" + itm.Id + "' href='javascript:void(0)'><i class='fas fa-edit mr-1'></i>Edit Board</a>" +
                            "<a class='dropdown-item addtask' id='" + itm.Id + "' href='javascript:void(0)'><i class='fas fa-plus mr-1'></i>Add Task</a>" +
                                    "<a class='dropdown-item deleteboard' id='" + itm.Id + "' href='javascript:void(0)'><i class='fas fa-trash mr-1'></i>Delete</a>" +
                                 "</div>"+
                     
                      "  </div>" +
                   " </div>" +
               " </div>";
                kanban.id = itm.Id.ToString();
                kanban.title1 = itm.Id.ToString();
                kanban.title = content;//(itm.TaskName == "New" ? itm.StatusName + "<span class='badge bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "New").Count() + "</span>" : itm.StatusName == "In Progress" ? itm.StatusName + "<span class='badge bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "In Progress").Count() + "</span>" : itm.StatusName == "On Hold" ? itm.StatusName + "<span class='badge bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "On Hold").Count() + "</span>" : itm.StatusName == "Overdue" ? itm.StatusName + "<span class='badge bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "Overdue").Count() + "</span>" : itm.StatusName + "<span class='badge bg-primary-500 ml-2'>" + viewModel.Where(c => c.StatusName == "Completed").Count() + "</span>");
                kanban.@class = "_light"+itm.Id +"_"+ itm.Color.Substring(1);//(itm.StatusName == "New" ? "light-primary" : itm.StatusName == "In Progress" ? "light-warning" : itm.StatusName == "On Hold" ? "light-dark" : itm.StatusName == "Overdue" ? "light-danger" : "light-success");
                Datakanban.Add(kanban);

            }

            foreach (var group1 in data)
            {
                var kanbanlist = new List<TaskKanban>();

                foreach (var sta in group1)
                {

                    var kanban1 = new TaskKanban();
                    kanban1.id = sta.Project.Id.ToString();
                    kanban1.creatorid = sta.Project.CreatorUserId.ToString();
                    kanban1.userid = String.Join(",", sta.Assignees.Select(c=>c.Id)); 
                    var html = "";
                    var html1 = "";
                    var html2 = "";
                    if (sta.Assignees.Count > 0)
                    {
                        int i = 1;
                        foreach (var itm in sta.Assignees)
                        {
                            if (i < 2)
                            {
                                if (itm.ProfilePictureId != null)
                                {
                                    var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + itm.Id;
                                    html += "<div class='user-avatar xs'><span><img src = '" + profilePicture1 + "' class='profile-image-sm rounded-circle'></span></div>";

                                }
                                else
                                {
                                    html += "<div class='user-avatar xs'><span>" + string.Join(" ", itm.FullName.Split(' ').Select(name => name.Take(0))).ToUpper() + "</span></div>";

                                }
                            }
                            else if (i == 2)
                            {
                                if (itm.ProfilePictureId != null)
                                {
                                    var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + itm.Id;
                                    html += "<div class='user-avatar xs'><span data-hasmore='" + (i) + "+' class='rounded-circle profile-image-sm'><img src = '" + profilePicture1 + "' class='profile-image-sm rounded-circle'></span></div>";

                                }
                                else
                                {
                                    html += "<div class='user-avatar xs'><span data-hasmore='" + (i + 1) + "' class='rounded-circle profile-image-sm'>" + string.Join(" ", itm.FullName.Split(' ').Select(name => name.Take(0))).ToUpper() + "</span></div>";

                                }
                            }
                            
                            else
                            {

                                if (itm.ProfilePictureId != null)
                                {
                                    var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + itm.Id;
                                    html1 += "      <li>" +
                                           "         <div class='user-card'>" +
                                            "            <div class='user-avatar sm'>" +
                                             "               <span><img src = '" + profilePicture1 + "' class='profile-image-sm rounded-circle'></span>" +
                                              "          </div>" +
                                               "         <div class='user-name'>" +
                                                "            <span class='tb-lead'>" + itm.FullName + "</span>" +
                                                 "       </div>" +
                                                  "  </div>" +
                                "                </li>";

                                }
                                else
                                {
                                    html1 += "      <li>" +
                                           "         <div class='user-card'>" +
                                            "            <div class='user-avatar sm'>" +
                                             "               <span>" + string.Join(" ", itm.FullName.Split(' ').Select(name => name.Take(0))).ToUpper() + "</span></div>" + "</span>" +
                                              "          </div>" +
                                               "         <div class='user-name'>" +
                                                "            <span class='tb-lead'>" + itm.FullName + "</span>" +
                                                 "       </div>" +
                                                  "  </div>" +
                                "                </li>";

                                }
                            }
                            i++;
                        }
                    }

                    // html;
                    //  var profilePicture = sta.User == null ? "/Profile/GetDefaultProfilePicture" : "/Profile/GetProfilePictureByUser?userId=" + sta.User;
                    //  var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + sta.Creator;
                    //  var user = _userManager.GetUserById(sta.Creator.Value);
                    if(sta.Project.Enddate.Value.Subtract(DateTime.Now).Days < 10 && sta.Project.Enddate.Value.Subtract(DateTime.Now).Days > 0)
                    {
                        html2 = "<li class='text-danger'><em class='icon mi ni-calendar'></em><span>"+ sta.Project.Enddate.Value.Subtract(DateTime.Now).Days + " d Due</span></li>";
                    }
                    else if(sta.Project.Enddate.Value.Subtract(DateTime.Now).Days  < 0)
                    {
                        html2 = "<li class='text-danger'><em class='icon mi ni-calendar'></em><span>" + DateTime.Now.Subtract(sta.Project.Enddate.Value).Days + " d passed</span></li>";

                    }
                    else
                    {
                        html2 = "<li><em class='icon mi ni-calendar'></em><span>" + sta.Project.Enddate.Value.ToString("dd/MM/yyyy") + "</span></li>";

                    }

                    kanban1.title = "<div class='kanban-item-title'>" +
                               " <h6 class='title'> " + sta.Project.Name + "</h6>" +
                               " <div class='dropdown'> " +
                                 "   <a href='#' class='dropdown-toggle' data-toggle='dropdown'>" +
                                  "      <div class='user-avatar-group'>" +
                                   html +
                                    "    </div>" +
                                   " </a>" +
                                    "<div class='dropdown-menu dropdown-md'>" +
                                     "   <ul class='link-list-opt no-bdr p-3 g-2'>" +
                                      html1 +
                             "           </ul>" +
                              "      </div>" +
                               " </div>" +
                               "<div class='drodown'>" +
                       " <a href='#' class='btn rounded-circle btn-icon waves-effect waves-themed mb-3' data-toggle='dropdown' aria-expanded='false'><em class='icon mi ni-more-h'></em></a>" +
                        "<div class='dropdown-menu dropdown-sm'>" +
                            "<a class='dropdown-item tblData' id='" + sta.Project.Id + "' href='javascript:void(0)'><i class='fas fa-edit mr-1'></i>Edit this task </ a>" +
                            "<a class='dropdown-item markComplete' id='" + sta.Project.Id + "' href='javascript:void(0)'><i class='fas fa-check-square mr-1'></i>Mark Complete </a>" +
                                //    "<a class='dropdown-item viewDetail' id='" + sta.Project.Id + "' href='javascript:void(0)'><i class='fas fa-eye mr-1'></i>View Details </ a>" +
                                //      "<a class='dropdown-item openTab' id='" + sta.Project.Id + "' href='javascript:void(0)'><i class='fas fa-expand-arrows-alt mr-1'></i>Open in New Tab</a>" +
                         //   "<a class='dropdown-item duplicate' id='" + sta.Project.Id + "' href='javascript:void(0)'><i class='fas fa-copy mr-1'></i>Duplicate task</a>" +
                            //        "<a class='dropdown-item copy' id='" + sta.Project.Id + "' href='javascript:void(0)'><i class='fas fa-link mr-1'></i>Copy task link</a>" +
                                                                  "<a class='dropdown-item delete' href='javascript:void(0)'><i class='fas fa-trash mr-1'></i>Delete</a>" +

                                    "</div>" +

                      "  </div>" +
                     "       </div>" +
                      "      <div class='kanban-item-text'>" +
                   //   "<img class='img-fluid rounded mb-50' src='' height='32'>"+
                       "         <p>"+sta.Project.Description+"</p>" +
                        "    </div>" +
                         //"   <ul class='kanban-item-tags'>" +
                         // "      <li><span class='badge bg-info'>Dashlite</span></li>" +
                         //  "     <li><span class='badge bg-warning'>UI Design</span></li>" +
                         //   "</ul>" +
                          "  <div class='kanban-item-meta'>" +
                           "     <ul class='kanban-item-meta-list'>" +
                           html2+
                            //"        <li class='text-danger'><em class='icon mi ni-calendar'></em><span>2d Due</span></li>" +
                            //  "       <li><em class=''></em><span>Design</span></li>" +
                    "  </ul>" +
                               " <ul class='kanban-item-meta-list'>" +
                                "    <li><em class='icon mi ni-clip'></em><span>"+sta.FileAttachedCount+"</span></li>" +
                                 "   <li><em class='icon mi ni-comments'></em><span>" + sta.CommentCount + "</span></li>" +
                   "             </ul>" +
                    "        </div>";


                   // kanban1.userid = sta.User.ToString();
                    kanbanlist.Add(kanban1);

                }

                var task = (from tk in Datakanban
                            where tk.title1 == group1.Key.ToString()
                            select tk).FirstOrDefault();

                task.item = kanbanlist;

                // Console.WriteLine(group.Key + " : " + group.Count());
                //Iterate through each student of a group
                //foreach (var student in group)
                //{
                //    Console.WriteLine("  Name :" + student.Id + ", Age: " + student.TaskTitle + ", Gender :" + student.AssignedTo);
                //}



            }



            var Settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                Formatting = Formatting.Indented
            };
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(Datakanban, Settings);

            //   var jdata = System.Text.Json.JsonSerializer.Serialize(Datakanban);

            //  var jdata1 = JsonConvert.SerializeObject(Datakanban,Formatting.Indented);
            //JSON Validator
            // JObject user = JObject.Parse(@jdata);
            //  var dat1a= jdata.TrimStart('"').TrimEnd('"');
            return Json(json);
        }
        public IActionResult DownloadFile(int id)
        {
                byte[] bytes = Encoding.UTF8.GetBytes("My first file");
                return File(bytes, "text/plain", "file.txt");
        }


        public IActionResult DownloadZip()
        {
            var zipName = $"TestFiles-{DateTime.Now.ToString("yyyy_MM_dd-HH_mm_ss")}.zip";
            using (MemoryStream ms = new MemoryStream())
            {
                //required: using System.IO.Compression;
                //using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                //{
                //    //QUery the Products table and get all image content
                //    _dbcontext.Products.ToList().ForEach(file =>
                //    {
                //        var entry = zip.CreateEntry(file.ProImageName);
                //        using (var fileStream = new MemoryStream(file.ProImageContent))
                //        using (var entryStream = entry.Open())
                //        {
                //            fileStream.CopyTo(entryStream);
                //        }
                //    });
                //}
                return File(ms.ToArray(), "application/zip", zipName);
            }
        }
    }
}