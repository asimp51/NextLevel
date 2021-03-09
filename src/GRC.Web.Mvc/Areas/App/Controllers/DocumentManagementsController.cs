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
using Abp.Domain.Repositories;
using System.Collections.Generic;
using Abp.Organizations;
using GRC.Authorization.Users;
using System.Linq;
using System.Linq.Dynamic.Core;
using elFinder.NetCore.Drivers.FileSystem;
using Microsoft.AspNetCore.Http.Extensions;
using elFinder.NetCore;
using Microsoft.AspNetCore.Authorization;

namespace GRC.Web.Areas.App.Controllers
{
    [Area("App")]
    [AbpMvcAuthorize(AppPermissions.Pages_DocumentManagements)]
    public class DocumentManagementsController : GRCControllerBase
    {
        private readonly IDocumentManagementsAppService _documentManagementsAppService;
        private readonly IRepository<DocumentType> _documentTypeRepository;
        private readonly IRepository<DisposalMethod> _disposalMethodRepository;
        private readonly IRepository<DocumentCategory> _documentCategoryRepository;
        private readonly IRepository<DocumentFlowLine> _documentFlowLineRepository;
        private readonly IRepository<MediaType> _mediaTypeRepository;
        private readonly IRepository<DocumentManagementReviewer> _documentManagementReviewerRepository;
        private readonly IRepository<DocumentViewRight> _documentViewRightRepository;
        private readonly IRepository<DocumentChangeRight> _documentChangeRightRepository;
        private readonly IRepository<User, long> _userRepository;
        private readonly IRepository<OrganizationUnit, long> _organizationUnitRepository;

        public DocumentManagementsController(IRepository<OrganizationUnit, long> organizationUnitRepository,IRepository<User, long> userRepository,IRepository<DocumentChangeRight> documentChangeRightRepository,IRepository<DocumentViewRight> documentViewRightRepository,IRepository<DocumentManagementReviewer> documentManagementReviewerRepository,IRepository<MediaType> mediaTypeRepository,IRepository<DocumentFlowLine> documentFlowLineRepository,IRepository<DocumentCategory> documentCategoryRepository,IRepository<DisposalMethod> disposalMethodRepository,IRepository<DocumentType> documentTypeRepository,IDocumentManagementsAppService documentManagementsAppService)
        {
            _documentManagementsAppService = documentManagementsAppService;
            _documentTypeRepository = documentTypeRepository;
            _disposalMethodRepository = disposalMethodRepository;
            _documentCategoryRepository = documentCategoryRepository;
            _documentFlowLineRepository = documentFlowLineRepository;
            _mediaTypeRepository = mediaTypeRepository;
            _documentManagementReviewerRepository = documentManagementReviewerRepository;
            _documentViewRightRepository = documentViewRightRepository;
            _documentChangeRightRepository = documentChangeRightRepository;
            _userRepository = userRepository;
            _organizationUnitRepository = organizationUnitRepository;

        }

        public ActionResult Index()
        {
            var model = new DocumentManagementsViewModel
			{
				FilterText = ""
			};

            return View(model);
        } 
       
[AbpMvcAuthorize(AppPermissions.Pages_DocumentManagements_Create, AppPermissions.Pages_DocumentManagements_Edit)]
			public async Task<ActionResult> CreateOrEdit(int? id)
			{
				GetDocumentManagementForEditOutput getDocumentManagementForEditOutput;
            List<OrganizationUnit> OrganizationUnits = null;
            List<DocumentType> DocumentType = null;
            List<DocumentCategory> DocumentCategory = null;

            List<long> MemberedReviewer = null;
            List<long> MemberedViewer = null;
            List<long> MemberedEditor = null;
            List<User> User = null;
         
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
            }
				else {
					getDocumentManagementForEditOutput = new GetDocumentManagementForEditOutput{
						DocumentManagement = new CreateOrEditDocumentManagementDto()
					};
				getDocumentManagementForEditOutput.DocumentManagement.Retention = DateTime.Now;
				getDocumentManagementForEditOutput.DocumentManagement.EffectiveDate = DateTime.Now;
				}
            DocumentType = _documentTypeRepository.GetAllList();
            DocumentCategory = _documentCategoryRepository.GetAllList();

            OrganizationUnits = _organizationUnitRepository.GetAllList();
            User = _userRepository.GetAllList();
            var viewModel = new CreateOrEditDocumentManagementViewModel()
            {
                DocumentManagement = getDocumentManagementForEditOutput.DocumentManagement,
                DocumentType = DocumentType,
                DocumentCategory = DocumentCategory,
                User = User,
                Department= OrganizationUnits,
                MemberedEditor=MemberedEditor,
                MemberedReviewer=MemberedEditor,
                MemberedViewer=MemberedViewer
            };

				return View(viewModel);
			}
			

        public async Task<ActionResult> ViewDocumentManagement(int id)
        {
			var getDocumentManagementForViewDto = await _documentManagementsAppService.GetDocumentManagementForView(id);

            var model = new DocumentManagementViewModel()
            {
                DocumentManagement = getDocumentManagementForViewDto.DocumentManagement
            };

            return View(model);
        }


    }

    [Route("el-finder/file-system")]
    [Area("App")]
    [AllowAnonymous]
    public class FileSystemController : GRCControllerBase
    {
        [Route("connector")]
        public async Task<IActionResult> Connector()
        {
            var connector = GetConnector();
            return await connector.ProcessAsync(Request);
        }

        [Route("thumb/{hash}")]
        public async Task<IActionResult> Thumbs(string hash)
        {
            var connector = GetConnector();
            return await connector.GetThumbnailAsync(HttpContext.Request, HttpContext.Response, hash);
        }

        private  Connector GetConnector()
        {
            var driver = new FileSystemDriver();

            string absoluteUrl = UriHelper.BuildAbsolute(Request.Scheme, Request.Host);
            var uri = new Uri(absoluteUrl);


            driver.AddRoot(new RootVolume(
                (string)GRC.Web.Startup.Startup.MapPath((string)"~/Files"),
                (string)$"{uri.Scheme}://{uri.Authority}/Files/",
                (string)$"{uri.Scheme}://{uri.Authority}/el-finder/file-system/thumb/")
            {
                //IsReadOnly = !User.IsInRole("Administrators")
                IsReadOnly = false, // Can be readonly according to user's membership permission
                IsLocked = false, // If locked, files and directories cannot be deleted, renamed or moved
                Alias = "Files", // Beautiful name given to the root/home folder
                //MaxUploadSizeInKb = 2048, // Limit imposed to user uploaded file <= 2048 KB
                //LockedFolders = new List<string>(new string[] { "Folder1" })
            });

            return new Connector(driver)
            {
                // This allows support for the "onlyMimes" option on the client.
                MimeDetect = MimeDetectOption.Internal
            };
        }
    }
}