using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using Microsoft.AspNetCore.Http;


namespace GRC.QMS.App.InternalAudit
{
    public interface IChecklistDetailsAppService : IApplicationService
    {
        Task<PagedResultDto<GetChecklistDetailForViewDto>> GetAll(GetAllChecklistDetailsInput input);

        Task<PagedResultDto<GetChecklistDetailForViewDto>> GetAllInspectionChecklists(GetAllChecklistDetailsInput input);

        Task<GetChecklistDetailForViewDto> GetChecklistDetailForView(int id);
        Task<string> UploadDocument(IFormFile files, string documentFolder);

        Task<string> UploadTemplateImage(string base64Data, int? checklistId, string imageType);

        Task<GetChecklistDetailForEditOutput> GetChecklistDetailForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditChecklistDetailDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetChecklistDetailsToExcel(GetAllChecklistDetailsForExcelInput input);

		Task<int> CloneChecklistDetail(EntityDto input);

		Task<List<DepartmentLookupDto>> GetAllDepartmentsForLookup();

		Task<List<ProcessLookupDto>> GetProcessesByDepartment(long departmentId);

    }
}