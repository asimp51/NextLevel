using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using GRC.Web.Areas.App.Models.FormBuilders;
using GRC.Web.Controllers;
using GRC.Authorization;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using Abp.Application.Services.Dto;
using Abp.Extensions;
using Abp.IO.Extensions;
using Abp.UI;
using DinkToPdf;
using GRC.WorkManagement;
using Microsoft.AspNetCore.Http;
using System.IO;
using Abp.Domain.Repositories;
using DocumentFormat.OpenXml.Office2010.Excel;
using System.Collections.Generic;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_FormBuilders)]
    public class FormBuildersController : GRCControllerBase
    {
        private readonly IFormBuildersAppService _formBuildersAppService;
		private readonly IFormEntriesAppService _formEntriesAppService;
		private readonly IRepository<GRC.DocumentControl.FormFile> _formFileRepository;

		public FormBuildersController(IRepository<GRC.DocumentControl.FormFile> formFileRepository,IFormEntriesAppService formEntriesAppService,IFormBuildersAppService formBuildersAppService)
        {
            _formBuildersAppService = formBuildersAppService;
			_formEntriesAppService = formEntriesAppService;
			_formFileRepository = formFileRepository;
		}

        public async Task<ActionResult> Index()
        {
            //var model = new FormBuildersViewModel
            //{
            //    FilterText = ""
            //};

            var getAllRecordGroupDto = await _formBuildersAppService.GetAllByRecordGroup();
        
            return View(getAllRecordGroupDto);
        }

        public async Task<PartialViewResult> GetFormBuilder(int rgId)
        {
            //var model = new FormBuildersViewModel
            //{
            //    FilterText = ""
            //};

            var getAllRecordGroupDto = await _formBuildersAppService.GetAllByCategory(rgId);

            return PartialView("_FileExplorer", getAllRecordGroupDto);
        }

        public async Task<PartialViewResult> GetRecords(int fbId)
        {
            //var model = new FormBuildersViewModel
            //{
            //    FilterText = ""
            //};

            var getAllRecordGroupDto = await _formBuildersAppService.GetAllByCategory(fbId);

            return PartialView("_Record", getAllRecordGroupDto);
        }
        public ActionResult Setup()
		{
			var model = new FormBuildersViewModel
			{
				FilterText = ""
			};
            //DataTable dt = new DataTable();
            //var v = dt.Compute("3 * (2+4)", "");
            return View(model);
		}

		[AbpMvcAuthorize(AppPermissions.Pages_FormBuilders_Create, AppPermissions.Pages_FormBuilders_Edit)]
        public async Task<ActionResult> CreateOrEdit(int? id)
        {
            GetFormBuilderForEditOutput getFormBuilderForEditOutput;

            if (id.HasValue)
            {
                getFormBuilderForEditOutput = await _formBuildersAppService.GetFormBuilderForEdit(new EntityDto { Id = (int)id });
            }
            else
            {
                getFormBuilderForEditOutput = new GetFormBuilderForEditOutput
                {
                    FormBuilder = new CreateOrEditFormBuilderDto()
                };
            }

            var viewModel = new CreateOrEditFormBuilderViewModel()
            {
                FormBuilder = getFormBuilderForEditOutput.FormBuilder,
                OrganizationUnitDisplayName = getFormBuilderForEditOutput.OrganizationUnitDisplayName,
                FormBuilderOrganizationUnitList = await _formBuildersAppService.GetAllOrganizationUnitForTableDropdown(),
                RecordGroupName = getFormBuilderForEditOutput.RecordGroupName,
                FormBuilderRecordGroupList = await _formBuildersAppService.GetAllRecordGroupForTableDropdown(),
            };

            return View(viewModel);
        }

        public async Task<ActionResult> ViewFormBuilder(int id)
        {
            var getFormBuilderForViewDto = await _formBuildersAppService.GetFormBuilderForView(id);

            var model = new FormBuilderViewModel()
            {
                FormBuilder = getFormBuilderForViewDto.FormBuilder
                ,
                OrganizationUnitDisplayName = getFormBuilderForViewDto.OrganizationUnitDisplayName

            };

            return View(model);
        }
		public async Task<PartialViewResult> ViewformBuilderModal(int id)
		{
			var getFormBuilderForViewDto = await _formBuildersAppService.GetFormBuilderForView(id);

			var model = new FormBuilderViewModel()
			{
				FormBuilder = getFormBuilderForViewDto.FormBuilder
				,
				OrganizationUnitDisplayName = getFormBuilderForViewDto.OrganizationUnitDisplayName
            };

            return PartialView("_ViewformBuilderModal", model);
        }

		public async Task<PartialViewResult> FillformBuilderModal(int id)
		{
			var getFormBuilderForViewDto = await _formBuildersAppService.GetFormBuilderForView(id);

			var model = new FormBuilderViewModel()
			{
				FormBuilder = getFormBuilderForViewDto.FormBuilder
				,
				OrganizationUnitDisplayName = getFormBuilderForViewDto.OrganizationUnitDisplayName
			};

			return PartialView("_FillformBuilderModal", model);
		}

		[HttpPost]
		public async Task<ActionResult> AddFile(CreateOrEditFormEntryDto obj, IFormCollection Form)
		{

			//var id = await _formEntriesAppService.CreateOrEdit(obj);


			if (Request.Form.Files.Count > 0 && obj.IsFineUploader)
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
					GRC.DocumentControl.FormFile Ff = new GRC.DocumentControl.FormFile();

					Ff.FileExtension = Path.GetExtension(file.FileName);
					Ff.Bytes = fileBytes;
					Ff.ContentType = file.ContentType;
					Ff.FileName = file.FileName;
					Ff.FileSize = file.Length;
					Ff.FormEntryId = obj.Id;
					if (AbpSession.TenantId != null)
					{
						Ff.TenantId = (int?)AbpSession.TenantId;
					}
					await _formFileRepository.InsertAsync(Ff);
					await CurrentUnitOfWork.SaveChangesAsync();

				
			}
			else
			{
				for(int i=0; i< Request.Form.Files.Count;i++)
				{
					var file = Request.Form.Files[i];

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
					GRC.DocumentControl.FormFile Ff = new GRC.DocumentControl.FormFile();

					Ff.FileExtension = Path.GetExtension(file.FileName);
					Ff.Bytes = fileBytes;
					Ff.ContentType = file.ContentType;
					Ff.FileName = file.FileName;
					Ff.FileSize = file.Length;
					Ff.FormEntryId = obj.Id;
					if (AbpSession.TenantId != null)
					{
						Ff.TenantId = (int?)AbpSession.TenantId;
					}
					await _formFileRepository.InsertAsync(Ff);
					await CurrentUnitOfWork.SaveChangesAsync();
				}
			}
		
			return View("Index");
		}

		public async Task<PartialViewResult> GetFilledForm(int id)
        {
            var getProjectFileForEditOutput = await _formBuildersAppService.GetAllRecords(id);

            ViewBag.FormBuilderId = id;
            return PartialView("_GetFilledForm" , getProjectFileForEditOutput);
        }
        public async Task<IActionResult> DownloadFile(int id)
        {
            var getProjectFileForEditOutput = await _formFileRepository.FirstOrDefaultAsync((int)id);

            byte[] bytes = getProjectFileForEditOutput.Bytes;
            return File(bytes, getProjectFileForEditOutput.ContentType, getProjectFileForEditOutput.FileName);
        }

    }
}