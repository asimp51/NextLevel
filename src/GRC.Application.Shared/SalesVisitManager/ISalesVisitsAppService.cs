using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.Inpection.Dtos;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using System.Collections.Generic;

namespace GRC.SalesVisitManager
{
    public interface ISalesVisitsAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesVisitForViewDto>> GetAll(GetAllSalesVisitsInput input);

        Task<GetSalesVisitForEditOutput> GetSalesVisitForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesVisitDto input);

        Task Delete(EntityDto input);

        Task<List<SalesVisitUserLookupTableDto>> GetAllUserForTableDropdown();

        Task<List<SalesVisitSalesCompanyLookupTableDto>> GetAllSalesCompanyForTableDropdown();

        Task<List<SalesVisitSalesCompanyLookupTableDto>> GetCompaniesByArea(int areaId);

        Task<CompanyContactDetailsDto> GetCompanyContactDetails(int companyId);
        //  Task<SalesVisitDto> GetSalesVisit(int id);
        Task<List<SalesAreaDto>> GetAllSalesAreaForTableDropdown();
        Task<List<SalesVisitDto>> GetAllVisitTypeForTableDropdown();
        Task<List<SalesServiceDto>> GetAllSaleServicesForTableDropdown();

        Task<List<GetSalesVisitForViewDto>> GetChildVisits(int parentId);

        Task<List<GetSalesVisitForViewDto>> GetVisitsByCompany(int companyId);

        Task<int?> GetVisitIdByCompanyAndDate(int salesCompanyId, string visitDate);

        Task<List<PendingActionItemDto>> GetPendingActions();

        Task MarkActionCompleted(MarkActionCompletedInput input);

        Task<FileDto> GetSalesDataToExcel();

        Task<List<CurrencyDto>> GetAllCurrenciesForDropdown();

    }
}