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
namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_ChecklistMasters)]
    public class ChecklistMastersController : GRCControllerBase
    {
        private readonly IChecklistMastersAppService _checklistMastersAppService;
        private readonly IRepository<ChecklistMaster> _checklistMastersRepository;

        private readonly IRepository<ManagementSystemType> _managementSystemTypeRepository;
        private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
        private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;

        private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
        private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;

        public ChecklistMastersController(IRepository<ChecklistSubClause> checklistSubClauseRepository,IRepository<ChecklistMaster> checklistMastersRepository,IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<ChecklistQuestion> checklistQuestionRepository ,IRepository<OrganizationProcess> organizationProcessRepository,IRepository<ManagementSystemType> managementSystemTypeRepository,IChecklistMastersAppService checklistMastersAppService)
        {
            _checklistMastersAppService = checklistMastersAppService;
            _checklistMastersRepository = checklistMastersRepository;
            _checklistSubClauseRepository = checklistSubClauseRepository;
            _managementSystemTypeRepository = managementSystemTypeRepository;
            _organizationProcessRepository = organizationProcessRepository;
            _checklistQuestionRepository = checklistQuestionRepository;
            _checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;

        }

        public ActionResult Index()
        {
            //         var model = new ChecklistMastersViewModel
            //{
            //	FilterText = ""
            //};

            CreateOrEditChecklistMasterDto getChecklistMasterForEditOutput;
            ManagementSystemType ManagementSystemType = new ManagementSystemType();
            List<ManagementSystemType> ManagementSystemTypeList = new List<ManagementSystemType>();

            List<ChecklistMasterDto> ChecklistMaster = null;
            List<ChecklistQuestionDto> ChecklistQuestion = null;
            ChecklistMasterDto ChecklistMasterSingle = new ChecklistMasterDto();

            List<ChecklistSubClauseDto> ChecklistSubClause = null;
            List<ChecklistQuestionOrganizationProcessDto> SelectedChecklistQuestionOrganizationProcess = null;
            List<int> ChecklistQuestionOrganizationProcess = null;
            List<OrganizationProcess> OrganizationProcess = null;

            
                ChecklistMaster = ObjectMapper.Map<List<ChecklistMasterDto>>((from o in _checklistMastersRepository.GetAllList()
                                                                              select o).ToList());
                for (int i = 0; i < ChecklistMaster.Count; i++)
                {
                    ChecklistSubClause = ObjectMapper.Map<List<ChecklistSubClauseDto>>((from o in _checklistSubClauseRepository.GetAllList()
                                                                                        where o.ChecklistMasterId == ChecklistMaster[i].Id
                                                                                        select o).ToList());
                    ChecklistMaster[i].ChecklistSubClause = new List<ChecklistSubClauseDto>();
                    ChecklistMaster[i].ChecklistSubClause.AddRange(ChecklistSubClause);

                    for (int j = 0; j < ChecklistSubClause.Count; j++)
                    {

                        ChecklistQuestion = ObjectMapper.Map<List<ChecklistQuestionDto>>((from o in _checklistQuestionRepository.GetAllList()
                                                                                          where o.ChecklistSubClauseId == ChecklistSubClause[j].Id
                                                                                          select o).ToList());
                        ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion = new List<ChecklistQuestionDto>();
                        ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion.AddRange(ChecklistQuestion);

                        for (int k = 0; k < ChecklistQuestion.Count; k++)
                        {
                            SelectedChecklistQuestionOrganizationProcess = ObjectMapper.Map<List<ChecklistQuestionOrganizationProcessDto>>((from o in _checklistQuestionOrganizationProcessRepository.GetAllList()
                                                                                                                                            where o.ChecklistQuestionId == ChecklistQuestion[k].Id
                                                                                                                                            select o).ToList());
                            ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess = new List<ChecklistQuestionOrganizationProcessDto>();
                            ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess.AddRange(SelectedChecklistQuestionOrganizationProcess);



                        }

                    }
                    OrganizationProcess = _organizationProcessRepository.GetAllList();
                    ManagementSystemTypeList = _managementSystemTypeRepository.GetAllList();
                }
                getChecklistMasterForEditOutput = new CreateOrEditChecklistMasterDto
                {
                    ChecklistMasterList = ChecklistMaster
                };
          

            return View(getChecklistMasterForEditOutput);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_ChecklistMasters_Create, AppPermissions.Pages_ChecklistMasters_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
            CreateOrEditChecklistMasterDto getChecklistMasterForEditOutput;
            ManagementSystemType ManagementSystemType = new ManagementSystemType();
            List<ManagementSystemType> ManagementSystemTypeList = new List<ManagementSystemType>();

            List<ChecklistMasterDto> ChecklistMaster = null;
            List<ChecklistQuestionDto> ChecklistQuestion = null;
            ChecklistMasterDto ChecklistMasterSingle = new ChecklistMasterDto();

            List<ChecklistSubClauseDto> ChecklistSubClause = null;
            List<ChecklistQuestionOrganizationProcessDto> SelectedChecklistQuestionOrganizationProcess = null;
            List<int> ChecklistQuestionOrganizationProcess = null;
            List<OrganizationProcess> OrganizationProcess = null;
            if (TempData["ChecklistMaster"] != null)
            {
                ChecklistMaster = (List<ChecklistMasterDto>)TempData["ChecklistMaster"];
                OrganizationProcess = _organizationProcessRepository.GetAllList();
                ManagementSystemTypeList = _managementSystemTypeRepository.GetAllList();
                getChecklistMasterForEditOutput = new CreateOrEditChecklistMasterDto
                {
                    ChecklistMasterList = ChecklistMaster
                };
            }
        
              else  if (id.HasValue)
                {
                ChecklistMaster = ObjectMapper.Map<List<ChecklistMasterDto>>((from o in _checklistMastersRepository.GetAllList()
                                                                              where o.ManagementSystemTypeId == id
                                                                              select o).ToList());
                for (int i = 0; i < ChecklistMaster.Count; i++)
                {
                    ChecklistSubClause = ObjectMapper.Map<List<ChecklistSubClauseDto>>((from o in _checklistSubClauseRepository.GetAllList()
                                                                                        where o.ChecklistMasterId == ChecklistMaster[i].Id
                                                                                        select o).ToList());
                    ChecklistMaster[i].ChecklistSubClause = new List<ChecklistSubClauseDto>();
                    ChecklistMaster[i].ChecklistSubClause.AddRange(ChecklistSubClause);

                    for (int j = 0; j < ChecklistSubClause.Count; j++)
                    {

                        ChecklistQuestion = ObjectMapper.Map<List<ChecklistQuestionDto>>((from o in _checklistQuestionRepository.GetAllList()
                                                                                          where o.ChecklistSubClauseId == ChecklistSubClause[j].Id
                                                                                          select o).ToList());
                        ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion = new List<ChecklistQuestionDto>();
                        ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion.AddRange(ChecklistQuestion);

                        for (int k = 0; k < ChecklistQuestion.Count; k++)
                        {
                            SelectedChecklistQuestionOrganizationProcess = ObjectMapper.Map<List<ChecklistQuestionOrganizationProcessDto>>((from o in _checklistQuestionOrganizationProcessRepository.GetAllList()
                                                                                                                                            where o.ChecklistQuestionId == ChecklistQuestion[k].Id
                                                                                                                                            select o).ToList());
                            ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess = new List<ChecklistQuestionOrganizationProcessDto>();
                            ChecklistMaster[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess.AddRange(SelectedChecklistQuestionOrganizationProcess);


                           
                        }

                    }
                    OrganizationProcess = _organizationProcessRepository.GetAllList();
                    ManagementSystemTypeList = _managementSystemTypeRepository.GetAllList();
                }
                getChecklistMasterForEditOutput = new CreateOrEditChecklistMasterDto
                    {
                        ChecklistMasterList = ChecklistMaster
                    };
                }

				else 
            {
                OrganizationProcess = _organizationProcessRepository.GetAllList();
                ManagementSystemTypeList = _managementSystemTypeRepository.GetAllList();

                    getChecklistMasterForEditOutput = new CreateOrEditChecklistMasterDto();
           	}

            var viewModel = new CreateOrEditChecklistMasterViewModel()
            {
                ManagementSystemTypeId = id==null ?0 : id.Value,
                ChecklistMasterList= getChecklistMasterForEditOutput.ChecklistMasterList,
                ManagementSystemType = ManagementSystemTypeList,
                OrganizationProcess= OrganizationProcess,
                
            };

				return View(viewModel);
			}


        [HttpPost]
        public ActionResult UploadExcelFile()
        {
            
            string Html = string.Empty;
            decimal? Amount = 0;
             IFormFile file = Request.Form.Files[0];
            List<ChecklistMasterDto> ChecklistMaster = new List<ChecklistMasterDto>();
            List<ChecklistQuestionDto> ChecklistQuestion = null;

            List<ChecklistSubClauseDto> ChecklistSubClause = null;
            List<ChecklistQuestionOrganizationProcessDto> SelectedChecklistQuestionOrganizationProcess = null;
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
                    for (int i = 0; i < result.Tables[0].Rows.Count; i++)
                    {
                        if (result.Tables[0].Rows[i]["Title"].ToString() != "")
                        {
                            string Title = result.Tables[0].Rows[i]["Title"].ToString();
                            ManagementSystemType mng = new ManagementSystemType();
                            mng.ManagementSystemName = Title;
                            Id = _managementSystemTypeRepository.InsertOrUpdateAndGetId(mng);


                        }
                        for (int z=1;z<10; z++)
                        {
                            
                            if (z == 1)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    j++;
                                    string MainClause = result.Tables[0].Rows[i].ItemArray[z].ToString();
                                    ChecklistMasterDto ChecklistMasterSingle = new ChecklistMasterDto();
                                    ChecklistMasterSingle.MainClauseTitle = MainClause;
                                    ChecklistMasterSingle.ManagementSystemTypeId = Id;
                                    ChecklistMaster.Add(ChecklistMasterSingle);
                                    ChecklistMaster[j].ChecklistSubClause = new List<ChecklistSubClauseDto>();
                                    k = -1;
                                }
                            }
                            if (z == 2)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    k++;
                                    string SubClause = result.Tables[0].Rows[i]["Sub Clause"].ToString();
                                    ChecklistSubClauseDto ChecklistSubSingle = new ChecklistSubClauseDto();
                                    ChecklistSubSingle.SubClause = SubClause;
                                    ChecklistMaster[j].ChecklistSubClause.Add(ChecklistSubSingle);
                                    ChecklistMaster[j].ChecklistSubClause[k].ChecklistQuestion = new List<ChecklistQuestionDto>();
                                    l = -1;
                                }
                            }
                            if (z == 3)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    l++;
                                    string Question = result.Tables[0].Rows[i]["Question"].ToString();
                                    ChecklistQuestionDto ChecklistQuestionSingle = new ChecklistQuestionDto();
                                    ChecklistQuestionSingle.Question = Question;
                                    ChecklistMaster[j].ChecklistSubClause[k].ChecklistQuestion.Add(ChecklistQuestionSingle);
                                    ChecklistMaster[j].ChecklistSubClause[k].ChecklistQuestion[l].SelectedChecklistQuestionOrganizationProcess = new List<ChecklistQuestionOrganizationProcessDto>();

                                }
                            }
                            if (z == 4)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();
                                    ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = 1;
                                    ChecklistMaster[j].ChecklistSubClause[k].ChecklistQuestion[l].SelectedChecklistQuestionOrganizationProcess.Add(ChecklistQuestionOrganizationProcessSingle);
                                }
                            }
                            if (z == 5)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

                                    ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = 2;
                                    ChecklistMaster[j].ChecklistSubClause[k].ChecklistQuestion[l].SelectedChecklistQuestionOrganizationProcess.Add(ChecklistQuestionOrganizationProcessSingle);
                                }
                            }
                            if (z == 6)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

                                    ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = 3;
                                    ChecklistMaster[j].ChecklistSubClause[k].ChecklistQuestion[l].SelectedChecklistQuestionOrganizationProcess.Add(ChecklistQuestionOrganizationProcessSingle);
                                }
                            }
                            if (z == 7)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

                                    ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = 4;
                                    ChecklistMaster[j].ChecklistSubClause[k].ChecklistQuestion[l].SelectedChecklistQuestionOrganizationProcess.Add(ChecklistQuestionOrganizationProcessSingle);
                                }
                            }
                            if (z == 8)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

                                    ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = 5;
                                    ChecklistMaster[j].ChecklistSubClause[k].ChecklistQuestion[l].SelectedChecklistQuestionOrganizationProcess.Add(ChecklistQuestionOrganizationProcessSingle);
                                }
                            }
                            if (z == 9)
                            {
                                if (result.Tables[0].Rows[i].ItemArray[z].ToString() != "")
                                {
                                    ChecklistQuestionOrganizationProcessDto ChecklistQuestionOrganizationProcessSingle = new ChecklistQuestionOrganizationProcessDto();

                                    ChecklistQuestionOrganizationProcessSingle.OrganizationProcessId = 6;
                                    ChecklistMaster[j].ChecklistSubClause[k].ChecklistQuestion[l].SelectedChecklistQuestionOrganizationProcess.Add(ChecklistQuestionOrganizationProcessSingle);
                                }
                            }
                        }
                       
                       
                
                    }
                }

                TempData["ChecklistMaster"] = ChecklistMaster;
            }
            JsonResult json = Json(new
            {
                noerror = true

            });
            return json;
        }



        public async Task<ActionResult> ViewChecklistMaster(int id)
        {
			var getChecklistMasterForViewDto = await _checklistMastersAppService.GetChecklistMasterForView(id);

            var model = new ChecklistMasterViewModel()
            {
                ChecklistMaster = getChecklistMasterForViewDto.ChecklistMaster
            };

            return View(model);
        }


    }
}