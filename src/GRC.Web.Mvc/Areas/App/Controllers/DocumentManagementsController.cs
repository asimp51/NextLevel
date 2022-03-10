using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.DocumentManagements;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using System.Collections.Generic;
using Abp.Domain.Repositories;
using System.Linq;
using Syncfusion.EJ2.PdfViewer;
using System.IO;
using GRC.Authorization.Users;
using GRC.MultiTenancy;
using Microsoft.Extensions.Hosting;
using Abp.Runtime.Session;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIO;
using Syncfusion.XlsIO;
using MariGold.OpenXHTML;
using DinkToPdf;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Syncfusion.EJ2.DocumentEditor;
using Microsoft.AspNetCore.Cors;
using WDocument = Syncfusion.DocIO.DLS.WordDocument;
using WFormatType = Syncfusion.DocIO.FormatType;
using Syncfusion.EJ2.Spreadsheet;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.Distributed;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentManagements)]
    public class DocumentManagementsController : GRCControllerBase
    {
        private readonly IDocumentManagementsAppService _documentManagementsAppService;
        private readonly IRepository<DocumentFlowLine> _documentFlowLineRepository;
        private readonly IRepository<MediaType> _mediaTypeRepository;
        private readonly IRepository<DocumentManagementReviewer> _documentManagementReviewerRepository;
        private readonly IRepository<DocumentViewRight> _documentViewRightRepository;
        private readonly IRepository<DocumentChangeRight> _documentChangeRightRepository;
        private readonly UserManager _userManager;
        private readonly TenantManager _tenantManager;
        private readonly IHostEnvironment _env;

        public DocumentManagementsController(TenantManager tenantManager, UserManager userManager, IHostEnvironment env, IRepository<DocumentChangeRight> documentChangeRightRepository, IRepository<DocumentViewRight> documentViewRightRepository, IRepository<DocumentManagementReviewer> documentManagementReviewerRepository, IRepository<MediaType> mediaTypeRepository, IRepository<DocumentFlowLine> documentFlowLineRepository, IDocumentManagementsAppService documentManagementsAppService)
        {
            _documentManagementsAppService = documentManagementsAppService;

            _documentFlowLineRepository = documentFlowLineRepository;
            _mediaTypeRepository = mediaTypeRepository;
            _documentManagementReviewerRepository = documentManagementReviewerRepository;
            _documentViewRightRepository = documentViewRightRepository;
            _documentChangeRightRepository = documentChangeRightRepository;
            _env = env;
            _userManager = userManager;
            _tenantManager = tenantManager;
        }

        public ActionResult Index()
        {
            var model = new DocumentManagementsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }
        public ActionResult Setup()
        {

            var model = new DocumentManagementsViewModel
            {
                FilterText = ""
            };

            return View(model);
        }
        //[HttpPost]
        //public async Task<PartialViewResult> CreateProcess(List<DocumentProcessDto> obj)
        //{
        //    List<DocumentProcessDto> TaskItem = new List<DocumentProcessDto>();

        //    if (obj != null)
        //    {


        //        foreach (var items in obj)
        //        {
        //            var Process = new DocumentProcessDto();
        //            Process.Id = items.Id;
        //            Process.ProcessName = items.ProcessName;
        //            foreach (var item in items.DocumentActivities)
        //            {
        //                ////////////////////// AjaxBased ///////////////////////////////
        //                var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;
        //                var AssignedTo = _userManager.FindByIdAsync(AbpSession.UserId.ToString()).Result.FullName;

        //                string tenant = "Think ISO";

        //                if (AbpSession.TenantId != null)
        //                {
        //                    tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
        //                }

        //                string filePath = string.Empty;
        //                string DirPath = "/Clients/" + tenant + "/" + Username + "/Files";
        //                string DirPathWithFileName = string.Empty;
        //                string fileName = string.Empty;
        //                string fileExt = string.Empty;

        //                if (Request.Form.Files.Count > 0 )
        //                {
        //                    var file = Request.Form.Files.First();
        //                    var uniqueFileName = GetUniqueFileName(file.FileName);
        //                    DirPathWithFileName = Path.Combine(DirPath, uniqueFileName);
        //                    var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant + "\\" + Username, "Files");
        //                    if (!Directory.Exists(dir))
        //                    {
        //                        Directory.CreateDirectory(dir);
        //                    }
        //                    filePath = Path.Combine(dir, uniqueFileName);
        //                    fileName = Path.GetFileName(file.FileName);
        //                    fileExt = Path.GetExtension(file.FileName);
        //                    await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
        //                    //  SaveImagePathToDb(input.Description, filePath);

        //                    var Activity = new DocumentActivityDto();
        //                    Activity.Id = item.Id;
        //                    Activity.Activity = item.Activity;
        //                    Activity.Records = item.Records;
        //                    Activity.ResponsibilityName = item.ResponsibilityName;
        //                    Activity.Controls = item.Controls;
        //                    Activity.FilePath = DirPathWithFileName == "" ? items.FilePath : DirPathWithFileName;
        //                    Task.IsFile = DirPathWithFileName == "" ? 0 : 0;
        //                    Task.FileExt = fileExt == "" ? items.FileExt : fileExt;
        //                    Task.FileName = fileName == "" ? items.FileName : fileName;
        //                    Task.Progress = items.Progress;
        //                    TaskItem.Add(Task);
        //                }
        //            }
        //                ///////////////////   Non AjaxBased      /////////////////
        //                //var uniqueFileName = GetUniqueFileName(items.FileUpload.FileName);
        //                //var dir = Path.Combine(_env.ContentRootPath, "Images");
        //                //if (!Directory.Exists(dir))
        //                //{
        //                //    Directory.CreateDirectory(dir);
        //                //}
        //                //var filePath = Path.Combine(dir, uniqueFileName);
        //                //await items.FileUpload.CopyToAsync(new FileStream(filePath, FileMode.Create));




        //            var Task = new CreateOrEditAgendaTaskDto();
        //            Task.Id = items.Id;
        //            Task.MasterRecordId = items.MasterRecordId;
        //            Task.ModuleId = items.ModuleId;
        //            Task.TaskTitle = items.TaskTitle;
        //            Task.TaskDetail = items.TaskDetail;
        //            Task.TargetDate = items.TargetDate;
        //            Task.TargetDateString = items.TargetDate.ToString("dd/MM/yyyy");
        //            Task.AssignedTo = items.AssignedTo;
        //            Task.AssignedToName = AssignedTo;
        //            Task.TaskPriority = items.TaskPriority;
        //            Task.TaskStatus = items.TaskStatus;
        //            Task.TaskPriorityName = items.TaskPriority == 1 ? "Low" : items.TaskPriority == 2 ? "Medium" : "High";
        //            Task.TaskStatusName = items.TaskStatus == 1 ? "New" : items.TaskStatus == 2 ? "In Progress" : "Done";
        //            Task.FilePath = DirPathWithFileName == "" ? items.FilePath : DirPathWithFileName;
        //            Task.IsFile = DirPathWithFileName == "" ? 0 : 0;
        //            Task.FileExt = fileExt == "" ? items.FileExt : fileExt;
        //            Task.FileName = fileName == "" ? items.FileName : fileName;
        //            Task.Progress = items.Progress;
        //            TaskItem.Add(Task);
        //        }



        //    }
        //    return PartialView(obj);
        //}



        [AbpMvcAuthorize(AppPermissions.Pages_DocumentManagements_Create, AppPermissions.Pages_DocumentManagements_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {

            List<long> MemberedReviewer = null;
            List<long> MemberedViewer = null;
            List<long> MemberedEditor = null;
            ViewBag.IsReviewed = false;
            List<CreateOrEditDocumentManagementReviewerDto> MemberedReviewers=null;
            GetDocumentManagementForEditOutput getDocumentManagementForEditOutput;
            var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

            if (id.HasValue)
            {
                getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int)id });

                MemberedReviewers = ObjectMapper.Map<List<CreateOrEditDocumentManagementReviewerDto>>((from o in _documentManagementReviewerRepository.GetAllList()
                                                                                                             where o.DocumentManagementId == id
                                                                                                            select o).ToList());

                
                if(MemberedReviewers.Where(c=>c.IsReviewed==true).Count()== MemberedReviewers.Count())
                {
                    ViewBag.IsReviewed = true;
                }
                MemberedViewer = (from o in _documentViewRightRepository.GetAllList()
                                  where o.DocumentManagementId == id
                                  select o.UserId).ToList();
                MemberedEditor = (from o in _documentChangeRightRepository.GetAllList()
                                  where o.DocumentManagementId == id
                                  select o.UserId).ToList();
                //getDocumentManagementForEditOutput.DocumentManagement.FilePath= Path.Combine(_env.ContentRootPath + getDocumentManagementForEditOutput.DocumentManagement.FilePath);
            }
            else
            {
                getDocumentManagementForEditOutput = new GetDocumentManagementForEditOutput
                {
                    DocumentManagement = new CreateOrEditDocumentManagementDto()
                };
                getDocumentManagementForEditOutput.DocumentManagement.Retention = DateTime.Now;
                getDocumentManagementForEditOutput.DocumentManagement.EffectiveDate = DateTime.Now;
            }

            var viewModel = new CreateOrEditDocumentManagementViewModel()
            {
                DocumentManagement = getDocumentManagementForEditOutput.DocumentManagement,
                DisposalMethodDisposalMethodName = getDocumentManagementForEditOutput.DisposalMethodDisposalMethodName,
                DocumentTypeDocumentTypeName = getDocumentManagementForEditOutput.DocumentTypeDocumentTypeName,
                DocumentCategoryDocumentCategoryName = getDocumentManagementForEditOutput.DocumentCategoryDocumentCategoryName,
                OrganizationUnitDisplayName = getDocumentManagementForEditOutput.OrganizationUnitDisplayName,
                UserName = getDocumentManagementForEditOutput.UserName,
                UserName2 = getDocumentManagementForEditOutput.UserName2,
                DocumentManagementDisposalMethodList = await _documentManagementsAppService.GetAllDisposalMethodForTableDropdown(),
                DocumentManagementDocumentTypeList = await _documentManagementsAppService.GetAllDocumentTypeForTableDropdown(),
                DocumentManagementDocumentCategoryList = await _documentManagementsAppService.GetAllDocumentCategoryForTableDropdown(),
                DocumentManagementOrganizationUnitList = await _documentManagementsAppService.GetAllOrganizationUnitForTableDropdown(),
                DocumentManagementUserList = await _documentManagementsAppService.GetAllUserForTableDropdown(),
                MemberedEditor = MemberedEditor,
                MemberedReviewer = MemberedReviewers!=null ? MemberedReviewers.Select(c => c.ReviewerId).ToList() : null,
                MemberedViewer = MemberedViewer,
                LoginUserName=Username
            };

            return View(viewModel);
        }


        public async Task<ActionResult> ViewDocumentManagement(int id)
        {
            var getDocumentManagementForViewDto = await _documentManagementsAppService.GetDocumentManagementForView(id);

            var model = new DocumentManagementViewModel()
            {
                DocumentManagement = getDocumentManagementForViewDto.DocumentManagement
                ,
                DisposalMethodDisposalMethodName = getDocumentManagementForViewDto.DisposalMethodDisposalMethodName

                ,
                DocumentTypeDocumentTypeName = getDocumentManagementForViewDto.DocumentTypeDocumentTypeName

                ,
                DocumentCategoryDocumentCategoryName = getDocumentManagementForViewDto.DocumentCategoryDocumentCategoryName

                ,
                OrganizationUnitDisplayName = getDocumentManagementForViewDto.OrganizationUnitDisplayName

                ,
                UserName = getDocumentManagementForViewDto.UserName

                ,
                UserName2 = getDocumentManagementForViewDto.UserName2

            };

            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> AddFile(CreateOrEditDocumentManagementDto obj, IFormCollection Form)
        {


            ///////////////////   Non AjaxBased      /////////////////
            //var uniqueFileName = GetUniqueFileName(items.FileUpload.FileName);
            //var dir = Path.Combine(_env.ContentRootPath, "Images");
            //if (!Directory.Exists(dir))
            //{
            //    Directory.CreateDirectory(dir);
            //}
            //var filePath = Path.Combine(dir, uniqueFileName);
            //await items.FileUpload.CopyToAsync(new FileStream(filePath, FileMode.Create));

            ////////////////////// AjaxBased ///////////////////////////////
            var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

            string tenant = "Next Level";

            if (AbpSession.TenantId != null)
            {
                tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
            }

            string filePath = string.Empty;
            string DirPath = "/Clients/" + tenant + "/DocumentManagement/"+ obj.DepartmentName + "/" + obj.DocumentCategoryName + "/";
            string DirPathWithFileName = string.Empty;
            string fileName = string.Empty;
            string fileNameWithExtension = string.Empty;
            string fileExt = string.Empty;
            var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant, "DocumentManagement", obj.DepartmentName, obj.DocumentCategoryName);

            if (obj.DocumentTemplateType == 1)
            {
                Syncfusion.DocIO.DLS.WordDocument document = new Syncfusion.DocIO.DLS.WordDocument();
                //Adds a section and a paragraph to the document
                document.EnsureMinimal();
                //Appends text to the last paragraph of the document
                document.LastParagraph.AppendText(obj.DocumentFreeStyle);
                MemoryStream stream = new MemoryStream();
                //Saves the Word document to MemoryStream
                document.Save(stream, Syncfusion.DocIO.FormatType.Docx);
                stream.Position = 0;
                document.Close();
                var uniqueFileName = GetUniqueFileName(obj.DocumentName);
                
                DirPathWithFileName = Path.Combine(DirPath, uniqueFileName);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                filePath = Path.Combine(dir, uniqueFileName);
                await stream.CopyToAsync(new FileStream(filePath, FileMode.Create));
            }
            else if (obj.DocumentTemplateType == 2)
            {
                var ProcessList = JsonConvert.DeserializeObject<List<DocumentProcessDto>>(obj.ProcessList);
            }
            else
            {
                if (Request.Form.Files.Count > 0)
                {
                    var file = Request.Form.Files.First();
                    var uniqueFileName = GetUniqueFileName(file.FileName);
                    ;
                    DirPathWithFileName = Path.Combine(DirPath, uniqueFileName);
                    if (!Directory.Exists(dir))
                    {
                        Directory.CreateDirectory(dir);
                    }
                    filePath = Path.Combine(dir, uniqueFileName);
                    fileName = Path.GetFileNameWithoutExtension(file.FileName);
                    fileExt = Path.GetExtension(file.FileName);
                    fileNameWithExtension = DirPath + Path.GetFileName(uniqueFileName);
                    obj.FilePath = fileNameWithExtension;
                    if (fileExt == ".docx" || fileExt == ".doc")
                    {
                        await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
                        // obj.FilePath = DirPath + file.FileName + FormatType.Odt;

                   //     FileStream fileStreamPath = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                        //Opens an existing document from file system through constructor of WordDocument class
                        //using (Syncfusion.DocIO.DLS.WordDocument document = new Syncfusion.DocIO.DLS.WordDocument(fileStreamPath, (fileExt == ".docx") ? FormatType.Docx : FormatType.Doc))
                        //{
                        //    MemoryStream stream = new MemoryStream();
                        //    Request.Form.Files[0].CopyTo(stream);
                        //Syncfusion.DocIO.DLS.WordDocument document = new Syncfusion.DocIO.DLS.WordDocument(stream, FormatType.Automatic);
                        //    stream.Dispose();
                        //    stream = null;
                        //    //Convert word document into ODT document
                        //    try
                        //    {
                        //        #region Document SaveOption
                        //        //Save as .odt format
                        //        FormatType type = FormatType.Odt;
                        //        #endregion Document SaveOption
                        //        MemoryStream ms = new MemoryStream();
                        //        document.Save(ms, type);
                        //        document.Close();
                        //        ms.Position = 0;
                        //        //Download Word document in the browser
                        //        //  return File(stream, "application/msword", "WordToODT.odt");

                        //             }
                        //catch (Exception ex)
                        //{ }
                    }
                    else if (fileExt == ".xlsx" || fileExt == ".xls")
                    {
                        await file.CopyToAsync(new FileStream(filePath, FileMode.Create));

                        using (ExcelEngine excelEngine = new ExcelEngine())
                        {

                            FileStream fileStreamPath = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                            //IWorkbook workbook = excelEngine.Excel.Workbooks.Open(fileStreamPath);

                            ////Saving the workbook as stream
                            //FileStream stream = new FileStream(fileName + ".ods", FileMode.Create, FileAccess.ReadWrite);
                            //workbook.SaveAs(stream, ExcelSaveType.SaveAsODS);
                            //workbook.Close();

                            //stream.Dispose();
                        }
                    }


                    //   await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
                    //  SaveImagePathToDb(input.Description, filePath);

                    else
                    {
                        await file.CopyToAsync(new FileStream(filePath, FileMode.Create));

                    }
                }

            }
            await _documentManagementsAppService.CreateOrEdit(obj);
            return Json(true);
        }

        public async Task<PartialViewResult> DraftDoc(CreateOrEditDocumentManagementDto obj)
        {

            return PartialView("_DraftDoc", obj);

        }


        private string GetUniqueFileName(string fileName)
        {
            fileName = Path.GetFileName(fileName);
            return Path.GetFileNameWithoutExtension(fileName)
                   + "_"
                   + Guid.NewGuid().ToString().Substring(0, 4)
                   + Path.GetExtension(fileName);
        }

        [IgnoreAntiforgeryToken]
        public IActionResult Open(IFormCollection openRequest)
        {
            OpenRequest open = new OpenRequest();
            open.File = openRequest.Files[0];
            return Content(Workbook.Open(open));
        }
        [IgnoreAntiforgeryToken]
        public async void Save(SaveSettings saveSettings)
        {
            var data = saveSettings.FileName.Split('-');
            saveSettings.FileName = data[0];

            
                ExcelEngine excelEngine = new ExcelEngine();
                IApplication application = excelEngine.Excel;
                // Convert Spreadsheet data as Stream
                Stream fileStream = Workbook.Save<Stream>(saveSettings);
                IWorkbook workbook = application.Workbooks.Open(fileStream);
                string tenant = "Next Level";

                tenant = _tenantManager.GetByIdAsync(AbpSession.TenantId.Value).Result.TenancyName;
                var getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id =Convert.ToInt32(data[1]) });

                //// Add your code to get files from database
                var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant, "DocumentManagement", getDocumentManagementForEditOutput.OrganizationUnitDisplayName, getDocumentManagementForEditOutput.DocumentCategoryDocumentCategoryName, saveSettings.FileName);
                FileStream outputStream = new FileStream(dir, FileMode.Create);
                workbook.SaveAs(outputStream);
                workbook.Close();
                outputStream.Dispose();
                
        }
    }

    [Route("api/[controller]")]
    public class DocumentEditorController : GRCControllerBase
    {
        private readonly IHostEnvironment _env;
        private IMemoryCache _cache;
        private readonly TenantManager _tenantManager;
        private IDistributedCache _distributedCache;
        private readonly IDocumentManagementsAppService _documentManagementsAppService;

        public DocumentEditorController(IDocumentManagementsAppService documentManagementsAppService,IDistributedCache distributedCache,TenantManager tenantManager,IHostEnvironment env,IMemoryCache cache)
        {
          
            _env = env;
            _cache = cache;
            _tenantManager = tenantManager;
            _distributedCache = distributedCache;
            _documentManagementsAppService = documentManagementsAppService;
        }

        [AcceptVerbs("Post")]
        [HttpPost]
        [Route("LoadDefault")]
        [IgnoreAntiforgeryToken]
        public async Task<string> LoadDefault([FromQuery]int id, [FromQuery] string fileName, [FromQuery]int tenantId)
        {
            string tenant = "Next Level";

           
                tenant = _tenantManager.GetByIdAsync(tenantId).Result.TenancyName;
           var getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int)id });

            // Add your code to get files from database
            var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant, "DocumentManagement", getDocumentManagementForEditOutput.OrganizationUnitDisplayName, getDocumentManagementForEditOutput.DocumentCategoryDocumentCategoryName, fileName);

            
            if (!System.IO.File.Exists(dir))
                return null;
            Stream stream = System.IO.File.OpenRead(dir);
            stream.Position = 0;
            // In database if document is stored as varbinary format. Convert it in to Stream and then pass the stream to Load method
            Syncfusion.EJ2.DocumentEditor.WordDocument document = Syncfusion.EJ2.DocumentEditor.WordDocument.Load(stream, Syncfusion.EJ2.DocumentEditor.FormatType.Docx);
            string json = JsonConvert.SerializeObject(document);
            document.Dispose();
            stream.Close();
            return json;
        }


        [AcceptVerbs("Post")]
        [HttpPost]
        [Route("Import")]
        [IgnoreAntiforgeryToken]
        public string Import(IFormCollection data)
        {

            Stream stream = new MemoryStream();
            string type = "docx";
            if (data.Files.Count == 0)
                return null;
            IFormFile file = data.Files[0];
            int index = file.FileName.LastIndexOf('.');
            type = index > -1 && index < file.FileName.Length - 1 ? file.FileName.Substring(index + 1) : "";
            file.CopyTo(stream);
            stream.Position = 0;

            Syncfusion.EJ2.DocumentEditor.WordDocument document = Syncfusion.EJ2.DocumentEditor.WordDocument.Load(stream, GetFormatType(type.ToLower()));
            string json = JsonConvert.SerializeObject(document);
            document.Dispose();
            return json;
        }

        //Save document in wwwroot folder.
        [AcceptVerbs("Post")]
        [HttpPost]
        [Route("Save")]
        [IgnoreAntiforgeryToken]
        public async Task<string> Save([FromBody] CustomParameter param)
        {
            string tenant = "Next Level";


            tenant = _tenantManager.GetByIdAsync(param.tenantId).Result.TenancyName;
            var getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int)param.id });

            // Add your code to get files from database
            var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant, "DocumentManagement", getDocumentManagementForEditOutput.OrganizationUnitDisplayName, getDocumentManagementForEditOutput.DocumentCategoryDocumentCategoryName, param.fileName);
            int index = param.fileName.LastIndexOf('.');
            string type = index > -1 && index < param.fileName.Length - 1 ? param.fileName.Substring(index + 1) : "";
            Byte[] byteArray = Convert.FromBase64String(param.documentData);
            Stream stream = new MemoryStream(byteArray);
            Syncfusion.EJ2.DocumentEditor.FormatType Ftype = GetFormatType(type);
            try
            {
                FileStream fileStream = new FileStream(dir, FileMode.Create, FileAccess.ReadWrite);

                if (Ftype != Syncfusion.EJ2.DocumentEditor.FormatType.Docx)
                {
                    Syncfusion.DocIO.DLS.WordDocument document = new Syncfusion.DocIO.DLS.WordDocument(stream, Syncfusion.DocIO.FormatType.Docx);
                    document.Save(fileStream, Syncfusion.DocIO.FormatType.Docx);
                    document.Close();
                }
                else
                {
                    stream.Position = 0;
                    stream.CopyTo(fileStream);
                }
                stream.Dispose();
                fileStream.Dispose();
                return "Sucess";
            }
            catch
            {
                Console.WriteLine("err");
                return "Failure";
            }
        }


        [AcceptVerbs("Post")]
        [HttpPost]
        [Route("SystemClipboard")]
        public string SystemClipboard([FromBody] CustomParameter param)
        {
            if (param.content != null && param.content != "")
            {
                Syncfusion.EJ2.DocumentEditor.WordDocument document = Syncfusion.EJ2.DocumentEditor.WordDocument.LoadString(param.content, GetFormatType(param.type.ToLower()));
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(document);
                document.Dispose();
                return json;
            }
            return "";
        }

        [AcceptVerbs("Post")]
        [HttpPost]
        [Route("RestrictEditing")]
        public string[] RestrictEditing([FromBody] CustomRestrictParameter param)
        {
            if (param.passwordBase64 == "" && param.passwordBase64 == null)
                return null;
            return Syncfusion.EJ2.DocumentEditor.WordDocument.ComputeHash(param.passwordBase64, param.saltBase64, param.spinCount);
        }

        internal static Syncfusion.EJ2.DocumentEditor.FormatType GetFormatType(string format)
        {
            if (string.IsNullOrEmpty(format))
                throw new NotSupportedException("EJ2 Document editor does not support this file format.");
            switch (format.ToLower())
            {
                case "dotx":
                case "docx":
                case "docm":
                case "dotm":
                    return Syncfusion.EJ2.DocumentEditor.FormatType.Docx;
                case "dot":
                case "doc":
                    return Syncfusion.EJ2.DocumentEditor.FormatType.Doc;
                case "rtf":
                case ".rtf":
                    return Syncfusion.EJ2.DocumentEditor.FormatType.Rtf;
                case "txt":
                    return Syncfusion.EJ2.DocumentEditor.FormatType.Txt;
                case "xml":
                    return Syncfusion.EJ2.DocumentEditor.FormatType.WordML;
                case "html":
                case ".html":
                    return Syncfusion.EJ2.DocumentEditor.FormatType.Html;
                default:
                    throw new NotSupportedException("EJ2 Document editor does not support this file format.");
            }
        }

        internal WDocument GetDocument(IFormCollection data)
        {
            Stream stream = new MemoryStream();
            if (data.Files.Count == 0)
                return null;
            IFormFile file = data.Files[0];

            file.CopyTo(stream);
            stream.Position = 0;

            WDocument document = new WDocument(stream, WFormatType.Docx);
            stream.Dispose();
            return document;
        }
 
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("api/[controller]/Load")]
        [IgnoreAntiforgeryToken]
        public IActionResult Load([FromBody] Dictionary<string, string> jsonObject)
    {
            PdfRenderer pdfviewer = new PdfRenderer(_cache, _distributedCache);
            MemoryStream stream = new MemoryStream();
            object jsonResult = new object();
            if (jsonObject != null && jsonObject.ContainsKey("document"))
            {
                if (bool.Parse(jsonObject["isFileName"]))
                {
                    string documentPath = GetDocumentPath(jsonObject["document"]);
                    if (!string.IsNullOrEmpty(documentPath))
                    {
                        byte[] bytes = System.IO.File.ReadAllBytes(documentPath);
                        stream = new MemoryStream(bytes);
                    }
                    else
                    {
                        return this.Content(jsonObject["document"] + " is not found");
                    }
                }
                else
                {
                    byte[] bytes = Convert.FromBase64String(jsonObject["document"]);
                    stream = new MemoryStream(bytes);
                }
            }
            jsonResult = pdfviewer.Load(stream, jsonObject);
            return Content(JsonConvert.SerializeObject(jsonResult));
        }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("api/[controller]/RenderPdfPages")]
    public IActionResult RenderPdfPages([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        object jsonResult = pdfviewer.GetPage(jsonObject);
        return Content(JsonConvert.SerializeObject(jsonResult));
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("api/[controller]/RenderAnnotationComments")]
    public IActionResult RenderAnnotationComments([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        object jsonResult = pdfviewer.GetAnnotationComments(jsonObject);
        return Content(JsonConvert.SerializeObject(jsonResult));
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("api/[controller]/Unload")]
    public IActionResult Unload([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        pdfviewer.ClearCache(jsonObject);
        return this.Content("Document cache is cleared");
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("api/[controller]/RenderThumbnailImages")]
    public IActionResult RenderThumbnailImages([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        object result = pdfviewer.GetThumbnailImages(jsonObject);
        return Content(JsonConvert.SerializeObject(result));
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("api/[controller]/Bookmarks")]
    public IActionResult Bookmarks([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        object jsonResult = pdfviewer.GetBookmarks(jsonObject);
        return Content(JsonConvert.SerializeObject(jsonResult));
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("api/[controller]/Download")]
        [IgnoreAntiforgeryToken]
        public IActionResult Download([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        string documentBase = pdfviewer.GetDocumentAsBase64(jsonObject);
        return Content(documentBase);
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("api/[controller]/PrintImages")]
        [IgnoreAntiforgeryToken]
        public IActionResult PrintImages([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        object pageImage = pdfviewer.GetPrintImage(jsonObject);
        return Content(JsonConvert.SerializeObject(pageImage));
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("api/[controller]/ExportAnnotations")]
    public IActionResult ExportAnnotations([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        string jsonResult = pdfviewer.ExportAnnotation(jsonObject);
        return Content(jsonResult);
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("api/[controller]/ImportAnnotations")]
    public IActionResult ImportAnnotations([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        string jsonResult = string.Empty;
        if (jsonObject != null && jsonObject.ContainsKey("fileName"))
        {
            string documentPath = GetDocumentPath(jsonObject["fileName"]);
            if (!string.IsNullOrEmpty(documentPath))
            {
                jsonResult = System.IO.File.ReadAllText(documentPath);
            }
            else
            {
                return Content(jsonObject["document"] + " is not found");
            }
        }
        return Content(jsonResult);
    }
    private string GetDocumentPath(string document)
    {
        string documentPath = string.Empty;
        if (!System.IO.File.Exists(document))
        {
            string basePath = _env.ContentRootPath;
            string dataPath = string.Empty;
            dataPath = basePath + @"/scripts/pdfviewer/";
            if (System.IO.File.Exists(dataPath + document))
                documentPath = dataPath + document;
        }
        else
        {
            documentPath = document;
        }
        return documentPath;
    }
    public class CustomParameter
    {
        public string content { get; set; }
        public string type { get; set; }
        public string fileName { get; set; }
            public int tenantId { get; set; }


            public string documentData { get; set; }
            public int id { get; set; }


        }

        public class CustomRestrictParameter
    {
        public string passwordBase64 { get; set; }
        public string saltBase64 { get; set; }
        public int spinCount { get; set; }
    }
}
}