using Abp.Application.Services.Dto;
using Abp.AspNetCore.Mvc.Authorization;
using Abp.Domain.Repositories;
using Abp.Extensions;
using Abp.IO.Extensions;
using Abp.Organizations;
using Abp.Runtime.Security;
using Abp.Runtime.Session;
using Abp.Timing;
using Abp.UI;
using Abp.Web.Models;
using Azure;
using Azure.AI.OpenAI;
using Azure.Core.GeoJson;
using Azure.Maps.Rendering;
using DevExpress.DashboardWeb;
using DevExpress.Map.Native;
using DevExpress.Office;
using DevExpress.Office.Utils;
using DevExpress.XtraReports.UI;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using GRC.Authorization;
using GRC.Authorization.Users;
using GRC.Authorization.Users.Dto;
using GRC.Configuration;
using GRC.FileStorage;
using GRC.Inspection;
using GRC.Inspection.Dtos;
using GRC.MRM;
using GRC.MultiTenancy;
using GRC.Organizations.Dto;
using GRC.Web.Areas.App.Models.IncidentFiles;
using GRC.Web.Areas.App.Models.Incidents;
using GRC.Web.Areas.App.PredefinedReports;
using GRC.Web.Controllers;
using GRC.WorkManagement;
using GRC.WorkManagement.Dtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.WindowsAzure.Storage.Blob;
using Newtonsoft.Json;
using NPOI.HPSF;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using UglyToad.PdfPig.Filters;
using static Abp.Zero.Configuration.AbpZeroSettingNames;
using static GRC.Web.Areas.App.Views.InternalAuditSchedules.Components.AuditStats.AuditStatsViewComponent;
namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_Incidents)]
    public class IncidentsController : GRCControllerBase
    {
        private static readonly string staticMapUrl = "https://atlas.microsoft.com/map/static/png";
        private readonly MapsRenderingClient _mapsRenderingClient;
        private readonly IIncidentsAppService _incidentsAppService;
        private readonly UserManager _userManager;
        private readonly TenantManager _tenantManager;
        private readonly IHostEnvironment _env;
        private readonly IIncidentFilesAppService _incidentFilesAppService;
        private readonly IRepository<IncidentFile> _incidentFileRepository;
        private readonly IRepository<IncidentInjury> _incidentInjuryRepository;
        private readonly IRepository<IncidentResponce> _incidentResponceRepository;
        private readonly IRepository<GRC.WorkManagement.Project> _projectRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IConfigurationRoot _appConfiguration;
        private readonly IRepository<IncidentCollaboration> _incidentCollaborationRepository;
        private readonly IRepository<OrganizationUnit, long> _lookup_organizationUnitRepository;
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly IAbpSession _session;
        private static readonly string subscriptionKey = "FjWU5dH8tg862xUMYOkiRpH7cceIy1XnV0lJFq0PC8AyTuy7R6l3JQQJ99AKAC5RqLJROXZFAAAgAZMP2FNA";
        private static readonly string baseUrl = "https://atlas.microsoft.com/map/static/png";
        private readonly IBlobMethods _blobMethods;
        private readonly IManagementReviewsAppService _managementReviewsAppService;
        private readonly IIncidentVehiclesAppService _incidentVehiclesAppService;

        public IncidentsController(IBlobMethods blobMethods,IAbpSession session, IHttpContextAccessor contextAccessor,IRepository<OrganizationUnit, long> lookup_organizationUnitRepository, IRepository<IncidentCollaboration> incidentCollaborationRepository, IAppConfigurationAccessor configurationAccessor, IRepository<ProjectFile> projectFileRepository, IRepository<GRC.WorkManagement.Project> projectRepository, IRepository<IncidentResponce> incidentResponceRepository, IRepository<IncidentInjury> incidentInjuryRepository, IRepository<IncidentFile> incidentFileRepository, IIncidentFilesAppService incidentFilesAppService, TenantManager tenantManager, UserManager userManager, IHostEnvironment env, IIncidentsAppService incidentsAppService, IManagementReviewsAppService managementReviewsAppService, IIncidentVehiclesAppService incidentVehiclesAppService)
        {
            _lookup_organizationUnitRepository = lookup_organizationUnitRepository;
            _projectFileRepository = projectFileRepository;
            _projectRepository = projectRepository;
            _contextAccessor = contextAccessor;
            _session = session;
            _incidentsAppService = incidentsAppService;
            _env = env;
            _userManager = userManager;
            _tenantManager = tenantManager;
            _incidentFilesAppService = incidentFilesAppService;
            _incidentFileRepository = incidentFileRepository;
            _incidentInjuryRepository = incidentInjuryRepository;
            _incidentResponceRepository = incidentResponceRepository;
            _appConfiguration = configurationAccessor.Configuration;
            _incidentCollaborationRepository = incidentCollaborationRepository;
            var credential = new AzureKeyCredential("FjWU5dH8tg862xUMYOkiRpH7cceIy1XnV0lJFq0PC8AyTuy7R6l3JQQJ99AKAC5RqLJROXZFAAAgAZMP2FNA"); 
            _mapsRenderingClient = new MapsRenderingClient(credential);
            _httpClient = new HttpClient();
            _blobMethods = blobMethods;
            _managementReviewsAppService = managementReviewsAppService;
            _incidentVehiclesAppService = incidentVehiclesAppService;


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
                ViewBag.Selected = await _incidentsAppService.GetSelectedUserForDM((int)id);

                //var todo = (from td in _todolistRepository.GetAll()
                //            where td.MasterRecordId == id && td.ModuleId == Convert.ToInt32(ModuleStatusNames.ChatModuleName.Document)
                //            select td.AssignedTo).ToList();
                Selected Selected = new Selected();

                Selected.SelectedIds = new List<long?>();

                ViewBag.val = null;
                ViewBag.Id = id;

                if (ViewBag.Selected.Count == 0)
                {

                    var MemberedReviewer = (from o in _incidentCollaborationRepository.GetAllList()
                                            where o.IncidentId == id
                                            select (long?)o.UserId).ToList();
                    if (MemberedReviewer.Count != 0)
                    {
                        Selected.SelectedIds.AddRange(MemberedReviewer);
                    }
                }
            }
            else
            {
              //  await _incidentsAppService.MakeFolder();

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
                MyFiles = getIncidentForEditOutput.MyFiles,
                Involved = getIncidentForEditOutput.Involved,
                Approver = getIncidentForEditOutput.Approver,
                Incident = getIncidentForEditOutput.Incident,
                UserName = getIncidentForEditOutput.UserName,
                PeopleEvidence = getIncidentForEditOutput.PeopleEvidence,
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
                HarmList = getIncidentForEditOutput.Incident.IncidentHarmData != null ? getIncidentForEditOutput.Incident.IncidentHarmData.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                UnsafePeopleList = getIncidentForEditOutput.Incident.UnsafePracticeData != null ? getIncidentForEditOutput.Incident.UnsafePracticeData.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                UnsafeConditionList = getIncidentForEditOutput.Incident.UnsafeWorkplaceData != null ? getIncidentForEditOutput.Incident.UnsafeWorkplaceData.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                PreventionList = getIncidentForEditOutput.Incident.PreventionData != null ? getIncidentForEditOutput.Incident.PreventionData.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                PossibleCauseList = getIncidentForEditOutput.Incident.PossibleCause != null ? getIncidentForEditOutput.Incident.PossibleCause.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                IncidentUserReportList = await _incidentsAppService.GetAllUserForTableDropdown(),
                IncidentNotifiedNameList = getIncidentForEditOutput.Incident.IncidentNotifiedName != null ? getIncidentForEditOutput.Incident.IncidentNotifiedName.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                IncidentWitnessNameList = getIncidentForEditOutput.Incident.IncidentWitnessName != null ? getIncidentForEditOutput.Incident.IncidentWitnessName.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                WhoNoifiedList = getIncidentForEditOutput.Incident.WhoNoified != null ? getIncidentForEditOutput.Incident.WhoNoified.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                ObservationInvolvedList = getIncidentForEditOutput.Incident.ObservationInvolved != null ? getIncidentForEditOutput.Incident.ObservationInvolved.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                ObservationWintnessList = getIncidentForEditOutput.Incident.ObservationWintnessName != null ? getIncidentForEditOutput.Incident.ObservationWintnessName.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,
                ObservationCommunicatedToList = getIncidentForEditOutput.Incident.ObservationCommunicatedTo != null ? getIncidentForEditOutput.Incident.ObservationCommunicatedTo.Split(',').Select(item => item.Trim().ToString()).ToArray() : null,

            };

            return View(viewModel);
        }

        public async Task<ActionResult> Dashboard()
        {
            HttpContext.Session.SetString("PageName", "Incident");
            string workingModeString = Request.Query["mode"];
            var workingMode = !string.IsNullOrEmpty(workingModeString) && workingModeString == "designer" ? WorkingMode.Designer : WorkingMode.Viewer;
            var dataSourceStorage = new CustomDataSourceStorage(_contextAccessor, _session);
            // Reinitialize or update your data source here  
            DashboardConfigurator.Default.SetDataSourceStorage(dataSourceStorage);
            return View(workingMode);
        }

        public IFormFile ConvertByteArrayToFormFile(byte[] fileBytes, string fileName, string contentType)
        {
            if (fileBytes == null || string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(contentType))
            {
                throw new ArgumentException("Invalid arguments provided");
            }

            using (var stream = new MemoryStream(fileBytes))
            {
                IFormFile formFile = new FormFile(stream, 0, fileBytes.Length, "file", fileName)
                {
                    Headers = new HeaderDictionary(),
                    ContentType = contentType
                };

                return formFile;
            }
        }
            [AbpMvcAuthorize(AppPermissions.Pages_Incidents_Create, AppPermissions.Pages_Incidents_Edit)]
        public async Task<ActionResult> AddFile(CreateOrEditIncidentDto1 obj)
        {

            var incident = ObjectMapper.Map<CreateOrEditIncidentDto>(await _incidentsAppService.CreateOrEdit(obj));
            int projectId;
            string category;
            var ou = _lookup_organizationUnitRepository.FirstOrDefault(c => c.Id == obj.OrganizationUnitId);
            var projectOU = (from pf in _projectRepository.GetAll()
                             where pf.OrganizationUnitId == obj.OrganizationUnitId
                             select pf).FirstOrDefault();
            projectId = await _incidentsAppService.MakeFolder(projectOU.Id);


            if (obj.IncidentCategoryId == 1)
            {
                category = "Accident";
               
            }
            else if (obj.IncidentCategoryId == 2)
            {
                category = "Near Miss";
                
            }
            else
            {
                category = "Observation";
               
            }

            if (!obj.Id.HasValue)
            {
                double latitude = Convert.ToDouble(obj.Latitude);  // Example latitude  
                double longitude = Convert.ToDouble(obj.Longitude); // Example longitude  
                                                                    // GetStaticMapImage(longitude, latitude, category,incident.AutoCode,incident.Id,projectId);
                var centerCoordinate = new GeoPosition(longitude, latitude); // Longitude, Latitude  

                // Optionally, define image pushpins and paths (empty lists for this example)  
                var pushpinPosition = new PushpinPosition(longitude, latitude);
                var imagePushpinStyles = new List<ImagePushpinStyle>
        {
            new ImagePushpinStyle(new List<PushpinPosition> { pushpinPosition })
        };
                var imagePathStyles = new List<ImagePathStyle>
        {
            new ImagePathStyle(new List<GeoPosition>
            {
                new GeoPosition(longitude - 0.01, latitude - 0.01), // Point A  
                new GeoPosition(longitude + 0.01, latitude + 0.01)  // Point B  
            })
        }; var container = await _blobMethods.SetUpContainer();

                // Set up the options for the static image  
                var options = new GetMapStaticImageOptions(centerCoordinate, 800, 600, imagePushpinStyles, imagePathStyles)
                {
                    ZoomLevel = 15,
                    Language = RenderingLanguage.EnglishUsa,
                    LocalizedMapView = Azure.Maps.LocalizedMapView.Unified
                };

                // Get the static map image  
                Response<Stream> response = _mapsRenderingClient.GetMapStaticImage(options);
                using (var memoryStream = new MemoryStream())
                {
                    response.Value.CopyTo(memoryStream);

                    string fileName = "Incident/" + category + "/" + incident.AutoCode + "/" + "map.png";
                    string contentType = "image/png";

                    //    IFormFile formFile = ConvertByteArrayToFormFile(memoryStream.ToArray(), fileName, contentType);

                    ProjectFile Pf = new ProjectFile();
                    //var file = formFile;

                    ////Check input
                    //if (file == null)
                    //{
                    //    throw new UserFriendlyException(L("File_Empty_Error"));
                    //}

                    //if (file.Length > 10000000) //10MB
                    //{
                    //    throw new UserFriendlyException(L("File_SizeLimit_Error"));
                    //}
                    var DisplayString = L("DocumentUploadedBy", _userManager.GetUserById((long)_session.UserId).FullName, Clock.Now.ToLocalTime().ToString("ddd d MMM yyyy H:mm"));

                    var metaData = new Dictionary<string, string>();
                    metaData.Add("MediaType", contentType);
                    metaData.Add("TenantId", _session.TenantId.ToString());
                    metaData.Add("UserId", _session.UserId.ToString());
                    metaData.Add("DisplayString", DisplayString);
                    metaData.Add("DocumentFolder", "Incident/" + category + "/" +incident.AutoCode);
                    byte[] fileData = memoryStream.ToArray();
                    long fileSizeInBytes = fileData.Length;
                    var blob = await _blobMethods.UploadFromByteArray(memoryStream.ToArray(), fileName, contentType, metaData, "no-cache");

                    // Get a reference to a blob  
                    CloudBlockBlob blockBlob = container.GetBlockBlobReference(fileName);
                    var URL = blob.Uri.ToString();
                    //_blobMethods.UploadFromByteArray(memoryStream.ToArray(), "Incident/" + category + "/" + AutoCode);
                    //      var URL = await _incidentsAppService.UploadDocument(file, "Incident/" + category + "/" + AutoCode);

                    Pf.FileExtension = Path.GetExtension(".png");
                    Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL); ;
                    Pf.ContentType = contentType;
                    Pf.FileName = Path.GetFileNameWithoutExtension("map.png");
                    Pf.DocumentName = Path.GetFileNameWithoutExtension("map.png");
                    Pf.FileSize = fileSizeInBytes;
                    Pf.RecordId = (int)incident.Id; //subfolders.FirstOrDefault().Project.Id;
                                                    //Pf.DocumentTemplateType = obj.DocumentTemplateType;
                                                    //Pf.OrganizationUnitId = obj.OrganizationUnitId;
                                                    //Pf.DocumentCategoryId = obj.DocumentCategoryId;
                                                    //Pf.DocumentTypeId = obj.DocumentTypeId;
                    Pf.ProjectId = projectId;
                    Pf.OldProjectId = projectId;
                    Pf.Hierarchy = "Incident >" + category;
                    Pf.ActiveFile = true;
                    Pf.CurrentFile = false;
                    Pf.RetentionType = 1;
                    Pf.ResolutionStatus = 4;
                    //    Pf.DocumentNo = obj.DocumentNo;
                    //  Pf.Version = "1";
                    Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Incident;
                    if (_session.TenantId != null)
                    {
                        Pf.TenantId = (int?)_session.TenantId;
                    }
                    await _projectFileRepository.InsertAsync(Pf);
                    await CurrentUnitOfWork.SaveChangesAsync();
                }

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

                    var URL = await _incidentsAppService.UploadDocument(file, "Incident/" + category + "/" + incident.AutoCode);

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
                    Pf.Hierarchy = "Incident >" + category;
                    Pf.ActiveFile = true;
                    Pf.CurrentFile = false;
                    Pf.RetentionType = 1;
                    Pf.ResolutionStatus = 4;
                    //    Pf.DocumentNo = obj.DocumentNo;
                    //  Pf.Version = "1";
                    Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Incident;
                    if (_session.TenantId != null)
                    {
                        Pf.TenantId = (int?)_session.TenantId;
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


        //public async Task GetStaticMapImage(double longitude, double latitude,string category, string AutoCode,int? id,int? projectId)
        //{
        //    var centerCoordinate = new GeoPosition(longitude, latitude); // Longitude, Latitude  

        //    // Optionally, define image pushpins and paths (empty lists for this example)  
        //    var imagePushpinStyles = new List<ImagePushpinStyle>();
        //    var imagePathStyles = new List<ImagePathStyle>();
        //    var container = await _blobMethods.SetUpContainer();

        //    // Set up the options for the static image  
        //    var options = new GetMapStaticImageOptions(centerCoordinate, 800, 600, imagePushpinStyles, imagePathStyles)
        //    {
        //        ZoomLevel = 10,
        //        Language = RenderingLanguage.EnglishUsa,
        //        LocalizedMapView = Azure.Maps.LocalizedMapView.Unified
        //    };

        //    // Get the static map image  
        //    Response<Stream> response =  _mapsRenderingClient.GetMapStaticImage(options);
        //    using (var memoryStream = new MemoryStream())
        //    { 
        //        response.Value.CopyTo(memoryStream);

        //        string fileName = "Incident/" + category + "/"+ "map.png";
        //        string contentType = "image/png";

        //    //    IFormFile formFile = ConvertByteArrayToFormFile(memoryStream.ToArray(), fileName, contentType);

        //        ProjectFile Pf = new ProjectFile();
        //        //var file = formFile;

        //        ////Check input
        //        //if (file == null)
        //        //{
        //        //    throw new UserFriendlyException(L("File_Empty_Error"));
        //        //}

        //        //if (file.Length > 10000000) //10MB
        //        //{
        //        //    throw new UserFriendlyException(L("File_SizeLimit_Error"));
        //        //}
        //        var DisplayString = L("DocumentUploadedBy", _userManager.GetUserById((long)_session.UserId).FullName, Clock.Now.ToLocalTime().ToString("ddd d MMM yyyy H:mm"));

        //        var metaData = new Dictionary<string, string>();
        //        metaData.Add("MediaType", contentType);
        //        metaData.Add("TenantId", _session.TenantId.ToString());
        //        metaData.Add("UserId", _session.UserId.ToString());
        //        metaData.Add("DisplayString", DisplayString);
        //        metaData.Add("DocumentFolder", "Incident/" + category + "/");
        //        byte[] fileData = memoryStream.ToArray();
        //        long fileSizeInBytes = fileData.Length;
        //        var blob = await _blobMethods.UploadFromByteArray(memoryStream.ToArray(), fileName, contentType, metaData, "no-cache");

        //        // Get a reference to a blob  
        //        CloudBlockBlob blockBlob = container.GetBlockBlobReference(fileName);
        //        var URL = blob.Uri.ToString();
        //        //_blobMethods.UploadFromByteArray(memoryStream.ToArray(), "Incident/" + category + "/" + AutoCode);
        //  //      var URL = await _incidentsAppService.UploadDocument(file, "Incident/" + category + "/" + AutoCode);

        //        Pf.FileExtension = Path.GetExtension(".png");
        //        Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL); ;
        //        Pf.ContentType = contentType;
        //        Pf.FileName = Path.GetFileNameWithoutExtension("map.png");
        //        Pf.DocumentName = Path.GetFileNameWithoutExtension("map.png");
        //        Pf.FileSize = fileSizeInBytes;
        //        Pf.RecordId = (int)id; //subfolders.FirstOrDefault().Project.Id;
        //                                        //Pf.DocumentTemplateType = obj.DocumentTemplateType;
        //                                        //Pf.OrganizationUnitId = obj.OrganizationUnitId;
        //                                        //Pf.DocumentCategoryId = obj.DocumentCategoryId;
        //                                        //Pf.DocumentTypeId = obj.DocumentTypeId;
        //        Pf.ProjectId = projectId;
        //        Pf.OldProjectId = projectId;
        //        Pf.Hierarchy = "Incident >" + category;
        //        Pf.ActiveFile = true;
        //        Pf.CurrentFile = false;
        //        Pf.RetentionType = 1;
        //        Pf.ResolutionStatus = 4;
        //        //    Pf.DocumentNo = obj.DocumentNo;
        //        //  Pf.Version = "1";
        //        Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Incident;
        //        if (_session.TenantId != null)
        //        {
        //            Pf.TenantId = (int?)_session.TenantId;
        //        }
        //        await _projectFileRepository.InsertAsync(Pf);
        //        await CurrentUnitOfWork.SaveChangesAsync();
        //    }
        //}

        [HttpPost]
        public async Task<IActionResult> Search(string query) 
        { 
            var url = $"https://atlas.microsoft.com/search/fuzzy/json?api-version=1.0&subscription-key={"FjWU5dH8tg862xUMYOkiRpH7cceIy1XnV0lJFq0PC8AyTuy7R6l3JQQJ99AKAC5RqLJROXZFAAAgAZMP2FNA"}&query={query}";
            var response = await _httpClient.GetStringAsync(url); 
            var jsonDoc = JsonDocument.Parse(response);
            var results = new List<SearchResult>();
            foreach (var result in jsonDoc.RootElement.GetProperty("results").EnumerateArray())
            {
                results.Add(new SearchResult
                {
                    Name = result.GetProperty("poi").GetProperty("name").GetString(),
                    Address = result.GetProperty("address").GetProperty("freeformAddress").GetString(),
                    Latitude = result.GetProperty("position").GetProperty("lat").GetDouble(), 
                    Longitude = result.GetProperty("position").GetProperty("lon").GetDouble(), 
                }); 
            }
            return Json(results);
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
        public async Task<JsonResult> ShowHideClosure(int? id)
        {
            var ShowHideClosure = await _incidentsAppService.ShowHideClosure(id);

            return Json(ShowHideClosure);
        }


        [HttpPost]
        public async Task<JsonResult> GetAIData(string Notes, bool IsGrammer)
        {
            //var api = new OpenAIClient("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", null);
            string endpoint = _appConfiguration["AzureOpenAI:EndPoint"];
            string key = _appConfiguration["AzureOpenAI:Key"];
            AzureOpenAIClient azureClient = null;

            try
            {
                azureClient = new AzureOpenAIClient(new Uri(endpoint), new AzureKeyCredential(key));
            }
            catch (Exception ex)
            {

            }
            ChatClient chatClient = azureClient.GetChatClient("MyNextLevelAIDeployment");

            if (IsGrammer)
            {

                ChatMessage[] messages =
           {
              // new SystemChatMessage("You are a helpful assistant that helps describe images."),
                new UserChatMessage("Fix all spelling and grammatical errors and rewrite the following in more professional manner: " + StripHTML(Notes))
                };
                //var options = new ChatCompletionOptions()
                //{
                //    MaxTokens = 2048,
                //};

                ChatCompletion completion = chatClient.CompleteChat(messages);
                // System messages represent instructions or other guidance about how the assistant should behave
                //new SystemChatMessage("You are a helpful assistant that talks like a pirate."),
                //// User messages represent user input, whether historical or the most recen tinput
                //new UserChatMessage("Hi, can you help me?"),
                //// Assistant messages in a request represent conversation history for responses
                //new AssistantChatMessage("Arrr! Of course, me hearty! What can I do for ye?"),



                var result = completion.Content[0].Text;
                return Json(result);


            }
            else
            {


                ChatCompletion completion = chatClient.CompleteChat(
                              // System messages represent instructions or other guidance about how the assistant should behave
                              //new SystemChatMessage("You are a helpful assistant that talks like a pirate."),
                              //// User messages represent user input, whether historical or the most recen tinput
                              //new UserChatMessage("Hi, can you help me?"),
                              //// Assistant messages in a request represent conversation history for responses
                              //new AssistantChatMessage("Arrr! Of course, me hearty! What can I do for ye?"),
                              new UserChatMessage("Fix the Grammatical errors in the following:: " + StripHTML(Notes) + ". Do not write anything before and after this.")

                          );


                var result = completion.Content[0].Text;
                return Json(result);




            }
        }
        public static string StripHTML(string input)
        {
            return Regex.Replace(input, "<.*?>", String.Empty);
        }

        public async Task<PartialViewResult> UpdateApprovalSection(int id)
        { 
        ViewBag.Selected = await _incidentsAppService.GetSelectedUserForDM((int) id);

        //var todo = (from td in _todolistRepository.GetAll()
        //            where td.MasterRecordId == id && td.ModuleId == Convert.ToInt32(ModuleStatusNames.ChatModuleName.Document)
        //            select td.AssignedTo).ToList();
        Selected Selected = new Selected();

        Selected.SelectedIds = new List<long?>();

                ViewBag.val = null;
                ViewBag.Id = id;

            if (ViewBag.Selected.Count == 0)
            {

                var MemberedReviewer = (from o in _incidentCollaborationRepository.GetAllList()
                                        where o.IncidentId == id
                                        select (long?)o.UserId).ToList();
                if (MemberedReviewer.Count != 0)
                {
                    Selected.SelectedIds.AddRange(MemberedReviewer);
                }
            }
            return PartialView("_UpdateApprovalSection", Selected);

        }


        public async Task<PartialViewResult> SendTask(int id, string title, string description)
        {
            ViewBag.UserList = await _incidentsAppService.UserListWithDepartment();
            ViewBag.Selected = await _incidentsAppService.GetSelectedUserForDM(id);

            //var todo = (from td in _todolistRepository.GetAll()
            //            where td.MasterRecordId == id && td.ModuleId == Convert.ToInt32(ModuleStatusNames.ChatModuleName.Document)
            //            select td.AssignedTo).ToList();
            Selected Selected = new Selected();

            Selected.SelectedIds = new List<long?>();

            ViewBag.val = null;
            ViewBag.Id = id;

            if (ViewBag.Selected.Count == 0)
            {

                var MemberedReviewer = (from o in _incidentCollaborationRepository.GetAllList()
                                        where o.IncidentId == id
                                        select (long?)o.UserId).ToList();
                if (MemberedReviewer.Count != 0)
                {
                    Selected.SelectedIds.AddRange(MemberedReviewer);
                }
            }
            //else
            //{
            //    ViewBag.val = new[] { string.Join(",", todo) };

            //}
            ViewBag.Id = id;
            ViewBag.Title = "Incident Id - (" + title + ")";
            ViewBag.Description = title + " is ready for your review.Click on the button to view the document and acknowledge by clicking the checkbox";
            //if (ViewBag.val == null)
            //{
            //    ViewBag.Users = new MultiSelectList(ViewBag.UserList, "Id", "DisplayName");
            //}
            //else
            //{
            //    ViewBag.Users = new MultiSelectList(ViewBag.UserList, "Id", "DisplayName", ViewBag.val);

            //}

            return PartialView("_SendTask", Selected);

        }


        public async Task<PartialViewResult> UpdateUserPanel(int? id)
        {
            var UserList = await _incidentsAppService.GetIncidentUsers(id);
           

            return PartialView("_UpdateUserPanel", UserList);

        }


        [HttpPost]
        public async Task<ActionResult> UploadFile(IFormCollection form)
        {

            var Id = Convert.ToInt32(form["id"]);
            var IncidentCategoryId = Convert.ToInt32(form["incidentCategoryId"]);
            var OrganizationUnitId = Convert.ToInt32(form["organizationUnitId"]);
            var AutoCode = form["autoCode"];

            //var getIncidentForViewDto = await _incidentsAppService.GetIncidentForView(Id);


            int projectId;
            string category;
            if (IncidentCategoryId == 1)
            {
                category = "Accident";
                var project = (from pf in _projectRepository.GetAll()
                               where pf.Name.Contains("Accident")
                               select pf).FirstOrDefault();
                var ou = _lookup_organizationUnitRepository.FirstOrDefault(c => c.Id == OrganizationUnitId);
                var project1 = (from pf in _projectRepository.GetAll()
                                where pf.Name.Contains(ou.DisplayName)
                                select pf).FirstOrDefault();
                project.ParentId = project1.Id;
                await _projectRepository.UpdateAsync(project);
                projectId = project.Id;
            }
            else if (IncidentCategoryId == 2)
            {
                category = "Near Miss";
                var project = (from pf in _projectRepository.GetAll()
                               where pf.Name.Contains("Near Miss")
                               select pf).FirstOrDefault();
                var ou = _lookup_organizationUnitRepository.FirstOrDefault(c => c.Id == OrganizationUnitId);
                var project1 = (from pf in _projectRepository.GetAll()
                                where pf.Name.Contains(ou.DisplayName)
                                select pf).FirstOrDefault();
                project.ParentId = project1.Id;
                await _projectRepository.UpdateAsync(project);
                projectId = project.Id;
            }
            else
            {
                category = "Observation";
                var project = (from pf in _projectRepository.GetAll()
                               where pf.Name.Contains("Observation")
                               select pf).FirstOrDefault();
                var ou = _lookup_organizationUnitRepository.FirstOrDefault(c => c.Id == OrganizationUnitId);
                var project1 = (from pf in _projectRepository.GetAll()
                                where pf.Name.Contains(ou.DisplayName)
                                select pf).FirstOrDefault();
                project.ParentId = project1.Id;
                await _projectRepository.UpdateAsync(project);
                projectId = project.Id;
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

                    var URL = await _incidentsAppService.UploadDocument(file, "Incident/" + category + "/" + AutoCode);

                    Pf.FileExtension = Path.GetExtension(file.FileName);
                    Pf.FilePath = SimpleStringCipher.Instance.Encrypt(URL); ;
                    Pf.ContentType = file.ContentType;
                    Pf.FileName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.DocumentName = Path.GetFileNameWithoutExtension(file.FileName);
                    Pf.FileSize = file.Length;
                    Pf.RecordId = (int)Id; //subfolders.FirstOrDefault().Project.Id;
                    //Pf.DocumentTemplateType = obj.DocumentTemplateType;
                    //Pf.OrganizationUnitId = obj.OrganizationUnitId;
                    //Pf.DocumentCategoryId = obj.DocumentCategoryId;
                    //Pf.DocumentTypeId = obj.DocumentTypeId;
                    Pf.ProjectId = projectId;
                    Pf.OldProjectId = projectId;
                    Pf.Hierarchy = "Incident >" + category;
                    Pf.ActiveFile = true;
                    Pf.CurrentFile = false;
                    Pf.RetentionType = 1;
                    Pf.ResolutionStatus = 4;
                    //    Pf.DocumentNo = obj.DocumentNo;
                    //  Pf.Version = "1";
                    Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Incident;
                    if (_session.TenantId != null)
                    {
                        Pf.TenantId = (int?)_session.TenantId;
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

        public async Task<PartialViewResult> UploadFiles(int id,int incidentCategoryId,int organizationUnitId,string autoCode)
        {
            ViewBag.id = id;
            ViewBag.incidentCategoryId = incidentCategoryId;
            ViewBag.organizationUnitId = organizationUnitId;
            ViewBag.autoCode = autoCode;
            return PartialView("_UploadFiles");
        }
        //public async Task<PartialViewResult> UploadFile(int id)
        //{
        //    ViewBag.Id = id;

        //    return PartialView("_UploadFile");
        //}

        public async Task<PartialViewResult> FileExplorer(int id)
        {
            var Files = await _incidentsAppService.GetIncidentFiles(id);

            
            return PartialView("_FileExplorer", Files);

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

        public async Task<IActionResult> Report(int id, int EventId)
        {
            
            var getIncidentForViewDto = await _incidentsAppService.GetIncidentReportView(id);
            var peopleEvidence = new List<InvestigationEvidence>();
            if (getIncidentForViewDto.Incident.PeopleEvidence != null)
            {
                peopleEvidence = JsonConvert.DeserializeObject<List<InvestigationEvidence>>(getIncidentForViewDto.Incident.PeopleEvidence);
            }
            var model = new IncidentReportViewDto()
            {
                Incident = getIncidentForViewDto.Incident,
                UserName = getIncidentForViewDto.UserName,
                IncidentCategoryCategoryName = getIncidentForViewDto.IncidentCategoryCategoryName,
                IncidentSubCategoryName = getIncidentForViewDto.IncidentSubCategoryName,
                UserName2 = getIncidentForViewDto.UserName2,
                UserName3 = getIncidentForViewDto.UserName3,
                Involved = getIncidentForViewDto.Involved,
                Task = getIncidentForViewDto.Task,
                Evidence = peopleEvidence,
                Approver = getIncidentForViewDto.Approver,
                InvestigationRequiredVisible = getIncidentForViewDto.Incident.InvestigationRequired,
                TaskCount = getIncidentForViewDto.TaskCount,
                IsTask = getIncidentForViewDto.IsTask,
                IncidentAnalysisName = getIncidentForViewDto.IncidentAnalysisName,
                IncidentTreatmentName = getIncidentForViewDto.IncidentTreatmentName,
                UserName4 = getIncidentForViewDto.UserName4,
                OrganizationUnitDisplayName = getIncidentForViewDto.OrganizationUnitDisplayName,
                IncidentUnsafeConditionName = getIncidentForViewDto.IncidentUnsafeConditionName,
                IncidentUnsafePeopleName = getIncidentForViewDto.IncidentUnsafePeopleName,
                IncidentPreventionName = getIncidentForViewDto.IncidentPreventionName,
                IncidentPreventionData = getIncidentForViewDto.IncidentPreventionData,
                WeatherConditionName = getIncidentForViewDto.WeatherConditionName,
                ClassificationName= getIncidentForViewDto.ClassificationName,
                UnsafeWorkplaceDataNames = getIncidentForViewDto.UnsafeWorkplaceDataNames,
                UnsafePracticeDataNames = getIncidentForViewDto.UnsafePracticeDataNames,
                IncidentHarmDataName = getIncidentForViewDto.IncidentHarmDataName,
                Transport = await _incidentsAppService.GetVehicles((int)id),
                TransportCount = (await _incidentsAppService.GetVehicles((int)id))?.Count ?? 0,
                IncidentInjuryCount = getIncidentForViewDto.IncidentInjuryCount,
                NotifiedUserName1= getIncidentForViewDto.NotifiedUserName1,
                NotifiedUserName2 = getIncidentForViewDto.NotifiedUserName2,
                NotifiedUserName3 = getIncidentForViewDto.NotifiedUserName3,
                NotifiedUserName4 = getIncidentForViewDto.NotifiedUserName4,
                NotifiedUserName5 = getIncidentForViewDto.NotifiedUserName5,
                NotifiedUserName6 = getIncidentForViewDto.NotifiedUserName6,
                NotifiedUserNameId1 = getIncidentForViewDto.NotifiedUserNameId1,
                NotifiedUserNameId2 = getIncidentForViewDto.NotifiedUserNameId2,
                NotifiedUserNameId3 = getIncidentForViewDto.NotifiedUserNameId3,
                NotifiedUserNameId4 = getIncidentForViewDto.NotifiedUserNameId4,
                NotifiedUserNameId5 = getIncidentForViewDto.NotifiedUserNameId5,
                NotifiedUserNameId6 = getIncidentForViewDto.NotifiedUserNameId6,
                DepartmentName1 = getIncidentForViewDto.DepartmentName1,
                DepartmentName2 = getIncidentForViewDto.DepartmentName2,
                DepartmentName3 = getIncidentForViewDto.DepartmentName3,
                DepartmentName4= getIncidentForViewDto.DepartmentName4,
                DepartmentName5 = getIncidentForViewDto.DepartmentName5,
                DepartmentName7 = getIncidentForViewDto.DepartmentName7,
                DepartmentName6 = getIncidentForViewDto.DepartmentName6,
                DesignationName1= getIncidentForViewDto.DesignationName1,
                DesignationName2 = getIncidentForViewDto.DesignationName2,
                DesignationName3 = getIncidentForViewDto.DesignationName3,
                DesignationName4 = getIncidentForViewDto.DesignationName4,
                DesignationName5 = getIncidentForViewDto.DesignationName5,
                DesignationName6 = getIncidentForViewDto.DesignationName6,
                DesignationName7 = getIncidentForViewDto.DesignationName7,
                WitnessUserName1 = getIncidentForViewDto.WitnessUserName1,
                WitnessUserName2 = getIncidentForViewDto.WitnessUserName2,
                WitnessUserName3=getIncidentForViewDto.WitnessUserName3,
                WitnessUserName4 = getIncidentForViewDto.WitnessUserName4,
                WitnessUserName5 = getIncidentForViewDto.WitnessUserName5,
                WitnessDepartment1 = getIncidentForViewDto.WitnessDepartment1,
                WitnessDepartment2 = getIncidentForViewDto.WitnessDepartment1,
                WitnessDepartment3 = getIncidentForViewDto.WitnessDepartment3,
                WitnessDepartment4= getIncidentForViewDto.WitnessDepartment4,
                WitnessDepartment5 = getIncidentForViewDto.WitnessDepartment5,
                WitnessDesignationName1 = getIncidentForViewDto.WitnessDesignationName1,
                WitnessDesignationName2 = getIncidentForViewDto.WitnessDesignationName2,
                WitnessDesignationName3 = getIncidentForViewDto.WitnessDesignationName3,
                WitnessDesignationName4 = getIncidentForViewDto.WitnessDesignationName4,
                WitnessDesignationName5 = getIncidentForViewDto.WitnessDesignationName5,
                IncidentHarmDataMajorInjury = getIncidentForViewDto.IncidentHarmDataMajorInjury,
                IncidentHarmDataMinorInjury = getIncidentForViewDto.IncidentHarmDataMinorInjury,
                TenantId = AbpSession.TenantId,
                UserId = AbpSession.UserId,
                MyFiles = getIncidentForViewDto.MyFiles.Where(f => !f.FileName.Equals("map", StringComparison.OrdinalIgnoreCase)).ToList(),
                MapURL = getIncidentForViewDto.MyFiles.FirstOrDefault(c => c.URL.Contains("map", StringComparison.OrdinalIgnoreCase))?.URL, 
                ObservationInvolvedDataNames = getIncidentForViewDto.ObservationInvolvedDataNames,
                ObservationWitnessDataNames = getIncidentForViewDto.ObservationWitnessDataNames,
                ObservationCommunicationDataNames= getIncidentForViewDto.ObservationCommunicationDataNames,
                IncidentInjury = getIncidentForViewDto.IncidentInjury.Select(injury => new IncidentInjuryDto
                {
                    Id = injury.Id,
                    IncidentId = injury.IncidentId,
                    LTDesignationId = injury.LTDesignationId,
                    IsInternal = injury.IsInternal,
                    Sex= injury.Sex,
                    Age= injury.Age,
                    EmployeeName= injury.EmployeeName,
                    NameAddressOfHospital= injury.NameAddressOfHospital,
                    InjuryDesignation = injury.InjuryDesignation,
                    OrganizationUnitId = injury.OrganizationUnitId,
                    Organizationname = injury.Organizationname,
                    InjuryDepartment = injury.InjuryDepartment,
                    InjuryNatureData = injury.InjuryNatureData,
                    InjuryNatureDataName = injury.InjuryNatureDataName,
                    BodyPartData = injury.BodyPartData,
                    BodyPartDataName = injury.BodyPartDataName,
                    IncidentTreatmentDataName = injury.IncidentTreatmentDataName,
                    InjuryClassificationName = injury.InjuryClassificationName,
                    IncidentInjuryBook1= getIncidentForViewDto.IncidentHarmDataMajorInjury,
                    IncidentInjuryBook2= getIncidentForViewDto.IncidentHarmDataMajorInjury,
                }).ToList()
            };
            var report = new IncidentReport();
            report.Parameters["WitnessUser1"].Value = model.WitnessUserName1;
            report.Parameters["WitnessDes1"].Value = model.WitnessDesignationName1;
            report.Parameters["WitnessDep1"].Value = model.WitnessDepartment1;
            report.Parameters["WitnessUser2"].Value = model.WitnessUserName2;
            report.Parameters["WitnessDes2"].Value = model.WitnessDesignationName2;
            report.Parameters["WitnessDep2"].Value = model.WitnessDepartment2;
            report.Parameters["WitnessUser3"].Value = model.WitnessUserName3;
            report.Parameters["WitnessDes3"].Value = model.WitnessDesignationName3;
            report.Parameters["WitnessDep3"].Value = model.WitnessDepartment3;
            report.DataSource = new List<IncidentReportViewDto> { model };
            var requestCulture = HttpContext.Features.Get<Microsoft.AspNetCore.Localization.IRequestCultureFeature>();
            var culture = requestCulture?.RequestCulture.Culture.Name;         // e.g. "ar"
            var uiCulture = requestCulture?.RequestCulture.UICulture.Name;
            report.Parameters["Culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

            if (uiCulture == "ar")
            {
                report.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
                report.RightToLeftLayout = DevExpress.XtraReports.UI.RightToLeftLayout.Yes;
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
                Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
                report.ApplyLocalization(Thread.CurrentThread.CurrentUICulture);
                report.Parameters["culture"].Value = Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;

                var toc = report.Bands.SelectMany(b => b.Controls.OfType<XRTableOfContents>()).FirstOrDefault();
                toc.LevelTitle.Text = "فهرس المحتويات";
                toc.RightToLeft = DevExpress.XtraReports.UI.RightToLeft.Yes;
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
        public async Task<PartialViewResult> SendEmail()
        {
            ViewBag.UserList = await _incidentsAppService.UserListWithDepartment();

            return PartialView("_SendEmail");

        }

        [AbpMvcAuthorize(AppPermissions.Pages_Incidents)]
        public ActionResult AnnotateImage(string imageUrl, string imageName, int incidentId)
        {
            var model = new ImageAnnotationViewModel
            {
                ImageUrl = imageUrl,
                ImageName = imageName,
                IncidentId = incidentId
            };

            return View(model);
        }

        [HttpPost]
        public async Task<JsonResult> SaveAnnotations(int incidentId, string imageName, string annotationData)
        {
            try
            {
                // Here you can implement saving annotation data to database
                // For now, we'll save to a file in the same directory as the image
                
                var annotationFileName = Path.GetFileNameWithoutExtension(imageName) + "_annotations.json";
                var category = GetIncidentCategory(incidentId);
                var incident = await _incidentsAppService.GetIncidentForView(incidentId);
                var folderPath = $"Incident/{category}/{incident.Incident.AutoCode}";
                
                // Save annotation data (implement your storage logic here)
                // This could be saved to database or blob storage
                
                return Json(new { success = true, message = "Annotations saved successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<JsonResult> LoadAnnotations(int incidentId, string imageName)
        {
            try
            {
                // Load annotation data from storage
                // For now, return empty data
                var annotationData = new
                {
                    annotations = new object[0],
                    comments = new object[0],
                    settings = new { }
                };

                return Json(annotationData);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private string GetIncidentCategory(int incidentId)
        {
            // Simple method to get incident category - you can implement this based on your logic
            // This is just a placeholder
            return "General";
        }

        [AbpMvcAuthorize(AppPermissions.Pages_Incidents)]
        public ActionResult TestAnnotation()
        {
            return View();
        }
        [HttpGet]
        public async Task<JsonResult> GetKpi1Data(string filterType)
        {
            try
            {
                GetIncidentCountAndPercentageDto result;
                if (filterType != null)
                {
                    result = await _incidentsAppService.IncidentfilterData(filterType);
                }
                else
                {
                    result = await _incidentsAppService.GetIncidentDashboard();
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
            }
        }
        [HttpGet]
        public async Task<JsonResult> OpenIncidentTask(string openfilter)
        {
            try
            {
             
                GetIncidentCountAndPercentageDto result = null;

                if(openfilter != null)
                {
                    result = await _incidentsAppService.IncidentOpenfilterData(openfilter);
                }
                else
                {
                    result = await _incidentsAppService.GetIncidentDashboard();
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
            }
        }
        [HttpGet]
        public async Task<JsonResult> IncidentLwdTask(string lwdfilter)
        {
            try
            {

                GetIncidentCountAndPercentageDto result = null;

                if (lwdfilter != null)
                {
                    result = await _incidentsAppService.IncidentLwdfilterData(lwdfilter);
                }
                else
                {
                    result = await _incidentsAppService.GetIncidentDashboard();
                }
                return Json(result);
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
            }
        }
        [HttpGet]
        public async Task<JsonResult> IncidentTrendGraph(string incidenttrendFilter)
        {
            try
            {
                IEnumerable<dynamic> monthIncident = await _incidentsAppService.GetIncidentTrend(incidenttrendFilter);

                if (monthIncident.Count() != 0)
                {
                    var series = new List<Serie>();

                    foreach (var itm in monthIncident)
                    {
                        foreach (var ser in itm)
                        {
                            if (ser.Key != "Month")
                            {
                                var serie = new Serie();
                                serie.Name = ser.Key;
                                serie.Data = ApexDataYTD(monthIncident, ser.Key);
                                series.Add(serie);
                            }
                        }
                        break;
                    }

                    var result = new
                    {
                        SeriesData = JsonConvert.SerializeObject(series),
                        MonthData = JsonConvert.SerializeObject(monthIncident.Select(c => c.Month).ToArray())
                    };

                    return Json(result);
                }

                return Json(new { success = false, message = "No data available" });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
            }
        }
        [HttpGet]
        public async Task<JsonResult> IncidentCategoryGraph(string incidentCategoryFilter)
        {
            try
            {
                IEnumerable<dynamic> inCategory = await _incidentsAppService.GetIncidentCategory(incidentCategoryFilter);

                if (inCategory.Count() != 0)
                {
                    var series = new List<Serie>();

                    foreach (var itm in inCategory)
                    {

                        foreach (var ser in itm)
                        {
                            if (ser.Key != "CategoryName")
                            {
                                var serie = new Serie();
                                serie.Name = ser.Key;
                                serie.Data = ApexDataYTD(inCategory, ser.Key);
                                // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                                series.Add(serie);

                            }
                        }
                        break;
                    }
                    var result = new
                    {
                        SeriesData = JsonConvert.SerializeObject(series),
                        CategoryData = JsonConvert.SerializeObject(inCategory.Select(c => c.CategoryName).ToArray())
                    };

                    return Json(result);
                }
                return Json(new { success = false, message = "No data available" });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
            }
        }
        [HttpGet]
        public async Task<JsonResult> IncidentSiteGraph(string incidentSiteFilter)
        {
            try
            {
                IEnumerable<dynamic> sitCount = await _incidentsAppService.GetIncidentCountBySite(incidentSiteFilter);
                if (sitCount.Count() != 0)
                {
                    var series = new List<Serie>();

                    foreach (var itm in sitCount)
                    {

                        foreach (var ser in itm)
                        {
                            if (ser.Key != "Site")
                            {
                                var serie = new Serie();
                                serie.Name = ser.Key;
                                serie.Data = ApexDataYTD(sitCount, ser.Key);
                                // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                                series.Add(serie);

                            }
                        }
                        break;
                    }
                    var result = new
                    {
                        SiteSeriesData = JsonConvert.SerializeObject(series),
                        IncidentSiteData = JsonConvert.SerializeObject(sitCount.Select(c => c.Site).ToArray())
                    };
                    return Json(result);
                  }
                    return Json(new { success = false, message = "No data available" });
                }
                catch (Exception ex)
                 {
                    Logger.Error(ex.Message, ex);
                    return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
                 }
            }
        [HttpGet]
        public async Task<JsonResult> IncidentShiftGraph(string incidentShiftFilter)
        {
            try
            {
                IEnumerable<dynamic> shifCount = await _incidentsAppService.GetIncidentCountByShift(incidentShiftFilter);
                if (shifCount.Count() != 0)
                {
                    var series = new List<Serie>();

                    foreach (var itm in shifCount)
                    {

                        foreach (var ser in itm)
                        {
                            if (ser.Key != "Shift")
                            {
                                var serie = new Serie();
                                serie.Name = ser.Key;
                                serie.Data = ApexDataYTD(shifCount, ser.Key);
                                // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                                series.Add(serie);

                            }
                        }
                        break;
                    }
                    var result = new
                    {
                        ShiftSeriesData = JsonConvert.SerializeObject(series),
                        IncidentShiftData = JsonConvert.SerializeObject(shifCount.Select(c => c.Shift).ToArray())
                    };
                    return Json(result);
                }
                return Json(new { success = false, message = "No data available" });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
            }
        }
        [HttpGet]
        public async Task<JsonResult> IncidentClassificationGraph(string incidentClassificationFilter)
        {
            try
            {
                IEnumerable<dynamic> calssification = await _incidentsAppService.GetIncidentCountByClassification(incidentClassificationFilter);
                if (calssification.Count() != 0)
                {
                    var series = new List<Serie>();

                    foreach (var itm in calssification)
                    {

                        foreach (var ser in itm)
                        {
                            if (ser.Key != "Name")
                            {
                                var serie = new Serie();
                                serie.Name = ser.Key;
                                serie.Data = ApexDataYTD(calssification, ser.Key);
                               
                                series.Add(serie);

                            }
                        }
                        break;
                    }
                    var result = new
                    {
                        CalssificationSeriesData = JsonConvert.SerializeObject(series),
                        IncidentCalssificationData = JsonConvert.SerializeObject(calssification.Select(c => c.Name).ToArray())
                    };
                    return Json(result);
                }
                return Json(new { success = false, message = "No data available" });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
            }
        }
        [HttpGet]
        public async Task<JsonResult> IncidentStatusGraph(string incidentStatusFilter)
        {
            try
            {
                IEnumerable<dynamic> task = await _incidentsAppService.GetIncidentCountByStatus(incidentStatusFilter);
                if (task.Count() != 0)
                {
                    var series = new List<Serie>();

                    foreach (var itm in task)
                    {

                        foreach (var ser in itm)
                        {
                            if (ser.Key != "StatusName")
                            {
                                var serie = new Serie();
                                serie.Name = ser.Key;
                                serie.Data = ApexDataYTD(task, ser.Key);

                                series.Add(serie);

                            }
                        }
                        break;
                    }
                    var result = new
                    {
                        TaskSeriesData = JsonConvert.SerializeObject(series),
                        IncidentTaskData = JsonConvert.SerializeObject(task.Select(c => c.StatusName).ToArray())
                    };
                    return Json(result);
                }
                return Json(new { success = false, message = "No data available" });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
            }
        }
        [HttpGet]
        public async Task<JsonResult> IncidentDepartmentGraph(string incidentDepartmentFilter)
        {
            try
            {
                IEnumerable<dynamic> DepartmentType = await _incidentsAppService.GetIncidentCountByDepartment(incidentDepartmentFilter);
                if (DepartmentType.Count() != 0)
                {
                    var series = new List<Serie>();

                    foreach (var itm in DepartmentType)
                    {

                        foreach (var ser in itm)
                        {
                            if (ser.Key != "DisplayName")
                            {
                                var serie = new Serie();
                                serie.Name = ser.Key;
                                serie.Data = ApexDataYTD(DepartmentType, ser.Key);
                                // var  dat= AuditData.Where(c=> c.Key== ser.Key).Select(c=>c.Value).ToArray();

                                series.Add(serie);

                            }
                        }
                        break;
                    }
                    var result = new
                    {
                        DepartmentSeriesData = JsonConvert.SerializeObject(series),
                        IncidentDepartmentData = JsonConvert.SerializeObject(DepartmentType.Select(c => c.DisplayName).ToArray())
                    };
                    return Json(result);
                }
                return Json(new { success = false, message = "No data available" });
            }
            catch (Exception ex)
            {
                Logger.Error(ex.Message, ex);
                return Json(new AjaxResponse(new ErrorInfo(ex.Message)));
            }
        }
        public class SearchResult
        {
            public string Name { get; set; }
            public string Address { get; set; }
            public double Latitude { get; set; }
            public double Longitude { get; set; }
        }
    }
}

    

