using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.InternalAudit.Dtos;
using GRC.Dto;


namespace GRC.InternalAudit
{
    public interface IInternalAuditScheduleDepartmentsesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetInternalAuditScheduleDepartmentsForViewDto>> GetAll(GetAllInternalAuditScheduleDepartmentsesInput input);

        Task<GetInternalAuditScheduleDepartmentsForViewDto> GetInternalAuditScheduleDepartmentsForView(int id);

		Task<GetInternalAuditScheduleDepartmentsForEditOutput> GetInternalAuditScheduleDepartmentsForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditInternalAuditScheduleDepartmentsDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetInternalAuditScheduleDepartmentsesToExcel(GetAllInternalAuditScheduleDepartmentsesForExcelInput input);

		
    }
}