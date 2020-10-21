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
            var model = new ChecklistMastersViewModel
			{
				FilterText = ""
			};

            return View(model);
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
            
                if (id.HasValue)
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
                ManagementSystemTypeId = id.Value,
                ChecklistMasterList= getChecklistMasterForEditOutput.ChecklistMasterList,
                ManagementSystemType = ManagementSystemTypeList,
                OrganizationProcess= OrganizationProcess,
                
            };

				return View(viewModel);
			}


        //[HttpPost]
        //public ActionResult UploadExcelFile(HttpPostedFileBase file)
        //{
        //    string Html = string.Empty;
        //    decimal? Amount = 0;
        //    if (ModelState.IsValid)
        //    {
        //        if ((file != null) && (file.ContentLength > 0) && !string.IsNullOrEmpty(file.FileName))
        //        {
        //            Stream stream = file.InputStream;

        //            // We return the interface, so that
        //            IExcelDataReader reader = null;


        //            if (file.FileName.EndsWith(".xls"))
        //            {
        //                reader = ExcelReaderFactory.CreateBinaryReader(stream);
        //            }
        //            else if (file.FileName.EndsWith(".xlsx"))
        //            {
        //                reader = ExcelReaderFactory.CreateOpenXmlReader(stream);
        //            }
        //            else
        //            {
        //                ModelState.AddModelError("File", "This file format is not supported");
        //                return View();
        //            }


        //            var result = reader.AsDataSet(new ExcelDataSetConfiguration()
        //            {
        //                ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
        //                {
        //                    UseHeaderRow = true
        //                }
        //            });
        //            int Count = result.Tables[0].Rows.Count;
        //            for (int i = 0; i < result.Tables[0].Rows.Count; i++)
        //            {
        //                string itemCode = result.Tables[0].Rows[i]["Item Code"].ToString();
        //                string itemVariant = result.Tables[0].Rows[i]["Item Variant(Barcode)"].ToString();
        //                string newVariant = string.Empty;
        //                if (itemCode == itemVariant)
        //                {
        //                    newVariant = itemCode + "_" + result.Tables[0].Rows[i]["Color ID"].ToString() + "_" + result.Tables[0].Rows[i]["Size ID"].ToString();
        //                }
        //                else if (itemVariant == "")
        //                {
        //                    newVariant = itemCode + "_" + result.Tables[0].Rows[i]["Color ID"].ToString() + "_" + result.Tables[0].Rows[i]["Size ID"].ToString();

        //                }
        //                else
        //                {
        //                    newVariant = itemVariant;
        //                }
        //                Amount += Convert.ToDecimal(result.Tables[0].Rows[i]["Unit Cost"].ToString()) * Convert.ToInt32(result.Tables[0].Rows[i]["Qty Ordered"].ToString());
        //                Html += "<tr>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Item Code"].ToString() + "</label><input type='hidden' name =Code" + i + " value=" + result.Tables[0].Rows[i]["Item Code"].ToString() + "></td>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Item Name"].ToString() + "</label><input type='hidden' name =Name" + i + " value=" + result.Tables[0].Rows[i]["Item Name"].ToString() + "></td>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Category ID"].ToString() + "</label><input type='hidden' name =Category" + i + " value=" + result.Tables[0].Rows[i]["Category ID"].ToString() + "></td>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Season ID"].ToString() + "</label><input type='hidden' name =Season" + i + " value=" + result.Tables[0].Rows[i]["Season ID"].ToString() + "></td>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Exit ID"].ToString() + "</label><input type='hidden' name =Exit" + i + " value=" + result.Tables[0].Rows[i]["Exit ID"].ToString() + "></td>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Collection ID"].ToString() + "</label><input type='hidden' name =Collection" + i + " value=" + result.Tables[0].Rows[i]["Collection ID"].ToString() + "></td>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Group ID"].ToString() + "</label><input type='hidden' name =Group" + i + " value=" + result.Tables[0].Rows[i]["Group ID"].ToString() + "></td>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Measurment ID"].ToString() + "</label><input type='hidden' name =Measurment" + i + " value=" + result.Tables[0].Rows[i]["Measurment ID"].ToString() + "></td>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["isTax"].ToString() + "</label><input type='hidden' name =Tax" + i + " value=" + result.Tables[0].Rows[i]["isTax"].ToString() + "></td>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Color ID"].ToString() + "</label><input type='hidden' name =Color" + i + " value=" + result.Tables[0].Rows[i]["Color ID"].ToString() + "></td>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Size ID"].ToString() + "</label><input type='hidden' name =Size" + i + " value=" + result.Tables[0].Rows[i]["Size ID"].ToString() + "></td>" +
        //                 "<td style='text-align:center'><label>" + newVariant + "</label><input type='hidden' name =Variant" + i + " value=" + newVariant + "></td>" +
        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Qty Ordered"].ToString() + "</label><input type='hidden' name =Qty" + i + " value=" + result.Tables[0].Rows[i]["Qty Ordered"].ToString() + "></td>" +
        //                 //   "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["QtyOnHand"].ToString() + "</label><input type='hidden' name =QtyOnHand" + i + " value=" + result.Tables[0].Rows[i]["QtyOnHand"].ToString() + "></td>" +
        //                 //   "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["QtyOnTrial"].ToString() + "</label><input type='hidden' name =QtyOnTrial" + i + " value=" + result.Tables[0].Rows[i]["QtyOnTrial"].ToString() + "></td>" +
        //                 //   "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["QtyInOrder"].ToString() + "</label><input type='hidden' name =QtyInOrder" + i + " value=" + result.Tables[0].Rows[i]["QtyInOrder"].ToString() + "></td>" +
        //                 //   "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["QtyBooked"].ToString() + "</label><input type='hidden' name =QtyBooked" + i + " value=" + result.Tables[0].Rows[i]["QtyBooked"].ToString() + "></td>" +
        //                 //   "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["ReorderLevel"].ToString() + "</label><input type='hidden' name =ReorderLevel" + i + " value=" + result.Tables[0].Rows[i]["ReorderLevel"].ToString() + "></td>" +
        //                 //   "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["ReorderQty"].ToString() + "</label><input type='hidden' name =ReorderQty" + i + " value=" + result.Tables[0].Rows[i]["ReorderQty"].ToString() + "></td>" +

        //                 "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Unit Cost"].ToString() + "</label><input type='hidden' name =Cost" + i + " value=" + result.Tables[0].Rows[i]["Unit Cost"].ToString() + "></td>" +
        //                  "<td style='text-align:center'><label>" + result.Tables[0].Rows[i]["Sale price"].ToString() + "</label><input type='hidden' name =Sale" + i + " value=" + result.Tables[0].Rows[i]["Sale price"].ToString() + "></td>" +

        //                 "</tr>";
        //            }
        //            JsonResult json = Json(new
        //            {
        //                data = Html,
        //                Count = Count,
        //                Amount = Amount

        //            });
        //         //   json.MaxJsonLength = int.MaxValue;
        //            return json;

        //        }
        //        else
        //        {
        //            ModelState.AddModelError("File", "Please Upload Your file");
        //        }
        //    }
        //    return View();
        //}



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