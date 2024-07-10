//using System;
//using System.Threading.Tasks;
//using Abp.AspNetCore.Mvc.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using GRC.Web.Areas.App.Models.Incidents;
//using GRC.Web.Controllers;
//using GRC.Authorization;
//using GRC.Inspection;
//using GRC.Inspection.Dtos;
//using Abp.Application.Services.Dto;
//using Abp.Extensions;
//using System.Collections.Generic;
//using GRC.MultiTenancy;
//using GRC.Authorization.Users;
//using Microsoft.Extensions.Hosting;
//using System.IO;
//using Abp.Runtime.Session;
//using System.Linq;
//using Abp.Domain.Repositories;
//using GRC.Web.Areas.App.Models.IncidentFiles;
//using Abp.IO.Extensions;
//using Abp.UI;

//namespace GRC.Web.Areas.App.Controllers
//{
//    [Area("App")]
//    [AbpMvcAuthorize(AppPermissions.Pages_Incidents)]
//    public class IncidentsController : GRCControllerBase
//    {
//        private readonly IIncidentsAppService _incidentsAppService;
//        private readonly UserManager _userManager;
//        private readonly TenantManager _tenantManager;
//        private readonly IHostEnvironment _env;
//        private readonly IIncidentFilesAppService _incidentFilesAppService;
//        private readonly IRepository<IncidentFile> _incidentFileRepository;
//        private readonly IRepository<IncidentInjury> _incidentInjuryRepository;
//        private readonly IRepository<IncidentResponce> _incidentResponceRepository;

//        public IncidentsController(IRepository<IncidentResponce> incidentResponceRepository, IRepository<IncidentInjury> incidentInjuryRepository, IRepository<IncidentFile> incidentFileRepository, IIncidentFilesAppService incidentFilesAppService, TenantManager tenantManager, UserManager userManager, IHostEnvironment env, IIncidentsAppService incidentsAppService)
//        {
//            _incidentsAppService = incidentsAppService;
//            _env = env;
//            _userManager = userManager;
//            _tenantManager = tenantManager;
//            _incidentFilesAppService = incidentFilesAppService;
//            _incidentFileRepository = incidentFileRepository;
//            _incidentInjuryRepository = incidentInjuryRepository;
//            _incidentResponceRepository = incidentResponceRepository;
//        }

//        public ActionResult Index()
//        {
//            var model = new IncidentsViewModel
//            {
//                FilterText = ""
//            };

//            return View(model);
//        }


//        [HttpPost]
//        public async Task<PartialViewResult> Filter()
//        {
//            //ViewBag.SiteDDL = _hseSiteRepository.GetAll()
//            //.Select(site => new HSESubHSECategoryLookupTableDto
//            //{
//            //    Id = site.Id,
//            //    DisplayName = site == null || site.SiteName == null ? "" : site.SiteName.ToString()
//            //}).ToList();

//            //ViewBag.CategoryDDL = _hseCategoryRepository.GetAll()
//            //    .Select(category => new HSESubHSECategoryLookupTableDto
//            //    {
//            //        Id = category.Id,
//            //        DisplayName = category == null || category.Name == null ? "" : category.Name.ToString()
//            //    }).ToList();
//            return PartialView("_Filter");
//        }
//        [HttpPost]
//        public async Task<PartialViewResult> SelectIcon()
//        {

//            return PartialView("_SelectIcon");
//        }

//        [HttpPost]
//        public async Task<ViewComponentResult> GetStatsVC(DateTime? startDate, DateTime? endDate, List<int?> sites, List<int?> categories)
//        {

//            return ViewComponent("IncidentStats", new { startDate = startDate, endDate = endDate, sites = sites, categories = categories });
//        }
//        public ActionResult Setup()
//        {

//            var model = new IncidentsViewModel
//            {
//                FilterText = ""
//            };

//            return View(model);
//        }
//        [AbpMvcAuthorize(AppPermissions.Pages_Incidents_Create, AppPermissions.Pages_Incidents_Edit)]
//        public async Task<ActionResult> CreateOrEdit(int? id, int EventId)
//        {
//            GetIncidentForEditOutput getIncidentForEditOutput;

//            if (id.HasValue)
//            {
//                getIncidentForEditOutput = await _incidentsAppService.GetIncidentForEdit(new EntityDto { Id = (int)id });
//            }
//            else
//            {
//                getIncidentForEditOutput = new GetIncidentForEditOutput
//                {
//                    Incident = new CreateOrEditIncidentDto
//                    {
//                        IncidentCategoryId = EventId,
//                    }
//                };
//                getIncidentForEditOutput.Incident.DueDate = DateTime.Now;
//                getIncidentForEditOutput.Incident.IncidentDate = DateTime.Now;
//            }

//            var viewModel = new CreateOrEditIncidentViewModel()
//            {
//                Incident = getIncidentForEditOutput.Incident,
//                UserName = getIncidentForEditOutput.UserName,
//                IncidentCategoryCategoryName = getIncidentForEditOutput.IncidentCategoryCategoryName,
//                IncidentSubCategoryName = getIncidentForEditOutput.IncidentSubCategoryName,
//                UserName2 = getIncidentForEditOutput.UserName2,
//                UserName3 = getIncidentForEditOutput.UserName3,
//                IncidentAnalysisName = getIncidentForEditOutput.IncidentAnalysisName,
//                IncidentTreatmentName = getIncidentForEditOutput.IncidentTreatmentName,
//                UserName4 = getIncidentForEditOutput.UserName4,
//                OrganizationUnitDisplayName = getIncidentForEditOutput.OrganizationUnitDisplayName,
//                IncidentUnsafeConditionName = getIncidentForEditOutput.IncidentUnsafeConditionName,
//                IncidentUnsafePeopleName = getIncidentForEditOutput.IncidentUnsafePeopleName,
//                IncidentPreventionName = getIncidentForEditOutput.IncidentPreventionName,
//                IncidentUserList = await _incidentsAppService.UserListWithDepartment(),
//                IncidentIncidentCategoryList = await _incidentsAppService.GetAllIncidentCategoryForTableDropdown(),
//                IncidentIncidentSubCategoryList = await _incidentsAppService.GetAllIncidentSubCategoryForTableDropdown(EventId),
//                IncidentIncidentAnalysisList = await _incidentsAppService.GetAllIncidentAnalysisForTableDropdown(),
//                IncidentIncidentTreatmentList = await _incidentsAppService.GetAllIncidentTreatmentForTableDropdown(),
//                IncidentOrganizationUnitList = await _incidentsAppService.GetAllOrganizationUnitForTableDropdown(),
//                IncidentIncidentUnsafeConditionList = await _incidentsAppService.GetAllIncidentUnsafeConditionForTableDropdown(),
//                IncidentIncidentUnsafePeopleList = await _incidentsAppService.GetAllIncidentUnsafePeopleForTableDropdown(),
//                IncidentIncidentPreventionList = await _incidentsAppService.GetAllIncidentPreventionForTableDropdown(),
//                IncidentWeatherConditionList = await _incidentsAppService.GetAllEnvironmentConditionForTableDropdown(),

//            };

//            return View(viewModel);
//        }
//        [AbpMvcAuthorize(AppPermissions.Pages_Incidents_Create, AppPermissions.Pages_Incidents_Edit)]
//        public async Task<ActionResult> AddFile(CreateOrEditIncidentDto obj)
//        {


//            ///////////////////   Non AjaxBased      /////////////////
//            //var uniqueFileName = GetUniqueFileName(items.FileUpload.FileName);
//            //var dir = Path.Combine(_env.ContentRootPath, "Images");
//            //if (!Directory.Exists(dir))
//            //{
//            //    Directory.CreateDirectory(dir);
//            //}
//            //var filePath = Path.Combine(dir, uniqueFileName);
//            //await items.FileUpload.CopyToAsync(new FileStream(filePath, FileMode.Create));


//            var id = await _incidentsAppService.CreateOrEdit(obj);




//            if (Request.Form.Files.Count > 0)
//            {
//                foreach (var itm in Request.Form.Files)
//                {
//                    CreateOrEditIncidentFileDto IncidentFile = new CreateOrEditIncidentFileDto();
//                    IncidentFile.IncidentId = (int)id;
//                    var file = itm;

//                    //Check input
//                    if (file == null)
//                    {
//                        throw new UserFriendlyException(L("File_Empty_Error"));
//                    }

//                    if (file.Length > 10000000) //10MB
//                    {
//                        throw new UserFriendlyException(L("File_SizeLimit_Error"));
//                    }

//                    byte[] fileBytes;
//                    using (var stream = file.OpenReadStream())
//                    {
//                        fileBytes = stream.GetAllBytes();
//                        //long fileSizeibKbs = fileSizeibBytes / 1024;
//                        //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
//                    }
//                    IncidentFile.FileExtension = Path.GetExtension(file.FileName);
//                    IncidentFile.Bytes = fileBytes;
//                    IncidentFile.ContentType = file.ContentType;
//                    IncidentFile.FileName = file.FileName;
//                    IncidentFile.FileSize = file.Length;

//                    await _incidentFilesAppService.CreateOrEdit(IncidentFile);
//                }
//            }

//            return Json(true);
//        }


//        //public async Task<ActionResult> AddReportFile(List<CreateOrEditIncidentFileDto> obj)
//        //{


//        //    ///////////////////   Non AjaxBased      /////////////////
//        //    //var uniqueFileName = GetUniqueFileName(items.FileUpload.FileName);
//        //    //var dir = Path.Combine(_env.ContentRootPath, "Images");
//        //    //if (!Directory.Exists(dir))
//        //    //{
//        //    //    Directory.CreateDirectory(dir);
//        //    //}
//        //    //var filePath = Path.Combine(dir, uniqueFileName);
//        //    //await items.FileUpload.CopyToAsync(new FileStream(filePath, FileMode.Create));




//        //    ////////////////////// AjaxBased ///////////////////////////////
//        //    var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

//        //    string tenant = "Next Level";

//        //    if (AbpSession.TenantId != null)
//        //    {
//        //        tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
//        //    }

//        //    string filePath = string.Empty;
//        //    string DirPath = "/Clients/" + tenant + "/Incident/" + obj.in + "/";
//        //    string DirPathWithFileName = string.Empty;
//        //    string fileName = string.Empty;
//        //    string fileExt = string.Empty;
//        //    var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant, "Incident\\" + id);

//        //    if (Request.Form.Files.Count > 0)
//        //    {
//        //        CreateOrEditIncidentFileDto IncidentFile = new CreateOrEditIncidentFileDto();
//        //        IncidentFile.IncidentId = (int)id;
//        //        // IncidentFile.StatusName = obj.StatusName;
//        //        IncidentFile.Status = obj.Status;

//        //        var file = Request.Form.Files.First();
//        //        var uniqueFileName = GetUniqueFileName(file.FileName);

//        //        IncidentFile.FilePath = DirPath + uniqueFileName;
//        //        DirPathWithFileName = Path.Combine(DirPath, uniqueFileName);
//        //        IncidentFile.FileName = Path.GetFileName(DirPathWithFileName);
//        //        IncidentFile.FileExtension = Path.GetExtension(DirPathWithFileName);
//        //        if (!Directory.Exists(dir))
//        //        {
//        //            Directory.CreateDirectory(dir);
//        //        }
//        //        filePath = Path.Combine(dir, uniqueFileName);
//        //        //  fileName = Path.GetFileNameWithoutExtension(file.FileName);
//        //        //  fileExt = Path.GetExtension(file.FileName);
//        //        await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
//        //        IncidentFile.FileSize = (int)new System.IO.FileInfo(filePath).Length;

//        //        await _incidentFilesAppService.CreateOrEdit(IncidentFile);
//        //    }

//        //    return Json(true);
//        //}

//        public ActionResult GetAttachments(int? id)
//        {
//            var data = (from caf in _incidentFileRepository.GetAll()
//                        where caf.IncidentId == id
//                        select caf).ToList();
//            //Get the images list from repository
//            var attachmentsList = new List<AttachmentsModel>();
//            foreach (var itm in data)
//            {
//                attachmentsList.Add(new AttachmentsModel
//                {
//                    AttachmentID = itm.Id,
//                    FileName = itm.FileName,
//                    FileSize = itm.FileSize,
//                    FileExtention = itm.FileExtension,
//                    FilePath = itm.FilePath,
//                    Status = itm.Status
//                });

//            }



//            return Json(attachmentsList);
//        }


//        private string GetUniqueFileName(string fileName)
//        {
//            fileName = Path.GetFileName(fileName);
//            return Path.GetFileNameWithoutExtension(fileName)
//                   + "_"
//                   + Guid.NewGuid().ToString().Substring(0, 4)
//                   + Path.GetExtension(fileName);
//        }

//        public async Task<ActionResult> ViewIncident(int id)
//        {
//            var getIncidentForViewDto = await _incidentsAppService.GetIncidentForView(id);

//            var model = new IncidentViewModel()
//            {
//                Incident = getIncidentForViewDto.Incident
//                ,
//                UserName = getIncidentForViewDto.UserName

//                ,
//                IncidentCategoryCategoryName = getIncidentForViewDto.IncidentCategoryCategoryName

//                ,
//                IncidentSubCategoryName = getIncidentForViewDto.IncidentSubCategoryName

//                ,
//                UserName2 = getIncidentForViewDto.UserName2

//                ,
//                UserName3 = getIncidentForViewDto.UserName3

//                ,
//                IncidentAnalysisName = getIncidentForViewDto.IncidentAnalysisName

//                ,
//                IncidentTreatmentName = getIncidentForViewDto.IncidentTreatmentName

//                ,
//                UserName4 = getIncidentForViewDto.UserName4

//                ,
//                OrganizationUnitDisplayName = getIncidentForViewDto.OrganizationUnitDisplayName

//                ,
//                IncidentUnsafeConditionName = getIncidentForViewDto.IncidentUnsafeConditionName

//                ,
//                IncidentUnsafePeopleName = getIncidentForViewDto.IncidentUnsafePeopleName

//                ,
//                IncidentPreventionName = getIncidentForViewDto.IncidentPreventionName

//            };

//            return View(model);
//        }

//        public async Task<PartialViewResult> CreateOrEditModal(int? id)
//        {
//            var incidentInjury = ObjectMapper.Map<List<IncidentInjuryDto>>((from ii in _incidentInjuryRepository.GetAll()
//                                                                            where ii.IncidentId == id
//                                                                            select ii).ToList());
//            var FiveId = (from ir in _incidentResponceRepository.GetAll()
//                          where ir.IncidentId == id
//                          select ir.FiveId).FirstOrDefault();
//            GetIncidentFileForEditOutput getIncidentFileForEditOutput;

//            if (id.HasValue)
//            {
//                getIncidentFileForEditOutput = await _incidentFilesAppService.GetIncidentFileForEdit(new EntityDto { Id = (int)id });
//            }
//            else
//            {
//                getIncidentFileForEditOutput = new GetIncidentFileForEditOutput
//                {
//                    IncidentFile = new CreateOrEditIncidentFileDto()
//                };
//            }

//            var viewModel = new CreateOrEditIncidentFileViewModel()
//            {
//                IncidentFile = getIncidentFileForEditOutput.IncidentFile,
//                IncidentIncidentName = getIncidentFileForEditOutput.IncidentIncidentName,
//                IncidentFileIncidentList = await _incidentFilesAppService.GetAllIncidentForTableDropdown(),
//                IncidentInjury = incidentInjury,
//                FiveId = FiveId,
//                IncidentUserList = await _incidentsAppService.UserListWithDepartment(),
//            };



//            return PartialView("CreateModal", viewModel);
//        }

//    }
//}