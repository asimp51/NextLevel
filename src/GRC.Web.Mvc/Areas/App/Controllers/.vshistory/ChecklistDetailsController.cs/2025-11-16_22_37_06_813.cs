using System;
using System.Data;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.ChecklistMasters;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.InternalAudit;
using GRC.InternalAudit.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.Domain.Repositories;
using GRC.LookUps;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using ExcelDataReader;
using System.IO;
using Microsoft.AspNetCore.Http;
using GRC.LookUps.Dtos;
using Newtonsoft.Json;
using Abp.Web.Models;
using GRC.QMS.App.InternalAudit;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Web.Areas.App.Models.ChecklistDetails;
using Microsoft.Office.Interop.Excel;
using System.Data.OleDb;
using Abp.Domain.Uow;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using GRC.Authorization.Users;
using GRC.MultiTenancy;
using Microsoft.Extensions.Hosting;
using Abp.Runtime.Session;
using NPOI.HSSF.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System.Text;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using GRC.FileStorage;
using GRC.WorkManagement.Dtos;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ChecklistDetails)]
    public class ChecklistDetailsController : GRCControllerBase
    {
        private readonly IChecklistDetailsAppService _checklistDetailsAppService;
         private readonly IChecklistMastersAppService _checklistMastersAppService;
        private readonly IRepository<ChecklistDetail> _checklistDetailRepository;

        private readonly IRepository<ChecklistMaster> _checklistMastersRepository;
        private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;

        private readonly IRepository<ManagementSystemType> _managementSystemTypeRepository;
        private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        private readonly IBlobMethods _blobMethods;

        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;

        private readonly UserManager _userManager;
        private readonly TenantManager _tenantManager;
        private readonly IHostEnvironment _env;
        public ChecklistDetailsController(IBlobMethods blobMethods,IHostEnvironment env,TenantManager tenantManager,UserManager userManager,IUnitOfWorkManager unitOfWorkManager,IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,IChecklistDetailsAppService checklistDetailsAppService,IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository, IRepository<ChecklistMaster> checklistMastersRepository, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<OrganizationProcess> organizationProcessRepository, IRepository<ManagementSystemType> managementSystemTypeRepository, IChecklistMastersAppService checklistMastersAppService)
        {
            _blobMethods = blobMethods;
            _unitOfWorkManager = unitOfWorkManager;
            _checklistDetailsAppService = checklistDetailsAppService;
            _checklistDetailRepository = checklistDetailRepository;
            _checklistMastersAppService = checklistMastersAppService;
            _checklistMastersRepository = checklistMastersRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _managementSystemTypeRepository = managementSystemTypeRepository;
            _organizationProcessRepository = organizationProcessRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
            _internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
            _env = env;
            _userManager = userManager;
            _tenantManager = tenantManager;
        }

        public ActionResult Index()
        {
            var model = new ChecklistDetailsViewModel
			{
				FilterText = ""
			};

            return View(model);
        }

        [AbpMvcAuthorize(AppPermissions.Pages_ChecklistDetails_Create, AppPermissions.Pages_ChecklistDetails_Edit)]
        public async Task<PartialViewResult> CreateOrEditModal(int? id)
        {
            GetChecklistDetailForEditOutput getChecklistDetailForEditOutput;

            if (id.HasValue)
            {
                getChecklistDetailForEditOutput = await _checklistDetailsAppService.GetChecklistDetailForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getChecklistDetailForEditOutput = new GetChecklistDetailForEditOutput
                {
                    ChecklistDetail = new CreateOrEditChecklistDetailDto()
                };
            }

            var viewModel = new CreateOrEditChecklistDetailModalViewModel()
            {
                ChecklistDetail = getChecklistDetailForEditOutput.ChecklistDetail
            };

            return PartialView("_CreateOrEditModal", viewModel);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ChecklistDetails_Create, AppPermissions.Pages_ChecklistDetails_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetChecklistDetailForEditOutput getChecklistDetailForEditOutput = new GetChecklistDetailForEditOutput();
          
            ChecklistMasterDto ChecklistMasterSingle = new ChecklistMasterDto();

        
            List<OrganizationProcessDto> OrganizationProcess = null;
            //if (TempData["checklistDetail"] != null)
            //{
            //    // ViewBag.Data = JsonConvert.DeserializeObject<System.Data.DataTable>(TempData["checklistDetail"].ToString());
            //    ViewBag.Data = JsonConvert.DeserializeObject<string>(TempData["checklistDetail"].ToString());

            //   ViewBag.FilePath = JsonConvert.DeserializeObject<string>(TempData["FilePath"].ToString());

            //       getChecklistDetailForEditOutput.ChecklistDetail = new CreateOrEditChecklistDetailDto();
            //    //   getChecklistDetailForEditOutput.ChecklistDetail= JsonConvert.DeserializeObject<CreateOrEditChecklistDetailDto>(TempData["checklistDetail"].ToString());
            //    //   OrganizationProcess = _organizationProcessRepository.GetAllList();

            //}
            //else
            if (id.HasValue)
            {
                getChecklistDetailForEditOutput = await _checklistDetailsAppService.GetChecklistDetailForEdit(new EntityDto { Id = (int)id });

                string fileExt = Path.GetExtension(getChecklistDetailForEditOutput.ChecklistDetail.FilePath);

                string tenant = "Next Level";

                if (AbpSession.TenantId != null)
                {
                    tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
                }
                string DirPath = "/Clients/" + tenant  + "/Checklists/";

                string FPath = getChecklistDetailForEditOutput.ChecklistDetail.FilePath;

                ViewBag.FilePath = FPath;
                TempData["FilePath"] = FPath;
                var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant + "\\Checklists");
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                string filePath = Path.Combine(dir, FPath);
            
                //Uri siteUri = new Uri("http://www.contoso.com/");
                using (var stream1 = System.IO.File.Create(filePath))
                {
                    stream1.Write(getChecklistDetailForEditOutput.ChecklistDetail.Bytes, 0, getChecklistDetailForEditOutput.ChecklistDetail.Bytes.Length);

                }
                StringBuilder sb = new StringBuilder();

                ISheet sheet;

                using (var stream = System.IO.File.Open(filePath, FileMode.Open, FileAccess.Read))
                {
                    stream.Position = 0;

                    if (fileExt == ".xls")

                    {

                        HSSFWorkbook hssfwb = new HSSFWorkbook(stream); //This will read the Excel 97-2000 formats  

                        sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook  
                        hssfwb.MissingCellPolicy = MissingCellPolicy.CREATE_NULL_AS_BLANK;

                    }

                    else

                    {

                        XSSFWorkbook hssfwb = new XSSFWorkbook(stream); //This will read 2007 Excel format  

                        sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook   
                        hssfwb.MissingCellPolicy = MissingCellPolicy.CREATE_NULL_AS_BLANK;
                    }

                    IRow headerRow = sheet.GetRow(0); //Get Header Row

                    int cellCount = headerRow.LastCellNum;

                    sb.Append("<table id='checklist' class='table m-0 table-responsive-sm table-striped  table-bordered table-hover'><thead>");

                    for (int j = 0; j < cellCount; j++)

                    {

                        NPOI.SS.UserModel.ICell cell = headerRow.GetCell(j);
                        List<int> Orpr = new List<int>();
                        if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                        if (j > 4)
                        {
                            var isExist = (from op in _organizationProcessRepository.GetAll()
                                           where op.OrganizationProcessName == cell.ToString()
                                           select op).FirstOrDefault();
                            if (isExist == null)
                            {
                                OrganizationProcess organizationProcess = new OrganizationProcess();
                                organizationProcess.OrganizationProcessName = cell.ToString();
                                if (AbpSession.TenantId != null)
                                {
                                    organizationProcess.TenantId = (int?)AbpSession.TenantId;
                                }
                                var Oid = await _organizationProcessRepository.InsertAndGetIdAsync(organizationProcess);
                                await CurrentUnitOfWork.SaveChangesAsync();
                                Orpr.Add(Oid);
                                sb.Append("<th contenteditable='true' id='j-" + j + "' data-id='" + Oid + "'>" + cell.ToString() + "</th>");

                            }
                            else
                            {

                                Orpr.Add(isExist.Id);

                                sb.Append("<th contenteditable='true' id='j-" + j + "' data-id='" + isExist.Id + "'>" + cell.ToString() + "</th>");
                            }
                        }
                        else
                        {

                            sb.Append("<th contenteditable='true'>" + cell.ToString() + "</th>");
                        }


                    }

                    sb.Append("</thead>");

                    sb.AppendLine("<tr>");

                    for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++) //Read Excel File

                    {


                        IRow row = sheet.GetRow(i);

                        if (row == null) continue;

                        if (row.Cells.All(d => d.CellType == CellType.Blank)) continue;
                        for (int colNumber = 0; colNumber < cellCount; colNumber++)
                        {
                            ICell cell = row.GetCell(colNumber, MissingCellPolicy.CREATE_NULL_AS_BLANK);

                            sb.Append("<td contenteditable='true'>" + cell.ToString() + "</td>");
                        }

                        //for (int j = row.FirstCellNum; j < cellCount; j++)

                        //{

                        //    if (row.GetCell(j) != null)

                        //        sb.Append("<td>" + row.GetCell(j).ToString() + "</td>");

                        //}

                        sb.AppendLine("</tr>");

                    }

                    sb.Append("</table>");





                }


                ////////////////////////////////////////////////////////////////////////////////////
                TempData["checklistDetail"] = JsonConvert.SerializeObject(sb.ToString());
                ViewBag.Data = JsonConvert.DeserializeObject<string>(TempData["checklistDetail"].ToString());

                //commented on 5-3-2022

                ////getChecklistDetailForEditOutput.ChecklistDetail = new CreateOrEditChecklistDetailDto();

                ////var data = _checklistDetailRepository.GetAll()
                ////          .Include(c => c.ChecklistMasters)
                ////          .ThenInclude(d => d.ChecklistSubClauses)
                ////          .ThenInclude(e => e.ChecklistQuestions)
                ////          .ThenInclude(e=>e.ChecklistQuestionOrganizationProcesses).Where(c => c.Id == id.Value).ToList();
                ////getChecklistDetailForEditOutput.ChecklistDetail = ObjectMapper.Map<CreateOrEditChecklistDetailDto>(data[0]);
                //getChecklistDetailForEditOutput = await _checklistDetailsAppService.GetChecklistDetailForEdit(new EntityDto { Id = (int) id });
                //           ChecklistMaster = ObjectMapper.Map<List<ChecklistMasterDto>>((from o in _checklistMastersRepository.GetAllList()
                //                                                                         where o.ChecklistDetailId ==id
                //                                                                         select o).ToList());
                //           getChecklistDetailForEditOutput.ChecklistDetail.ChecklistMasterList= new List<ChecklistMasterDto>();
                //           getChecklistDetailForEditOutput.ChecklistDetail.ChecklistMasterList.AddRange(ChecklistMaster);
                //           for (int i = 0; i < ChecklistMaster.Count; i++)
                //           {
                //               ChecklistSubClause = ObjectMapper.Map<List<ChecklistSubClauseDto>>((from o in _checklistSubClauseRepository.GetAllList()
                //                                                                                   where o.ChecklistMasterId == ChecklistMaster[i].Id
                //                                                                                   select o).ToList());
                //               ChecklistMaster[i].ChecklistSubClause = new List<ChecklistSubClauseDto>();
                //               ChecklistMaster[i].ChecklistSubClause.AddRange(ChecklistSubClause);

                //               for (int j = 0; j < ChecklistSubClause.Count; j++)
                //               {

                //                   ChecklistQuestion = ObjectMapper.Map<List<ChecklistQuestionDto>>((from o in _checklistQuestionRepository.GetAllList()
                //                                                                                     where o.ChecklistSubClauseId == ChecklistSubClause[j].Id
                //                                                                                     select o).ToList());
                //                   ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion = new List<ChecklistQuestionDto>();
                //                   ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion.AddRange(ChecklistQuestion);

                //                   for (int k = 0; k < ChecklistQuestion.Count; k++)
                //                   {
                //                       SelectedChecklistQuestionOrganizationProcess = ObjectMapper.Map<List<ChecklistQuestionOrganizationProcessDto>>((from o in _checklistQuestionOrganizationProcessRepository.GetAllList()
                //                                                                                                                                       where o.ChecklistQuestionId == ChecklistQuestion[k].Id
                //                                                                                                                                       select o).ToList());
                //                       ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess = new List<ChecklistQuestionOrganizationProcessDto>();
                //                       ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess.AddRange(SelectedChecklistQuestionOrganizationProcess);



                //                   }

                //               }

                //     }
            }
            else {
					getChecklistDetailForEditOutput = new GetChecklistDetailForEditOutput{
						ChecklistDetail = new CreateOrEditChecklistDetailDto()
					};
				}
            OrganizationProcess = ObjectMapper.Map<List<OrganizationProcessDto>>(_organizationProcessRepository.GetAllList());
         //   ManagementSystemTypeList = _managementSystemTypeRepository.GetAllList();

            var viewModel = new CreateOrEditChecklistDetailViewModel()
				{
					ChecklistDetail = getChecklistDetailForEditOutput.ChecklistDetail,
                OrganizationProcess= OrganizationProcess
            };

				return View(viewModel);
			}

        [IgnoreAntiforgeryToken]
        public PartialViewResult GetAuditPlanChecklistModel(int? auditPlanid,int? InternalAuditSchedule)
        {
            //var checkIC= (from ic in _internalAuditPlanChecklistRepository.GetAll()
            //           where ic.InternalAuditPlanId == auditPlanid
            //           select ic).FirstOrDefault();
            //if (checkIC != null)
            //{
            //    return RedirectToAction("InternalAuditPlanChecklist", "InternalAuditPlans",new { auditPlanId= checkIC.InternalAuditPlanId, checklistId= checkIC.ChecklistId,isthere=true });
            //}
            //else
            //{
               ViewBag.InternalAuditSchedule = InternalAuditSchedule  ; 
                ViewBag.AuditPlanId = auditPlanid;
                return PartialView("_GetAuditPlanChecklistModel");
           // }
        }



        //[AbpMvcAuthorize(AppPermissions.Pages_ChecklistMasters_Create, AppPermissions.Pages_ChecklistMasters_Edit)]
        //[DontWrapResult]
        //public async Task<ActionResult> CreateOrEdit(int? id)
        //{
        //    CreateOrEditChecklistMasterDto getChecklistMasterForEditOutput;
        //    ManagementSystemTypeDto ManagementSystemType = new ManagementSystemTypeDto();
        //    List<ManagementSystemType> ManagementSystemTypeList = new List<ManagementSystemType>();

        //    List<ChecklistMasterDto> ChecklistMaster = null;
        //    List<ChecklistQuestionDto> ChecklistQuestion = null;
        //    ChecklistMasterDto ChecklistMasterSingle = new ChecklistMasterDto();

        //    List<ChecklistSubClauseDto> ChecklistSubClause = null;
        //    List<ChecklistQuestionOrganizationProcessDto> SelectedChecklistQuestionOrganizationProcess = null;
        //    List<int> ChecklistQuestionOrganizationProcess = null;
        //    List<OrganizationProcess> OrganizationProcess = null;
        //    if (TempData["ChecklistMaster"] != null)
        //    {
        //        ChecklistMaster = JsonConvert.DeserializeObject<List<ChecklistMasterDto>>(TempData["ChecklistMaster"].ToString());
        //        OrganizationProcess = _organizationProcessRepository.GetAllList();
        //        ManagementSystemTypeList = _managementSystemTypeRepository.GetAllList();
        //        getChecklistMasterForEditOutput = new CreateOrEditChecklistMasterDto
        //        {
        //            ChecklistMasterList = ChecklistMaster
        //        };
        //    }

        //    else if (id.HasValue)
        //    {
        //        ChecklistMaster = ObjectMapper.Map<List<ChecklistMasterDto>>((from o in _checklistMastersRepository.GetAllList()
        //                                                                      where o.ManagementSystemTypeId == id
        //                                                                      select o).ToList());
        //        for (int i = 0; i < ChecklistMaster.Count; i++)
        //        {
        //            ChecklistSubClause = ObjectMapper.Map<List<ChecklistSubClauseDto>>((from o in _checklistSubClauseRepository.GetAllList()
        //                                                                                where o.ChecklistMasterId == ChecklistMaster[i].Id
        //                                                                                select o).ToList());
        //            ChecklistMaster[i].ChecklistSubClause = new List<ChecklistSubClauseDto>();
        //            ChecklistMaster[i].ChecklistSubClause.AddRange(ChecklistSubClause);

        //            for (int j = 0; j < ChecklistSubClause.Count; j++)
        //            {

        //                ChecklistQuestion = ObjectMapper.Map<List<ChecklistQuestionDto>>((from o in _checklistQuestionRepository.GetAllList()
        //                                                                                  where o.ChecklistSubClauseId == ChecklistSubClause[j].Id
        //                                                                                  select o).ToList());
        //                ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion = new List<ChecklistQuestionDto>();
        //                ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion.AddRange(ChecklistQuestion);

        //                for (int k = 0; k < ChecklistQuestion.Count; k++)
        //                {
        //                    SelectedChecklistQuestionOrganizationProcess = ObjectMapper.Map<List<ChecklistQuestionOrganizationProcessDto>>((from o in _checklistQuestionOrganizationProcessRepository.GetAllList()
        //                                                                                                                                    where o.ChecklistQuestionId == ChecklistQuestion[k].Id
        //                                                                                                                                    select o).ToList());
        //                    ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess = new List<ChecklistQuestionOrganizationProcessDto>();
        //                    ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess.AddRange(SelectedChecklistQuestionOrganizationProcess);



        //                }

        //            }
        //            OrganizationProcess = _organizationProcessRepository.GetAllList();
        //            ManagementSystemTypeList = _managementSystemTypeRepository.GetAllList();
        //        }
        //        getChecklistMasterForEditOutput = new CreateOrEditChecklistMasterDto
        //        {
        //            ChecklistMasterList = ChecklistMaster
        //        };
        //    }

        //    else
        //    {
        //        OrganizationProcess = _organizationProcessRepository.GetAllList();
        //        ManagementSystemTypeList = _managementSystemTypeRepository.GetAllList();

        //        getChecklistMasterForEditOutput = new CreateOrEditChecklistMasterDto();
        //    }

        //    var viewModel = new CreateOrEditChecklistMasterViewModel()
        //    {
        //        ManagementSystemTypeId = id == null ? 0 : id.Value,
        //        ChecklistMasterList = getChecklistMasterForEditOutput.ChecklistMasterList,
        //        ManagementSystemType = ManagementSystemTypeList,
        //        OrganizationProcess = OrganizationProcess,

        //    };

        //    return View(viewModel);
        //}


        /// <summary>
        /// Uploads and parses an Excel checklist file.
        /// Expected Excel Structure:
        /// - Columns 0-1: System/metadata fields
        /// - Column 2: Main Clause Title
        /// - Column 3: Sub Clause
        /// - Column 4: Question
        /// - Column 5: Additional field
        /// - Columns 6+: Organization Process Names (auto-created if not exists)
        /// </summary>
        [HttpPost]
        [UnitOfWork]
        [RequestSizeLimit(10485760)] // 10MB file size limit
        public async Task<JsonResult> UploadExcelFile(IFormFile postedFile)
        {

            ////////////////////// AjaxBased ///////////////////////////////
            //var Username = _userManager.FindByIdAsync(AbpSession.GetUserId().ToString()).Result.FullName;

            //string tenant = "Next Level";

            //if (AbpSession.TenantId != null)
            //{
            //    tenant = _tenantManager.GetByIdAsync(AbpSession.GetTenantId()).Result.TenancyName;
            //}

            //string filePath = string.Empty;
            //string DirPath = "/Clients/" + tenant + "/" + Username + "/Files/Checklists/";
            string fileName = string.Empty;

            //var dir = Path.Combine(_env.ContentRootPath + "\\wwwroot\\Clients\\" + tenant + "\\Files\\Checklists");
            //if (!Directory.Exists(dir))
            //{
            //    Directory.CreateDirectory(dir);
            //}
            var file = Request.Form.Files.First();
            StringBuilder sb = new StringBuilder();

            if (file.Length > 0)
            {

                var URL = await _checklistDetailsAppService.UploadDocument(file, "Checklists");

                //  var uniqueFileName = GetUniqueFileName(file.FileName);
                // filePath = Path.Combine(dir, uniqueFileName);
                string fileExt = Path.GetExtension(file.FileName);
                ISheet sheet;

                TempData["FilePath"] = JsonConvert.SerializeObject(file.FileName);

                fileName = Path.GetFileNameWithoutExtension(file.FileName);

                byte[] fileBytes;
                using (var stream = file.OpenReadStream())
                {

               //     file.CopyTo(stream);

                    stream.Position = 0;

                    if (fileExt == ".xls")

                    {

                        HSSFWorkbook hssfwb = new HSSFWorkbook(stream); //This will read the Excel 97-2000 formats  

                        sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook  
                        hssfwb.MissingCellPolicy = MissingCellPolicy.CREATE_NULL_AS_BLANK;

                    }

                    else

                    {

                        XSSFWorkbook hssfwb = new XSSFWorkbook(stream); //This will read 2007 Excel format  

                        sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook   
                        hssfwb.MissingCellPolicy = MissingCellPolicy.CREATE_NULL_AS_BLANK;
                    }
                }
                IRow headerRow = sheet.GetRow(0); //Get Header Row

                int cellCount = headerRow.LastCellNum;
                int cellActualCount = 0;

                sb.Append("<table id='checklist' class='table m-0 table-responsive-sm table-striped  table-bordered table-hover'><thead>");

                for (int j = 0; j < cellCount; j++)

                {

                    NPOI.SS.UserModel.ICell cell = headerRow.GetCell(j);
                    List<int> Orpr = new List<int>();
                    if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                    if (j > 5)
                    {
                        var isExist = (from op in _organizationProcessRepository.GetAll()
                                       where op.OrganizationProcessName == cell.ToString()
                                       select op).FirstOrDefault();
                        if (isExist == null)
                        {
                            OrganizationProcess organizationProcess = new OrganizationProcess();
                            organizationProcess.OrganizationProcessName = cell.ToString();
                            if (AbpSession.TenantId != null)
                            {
                                organizationProcess.TenantId = (int?)AbpSession.TenantId;
                            }
                            var id = await _organizationProcessRepository.InsertAndGetIdAsync(organizationProcess);
                            await CurrentUnitOfWork.SaveChangesAsync();
                            Orpr.Add(id);
                            sb.Append("<th id='j-" + j + "' data-id='" + id + "'>" + cell.ToString() + "</th>");
                            cellActualCount += 1;
                        }
                        else
                        {

                            Orpr.Add(isExist.Id);

                            sb.Append("<th id='j-" + j + "' data-id='" + isExist.Id + "'>" + cell.ToString() + "</th>");
                            cellActualCount += 1;

                        }

                    }
                    else
                    {

                        sb.Append("<th id='j-" + j + "'>" + cell.ToString() + "</th>");
                        cellActualCount += 1;

                    }

                }

                sb.Append("</thead>");


                for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++) //Read Excel File

                {
                    sb.AppendLine("<tr id='tr-" + i + "'>");


                    IRow row = sheet.GetRow(i);

                    if (row == null) continue;

                    if (row.Cells.All(d => d.CellType == CellType.Blank)) continue;
                    for (int colNumber = 0; colNumber < cellActualCount; colNumber++)
                    {
                        ICell cell = row.GetCell(colNumber, MissingCellPolicy.CREATE_NULL_AS_BLANK);

                        sb.Append("<td id='td-" + colNumber + "' contenteditable='true'>" + cell.ToString() + "</td>");
                    }

                    //for (int j = row.FirstCellNum; j < cellCount; j++)

                    //{

                    //    if (row.GetCell(j) != null)

                    //        sb.Append("<td>" + row.GetCell(j).ToString() + "</td>");

                    //}

                    sb.AppendLine("</tr>");

                }

                sb.Append("</table>");

            }
         
         

            //System.IO.File.Delete(filePath);


            //////////////////  // this is working code////////////////////////

            //System.Data.DataTable dt = new System.Data.DataTable();
            //using (XLWorkbook workBook = new XLWorkbook(filePath))
            //{
            //    IXLWorksheet workSheet = workBook.Worksheet(1);
            //    bool firstRow = true;
            //    int j = 0;
            //    foreach (IXLRow row in workSheet.Rows())
            //    {
            //        if (firstRow)
            //        {
            //            foreach (IXLCell cell in row.Cells())
            //            {
            //                if (!String.IsNullOrWhiteSpace(cell.Value.ToString()))
            //                {
            //                    dt.Columns.Add(cell.Value.ToString());
            //                    j++;
            //                }
            //                else
            //                {
            //                    break;
            //                }
            //            }
            //            firstRow = false;
            //        }
            //        else
            //        {
            //            dt.Rows.Add();
            //            int i = 0;
            //            foreach (IXLCell cell in row.Cells())
            //            {
            //                if (i < j)
            //                {
            //                    dt.Rows[dt.Rows.Count - 1][i] = cell.Value.ToString();
            //                    i++;
            //                }

            //            }
            //        }
            //    }
            //}
            //  TempData["checklistDetail"] = JsonConvert.SerializeObject(checkListDetail);

            ////////////////////////////////////////////////////////////////////////////////////
            TempData["checklistDetail"] = JsonConvert.SerializeObject(sb.ToString());
            ViewBag.Data = JsonConvert.SerializeObject(sb.ToString());
            //     var uniqueFileName = GetUniqueFileName(file.FileName);

            // filePath = Path.Combine(dir, uniqueFileName);
            // fileName = Path.GetFileNameWithoutExtension(postedFile.FileName);
            // using (FileStream stream = new FileStream(filePath, FileMode.Create))
            // {
            //     postedFile.CopyTo(stream);
            // }
            //System.Data.DataTable  dt = new System.Data.DataTable();
            // using (XLWorkbook workBook = new XLWorkbook(filePath))
            // {
            //     IXLWorksheet workSheet = workBook.Worksheet(1);
            //     bool firstRow = true;
            //     foreach (IXLRow row in workSheet.Rows())
            //     {
            //         if (firstRow)
            //         {
            //             foreach (IXLCell cell in row.Cells())
            //             {
            //                 dt.Columns.Add(cell.Value.ToString());
            //             }
            //             firstRow = false;
            //         }
            //         else
            //         {
            //             dt.Rows.Add();
            //             int i = 0;
            //             foreach (IXLCell cell in row.Cells())
            //             {
            //                 dt.Rows[dt.Rows.Count - 1][i] = cell.Value.ToString();
            //                 i++;
            //             }
            //         }
            //     }
            // }
            // //  TempData["checklistDetail"] = JsonConvert.SerializeObject(checkListDetail);
            // TempData["checklistDetail"] = JsonConvert.SerializeObject(dt);
            //ChecklistDetailDto checkListDetail = new ChecklistDetailDto();
            //checkListDetail.ChecklistMasters= new List<ChecklistMasterDto>();

            //if (postedFile.Length > 0)
            //{
            //    XLWorkbook Workbook;
            //    try//incase if the file is corrupt
            //                {
            //        Workbook = new XLWorkbook(file.FileName);
            //    }
            //     catch (Exception ex)
            //    {
            //      throw  ex;
            //    }
            //    //string sFileExtension = Path.GetExtension(file.FileName).ToLower();
            //    //string newPath = Path(file.FileName).ToLower();

            //    ////ISheet sheet;
            //    //string fullPath = Path.Combine(newPath, file.FileName);
            //    System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
            //    using (var stream = new MemoryStream())
            //    {
            //        file.CopyTo(stream);
            //        stream.Position = 0;

            //        //if (sFileExtension == ".xls")
            //        //{
            //        //    HSSFWorkbook hssfwb = new HSSFWorkbook(stream); //This will read the Excel 97-2000 formats  
            //        //    sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook  
            //        //}
            //        //else
            //        //{
            //        //    XSSFWorkbook hssfwb = new XSSFWorkbook(stream); //This will read 2007 Excel format  
            //        //    sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook   
            //        //}

            //        // We return the interface, so that
            //        IExcelDataReader reader = null;


            //        if (file.FileName.EndsWith(".xls"))
            //        {
            //            reader = ExcelReaderFactory.CreateBinaryReader(stream);
            //        }
            //        else
            //        {
            //            reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
            //        }



            //        var result = reader.AsDataSet(new ExcelDataSetConfiguration()
            //        {
            //            ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
            //            {
            //                UseHeaderRow = true
            //            }
            //        });

            //        int Count = result.Tables[0].Rows.Count;
            //        int Id = 0;
            //        int j = -1;
            //        int k = -1;
            //        int l = -1;
            //        int ColumnCount = result.Tables[0].Columns.Count;
            //        for (int i = 0; i < 1; i++)
            //        {
            //            for (int jw = 5; jw < result.Tables[0].Columns.Count; jw++)
            //            {
            //                var data = result.Tables[0].Columns[jw].ColumnName;
            //                var isExist = (from op in _organizationProcessRepository.GetAll()
            //                               where op.OrganizationProcessName == data
            //                               select op).FirstOrDefault();
            //                if (isExist == null)
            //                {
            //                    OrganizationProcess organizationProcess = new OrganizationProcess();
            //                    organizationProcess.OrganizationProcessName = data;
            //                    if (AbpSession.TenantId != null)
            //                    {
            //                        organizationProcess.TenantId = (int?)AbpSession.TenantId;
            //                    }
            //                  await  _organizationProcessRepository.InsertAsync(organizationProcess);
            //                    await CurrentUnitOfWork.SaveChangesAsync();
            //                }

            //            }
            //        }
            //            for (int i = 0; i < result.Tables[0].Rows.Count; i++)
            //        {
            //            if (result.Tables[0].Rows[i]["Title"].ToString() != "")
            //            {
            //                string Title = result.Tables[0].Rows[i]["Title"].ToString();
            //                string Description = result.Tables[0].Rows[i]["Description"].ToString();
            //                //  ChecklistDetail mng = new ChecklistDetail();
            //                checkListDetail.ChecklistName = Title;
            //                checkListDetail.Description = Description;

            //              //  Id = _checklistDetailRepository.InsertOrUpdateAndGetId(mng);


            //            }

            //            for (int z = 2; z < ColumnCount; z++)
            //            {

            //                if (z == 2)
            //                {
            //                    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
            //                    {
            //                        j++;
            //                        string MainClause = result.Tables[0].Rows[i].ItemArray[z].ToString();
            //                        ChecklistMasterDto ChecklistMasterSingle = new ChecklistMasterDto();
            //                        ChecklistMasterSingle.MainClauseTitle = MainClause;
            //                        ChecklistMasterSingle.ChecklistDetailId = Id;
            //                        checkListDetail.ChecklistMasters.Add(ChecklistMasterSingle);
            //                        checkListDetail.ChecklistMasters[j].ChecklistSubClauses = new List<ChecklistSubClauseDto>();
            //                        k = -1;
            //                    }
            //                }
            //                if (z == 3)
            //                {
            //                    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
            //                    {
            //                        k++;
            //                        string SubClause = result.Tables[0].Rows[i]["Sub Clause"].ToString();
            //                        ChecklistSubClauseDto ChecklistSubSingle = new ChecklistSubClauseDto();
            //                        ChecklistSubSingle.SubClause = SubClause;
            //                        checkListDetail.ChecklistMasters[j].ChecklistSubClauses.Add(ChecklistSubSingle);
            //                        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions = new List<ChecklistQuestionDto>();
            //                        l = -1;
            //                    }
            //                }
            //                if (z == 4)
            //                {
            //                    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
            //                    {
            //                        l++;
            //                        string Question = result.Tables[0].Rows[i]["Question"].ToString();
            //                        ChecklistQuestionDto ChecklistQuestionSingle = new ChecklistQuestionDto();
            //                        ChecklistQuestionSingle.Question = Question;
            //                        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions.Add(ChecklistQuestionSingle);
            //                        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses = new List<ChecklistQuestionOrganizationProcessDto>();

            //                    }
            //                }
            //                if (z > 4 && z < ColumnCount)
            //                {
            //                    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
            //                    {
            //                        ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();
            //                        var data = result.Tables[0].Columns[z].ColumnName;
            //                        var isExist = (from op in _organizationProcessRepository.GetAll()
            //                                       where op.OrganizationProcessName == data
            //                                       select op).FirstOrDefault();
            //                        ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
            //                        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
            //                    }
            //                }
            //                //if (z == 6)
            //                //{
            //                //    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
            //                //    {
            //                //        ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

            //                //        var data = result.Tables[0].Columns[z].ColumnName;
            //                //        var isExist = (from op in _organizationProcessRepository.GetAll()
            //                //                       where op.OrganizationProcessName == data
            //                //                       select op).FirstOrDefault();
            //                //        ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
            //                //        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
            //                //    }
            //                //}
            //                //if (z == 7)
            //                //{
            //                //    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
            //                //    {
            //                //        ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

            //                //        var data = result.Tables[0].Columns[z].ColumnName;
            //                //        var isExist = (from op in _organizationProcessRepository.GetAll()
            //                //                       where op.OrganizationProcessName == data
            //                //                       select op).FirstOrDefault();
            //                //        ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
            //                //        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
            //                //    }
            //                //}
            //                //if (z == 8)
            //                //{
            //                //    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
            //                //    {
            //                //        ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

            //                //        var data = result.Tables[0].Columns[z].ColumnName;
            //                //        var isExist = (from op in _organizationProcessRepository.GetAll()
            //                //                       where op.OrganizationProcessName == data
            //                //                       select op).FirstOrDefault();
            //                //        ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
            //                //        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
            //                //    }
            //                //}
            //                //if (z == 9)
            //                //{
            //                //    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
            //                //    {
            //                //        ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

            //                //        var data = result.Tables[0].Columns[z].ColumnName;
            //                //        var isExist = (from op in _organizationProcessRepository.GetAll()
            //                //                       where op.OrganizationProcessName == data
            //                //                       select op).FirstOrDefault();
            //                //        ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
            //                //        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
            //                //    }
            //                //}
            //                //if (z == 10)
            //                //{
            //                //    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
            //                //    {
            //                //        ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

            //                //        var data = result.Tables[0].Columns[z].ColumnName;
            //                //        var isExist = (from op in _organizationProcessRepository.GetAll()
            //                //                       where op.OrganizationProcessName == data
            //                //                       select op).FirstOrDefault();
            //                //        ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
            //                //        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
            //                //    }
            //                //}
            //            }



            //        }
            //    }

            //    TempData["checklistDetail"] = JsonConvert.SerializeObject(checkListDetail);
            //}


            return Json(true);
        }
        public async Task<ActionResult> ViewChecklistDetail(int id)
        {
			var getChecklistDetailForViewDto = await _checklistDetailsAppService.GetChecklistDetailForView(id);

            var model = new ChecklistDetailViewModel()
            {
                ChecklistDetail = getChecklistDetailForViewDto.ChecklistDetail
            };

            return View(model);
        }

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