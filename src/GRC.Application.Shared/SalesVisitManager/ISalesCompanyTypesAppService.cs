using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;

namespace GRC.SalesVisitManager
{
    public interface ISalesCompanyTypesAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesCompanyTypeForViewDto>> GetAll(GetAllSalesCompanyTypesInput input);

        Task<GetSalesCompanyTypeForEditOutput> GetSalesCompanyTypeForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesCompanyTypeDto input);

        Task Delete(EntityDto input);

    }
}