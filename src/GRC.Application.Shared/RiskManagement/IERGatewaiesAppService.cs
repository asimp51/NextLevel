using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.RiskManagement
{
    public interface IERGatewaiesAppService : IApplicationService
    {
        Task<PagedResultDto<GetERGatewayForViewDto>> GetAll(GetAllERGatewaiesInput input);

        Task<GetERGatewayForEditOutput> GetERGatewayForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditERGatewayDto input);

        Task Delete(EntityDto input);

        Task<List<ERGatewayDto>> GetByOrganizationUnitId(long organizationUnitId);

        Task SaveBulk(SaveERGatewayBulkInput input);

        Task InitializeTemplateIfNeeded(long organizationUnitId);

    }
}