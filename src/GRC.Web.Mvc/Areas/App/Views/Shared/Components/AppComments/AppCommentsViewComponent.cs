using Abp.Domain.Repositories;
using Abp.Domain.Uow;
using Abp.Runtime.Session;
using GRC.Authorization.Users;
using GRC.Common;
using GRC.Common.Dtos;
using GRC.DocumentControl;
using GRC.DocumentControl.Dtos;
using GRC.MRM;
using GRC.Web.Areas.App.Models.ApplicationCommentses;
using GRC.Web.Session;
using GRC.Web.Views;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;


namespace GRC.Web.Areas.App.Views.Shared.Components.AppComments
{
    public class AppCommentsViewComponent : GRCViewComponent
    {
        private readonly IApplicationCommentsesAppService _applicationCommentsesAppService;
        private readonly IRepository<DocumentManagementReviewer> _documentManagementReviewerRepository;
        private readonly IUnitOfWorkManager _unitOfWorkManager;


        public AppCommentsViewComponent(IUnitOfWorkManager unitOfWorkManager,IRepository<DocumentManagementReviewer> documentManagementReviewerRepository,IApplicationCommentsesAppService applicationCommentsesAppService)
        {
          _applicationCommentsesAppService= applicationCommentsesAppService;
           _documentManagementReviewerRepository = documentManagementReviewerRepository;
            _unitOfWorkManager = unitOfWorkManager;
        }
        public async Task<IViewComponentResult> InvokeAsync(int MasterRecordId, int ModuleId,long? Approver, long? DocController, long? CreatorId, bool IsReviewed=false)
        {
            ViewBag.IsReviewed = false;
            ViewBag.AllReviewed = null;
            ViewBag.MemberedReviewers = null;
            ViewBag.Approver = Approver;
            ViewBag.DocController = DocController;
            var input = new ApplicationCommentsDto
            {
                MasterRecordId = MasterRecordId,
                ModuleId = ModuleId

            };
            ViewBag.CreatorId = CreatorId;

            
            if (ModuleId==(int)GRC.Status.ModuleStatusNames.ChatModuleName.Document)
            {
                List<CreateOrEditDocumentManagementReviewerDto> MemberedReviewers = null;


                MemberedReviewers = ObjectMapper.Map<List<CreateOrEditDocumentManagementReviewerDto>>(await _documentManagementReviewerRepository.GetAllListAsync(c => c.DocumentManagementId == MasterRecordId));


                    ViewBag.MemberedReviewers = MemberedReviewers;
                    ViewBag.ModuleId = ModuleId;
                    ViewBag.IsReviewed = IsReviewed;
                 

            }
          //  var UserComment =await _applicationCommentsesAppService.GetAllComments(input);
            ViewBag.MasterRecordId = MasterRecordId;
            ViewBag.ModuleId = ModuleId;
             return View(new List<GetApplicationCommentsForViewDto>());
          //  return View();
        }
    }
}
