using System;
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

        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
        public ChecklistDetailsController(IUnitOfWorkManager unitOfWorkManager,IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,IChecklistDetailsAppService checklistDetailsAppService,IRepository<ChecklistDetail> checklistDetailRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository, IRepository<ChecklistMaster> checklistMastersRepository, IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<OrganizationProcess> organizationProcessRepository, IRepository<ManagementSystemType> managementSystemTypeRepository, IChecklistMastersAppService checklistMastersAppService)
        {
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
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetChecklistDetailForEditOutput getChecklistDetailForEditOutput = new GetChecklistDetailForEditOutput();
            ChecklistDetailDto ChecklistDetail = null;

            List<ChecklistMasterDto> ChecklistMaster = null;
            List<ChecklistQuestionDto> ChecklistQuestion = null;
            ChecklistMasterDto ChecklistMasterSingle = new ChecklistMasterDto();

            List<ChecklistSubClauseDto> ChecklistSubClause = null;
            List<ChecklistQuestionOrganizationProcessDto> SelectedChecklistQuestionOrganizationProcess = null;
            List<int> ChecklistQuestionOrganizationProcess = null;
            List<OrganizationProcessDto> OrganizationProcess = null;
            if (TempData["checklistDetail"] != null)
            {
                getChecklistDetailForEditOutput.ChecklistDetail = new CreateOrEditChecklistDetailDto();
                getChecklistDetailForEditOutput.ChecklistDetail= JsonConvert.DeserializeObject<CreateOrEditChecklistDetailDto>(TempData["checklistDetail"].ToString());
             //   OrganizationProcess = _organizationProcessRepository.GetAllList();
               
            }
            else if (id.HasValue){
                getChecklistDetailForEditOutput.ChecklistDetail = new CreateOrEditChecklistDetailDto();

                var data = _checklistDetailRepository.GetAll()
                          .Include(c => c.ChecklistMasters)
                          .ThenInclude(d => d.ChecklistSubClauses)
                          .ThenInclude(e => e.ChecklistQuestions)
                          .ThenInclude(e=>e.ChecklistQuestionOrganizationProcesses).Where(c => c.Id == id.Value).ToList();
                getChecklistDetailForEditOutput.ChecklistDetail = ObjectMapper.Map<CreateOrEditChecklistDetailDto>(data[0]);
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

        [AbpMvcAuthorize(AppPermissions.Pages_InternalAuditActivities_Create, AppPermissions.Pages_InternalAuditActivities_Edit)]
        [IgnoreAntiforgeryToken]
        public async Task<ActionResult> GetAuditPlanChecklistModel(int? auditPlanid)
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


        [HttpPost]
        [UnitOfWork]
        public async Task<JsonResult>  UploadExcelFile()
        {


            IFormFile file = Request.Form.Files[0];
            ChecklistDetailDto checkListDetail = new ChecklistDetailDto();
            checkListDetail.ChecklistMasters= new List<ChecklistMasterDto>();
            ////using (OLEDBConnection connection = new OleDbConnection(OledbConnectionString))
            ////{
            //    OleDbCommand command = new OleDbCommand("SELECT * FROM[Sheet1$]", connection);
            //    OleDbDataAdapter dataAdapter = new OleDbDataAdapter();
            //    dataAdapter.SelectCommand = command;
            //    DataSet dataSet = new DataSet();
            //    dataAdapter.Fill(dataSet);

            //    DataTable dataTable = dataSet.Tables[0];
            //    int cols = dataTable.Columns.Count;

            //    foreach (DataRow row in dataTable.Rows)
            //    {
            //        for (int i = 0; i < cols; i)
            //        {
            //            object val = row[i];
            //            // Do something usefull
            //        }
            //    }
            //}
            if (file.Length > 0)
            {
                //string sFileExtension = Path.GetExtension(file.FileName).ToLower();
                //string newPath = Path(file.FileName).ToLower();

                ////ISheet sheet;
                //string fullPath = Path.Combine(newPath, file.FileName);
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
                using (var stream = new MemoryStream())
                {
                    file.CopyTo(stream);
                    stream.Position = 0;

                    //if (sFileExtension == ".xls")
                    //{
                    //    HSSFWorkbook hssfwb = new HSSFWorkbook(stream); //This will read the Excel 97-2000 formats  
                    //    sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook  
                    //}
                    //else
                    //{
                    //    XSSFWorkbook hssfwb = new XSSFWorkbook(stream); //This will read 2007 Excel format  
                    //    sheet = hssfwb.GetSheetAt(0); //get first sheet from workbook   
                    //}

                    // We return the interface, so that
                    IExcelDataReader reader = null;


                    if (file.FileName.EndsWith(".xls"))
                    {
                        reader = ExcelReaderFactory.CreateBinaryReader(stream);
                    }
                    else
                    {
                        reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
                    }



                    var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = true
                        }
                    });
                   
                    int Count = result.Tables[0].Rows.Count;
                    int Id = 0;
                    int j = -1;
                    int k = -1;
                    int l = -1;
                    int ColumnCount = result.Tables[0].Columns.Count;
                    for (int i = 0; i < 1; i++)
                    {
                        for (int jw = 5; jw < result.Tables[0].Columns.Count; jw++)
                        {
                            var data = result.Tables[0].Columns[jw].ColumnName;
                            var isExist = (from op in _organizationProcessRepository.GetAll()
                                           where op.OrganizationProcessName == data
                                           select op).FirstOrDefault();
                            if (isExist == null)
                            {
                                OrganizationProcess organizationProcess = new OrganizationProcess();
                                organizationProcess.OrganizationProcessName = data;
                                if (AbpSession.TenantId != null)
                                {
                                    organizationProcess.TenantId = (int?)AbpSession.TenantId;
                                }
                              await  _organizationProcessRepository.InsertAsync(organizationProcess);
                                await CurrentUnitOfWork.SaveChangesAsync();
                            }

                        }
                    }
                        for (int i = 0; i < result.Tables[0].Rows.Count; i++)
                    {
                        if (result.Tables[0].Rows[i]["Title"].ToString() != "")
                        {
                            string Title = result.Tables[0].Rows[i]["Title"].ToString();
                            string Description = result.Tables[0].Rows[i]["Description"].ToString();
                            //  ChecklistDetail mng = new ChecklistDetail();
                            checkListDetail.ChecklistName = Title;
                            checkListDetail.Description = Description;

                          //  Id = _checklistDetailRepository.InsertOrUpdateAndGetId(mng);


                        }

                        for (int z = 2; z < ColumnCount; z++)
                        {

                            if (z == 2)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    j++;
                                    string MainClause = result.Tables[0].Rows[i].ItemArray[z].ToString();
                                    ChecklistMasterDto ChecklistMasterSingle = new ChecklistMasterDto();
                                    ChecklistMasterSingle.MainClauseTitle = MainClause;
                                    ChecklistMasterSingle.ChecklistDetailId = Id;
                                    checkListDetail.ChecklistMasters.Add(ChecklistMasterSingle);
                                    checkListDetail.ChecklistMasters[j].ChecklistSubClauses = new List<ChecklistSubClauseDto>();
                                    k = -1;
                                }
                            }
                            if (z == 3)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    k++;
                                    string SubClause = result.Tables[0].Rows[i]["Sub Clause"].ToString();
                                    ChecklistSubClauseDto ChecklistSubSingle = new ChecklistSubClauseDto();
                                    ChecklistSubSingle.SubClause = SubClause;
                                    checkListDetail.ChecklistMasters[j].ChecklistSubClauses.Add(ChecklistSubSingle);
                                    checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions = new List<ChecklistQuestionDto>();
                                    l = -1;
                                }
                            }
                            if (z == 4)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    l++;
                                    string Question = result.Tables[0].Rows[i]["Question"].ToString();
                                    ChecklistQuestionDto ChecklistQuestionSingle = new ChecklistQuestionDto();
                                    ChecklistQuestionSingle.Question = Question;
                                    checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions.Add(ChecklistQuestionSingle);
                                    checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses = new List<ChecklistQuestionOrganizationProcessDto>();

                                }
                            }
                            if (z > 4 && z < ColumnCount)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();
                                    var data = result.Tables[0].Columns[z].ColumnName;
                                    var isExist = (from op in _organizationProcessRepository.GetAll()
                                                   where op.OrganizationProcessName == data
                                                   select op).FirstOrDefault();
                                    ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
                                    checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
                                }
                            }
                            //if (z == 6)
                            //{
                            //    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                            //    {
                            //        ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

                            //        var data = result.Tables[0].Columns[z].ColumnName;
                            //        var isExist = (from op in _organizationProcessRepository.GetAll()
                            //                       where op.OrganizationProcessName == data
                            //                       select op).FirstOrDefault();
                            //        ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
                            //        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
                            //    }
                            //}
                            //if (z == 7)
                            //{
                            //    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                            //    {
                            //        ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

                            //        var data = result.Tables[0].Columns[z].ColumnName;
                            //        var isExist = (from op in _organizationProcessRepository.GetAll()
                            //                       where op.OrganizationProcessName == data
                            //                       select op).FirstOrDefault();
                            //        ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
                            //        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
                            //    }
                            //}
                            //if (z == 8)
                            //{
                            //    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                            //    {
                            //        ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

                            //        var data = result.Tables[0].Columns[z].ColumnName;
                            //        var isExist = (from op in _organizationProcessRepository.GetAll()
                            //                       where op.OrganizationProcessName == data
                            //                       select op).FirstOrDefault();
                            //        ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
                            //        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
                            //    }
                            //}
                            //if (z == 9)
                            //{
                            //    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                            //    {
                            //        ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

                            //        var data = result.Tables[0].Columns[z].ColumnName;
                            //        var isExist = (from op in _organizationProcessRepository.GetAll()
                            //                       where op.OrganizationProcessName == data
                            //                       select op).FirstOrDefault();
                            //        ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
                            //        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
                            //    }
                            //}
                            //if (z == 10)
                            //{
                            //    if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                            //    {
                            //        ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

                            //        var data = result.Tables[0].Columns[z].ColumnName;
                            //        var isExist = (from op in _organizationProcessRepository.GetAll()
                            //                       where op.OrganizationProcessName == data
                            //                       select op).FirstOrDefault();
                            //        ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = isExist.Id;
                            //        checkListDetail.ChecklistMasters[j].ChecklistSubClauses[k].ChecklistQuestions[l].ChecklistQuestionOrganizationProcesses.Add(ChecklistQuestionOrganizationProcessSingle);
                            //    }
                            //}
                        }



                    }
                }

                TempData["checklistDetail"] = JsonConvert.SerializeObject(checkListDetail);
            }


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


    }
}