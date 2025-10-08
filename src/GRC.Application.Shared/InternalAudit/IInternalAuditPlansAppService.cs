using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using GRC.MRM.Dtos;
using GRC.QMS.InternalAudit.Question.Dtos;

namespace GRC.InternalAudit
{
    public interface IInternalAuditPlansAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditPlanForViewDto>> GetAll(GetAllInternalAuditPlansInput input);

        Task<GetInternalAuditPlanForViewDto> GetInternalAuditPlanForView(int id);

		Task<GetInternalAuditPlanForEditOutput> GetInternalAuditPlanForEdit(EntityDto input);
        Task<GetChecklistQuestionForEditOutput> AddEditQuestion(int id, int ChecklistSubClauseId, int PlanId,
     int InternalAuditPlanChecklistId, string flow = "", int CLC = 1);

        Task<GetChecklistQuestionForEditOutput> AddEditQuestionByProcess(int id, int OrganizationProcessId, int PlanId,
            int ChecklistSubClauseId, int InternalAuditPlanChecklistId, string flow = "", int CLC = 1);

        Task<AuditQuestionCountsDto> ChecklistProgress(int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool isProcess, bool isOverall, int? OrganizationProcessId);

        Task<CreateOrEditAuditQuestionDto> AuditQuestionProfile(int? Id, int? ChecklistSubClauseId, int? InternalAuditPlanChecklistId, bool IsProcess, int? OrganizationProcessId);

        Task<object> CreateOrEdit(CreateOrEditInternalAuditPlanDto input);
        Task SendAndNotify(EntityDto input);


        Task Delete(EntityDto input);
        Task<IEnumerable<SelectListItem>> UserListWithDepartment();
        Task<IEnumerable<SelectListItem>> Auditor();

        Task<string> MemberedOrganizationUnits(int? id);

        Task<string> MemberedAuditCriteria(int? id);

        Task<IEnumerable<Employee>> UserListWithDepartmentEmail();

        Task<string> UploadAuditPlanDocument(Microsoft.AspNetCore.Http.IFormFile file, string documentFolder);

        Task UpdatePlanWithFileInfo(int planId, InternalAuditPlanFileDto fileDto);

        Task<byte[]> DownloadAuditPlanDocument(string fileUrl);

    }
}