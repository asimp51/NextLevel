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
}