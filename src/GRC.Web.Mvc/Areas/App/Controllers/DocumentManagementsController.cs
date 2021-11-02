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
            Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense("NDY0NTg3QDMxMzkyZTMxMmUzMGxEQnRjYkhxaWhpeHRGUFJxUzdGNzdSNFNDc2RiMmtGZUthYnJoS0Q4aFU9");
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
            GetDocumentManagementForEditOutput getDocumentManagementForEditOutput;

				if (id.HasValue){
					getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int) id });
                MemberedReviewer = (from o in _documentManagementReviewerRepository.GetAllList()
                                    where o.DocumentManagementId == id
                                    select o.ReviewerId).ToList();
                MemberedViewer = (from o in _documentViewRightRepository.GetAllList()
                                  where o.DocumentManagementId == id
                                  select o.UserId).ToList();
                MemberedEditor = (from o in _documentChangeRightRepository.GetAllList()
                                  where o.DocumentManagementId == id
                                  select o.UserId).ToList();
                //getDocumentManagementForEditOutput.DocumentManagement.FilePath= Path.Combine(_env.ContentRootPath + getDocumentManagementForEditOutput.DocumentManagement.FilePath);
            }
				else {
					getDocumentManagementForEditOutput = new GetDocumentManagementForEditOutput{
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
                    MemberedReviewer = MemberedEditor,
                    MemberedViewer = MemberedViewer
                };

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewDocumentManagement(int id)
        {
			var getDocumentManagementForViewDto = await _documentManagementsAppService.GetDocumentManagementForView(id);

            var model = new DocumentManagementViewModel()
            {
                DocumentManagement = getDocumentManagementForViewDto.DocumentManagement
                , DisposalMethodDisposalMethodName = getDocumentManagementForViewDto.DisposalMethodDisposalMethodName 

                , DocumentTypeDocumentTypeName = getDocumentManagementForViewDto.DocumentTypeDocumentTypeName 

                , DocumentCategoryDocumentCategoryName = getDocumentManagementForViewDto.DocumentCategoryDocumentCategoryName 

                , OrganizationUnitDisplayName = getDocumentManagementForViewDto.OrganizationUnitDisplayName 

                , UserName = getDocumentManagementForViewDto.UserName 

                , UserName2 = getDocumentManagementForViewDto.UserName2 

            };

            return View(model);
        }

        [HttpPost]
        public async Task<ActionResult> AddFile(CreateOrEditDocumentManagementDto obj)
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

            string tenant = "Think ISO";

            if (AbpSession.TenantId != null)
            {
                tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
            }

            string filePath = string.Empty;
            string DirPath = "/Clients/" + tenant + "/" + Username + "/Files";
            string DirPathWithFileName = string.Empty;
            string fileName = string.Empty;
            string fileExt = string.Empty;
            var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant + "\\" + Username, "Files");

            if (Request.Form.Files.Count > 0)
            {
                var file = Request.Form.Files.First();
                var uniqueFileName = GetUniqueFileName(file.FileName);
                obj.FilePath = DirPath;
                DirPathWithFileName = Path.Combine(DirPath, uniqueFileName);
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                filePath = Path.Combine(dir, uniqueFileName);
                fileName = Path.GetFileName(file.FileName);
                fileExt = Path.GetExtension(file.FileName);
                if (fileExt == ".docx" || fileExt == ".doc")
                {
                    await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
                    obj.FilePath = DirPath+ file.FileName+ FormatType.Odt;

                    FileStream fileStreamPath = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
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
                        IWorkbook workbook = excelEngine.Excel.Workbooks.Open(fileStreamPath);

                        //Saving the workbook as stream
                        FileStream stream = new FileStream(fileName + ".ods", FileMode.Create, FileAccess.ReadWrite);
                        workbook.SaveAs(stream, ExcelSaveType.SaveAsODS);
                        stream.Dispose();
                    }
                }


                //   await file.CopyToAsync(new FileStream(filePath, FileMode.Create));
                //  SaveImagePathToDb(input.Description, filePath);

                else
                {
                    await file.CopyToAsync(new FileStream(filePath, FileMode.Create));

                }
            }
            if (obj.DocumentFreeStyle != null)
            {
                var converter = new SynchronizedConverter(new PdfTools());
                var doc = new HtmlToPdfDocument()
                {
                    GlobalSettings = {
        ColorMode = ColorMode.Color,
        Orientation = Orientation.Landscape,
        PaperSize = PaperKind.A4Plus,
         Out=dir
    },
                    Objects = {
        new ObjectSettings() {
            PagesCount = true,
            HtmlContent =  obj.DocumentFreeStyle,
            WebSettings = { DefaultEncoding = "utf-8" },
            HeaderSettings = { FontSize = 9, Right = "Page [page] of [toPage]", Line = true, Spacing = 2.812 }
        }
    }
                };
                converter.Convert(doc);
                //using (MemoryStream mem = new MemoryStream())
                //{
                //    MariGold.OpenXHTML.WordDocument doc = new MariGold.OpenXHTML.WordDocument(mem);
                //    doc.Process(new HtmlParser(obj.DocumentFreeStyle));
                //    doc.BaseURL = dir;
                //    doc.Save();

                //    return File(mem.ToArray(), "application/msword", fileName + ".docx");
                //}
            }

            await _documentManagementsAppService.CreateOrEdit(obj);
            return View();
        }

        //public async Task<PartialViewResult> ProcessMap(int id)
        //{

        //    var viewModel = from o in _managementReviewRepository.GetAll()
        //                    let Agenda = from a in _managementReviewAgendaRepository.GetAll()
        //                                 where a.ManagementReviewId == o.Id
        //                                 select a
        //                    let Participant = from o1 in _managementReviewParticipantRepository.GetAll()
        //                                      join o2 in _userRepository.GetAll() on o1.ParticipantId equals o2.Id
        //                                      where o1.ParticipantId == o2.Id && o1.ManagementReviewId == o.Id
        //                                      select o2
        //                    let Minutes = from a in _managementReviewAgendaRepository.GetAll()
        //                                  join m in _agendaMinuteRepository.GetAll() on a.Id equals m.AgendaId
        //                                  where a.ManagementReviewId == o.Id && a.Id == m.AgendaId
        //                                  select m
        //                    let Task = from a in _agendaMinuteRepository.GetAll()
        //                               join m in _agendaTaskRepository.GetAll() on a.Id equals m.MasterRecordId
        //                               where m.ModuleId == 1
        //                               select m

        //                    where o.Id == id
        //                    select new GetManagementReviewForViewDto()
        //                    {
        //                        ManagementReview = new ManagementReviewDto
        //                        {
        //                            Objective = o.Objective,
        //                            StartTime = o.StartTime,
        //                            EndTime = o.EndTime,
        //                            MeetingLocation = o.MeetingLocation,
        //                            MeetingType = (from o1 in _ltMeetingTypeRepository.GetAll() where o1.Id == o.MeetingTypeId select o1.MeetingTypeName).FirstOrDefault(),
        //                            OrganizationUnit = (from o1 in _organizationUnitRepository.GetAll() where o1.Id == o.OrganizationUnitId select o1.DisplayName).FirstOrDefault(),
        //                        },
        //                        Agenda = ObjectMapper.Map<List<ManagementReviewAgendaDto>>(Agenda),
        //                        Participant = ObjectMapper.Map<List<UserLoginInfoDto>>(Participant),
        //                        Minutes = ObjectMapper.Map<List<AgendaMinuteDto>>(Minutes),
        //                        Task = ObjectMapper.Map<List<AgendaTaskDto>>(Task)

        //                    };




        //    return PartialView("GetMinutes", viewModel.ToList());
        //}




        private string GetUniqueFileName(string fileName)
            {
                fileName = Path.GetFileName(fileName);
                return Path.GetFileNameWithoutExtension(fileName)
                       + "_"
                       + Guid.NewGuid().ToString().Substring(0, 4)
                       + Path.GetExtension(fileName);
            }

        }
    }