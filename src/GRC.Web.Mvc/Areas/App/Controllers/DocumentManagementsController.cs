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
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Syncfusion.EJ2.DocumentEditor;
using Microsoft.AspNetCore.Cors;
using WDocument = Syncfusion.DocIO.DLS.WordDocument;
using WFormatType = Syncfusion.DocIO.FormatType;
using Syncfusion.EJ2.Spreadsheet;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Syncfusion.EJ2.Diagrams;
using System.ComponentModel;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM;
using System.Net;

using GRC.Status;
using System.Collections;
using AspNetCore.Reporting;
using GRC.WorkManagement;
using Abp.IO.Extensions;
using Abp.UI;
using DinkToPdf;
using DinkToPdf.Contracts;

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
        private readonly IRepository<Todolist> _todolistRepository;
        private readonly IRepository<ProjectFile> _projectFileRepository;
        private readonly IProjectsAppService _projectsAppService;
        private IConverter _converter;

        public DocumentManagementsController(IConverter converter,IProjectsAppService projectsAppService,IRepository<ProjectFile> projectFileRepository,IRepository<Todolist> todolistRepository,TenantManager tenantManager, UserManager userManager, IHostEnvironment env, IRepository<DocumentChangeRight> documentChangeRightRepository, IRepository<DocumentViewRight> documentViewRightRepository, IRepository<DocumentManagementReviewer> documentManagementReviewerRepository, IRepository<MediaType> mediaTypeRepository, IRepository<DocumentFlowLine> documentFlowLineRepository, IDocumentManagementsAppService documentManagementsAppService)
        {
            _documentManagementsAppService = documentManagementsAppService;
            _projectFileRepository = projectFileRepository;
            _documentFlowLineRepository = documentFlowLineRepository;
            _mediaTypeRepository = mediaTypeRepository;
            _documentManagementReviewerRepository = documentManagementReviewerRepository;
            _documentViewRightRepository = documentViewRightRepository;
            _documentChangeRightRepository = documentChangeRightRepository;
            _env = env;
            _userManager = userManager;
            _tenantManager = tenantManager;
            _todolistRepository = todolistRepository;
            _projectsAppService = projectsAppService;
            _converter = converter;
        }

        public async Task<ActionResult> Index()
        {
            var model = new DocumentManagementsViewModel
            {
                FilterText = "",
                DocumentManagementDocumentTypeList = await _documentManagementsAppService.GetAllDocumentTypeForTableDropdown(),
                DocumentManagementDocumentCategoryList = await _documentManagementsAppService.GetAllDocumentCategoryForTableDropdown(),
                DocumentManagementOrganizationUnitList = await _documentManagementsAppService.GetAllOrganizationUnitForTableDropdown(),
                DocumentManagementUserList = await _documentManagementsAppService.GetAllUserForTableDropdown(),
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
        public async Task<ActionResult> CreateOrEdit(int? id,bool IsMOC)
        {

            List<long> MemberedReviewer = null;
            List<long> MemberedViewer = null;
            List<long> MemberedEditor = null;
            ViewBag.IsReviewed = false;
            ViewBag.IsMOC = false;

            List<CreateOrEditDocumentManagementReviewerDto> MemberedReviewers=null;
            GetDocumentManagementForEditOutput getDocumentManagementForEditOutput;
            var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;
            if (IsMOC)
            {
                ViewBag.IsMOC = IsMOC;
                GetDocumentManagementForEditOutput getDocumentManagementForEditOutput1;

                getDocumentManagementForEditOutput1 = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int)id });

                getDocumentManagementForEditOutput = new GetDocumentManagementForEditOutput
                {
                    DocumentManagement = new CreateOrEditDocumentManagementDto
                    {
                        DocumentCategoryId = getDocumentManagementForEditOutput1.DocumentManagement.DocumentCategoryId,
                        DocumentTypeId = getDocumentManagementForEditOutput1.DocumentManagement.DocumentTypeId,
                        DocumentVersion = getDocumentManagementForEditOutput1.DocumentManagement.DocumentVersion,
                        DocumentName = getDocumentManagementForEditOutput1.DocumentManagement.DocumentName,
                        OrganizationUnitId = getDocumentManagementForEditOutput1.DocumentManagement.OrganizationUnitId,
                        DocumentCode = getDocumentManagementForEditOutput1.DocumentManagement.DocumentCode,
                        FileName = getDocumentManagementForEditOutput1.DocumentManagement.FileName,
                        FilePath = getDocumentManagementForEditOutput1.DocumentManagement.FilePath.Replace("Approved Documents", "Draft Documents"),

                    }
                };
                var tenant = _tenantManager.GetByIdAsync(AbpSession.TenantId.Value).Result.TenancyName;

                var Destdir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant + "\\Document Management\\Draft Documents", getDocumentManagementForEditOutput1.OrganizationUnitDisplayName, getDocumentManagementForEditOutput1.DocumentTypeDocumentTypeName);
                var Sourcedir = Path.Combine(_env.ContentRootPath + getDocumentManagementForEditOutput1.DocumentManagement.FilePath.Replace("/", "\\"), getDocumentManagementForEditOutput1.DocumentManagement.FileName);

                if (!Directory.Exists(Destdir))
                {
                    Directory.CreateDirectory(Destdir);
                }
                Destdir = Path.Combine(Destdir, getDocumentManagementForEditOutput1.DocumentManagement.FileName);
                Destdir = Destdir.Replace("/", @"\");
                Sourcedir = Sourcedir.Replace("/", @"\");
                System.IO.File.Copy(Sourcedir, Destdir,true);


                List<DiagramNodeAnnotation> Node1 = new List<DiagramNodeAnnotation>();
                Node1.Add(new DiagramNodeAnnotation() { Content = "Start" });
                List<DiagramNodeAnnotation> Node2 = new List<DiagramNodeAnnotation>();
                Node2.Add(new DiagramNodeAnnotation() { Content = "Alarm Rings" });
                List<DiagramNodeAnnotation> Node3 = new List<DiagramNodeAnnotation>();
                Node3.Add(new DiagramNodeAnnotation() { Content = "Ready to Get Up" });
                List<DiagramNodeAnnotation> Node4 = new List<DiagramNodeAnnotation>();
                Node4.Add(new DiagramNodeAnnotation() { Content = "Climb Out of Bed" });
                List<DiagramNodeAnnotation> Node5 = new List<DiagramNodeAnnotation>();
                Node5.Add(new DiagramNodeAnnotation() { Content = "End" });
                List<DiagramNodeAnnotation> Node6 = new List<DiagramNodeAnnotation>();
                Node6.Add(new DiagramNodeAnnotation() { Content = "Relay" });
                List<DiagramNodeAnnotation> Node7 = new List<DiagramNodeAnnotation>();
                Node7.Add(new DiagramNodeAnnotation() { Content = "Hit Snooze Button", Margin = new DiagramMargin() { Left = 10, Right = 10, Bottom = 10, Top = 10 } });
                List<DiagramNode> Nodes = new List<DiagramNode>();

                List<DiagramConnectorAnnotation> Connector1 = new List<DiagramConnectorAnnotation>();
                Connector1.Add(new DiagramConnectorAnnotation() { Content = "Yes", Style = new DiagramTextStyle() { Fill = "White" } });

                List<DiagramConnectorAnnotation> Connector2 = new List<DiagramConnectorAnnotation>();
                Connector2.Add(new DiagramConnectorAnnotation() { Content = "No", Style = new DiagramTextStyle() { Fill = "White" } });

                Nodes.Add(new DiagramNode()
                {
                    Id = "Start",
                    OffsetX = 250,
                    OffsetY = 60,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#d0f0f1", StrokeColor = "#797979" },
                    Annotations = Node1,
                    Shape = new { type = "Flow", shape = "Terminator" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "Alarm",
                    OffsetX = 250,
                    OffsetY = 160,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#fbfdc5", StrokeColor = "#797979" },
                    Annotations = Node2,
                    Shape = new { type = "Flow", shape = "Process" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "Ready",
                    OffsetX = 250,
                    OffsetY = 260,
                    Width = 100,
                    Height = 80,
                    Style = new DiagramShapeStyle() { Fill = "#c5efaf", StrokeColor = "#797979" },
                    Annotations = Node3,
                    Shape = new { type = "Flow", shape = "Decision" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "Climb",
                    OffsetX = 250,
                    OffsetY = 370,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#fbfdc5", StrokeColor = "#797979" },
                    Annotations = Node4,
                    Shape = new { type = "Flow", shape = "Process" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "End",
                    OffsetX = 250,
                    OffsetY = 460,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#d0f0f1", StrokeColor = "#797979" },
                    Annotations = Node5,
                    Shape = new { type = "Flow", shape = "Terminator" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "Relay",
                    OffsetX = 450,
                    OffsetY = 160,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#f8eee5", StrokeColor = "#797979" },
                    Annotations = Node6,
                    Shape = new { type = "Flow", shape = "Delay" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "Hit",
                    OffsetX = 450,
                    OffsetY = 260,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#fbfdc5", StrokeColor = "#797979" },
                    Annotations = Node7,
                    Shape = new { type = "Flow", shape = "Process" }
                });

                List<DiagramConnector> Connectors = new List<DiagramConnector>();
                Connectors.Add(new DiagramConnector() { Id = "connector1", SourceID = "Start", TargetID = "Alarm", });
                Connectors.Add(new DiagramConnector() { Id = "connector2", SourceID = "Alarm", TargetID = "Ready" });
                Connectors.Add(new DiagramConnector() { Id = "connector3", SourceID = "Ready", TargetID = "Climb", Annotations = Connector1 });
                Connectors.Add(new DiagramConnector() { Id = "connector4", SourceID = "Climb", TargetID = "End" });
                Connectors.Add(new DiagramConnector() { Id = "connector5", SourceID = "Ready", TargetID = "Hit", Annotations = Connector2 });
                Connectors.Add(new DiagramConnector() { Id = "connector6", SourceID = "Hit", TargetID = "Relay" });
                Connectors.Add(new DiagramConnector() { Id = "connector7", SourceID = "Relay", TargetID = "Alarm" });
                ViewBag.nodes = Nodes;
                ViewBag.connectors = Connectors;


                List<DiagramNode> SymbolPaletee = new List<DiagramNode>();
                SymbolPaletee.Add(new DiagramNode() { Id = "Terminator", Shape = new { type = "Flow", shape = "Terminator" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Process", Shape = new { type = "Flow", shape = "Process" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Decision", Shape = new { type = "Flow", shape = "Decision" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Document", Shape = new { type = "Flow", shape = "Document" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "PreDefinedProcess", Shape = new { type = "Flow", shape = "PreDefinedProcess" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "PaperTap", Shape = new { type = "Flow", shape = "PaperTap" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "DirectData", Shape = new { type = "Flow", shape = "DirectData" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "SequentialData", Shape = new { type = "Flow", shape = "SequentialData" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Sort", Shape = new { type = "Flow", shape = "Sort" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "MultiDocument", Shape = new { type = "Flow", shape = "MultiDocument" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Collate", Shape = new { type = "Flow", shape = "Collate" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "SummingJunction", Shape = new { type = "Flow", shape = "SummingJunction" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Or", Shape = new { type = "Flow", shape = "Or" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "InternalStorage", Shape = new { type = "Flow", shape = "InternalStorage" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Extract", Shape = new { type = "Flow", shape = "Extract" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "ManualOperation", Shape = new { type = "Flow", shape = "ManualOperation" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Merge", Shape = new { type = "Flow", shape = "Merge" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "OffPageReference", Shape = new { type = "Flow", shape = "OffPageReference" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "SequentialAccessStorage", Shape = new { type = "Flow", shape = "SequentialAccessStorage" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Annotation", Shape = new { type = "Flow", shape = "Annotation" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Annotation2", Shape = new { type = "Flow", shape = "Annotation2" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Data", Shape = new { type = "Flow", shape = "Data" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Card", Shape = new { type = "Flow", shape = "Card" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Delay", Shape = new { type = "Flow", shape = "Delay" } });



                List<Lane> lanes = new List<Lane>();
                Lane lane1 = new Lane();
                lane1.Id = "lane1";
                lane1.Height = 60;
                lane1.Width = 150;
                lane1.Header = new Header() { Width = 50, Height = 50, Style = new DiagramTextStyle() { StrokeColor = "#757575", FontSize = 11 } };
                lanes.Add(lane1);

                List<Lane> lanes1 = new List<Lane>();
                Lane lane2 = new Lane();
                lane2.Id = "lane2";
                lane2.Height = 150;
                lane2.Width = 60;
                lane2.Header = new Header() { Width = 50, Height = 50, Style = new DiagramTextStyle() { StrokeColor = "#757575", FontSize = 11 } };
                lanes1.Add(lane2);

                List<DiagramNode> swimlanePalette = new List<DiagramNode>();
                Dictionary<string, object> addInfo5 = new Dictionary<string, object>();
                addInfo5.Add("tooltip", "Horizontal swimlane");
                swimlanePalette.Add(new DiagramNode()
                {
                    Id = "stackCanvas1",
                    Height = 60,
                    Width = 140,
                    AddInfo = addInfo5,
                    Shape = new SwimLaneModel()
                    {
                        Type = "SwimLane",
                        Lanes = lanes,
                        Orientation = "Horizontal",
                        IsLane = true
                    },
                    OffsetX = 70,
                    OffsetY = 30
                });
                Dictionary<string, object> addInfo6 = new Dictionary<string, object>();
                addInfo6.Add("tooltip", "Vertical swimlane");
                swimlanePalette.Add(new DiagramNode()
                {
                    Id = "stackCanvas2",
                    Height = 140,
                    Width = 60,
                    AddInfo = addInfo6,
                    Shape = new SwimLaneModel()
                    {
                        Type = "SwimLane",
                        Lanes = lanes1,
                        Orientation = "Vertical",
                        IsLane = true
                    },
                    OffsetX = 70,
                    OffsetY = 30
                });
                Dictionary<string, object> addInfo7 = new Dictionary<string, object>();
                addInfo7.Add("tooltip", "Vertical phase");
                swimlanePalette.Add(new DiagramNode()
                {
                    Id = "verticalPhase",
                    Height = 60,
                    Width = 140,
                    AddInfo = addInfo7,
                    Shape = new SwimLaneModel()
                    {
                        Type = "SwimLane",
                        Orientation = "Horizontal",
                        IsPhase = true
                    }
                });
                Dictionary<string, object> addInfo8 = new Dictionary<string, object>();
                addInfo8.Add("tooltip", "Horizontal phase");
                swimlanePalette.Add(new DiagramNode()
                {
                    Id = "horizontalPhase",
                    Height = 60,
                    Width = 140,
                    AddInfo = addInfo8,
                    Shape = new SwimLaneModel()
                    {
                        Type = "SwimLane",
                        Orientation = "Vertical",
                        IsPhase = true
                    }
                });



                List<DiagramConnector> SymbolPaletteConnectors = new List<DiagramConnector>();
                SymbolPaletteConnectors.Add(new DiagramConnector()
                {
                    Id = "Link1",
                    Type = Segments.Orthogonal,
                    SourcePoint = new DiagramPoint() { X = 0, Y = 0 },
                    TargetPoint = new DiagramPoint() { X = 40, Y = 40 },
                    TargetDecorator = new ConnectorTargetDecoratorConnectors() { Shape = DecoratorShapes.Arrow, Style = new DiagramShapeStyle() { StrokeColor = "#757575", Fill = "#757575" } },
                    Style = new DiagramStrokeStyle() { StrokeWidth = 2, StrokeColor = "#757575" }
                });
                SymbolPaletteConnectors.Add(new DiagramConnector()
                {
                    Id = "Link2",
                    Type = Segments.Orthogonal,
                    SourcePoint = new DiagramPoint() { X = 0, Y = 0 },
                    TargetPoint = new DiagramPoint() { X = 40, Y = 40 },
                    TargetDecorator = new ConnectorTargetDecoratorConnectors() { Shape = DecoratorShapes.None },
                    Style = new DiagramStrokeStyle() { StrokeWidth = 2, StrokeColor = "#757575" }
                });
                SymbolPaletteConnectors.Add(new DiagramConnector()
                {
                    Id = "Link3",
                    Type = Segments.Straight,
                    SourcePoint = new DiagramPoint() { X = 0, Y = 0 },
                    TargetPoint = new DiagramPoint() { X = 40, Y = 40 },
                    TargetDecorator = new ConnectorTargetDecoratorConnectors() { Shape = DecoratorShapes.Arrow, Style = new DiagramShapeStyle() { StrokeColor = "#757575", Fill = "#757575" } },
                    Style = new DiagramStrokeStyle() { StrokeWidth = 2, StrokeColor = "#757575" }
                });
                SymbolPaletteConnectors.Add(new DiagramConnector()
                {
                    Id = "Link4",
                    Type = Segments.Straight,
                    SourcePoint = new DiagramPoint() { X = 0, Y = 0 },
                    TargetPoint = new DiagramPoint() { X = 40, Y = 40 },
                    TargetDecorator = new ConnectorTargetDecoratorConnectors() { Shape = DecoratorShapes.None },
                    Style = new DiagramStrokeStyle() { StrokeWidth = 2, StrokeColor = "#757575" }
                });
                SymbolPaletteConnectors.Add(new DiagramConnector()
                {
                    Id = "Link5",
                    Type = Segments.Bezier,
                    SourcePoint = new DiagramPoint() { X = 0, Y = 0 },
                    TargetPoint = new DiagramPoint() { X = 40, Y = 40 },
                    TargetDecorator = new ConnectorTargetDecoratorConnectors() { Shape = DecoratorShapes.None },
                    Style = new DiagramStrokeStyle() { StrokeWidth = 2, StrokeColor = "#757575" }
                });

                List<SymbolPalettePalette> Palette = new List<SymbolPalettePalette>();
                Palette.Add(new SymbolPalettePalette() { Id = "flow", Expanded = true, Symbols = SymbolPaletee, IconCss = "e-ddb-icons1 e-flow", Title = "Flow Shapes" });
                Palette.Add(new SymbolPalettePalette() { Id = "connectors", Expanded = true, Symbols = SymbolPaletteConnectors, IconCss = "e-ddb-icons1 e-connector", Title = "Connectors" });
                Palette.Add(new SymbolPalettePalette() { Id = "swimlane", Expanded = true, Symbols = swimlanePalette, IconCss = "e-ddb-icons1 e-basic", Title = "Swimlane" });


                ViewBag.Palette = Palette;
                ViewBag.Spconnectors = SymbolPaletteConnectors;
                ViewBag.getNodeDefaults = "getNodeDefaults";

                double[] intervals = { 1, 9, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75 };
                DiagramGridlines grIdLines = new DiagramGridlines()
                { LineColor = "#e0e0e0", LineIntervals = intervals };
                ViewBag.gridLines = grIdLines;

                DiagramMargin margin = new DiagramMargin() { Left = 15, Right = 15, Bottom = 15, Top = 15 };
                ViewBag.margin = margin;
                ViewBag.getSymbolInfo = "getSymbolInfo";
                //getDocumentManagementForEditOutput.DocumentManagement.FilePath= Path.Combine(_env.ContentRootPath + getDocumentManagementForEditOutput.DocumentManagement.FilePath);
            }

            else if (id.HasValue)
            {
                getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int)id });

               
                MemberedViewer = (from o in _documentViewRightRepository.GetAllList()
                                  where o.DocumentManagementId == id
                                  select o.UserId).ToList();
                MemberedEditor = (from o in _documentChangeRightRepository.GetAllList()
                                  where o.DocumentManagementId == id
                                  select o.UserId).ToList();
                MemberedReviewer = (from o in _documentManagementReviewerRepository.GetAllList()
                                  where o.DocumentManagementId == id
                                  select o.ReviewerId).ToList();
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

                List<DiagramNodeAnnotation> Node1 = new List<DiagramNodeAnnotation>();
                Node1.Add(new DiagramNodeAnnotation() { Content = "Start" });
                List<DiagramNodeAnnotation> Node2 = new List<DiagramNodeAnnotation>();
                Node2.Add(new DiagramNodeAnnotation() { Content = "Alarm Rings" });
                List<DiagramNodeAnnotation> Node3 = new List<DiagramNodeAnnotation>();
                Node3.Add(new DiagramNodeAnnotation() { Content = "Ready to Get Up" });
                List<DiagramNodeAnnotation> Node4 = new List<DiagramNodeAnnotation>();
                Node4.Add(new DiagramNodeAnnotation() { Content = "Climb Out of Bed" });
                List<DiagramNodeAnnotation> Node5 = new List<DiagramNodeAnnotation>();
                Node5.Add(new DiagramNodeAnnotation() { Content = "End" });
                List<DiagramNodeAnnotation> Node6 = new List<DiagramNodeAnnotation>();
                Node6.Add(new DiagramNodeAnnotation() { Content = "Relay" });
                List<DiagramNodeAnnotation> Node7 = new List<DiagramNodeAnnotation>();
                Node7.Add(new DiagramNodeAnnotation() { Content = "Hit Snooze Button", Margin = new DiagramMargin() { Left = 10, Right = 10, Bottom = 10, Top = 10 } });
                List<DiagramNode> Nodes = new List<DiagramNode>();

                List<DiagramConnectorAnnotation> Connector1 = new List<DiagramConnectorAnnotation>();
                Connector1.Add(new DiagramConnectorAnnotation() { Content = "Yes", Style = new DiagramTextStyle() { Fill = "White" } });

                List<DiagramConnectorAnnotation> Connector2 = new List<DiagramConnectorAnnotation>();
                Connector2.Add(new DiagramConnectorAnnotation() { Content = "No", Style = new DiagramTextStyle() { Fill = "White" } });

                Nodes.Add(new DiagramNode()
                {
                    Id = "Start",
                    OffsetX = 250,
                    OffsetY = 60,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#d0f0f1", StrokeColor = "#797979" },
                    Annotations = Node1,
                    Shape = new { type = "Flow", shape = "Terminator" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "Alarm",
                    OffsetX = 250,
                    OffsetY = 160,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#fbfdc5", StrokeColor = "#797979" },
                    Annotations = Node2,
                    Shape = new { type = "Flow", shape = "Process" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "Ready",
                    OffsetX = 250,
                    OffsetY = 260,
                    Width = 100,
                    Height = 80,
                    Style = new DiagramShapeStyle() { Fill = "#c5efaf", StrokeColor = "#797979" },
                    Annotations = Node3,
                    Shape = new { type = "Flow", shape = "Decision" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "Climb",
                    OffsetX = 250,
                    OffsetY = 370,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#fbfdc5", StrokeColor = "#797979" },
                    Annotations = Node4,
                    Shape = new { type = "Flow", shape = "Process" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "End",
                    OffsetX = 250,
                    OffsetY = 460,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#d0f0f1", StrokeColor = "#797979" },
                    Annotations = Node5,
                    Shape = new { type = "Flow", shape = "Terminator" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "Relay",
                    OffsetX = 450,
                    OffsetY = 160,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#f8eee5", StrokeColor = "#797979" },
                    Annotations = Node6,
                    Shape = new { type = "Flow", shape = "Delay" }
                });
                Nodes.Add(new DiagramNode()
                {
                    Id = "Hit",
                    OffsetX = 450,
                    OffsetY = 260,
                    Width = 100,
                    Height = 50,
                    Style = new DiagramShapeStyle() { Fill = "#fbfdc5", StrokeColor = "#797979" },
                    Annotations = Node7,
                    Shape = new { type = "Flow", shape = "Process" }
                });

                List<DiagramConnector> Connectors = new List<DiagramConnector>();
                Connectors.Add(new DiagramConnector() { Id = "connector1", SourceID = "Start", TargetID = "Alarm", });
                Connectors.Add(new DiagramConnector() { Id = "connector2", SourceID = "Alarm", TargetID = "Ready" });
                Connectors.Add(new DiagramConnector() { Id = "connector3", SourceID = "Ready", TargetID = "Climb", Annotations = Connector1 });
                Connectors.Add(new DiagramConnector() { Id = "connector4", SourceID = "Climb", TargetID = "End" });
                Connectors.Add(new DiagramConnector() { Id = "connector5", SourceID = "Ready", TargetID = "Hit", Annotations = Connector2 });
                Connectors.Add(new DiagramConnector() { Id = "connector6", SourceID = "Hit", TargetID = "Relay" });
                Connectors.Add(new DiagramConnector() { Id = "connector7", SourceID = "Relay", TargetID = "Alarm" });
                ViewBag.nodes = Nodes;
                ViewBag.connectors = Connectors;


                List<DiagramNode> SymbolPaletee = new List<DiagramNode>();
                SymbolPaletee.Add(new DiagramNode() { Id = "Terminator", Shape = new { type = "Flow", shape = "Terminator" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Process", Shape = new { type = "Flow", shape = "Process" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Decision", Shape = new { type = "Flow", shape = "Decision" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Document", Shape = new { type = "Flow", shape = "Document" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "PreDefinedProcess", Shape = new { type = "Flow", shape = "PreDefinedProcess" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "PaperTap", Shape = new { type = "Flow", shape = "PaperTap" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "DirectData", Shape = new { type = "Flow", shape = "DirectData" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "SequentialData", Shape = new { type = "Flow", shape = "SequentialData" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Sort", Shape = new { type = "Flow", shape = "Sort" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "MultiDocument", Shape = new { type = "Flow", shape = "MultiDocument" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Collate", Shape = new { type = "Flow", shape = "Collate" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "SummingJunction", Shape = new { type = "Flow", shape = "SummingJunction" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Or", Shape = new { type = "Flow", shape = "Or" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "InternalStorage", Shape = new { type = "Flow", shape = "InternalStorage" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Extract", Shape = new { type = "Flow", shape = "Extract" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "ManualOperation", Shape = new { type = "Flow", shape = "ManualOperation" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Merge", Shape = new { type = "Flow", shape = "Merge" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "OffPageReference", Shape = new { type = "Flow", shape = "OffPageReference" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "SequentialAccessStorage", Shape = new { type = "Flow", shape = "SequentialAccessStorage" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Annotation", Shape = new { type = "Flow", shape = "Annotation" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Annotation2", Shape = new { type = "Flow", shape = "Annotation2" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Data", Shape = new { type = "Flow", shape = "Data" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Card", Shape = new { type = "Flow", shape = "Card" } });
                SymbolPaletee.Add(new DiagramNode() { Id = "Delay", Shape = new { type = "Flow", shape = "Delay" } });



                List<Lane> lanes = new List<Lane>();
                Lane lane1 = new Lane();
                lane1.Id = "lane1";
                lane1.Height = 60;
                lane1.Width = 150;
                lane1.Header = new Header() { Width = 50, Height = 50, Style = new DiagramTextStyle() { StrokeColor = "#757575", FontSize = 11 } };
                lanes.Add(lane1);

                List<Lane> lanes1 = new List<Lane>();
                Lane lane2 = new Lane();
                lane2.Id = "lane2";
                lane2.Height = 150;
                lane2.Width = 60;
                lane2.Header = new Header() { Width = 50, Height = 50, Style = new DiagramTextStyle() { StrokeColor = "#757575", FontSize = 11 } };
                lanes1.Add(lane2);

                List<DiagramNode> swimlanePalette = new List<DiagramNode>();
                Dictionary<string, object> addInfo5 = new Dictionary<string, object>();
                addInfo5.Add("tooltip", "Horizontal swimlane");
                swimlanePalette.Add(new DiagramNode()
                {
                    Id = "stackCanvas1",
                    Height = 60,
                    Width = 140,
                    AddInfo = addInfo5,
                    Shape = new SwimLaneModel()
                    {
                        Type = "SwimLane",
                        Lanes = lanes,
                        Orientation = "Horizontal",
                        IsLane = true
                    },
                    OffsetX = 70,
                    OffsetY = 30
                });
                Dictionary<string, object> addInfo6 = new Dictionary<string, object>();
                addInfo6.Add("tooltip", "Vertical swimlane");
                swimlanePalette.Add(new DiagramNode()
                {
                    Id = "stackCanvas2",
                    Height = 140,
                    Width = 60,
                    AddInfo = addInfo6,
                    Shape = new SwimLaneModel()
                    {
                        Type = "SwimLane",
                        Lanes = lanes1,
                        Orientation = "Vertical",
                        IsLane = true
                    },
                    OffsetX = 70,
                    OffsetY = 30
                });
                Dictionary<string, object> addInfo7 = new Dictionary<string, object>();
                addInfo7.Add("tooltip", "Vertical phase");
                swimlanePalette.Add(new DiagramNode()
                {
                    Id = "verticalPhase",
                    Height = 60,
                    Width = 140,
                    AddInfo = addInfo7,
                    Shape = new SwimLaneModel()
                    {
                        Type = "SwimLane",
                        Orientation = "Horizontal",
                        IsPhase = true
                    }
                });
                Dictionary<string, object> addInfo8 = new Dictionary<string, object>();
                addInfo8.Add("tooltip", "Horizontal phase");
                swimlanePalette.Add(new DiagramNode()
                {
                    Id = "horizontalPhase",
                    Height = 60,
                    Width = 140,
                    AddInfo = addInfo8,
                    Shape = new SwimLaneModel()
                    {
                        Type = "SwimLane",
                        Orientation = "Vertical",
                        IsPhase = true
                    }
                });



                List<DiagramConnector> SymbolPaletteConnectors = new List<DiagramConnector>();
                SymbolPaletteConnectors.Add(new DiagramConnector()
                {
                    Id = "Link1",
                    Type = Segments.Orthogonal,
                    SourcePoint = new DiagramPoint() { X = 0, Y = 0 },
                    TargetPoint = new DiagramPoint() { X = 40, Y = 40 },
                    TargetDecorator = new ConnectorTargetDecoratorConnectors() { Shape = DecoratorShapes.Arrow, Style = new DiagramShapeStyle() { StrokeColor = "#757575", Fill = "#757575" } },
                    Style = new DiagramStrokeStyle() { StrokeWidth = 2, StrokeColor = "#757575" }
                });
                SymbolPaletteConnectors.Add(new DiagramConnector()
                {
                    Id = "Link2",
                    Type = Segments.Orthogonal,
                    SourcePoint = new DiagramPoint() { X = 0, Y = 0 },
                    TargetPoint = new DiagramPoint() { X = 40, Y = 40 },
                    TargetDecorator = new ConnectorTargetDecoratorConnectors() { Shape = DecoratorShapes.None },
                    Style = new DiagramStrokeStyle() { StrokeWidth = 2, StrokeColor = "#757575" }
                });
                SymbolPaletteConnectors.Add(new DiagramConnector()
                {
                    Id = "Link3",
                    Type = Segments.Straight,
                    SourcePoint = new DiagramPoint() { X = 0, Y = 0 },
                    TargetPoint = new DiagramPoint() { X = 40, Y = 40 },
                    TargetDecorator = new ConnectorTargetDecoratorConnectors() { Shape = DecoratorShapes.Arrow, Style = new DiagramShapeStyle() { StrokeColor = "#757575", Fill = "#757575" } },
                    Style = new DiagramStrokeStyle() { StrokeWidth = 2, StrokeColor = "#757575" }
                });
                SymbolPaletteConnectors.Add(new DiagramConnector()
                {
                    Id = "Link4",
                    Type = Segments.Straight,
                    SourcePoint = new DiagramPoint() { X = 0, Y = 0 },
                    TargetPoint = new DiagramPoint() { X = 40, Y = 40 },
                    TargetDecorator = new ConnectorTargetDecoratorConnectors() { Shape = DecoratorShapes.None },
                    Style = new DiagramStrokeStyle() { StrokeWidth = 2, StrokeColor = "#757575" }
                });
                SymbolPaletteConnectors.Add(new DiagramConnector()
                {
                    Id = "Link5",
                    Type = Segments.Bezier,
                    SourcePoint = new DiagramPoint() { X = 0, Y = 0 },
                    TargetPoint = new DiagramPoint() { X = 40, Y = 40 },
                    TargetDecorator = new ConnectorTargetDecoratorConnectors() { Shape = DecoratorShapes.None },
                    Style = new DiagramStrokeStyle() { StrokeWidth = 2, StrokeColor = "#757575" }
                });

                List<SymbolPalettePalette> Palette = new List<SymbolPalettePalette>();
                Palette.Add(new SymbolPalettePalette() { Id = "flow", Expanded = true, Symbols = SymbolPaletee, IconCss = "e-ddb-icons1 e-flow", Title = "Flow Shapes" });
                Palette.Add(new SymbolPalettePalette() { Id = "connectors", Expanded = true, Symbols = SymbolPaletteConnectors, IconCss = "e-ddb-icons1 e-connector", Title = "Connectors" });
                Palette.Add(new SymbolPalettePalette() { Id = "swimlane", Expanded = true, Symbols = swimlanePalette, IconCss = "e-ddb-icons1 e-basic", Title = "Swimlane" });


                ViewBag.Palette = Palette;
                ViewBag.Spconnectors = SymbolPaletteConnectors;
                ViewBag.getNodeDefaults = "getNodeDefaults";

                double[] intervals = { 1, 9, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75, 0.25, 9.75 };
                DiagramGridlines grIdLines = new DiagramGridlines()
                { LineColor = "#e0e0e0", LineIntervals = intervals };
                ViewBag.gridLines = grIdLines;

                DiagramMargin margin = new DiagramMargin() { Left = 15, Right = 15, Bottom = 15, Top = 15 };
                ViewBag.margin = margin;
                ViewBag.getSymbolInfo = "getSymbolInfo";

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
                DocumentManagementUserList = await _documentManagementsAppService.UserListWithDepartment(),
                DocumentManagementControllerList= await _documentManagementsAppService.GetAllDocumentControllerForTableDropdown(),
                MemberedEditor = MemberedEditor,
                MemberedReviewer = MemberedReviewer,
                MemberedViewer = MemberedViewer,
                LoginUserName=Username
            };



            return View(viewModel);
        }


        public async Task<ActionResult> CreateOrEditForMaster(int? id)
        {

            List<long> MemberedReviewer = null;
            List<long> MemberedViewer = null;
            List<long> MemberedEditor = null;
            ViewBag.IsReviewed = false;
            List<CreateOrEditDocumentManagementReviewerDto> MemberedReviewers = null;
            GetDocumentManagementForEditOutput getDocumentManagementForEditOutput;
            var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

            if (id.HasValue)
            {
                getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int)id });


                //MemberedViewer = (from o in _documentViewRightRepository.GetAllList()
                //                  where o.DocumentManagementId == id
                //                  select o.UserId).ToList();
                //MemberedEditor = (from o in _documentChangeRightRepository.GetAllList()
                //                  where o.DocumentManagementId == id
                //                  select o.UserId).ToList();
                MemberedReviewer = (from o in _documentManagementReviewerRepository.GetAllList()
                                    where o.DocumentManagementId == id
                                    select o.ReviewerId).ToList();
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
                DocumentManagementUserList = await _documentManagementsAppService.UserListWithDepartment(),
             //   MemberedEditor = MemberedEditor,
                MemberedReviewer = MemberedReviewer,
             //   MemberedViewer = MemberedViewer,
                LoginUserName = Username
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
        public async Task<ViewComponentResult> UpdateCommentVC(int? MasterRecordId, int? ModuleId, long? Approver, long? DocController, long? CreatorId)
        {

            return ViewComponent("AppComments", new { MasterRecordId = MasterRecordId, ModuleId = ModuleId,  Approver= Approver, DocController = DocController, CreatorId= CreatorId });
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

        public async Task<PartialViewResult> TransferFile(int id, int Type)
        {
            var getProjectForViewDto = await _projectsAppService.GetProjectChilds(id, Type);
            ViewBag.Type = Type;
            return PartialView("_TransferFile", getProjectForViewDto.Where(c => c.Project.Type != 4).ToList());
        }

       

        [HttpPost]
        public async Task<ActionResult> AddSingleFile(IFormCollection form)
        {
            int Id = 0;
            var filedata = await _projectFileRepository.GetAsync(Convert.ToInt32(form["id"]));
            var allRelatedFiles = _projectFileRepository.GetAll().Where(c => c.DocumentName == filedata.DocumentName).ToList();
            foreach (var itm in allRelatedFiles)
            {
                var data = await _projectFileRepository.GetAsync(itm.Id);
                data.ActiveFile = false;
                data.CurrentFile = false;
                await _projectFileRepository.UpdateAsync(data);
            }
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

                byte[] fileBytes;
                using (var stream = file.OpenReadStream())
                {
                    fileBytes = stream.GetAllBytes();
                    //long fileSizeibKbs = fileSizeibBytes / 1024;
                    //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                }
                ProjectFile Pf = new ProjectFile();
                Pf.FileExtension = Path.GetExtension(file.FileName);
                Pf.Bytes = fileBytes;
                Pf.ContentType = file.ContentType;
                Pf.FileName = file.FileName;
                Pf.DocumentName = filedata.DocumentName;
                Pf.FileSize = file.Length;
                Pf.RecordId = filedata.RecordId;
                Pf.ParentId = filedata.Id;
                Pf.ActiveFile = true;
                Pf.CurrentFile = true;
                Pf.RetentionType = 1;
                Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Project;
                if (AbpSession.TenantId != null)
                {
                    Pf.TenantId = (int?)AbpSession.TenantId;
                }
                Id = await _projectFileRepository.InsertAndGetIdAsync(Pf);
                await CurrentUnitOfWork.SaveChangesAsync();

            }


            return Json(Id);
        }
        public async Task<PartialViewResult> FileExplorer(int id)
        {
            var ProjectUserList = await _projectsAppService.GetProjectUsers(id); //await _projectsAppService.UserListWithDepartment();

            var getProjectForViewDto = await _projectsAppService.GetProjectChilds(id, 1);
            // var data = getProjectForViewDto.Where(c => c.Project.Type == 3 || c.ProjectFiles.Count!=0).ToList();


            return PartialView("_FileExplorer", getProjectForViewDto);
        }


        [HttpPost]
        public async Task<ActionResult> AddFile(CreateOrEditDocumentManagementDto obj, IFormCollection Form)
        {

            var Id = await _documentManagementsAppService.CreateOrEdit(obj);
            ProjectFile Pf = new ProjectFile();

            if (obj.DocumentTemplateType == 2)
            {
                var globalSettings = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = DinkToPdf.Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10 },
                    DocumentTitle = obj.DocumentName
                };
                var objectSettings = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = obj.ProcessList,
                 //   WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "assets", "styles.css") },
                    HeaderSettings = { FontName = "Arial", FontSize = 9, Right = "Page [page] of [toPage]", Line = true },
                    FooterSettings = { FontName = "Arial", FontSize = 9, Line = true, Center = "Report Footer" }
                };
                var pdf = new HtmlToPdfDocument()
                {
                    GlobalSettings = globalSettings,
                    Objects = { objectSettings }
                };
                var file = _converter.Convert(pdf);
                Pf.FileExtension = ".pdf";
                Pf.Bytes = file;
                Pf.ContentType = "application/pdf";
                Pf.FileName = obj.DocumentName;
                Pf.DocumentName = obj.DocumentName;
                Pf.FileSize = file.Length;
                Pf.RecordId = (int)Id;
                Pf.ActiveFile = true;
                Pf.RetentionType = 1;
                Pf.DocumentNo = obj.DocumentCode;
                Pf.Version = 1;
                Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document;
                if (AbpSession.TenantId != null)
                {
                    Pf.TenantId = (int?)AbpSession.TenantId;
                }
                await _projectFileRepository.InsertAsync(Pf);
                await CurrentUnitOfWork.SaveChangesAsync();
                //    var ProcessList = JsonConvert.Deseriali
                //    zeObject<List<DocumentProcessDto>>(obj.ProcessList);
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

                        byte[] fileBytes;
                        using (var stream = file.OpenReadStream())
                        {
                            fileBytes = stream.GetAllBytes();
                            //long fileSizeibKbs = fileSizeibBytes / 1024;
                            //long fileSizeibMbs = fileSizeibBytes / (1024 * 1024);
                        }
                        Pf.FileExtension = Path.GetExtension(file.FileName);
                        Pf.Bytes = fileBytes;
                        Pf.ContentType = file.ContentType;
                        Pf.FileName = file.FileName;
                        Pf.DocumentName = file.FileName;
                        Pf.FileSize = file.Length;
                        Pf.RecordId = (int)Id;
                        Pf.ActiveFile = true;
                        Pf.RetentionType = 1;
                        Pf.DocumentNo = obj.DocumentCode;
                        Pf.Version = 1;
                        Pf.ModuleId = (int?)GRC.Status.ModuleStatusNames.ChatModuleName.Document;
                        if (AbpSession.TenantId != null)
                        {
                            Pf.TenantId = (int?)AbpSession.TenantId;
                        }
                        await _projectFileRepository.InsertAsync(Pf);
                        await CurrentUnitOfWork.SaveChangesAsync();
                    
                }

            }
            return Json(Pf.Id);
        }

        [HttpPost]
        public async Task<ViewComponentResult> GetStatsVC()
        {

            return ViewComponent("DocumentManagementStats");
        }

        public async Task<PartialViewResult> SendTask(int id,string title,string description)
        {
            ViewBag.UserList = await _documentManagementsAppService.GetAllUserForDM(id);
            ViewBag.Selected = await _documentManagementsAppService.GetSelectedUserForDM(id);

            //var todo = (from td in _todolistRepository.GetAll()
            //            where td.MasterRecordId == id && td.ModuleId == Convert.ToInt32(ModuleStatusNames.ChatModuleName.Document)
            //            select td.AssignedTo).ToList();
            ViewBag.val = null;

            if (ViewBag.Selected.Count == 0)
            {
                //ViewBag.MemberedViewer = (from o in _documentViewRightRepository.GetAllList()
                //                          where o.DocumentManagementId == id
                //                          select o.UserId).ToList();
                //if (ViewBag.MemberedViewer.Count != 0)
                //{
                //    ViewBag.val = new[] { string.Join(",",ViewBag.MemberedViewer) };
                //}
                //ViewBag.MemberedEditor = (from o in _documentChangeRightRepository.GetAllList()
                //                          where o.DocumentManagementId == id
                //                          select o.UserId).ToList();
                //if (ViewBag.MemberedEditor.Count != 0)
                //{
                //    ViewBag.val = new[] { string.Join(",", ViewBag.MemberedViewer) };
                //}
                ViewBag.MemberedReviewer = (from o in _documentManagementReviewerRepository.GetAllList()
                                            where o.DocumentManagementId == id
                                            select o.ReviewerId).ToList();
                if (ViewBag.MemberedReviewer.Count != 0)
                {
                    ViewBag.val = new[] { string.Join(",", ViewBag.MemberedReviewer) };
                }
           }
            //else
            //{
            //    ViewBag.val = new[] { string.Join(",", todo) };

            //}
            ViewBag.Id = id;
            ViewBag.Title = title +" document is ready";
            ViewBag.Description = description;
            if (ViewBag.val == null)
            {
                ViewBag.Users = new MultiSelectList(ViewBag.UserList, "Id", "DisplayName");
            }
            else
            {
                ViewBag.Users = new MultiSelectList(ViewBag.UserList, "Id", "DisplayName", ViewBag.val[0]);

            }

            return PartialView("_SendTask");

        }
        public async Task<PartialViewResult> DraftDoc(CreateOrEditDocumentManagementDto obj)
        {

            return PartialView("_DraftDoc", obj);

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


        [HttpPost]
        public async Task<ActionResult> ByDocCategoryCount()
        {
            IEnumerable<dynamic> ByDocCategoryCount = await _documentManagementsAppService.ByDocCategoryCount();

            if (ByDocCategoryCount.Count() != 0)
            {

                ViewBag.ByDocCategoryCount = JsonConvert.SerializeObject(ChartData(ByDocCategoryCount));
            }
            return PartialView("_ByDocCategoryCount");
        }


        [HttpPost]
        public async Task<ActionResult> ByDocTypeCount()
        {
            IEnumerable<dynamic> ByDocTypeCount = await _documentManagementsAppService.ByDocTypeCount();

            if (ByDocTypeCount.Count() != 0)
            {

                ViewBag.ByDocTypeCount = JsonConvert.SerializeObject(ChartData(ByDocTypeCount));
            }
            return PartialView("_ByDocTypeCount");
        }

        [HttpPost]
        public async Task<ActionResult> Print()
        {
            string mime = "";
            int ext = 1;
            var path = _env.ContentRootPath + "\\wwwroot\\Reports\\RiskReport.rdlc";
            Dictionary<string,string> parameters = new Dictionary<string, string>();
            parameters.Add("asd", "Risk");
            LocalReport report = new LocalReport(path);
           var resutl= report.Execute(RenderType.Pdf, ext, parameters, mime);
            return File(resutl.MainStream,"application/pdf");
        }

        [HttpPost]
        public async Task<ActionResult> DMCategoryByDepartmentChart()
        {
            IEnumerable<dynamic> DMCategoryByDepartmentChart = await _documentManagementsAppService.DMCategoryByDepartmentChart();

            if (DMCategoryByDepartmentChart.Count() != 0)
            {

                ViewBag.DMCategoryByDepartmentChart = JsonConvert.SerializeObject(ChartData(DMCategoryByDepartmentChart));
            }
            return PartialView("_DMCategoryByDepartmentChart");
        }


        [HttpPost]
        public async Task<ActionResult> DMTypeByDepartmentChart()
        {
            IEnumerable<dynamic> DMTypeByDepartmentChart = await _documentManagementsAppService.DMTypeByDepartmentChart();

            if (DMTypeByDepartmentChart.Count() != 0)
            {

                ViewBag.DMTypeByDepartmentChart = JsonConvert.SerializeObject(ChartData(DMTypeByDepartmentChart));
            }
            return PartialView("_DMTypeByDepartmentChart");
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
              Syncfusion.DocIO.DLS.WordDocument document = new Syncfusion.DocIO.DLS.WordDocument(outputStream, Syncfusion.DocIO.FormatType.Docx);
            //Iterates into all the revisions in Word document
            //for (int i = document.Revisions.Count - 1; i >= 0; i--)
            //{
            //    //Checks the author of current revision and accepts it.
            //    if (document.Revisions[i].Author == getDocumentManagementForEditOutput.UserName)
            //        document.Revisions[i].Accept();
            //    //Resets to last item when accept the moving related revisions.
            //    if (i > document.Revisions.Count - 1)
            //        i = document.Revisions.Count;

            //    if (document.Revisions[i].Author == getDocumentManagementForEditOutput.UserName)
            //        document.Revisions[i].Reject();
            //    //Resets to last item when reject the moving related revisions.
            //    if (i > document.Revisions.Count - 1)
            //        i = document.Revisions.Count;
            //}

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
        public async Task<string> LoadDefault([FromQuery] string filePath, [FromQuery] string fileName)
        {
          //  string tenant = "Next Level";

           
          //      tenant = _tenantManager.GetByIdAsync(tenantId).Result.TenancyName;
         //  var getDocumentManagementForEditOutput = await _documentManagementsAppService.GetDocumentManagementForEdit(new EntityDto { Id = (int)id });

            // Add your code to get files from database
            var dir = Path.Combine(_env.ContentRootPath + filePath.Replace("/", "\\"), fileName);

            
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
            var dir = Path.Combine(_env.ContentRootPath + getDocumentManagementForEditOutput.DocumentManagement.FilePath.Replace("/", "\\"), getDocumentManagementForEditOutput.DocumentManagement.FileName);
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
    [Route("Load")]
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
                        string fileName = jsonObject["document"].Split(new string[] { "://" }, StringSplitOptions.None)[0];

                        if (fileName == "http" || fileName == "https")
                        {
                            WebClient WebClient = new WebClient();

                            byte[] pdfDoc = WebClient.DownloadData(jsonObject["document"]);

                            stream = new MemoryStream(pdfDoc);
                        }
                        else
                        {
                            return this.Content(jsonObject["document"] + " is not found");
                        }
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
    [Route("RenderPdfPages")]
        [IgnoreAntiforgeryToken]
        public IActionResult RenderPdfPages([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        object jsonResult = pdfviewer.GetPage(jsonObject);
        return Content(JsonConvert.SerializeObject(jsonResult));
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("RenderAnnotationComments")]
        [IgnoreAntiforgeryToken]
        public IActionResult RenderAnnotationComments([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        object jsonResult = pdfviewer.GetAnnotationComments(jsonObject);
        return Content(JsonConvert.SerializeObject(jsonResult));
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("Unload")]
        [IgnoreAntiforgeryToken]
        public IActionResult Unload([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        pdfviewer.ClearCache(jsonObject);
        return this.Content("Document cache is cleared");
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("RenderThumbnailImages")]
        [IgnoreAntiforgeryToken]
        public IActionResult RenderThumbnailImages([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        object result = pdfviewer.GetThumbnailImages(jsonObject);
        return Content(JsonConvert.SerializeObject(result));
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("Bookmarks")]
        [IgnoreAntiforgeryToken]
        public IActionResult Bookmarks([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        object jsonResult = pdfviewer.GetBookmarks(jsonObject);
        return Content(JsonConvert.SerializeObject(jsonResult));
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("Download")]
        [IgnoreAntiforgeryToken]
        public IActionResult Download([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        string documentBase = pdfviewer.GetDocumentAsBase64(jsonObject);
        return Content(documentBase);
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("PrintImages")]
        [IgnoreAntiforgeryToken]
        public IActionResult PrintImages([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        object pageImage = pdfviewer.GetPrintImage(jsonObject);
        return Content(JsonConvert.SerializeObject(pageImage));
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("ExportAnnotations")]
        [IgnoreAntiforgeryToken]
        public IActionResult ExportAnnotations([FromBody] Dictionary<string, string> jsonObject)
    {
        PdfRenderer pdfviewer = new PdfRenderer(_cache);
        string jsonResult = pdfviewer.ExportAnnotation(jsonObject);
        return Content(jsonResult);
    }
    [AcceptVerbs("Post")]
    [HttpPost]
    [Route("ImportAnnotations")]
        [IgnoreAntiforgeryToken]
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
       var Sourcedir = Path.Combine(_env.ContentRootPath + document.Replace("/", "\\"));

            if (System.IO.File.Exists(Sourcedir))
                documentPath = Sourcedir;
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



    internal class SwimLaneModel
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("type")]
        [JsonProperty("type")]
        public string Type { get; set; }

        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("lanes")]
        [JsonProperty("lanes")]
        public List<Lane> Lanes { get; set; }

        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("orientation")]
        [JsonProperty("orientation")]
        public string Orientation { get; set; }

        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("isLane")]
        [JsonProperty("isLane")]
        public bool IsLane { get; set; }

        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("isPhase")]
        [JsonProperty("isPhase")]
        public bool IsPhase { get; set; }
    }

    public class SwimLane
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("type")]
        [JsonProperty("type")]
        public string Type
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("header")]
        [JsonProperty("header")]
        public Header Header
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("lanes")]
        [JsonProperty("lanes")]
        public List<Lane> Lanes
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("phases")]
        [JsonProperty("phases")]
        public List<Phase> Phases
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("phaseSize")]
        [JsonProperty("phaseSize")]
        public double PhaseSize
        {
            get;
            set;
        }
    }

    public class Header
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("annotation")]
        [JsonProperty("annotation")]
        public object Annotation
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("height")]
        [JsonProperty("height")]
        public double Height
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("width")]
        [JsonProperty("width")]
        public double Width
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("orientation")]
        [JsonProperty("orientation")]
        public string Orientation
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("style")]
        [JsonProperty("style")]
        public DiagramTextStyle Style
        {
            get;
            set;
        }
    }

    public class Lane
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("id")]
        [JsonProperty("id")]
        public string Id
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("header")]
        [JsonProperty("header")]
        public Header Header
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("style")]
        [JsonProperty("style")]
        public DiagramTextStyle Style
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("height")]
        [JsonProperty("height")]
        public double Height
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("width")]
        [JsonProperty("width")]
        public double Width
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("children")]
        [JsonProperty("children")]
        public List<DiagramNode> Children
        {
            get;
            set;
        }
    }

    public class Phase
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("id")]
        [JsonProperty("id")]
        public string Id
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("offset")]
        [JsonProperty("offset")]
        public double Offset
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("style")]
        [JsonProperty("style")]
        public DiagramTextStyle Style
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("header")]
        [JsonProperty("header")]
        public Header Header
        {
            get;
            set;
        }
    }

    public class MenuItems
    {
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("text")]
        [JsonProperty("text")]
        public string Text
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("id")]
        [JsonProperty("id")]
        public string Id
        {
            get;
            set;
        }
        [DefaultValue(null)]
        [Microsoft.AspNetCore.Razor.TagHelpers.HtmlAttributeName("target")]
        [JsonProperty("target")]
        public string Target
        {
            get;
            set;
        }
    }
}
