using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement
{
    public interface IRiskTypesAppService : IApplicationService 
    {
        Task<PagedResultDto<GetRiskTypeForViewDto>> GetAll(GetAllRiskTypesInput input);

		Task<List<RiskTypeDto>> GetAllType(long OrganizationId);
        Task<List<RiskActivityDto>> GetAllType(int?[] Ids);


        Task<GetRiskTypeForViewDto> GetRiskTypeForView(int id);

		Task<GetRiskTypeForEditOutput> GetRiskTypeForEdit(EntityDto input);

		Task CreateOrEdit(CreateOrEditRiskTypeDto input);

		Task Delete(EntityDto input);

		Task<FileDto> GetRiskTypesToExcel(GetAllRiskTypesForExcelInput input);

        Task<List<RiskTypeDto>> GetRiskTypesWithEscalationTriggers(long organizationUnitId);

        Task SaveRiskTypeEscalationTriggersBulk(SaveRiskTypeEscalationBulkInput input);

        Task InitializeRiskTypeEscalationTemplates(long organizationUnitId);


    }
}