using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.Incidents;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using GRC.MultiTenancy;
using GRC.Authorization.Users;
using Microsoft.Extensions.Hosting;
using System.IO;
using Abp.Runtime.Session;
using System.Linq;
using Abp.Domain.Repositories;
using GRC.Web.Areas.App.Models.IncidentFiles;
using Abp.IO.Extensions;
using Abp.UI;
using Abp.Runtime.Security;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Bibliography;
using GRC.WorkManagement;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Incidents)]
    public class IncidentsController : GRCControllerBase
    {
        private readonly IIncidentsAppService _incidentsAppService;
        private readonly UserManager _userManager;
        private readonly TenantManager _tenantManager;
        private readonly IHostEnvironment _env;
        private readonly IIncidentFilesAppService _incidentFilesAppService;
        private readonly IRepository<IncidentFile> _incidentFileRepository;
        private readonly IRepository<IncidentInjury> _incidentInjuryRepository;
        private readonly IRepository<IncidentResponce> _incidentResponceRepository;
        private readonly IRepository<Project> _projectRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;

        public IncidentsController(IRepository<ProjectFile> projectFileRepository,IRepository<Project> projectRepository,IRepository<IncidentResponce> incidentResponceRepository, IRepository<IncidentInjury> incidentInjuryRepository, IRepository<IncidentFile> incidentFileRepository, IIncidentFilesAppService incidentFilesAppService, TenantManager tenantManager, UserManager userManager, IHostEnvironment env, IIncidentsAppService incidentsAppService)
        {
            _projectFileRepository = projectFileRepository;
            _projectRepository = projectRepository;
            _incidentsAppService = incidentsAppService;
            _env = env;
            _userManager = userManager;
            _tenantManager = tenantManager;
            _incidentFilesAppService = incidentFilesAppService;
            _incidentFileRepository = incidentFileRepository;
            _incidentInjuryRepository = incidentInjuryRepository;
            _incidentResponceRepository = incidentResponceRepository;
        }

        public ActionResult Index()
        {
            var model = new IncidentsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }


        [HttpPost]
        public async Task<PartialViewResult> Filter()
        {
            //ViewBag.SiteDDL = _hseSiteRepository.GetAll()
            //.Select(site => new HSESubHSECategoryLookupTableDto
            //{
            //    Id = site.Id,
            //    DisplayName = site == null || site.SiteName == null ? "" : site.SiteName.ToString()
            //}).ToList();

            //ViewBag.CategoryDDL = _hseCategoryRepository.GetAll()
            //    .Select(category => new HSESubHSECategoryLookupTableDto
            //    {
            //        Id = category.Id,
            //        DisplayName = category == null || category.Name == null ? "" : category.Name.ToString()
            //    }).ToList();
            return PartialView("_Filter");
        }
        [HttpPost]
        public async Task<PartialViewResult> SelectIcon()
        {

            return PartialView("_SelectIcon");
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC(DateTime? startDate, DateTime? endDate, List<int?> sites, List<int?> categories)
        {

            return ViewComponent("IncidentStats", new { startDate = startDate, endDate = endDate, sites = sites, categories = categories });
        }
        public ActionResult Setup()
        {

            var model = new IncidentsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }
        [AbpMvcAuthorize(AppPermissions.Pages_Incidents_Create, AppPermissions.Pages_Incidents_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id, int EventId)
        {
            GetIncidentForEditOutput getIncidentForEditOutput;

            if (id.HasValue)
            {
                getIncidentForEditOutput = await _incidentsAppService.GetIncidentForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                 await _incidentsAppService.MakeFolder();

                getIncidentForEditOutput = new GetIncidentForEditOutput
                {
                    Incident = new CreateOrEditIncidentDto
                    {
                        IncidentCategoryId = EventId,
                        Status = 1
                    }
                };
             //   getIncidentForEditOutput.Incident.ReportedDate = DateTime.Now;
              //  getIncidentForEditOutput.Incident.IncidentDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditIncidentViewModel()
            {
                MyFiles= getIncidentForEditOutput.MyFiles,
                IncidentResponce = getIncidentForEditOutput.IncidentResponce ?? new CreateOrEditIncidentResponceDto(),
                Incident = getIncidentForEditOutput.Incident,
                UserName = getIncidentForEditOutput.UserName,
                IncidentCategoryCategoryName = getIncidentForEditOutput.IncidentCategoryCategoryName,
                IncidentSubCategoryName = getIncidentForEditOutput.IncidentSubCategoryName,
                UserName2 = getIncidentForEditOutput.UserName2,
                UserName3 = getIncidentForEditOutput.UserName3,
                IncidentAnalysisName = getIncidentForEditOutput.IncidentAnalysisName,
                IncidentTreatmentName = getIncidentForEditOutput.IncidentTreatmentName,
                UserName4 = getIncidentForEditOutput.UserName4,
                OrganizationUnitDisplayName = getIncidentForEditOutput.OrganizationUnitDisplayName,
                IncidentUnsafeConditionName = getIncidentForEditOutput.IncidentUnsafeConditionName,
                IncidentUnsafePeopleName = getIncidentForEditOutput.IncidentUnsafePeopleName,
                IncidentPreventionName = getIncidentForEditOutput.IncidentPreventionName,
                IncidentUserList = await _incidentsAppService.UserListWithDepartment(),
                IncidentIncidentCategoryList = await _incidentsAppService.GetAllIncidentCategoryForTableDropdown(),
                IncidentIncidentSubCategoryList = (id.HasValue ? await _incidentsAppService.GetAllIncidentSubCategoryForTableDropdown((int)getIncidentForEditOutput.Incident.IncidentCategoryId) : await _incidentsAppService.GetAllIncidentSubCategoryForTableDropdown(EventId)),
                IncidentIncidentAnalysisList = await _incidentsAppService.GetAllIncidentAnalysisForTableDropdown(),
                IncidentIncidentTreatmentList = await _incidentsAppService.GetAllIncidentTreatmentForTableDropdown(),
                IncidentOrganizationUnitList = await _incidentsAppService.GetAllOrganizationUnitForTableDropdown(),
                IncidentIncidentUnsafeConditionList = await _incidentsAppService.GetAllIncidentUnsafeConditionForTableDropdown(),
                IncidentIncidentUnsafePeopleList = await _incidentsAppService.GetAllIncidentUnsafePeopleForTableDropdown(),
                IncidentIncidentPreventionList = await _incidentsAppService.GetAllIncidentPreventionForTableDropdown(),
                IncidentWeatherConditionList = await _incidentsAppService.GetAllEnvironmentConditionForTableDropdown(),
                IncidentPossibleCauseList = await _incidentsAppService.GetAllIncidentPossibleCauseForTableDropdown(),
                HarmList = getIncidentForEditOutput.Incident.IncidentHarmData!=null ?getIncidentForEditOutput.Incident.IncidentHarmData.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                UnsafePeopleList = getIncidentForEditOutput.Incident.UnsafePracticeData !=null ? getIncidentForEditOutput.Incident.UnsafePracticeData.Split(',').Select(item => item.Trim().ToString()).ToArray() :null,
                UnsafeConditionList = getIncidentForEditOutput.Incident.UnsafeWorkplaceData != null ?getIncidentForEditOutput.Incident.UnsafeWorkplaceData.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                PreventionList = getIncidentForEditOutput.Incident.PreventionData !=null ? getIncidentForEditOutput.Incident.PreventionData.Split(',').Select(item => item.Trim().ToString()).ToArray() :null,
                PossibleCauseList = getIncidentForEditOutput.Incident.PossibleCause != null ? getIncidentForEditOutput.Incident.PossibleCause.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,

            };

            return View(viewModel);
        }
        [AbpMvcAuthorize(AppPermissions.Pages_Incidents_Create, AppPermissions.Pages_Incidents_Edit)]
        public async Task<ActionResult> AddFile(CreateOrEditIncidentDto1 obj)
        {

            var incident = ObjectMapper.Map<CreateOrEditIncidentDto>(await _incidentsAppService.CreateOrEdit(obj));
            int projectId;
            string category;
            if(obj.IncidentCategoryId==1)
            {
                category = "Accident";
                projectId = (from pf in _projectRepository.GetAll()
                           where pf.Name.Contains("Accident")
                           select pf.Id).FirstOrDefault();
            }
            else if(obj.IncidentCategoryId==2)
            {
                category = "Near Miss";
                projectId = (from pf in _projectRepository.GetAll()
                             where pf.Name.Contains("Near Miss")
                             select pf.Id).FirstOrDefault();
            }
            else
            {
                category = "Observation";
                projectId = (from pf in _projectRepository.GetAll()
                             where pf.Name.Contains("Observation")
                             select pf.Id).FirstOrDefault();
            }

            if (Request.Form.Files.Count > 0)
            {
                foreach (var itm in Request.Form.Files)
                {
                    ProjectFile Pf = new ProjectFile();
                    var file = itm;

                    //Check input
                    if (file == null)
                    {
                        throw new UserFriendlyException(L("File_Empty_Error"));
                    }

                    if (file.Length > 10000000) //10MB
                    {
                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    }

                    var URL = await _incidentsAppService.UploadDocument(file, "Incident/"+category+"/" + incident.AutoCode);

                    Pf.FileExtension = Path.GetExtension(file.FileName);
                    Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL); ;
                    Pf.ContentType = file.ContentType;
                    Pf.FileName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.DocumentName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.FileSize = file.Length;
                    Pf.RecordId = (int)incident.Id; //subfolders.FirstOrDefault().Project.Id;
                    //Pf.DocumentTemplateType = obj.DocumentTemplateType;
                    //Pf.OrganizationUnitId = obj.OrganizationUnitId;
                    //Pf.DocumentCategoryId = obj.DocumentCategoryId;
                    //Pf.DocumentTypeId = obj.DocumentTypeId;
                    Pf.ProjectId = projectId;
                    Pf.OldProjectId = projectId;
                    Pf.Hierarchy = "Incident >"+ category;
                    Pf.ActiveFile = true;
                    Pf.CurrentFile = false;
                    Pf.RetentionType = 1;
                    Pf.ResolutionStatus = 4;
                //    Pf.DocumentNo = obj.DocumentNo;
                    //  Pf.Version = "1";
                    Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Incident;
                    if (AbpSession.TenantId != null)
                    {
                        Pf.TenantId = (int?)AbpSession.TenantId;
                    }
                    await _projectFileRepository.InsertAsync(Pf);
                    await CurrentUnitOfWork.SaveChangesAsync();
                    //byte[] fileBytes;
                    //using (var stream = file.OpenReadStream())
                    //{
                    //    fileBytes = stream.GetAllBytes();
                    //    //long fileSizeibKbs = fileSizeibBytes / 1024;
                    //    //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                    //}
                    //IncidentFile.FileExtension = Path.GetExtension(file.FileName);
                    //IncidentFile.Bytes = fileBytes;
                    //IncidentFile.ContentType = file.ContentType;
                    //IncidentFile.FileName = file.FileName;
                    //IncidentFile.FileSize = file.Length;

                    //await _incidentFilesAppService.CreateOrEdit(IncidentFile);
                }
            }

            return Json(true);
        }
        public async Task<IActionResult> ViewFile(string url, string ext)
        {

            if (ext == ".docx" || ext == ".xlsx" || ext == ".pptx")
            {

                return View(model: url);
            }
            else
            {
                var file = await _incidentsAppService.DownloadDocument(url);

                return File(file.Item1, file.Item2);

            }
        }

        public async Task<IActionResult> DownloadFile(string url)
        {
            var file = await _incidentsAppService.DownloadDocument(url);

            return File(file.Item1, file.Item2);
        }
        public async Task<JsonResult> DeleteFile(string url)
        {
            var file = await _incidentsAppService.DeleteDocument(url);

            return Json(file);
        }

        //public async Task<ActionResult> AddReportFile(List<CreateOrEditIncidentFileDto> obj)
        //{


        //    ///////////////////   Non AjaxBased      /////////////////
        //    //var uniqueFileName = GetUniqueFileName(items.FileUpload.FileName);
        //    //var dir = Path.Combine(_env.ContentRootPath, "Images");
        //    //if (!Directory.Exists(dir))
        //    //{
        //    //    Directory.CreateDirectory(dir);
        //    //}
        //    //var filePath = Path.Combine(dir, uniqueFileName);
        //    //await items.FileUpload.CopyToAsync(new FileStream(filePath, FileMode.Create));




        //    ////////////////////// AjaxBased ///////////////////////////////
        //    var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

        //    string tenant = "Next Level";

        //    if (AbpSession.TenantId != null)
        //    {
        //        tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
        //    }

        //    string filePath = string.Empty;
        //    string DirPath = "/Clients/" + tenant + "/Incident/" + obj.in + "/";
        //    string DirPathWithFileName = string.Empty;
        //    string fileName = string.Empty;
        //    string fileExt = string.Empty;
        //    var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant, "Incident\\" + id);

        //    if (Request.Form.Files.Count > 0)
        //    {
        //        CreateOrEditIncidentFileDto IncidentFile = new CreateOrEditIncidentFileDto();
        //        IncidentFile.IncidentId = (int)id;
        //        // IncidentFile.StatusName = obj.StatusName;
        //        IncidentFile.Status = obj.Status;

        //        var file = Request.Form.Files.First();
        //        var uniqueFileName = GetUniqueFileName(file.FileName);

        //        IncidentFile.FilePath = DirPath + uniqueFileName;
        //        DirPathWithFileName = Path.Combine(DirPath, uniqueFileName);
        //        IncidentFile.FileName = Path.GetFileName(DirPathWithFileName);
        //        IncidentFile.FileExtension = Path.GetExtension(DirPathWithFileName);
        //        if (!Directory.Exists(dir))
        //        {
        //            Directory.CreateDirectory(dir);
        //        }
        //        filePath = Path.Combine(dir, uniqueFileName);
        //        //  fileName = Path.GetFileNameWithoutExtension(file.FileName);
        //        //  fileExt = Path.GetExtension(file.FileName);
        //        await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
        //        IncidentFile.FileSize = (int)new System.IO.FileInfo(filePath).Length;

        //        await _incidentFilesAppService.CreateOrEdit(IncidentFile);
        //    }

        //    return Json(true);
        //}

        public ActionResult GetAttachments(string autoCode, string name)
        {
            //var data = (from caf in _incidentFileRepository.GetAll()
            //            where caf.IncidentId == id
            //            select caf).ToList();
            //Get the images list from repository
            var attachmentsList = new List<AttachmentsModel>();
            //foreach (var itm in data)
            //{
            //    attachmentsList.Add(new AttachmentsModel
            //    {
            //        AttachmentID = itm.Id,
            //        FileName = itm.FileName,
            //        FileSize = itm.FileSize,
            //        FileExtention = itm.FileExtension,
            //        FilePath = itm.FilePath,
            //        Status = itm.Status
            //    });

            //}



            return Json(attachmentsList);
        }


        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }

        public async Task<ActionResult> ViewIncident(int id)
        {
            var getIncidentForViewDto = await _incidentsAppService.GetIncidentForView(id);

            var model = new IncidentViewModel()
            {
                Incident = getIncidentForViewDto.Incident
                ,
                UserName = getIncidentForViewDto.UserName

                ,
                IncidentCategoryCategoryName = getIncidentForViewDto.IncidentCategoryCategoryName

                ,
                IncidentSubCategoryName = getIncidentForViewDto.IncidentSubCategoryName

                ,
                UserName2 = getIncidentForViewDto.UserName2

                ,
                UserName3 = getIncidentForViewDto.UserName3

                ,
                IncidentAnalysisName = getIncidentForViewDto.IncidentAnalysisName

                ,
                IncidentTreatmentName = getIncidentForViewDto.IncidentTreatmentName

                ,
                UserName4 = getIncidentForViewDto.UserName4

                ,
                OrganizationUnitDisplayName = getIncidentForViewDto.OrganizationUnitDisplayName

                ,
                IncidentUnsafeConditionName = getIncidentForViewDto.IncidentUnsafeConditionName

                ,
                IncidentUnsafePeopleName = getIncidentForViewDto.IncidentUnsafePeopleName

                ,
                IncidentPreventionName = getIncidentForViewDto.IncidentPreventionName

            };

            return View(model);
        }

        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            var incidentInjury = ObjectMapper.Map<List<IncidentInjuryDto>>((from ii in _incidentInjuryRepository.GetAll()
                                                                            where ii.IncidentId == id
                                                                            select ii).ToList());
            var FiveId = (from ir in _incidentResponceRepository.GetAll()
                          where ir.IncidentId == id
                          select ir.FiveId).FirstOrDefault();
            GetIncidentFileForEditOutput getIncidentFileForEditOutput;

            if (id.HasValue)
            {
                getIncidentFileForEditOutput = await _incidentFilesAppService.GetIncidentFileForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getIncidentFileForEditOutput = new GetIncidentFileForEditOutput
                {
                    IncidentFile = new CreateOrEditIncidentFileDto()
                };
            }

            var viewModel = new CreateOrEditIncidentFileViewModel()
            {
                IncidentFile = getIncidentFileForEditOutput.IncidentFile,
                IncidentIncidentName = getIncidentFileForEditOutput.IncidentIncidentName,
                IncidentFileIncidentList = await _incidentFilesAppService.GetAllIncidentForTableDropdown(),
                IncidentInjury = incidentInjury,
                FiveId = FiveId,
                IncidentUserList = await _incidentsAppService.UserListWithDepartment(),
            };



            return PartialView("CreateModal", viewModel);
        }

    }
}