using System;
using System.Threading.Tasks;
using Abp.Application.Services;
using Abp.Application.Services.Dto;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using System.Collections.Generic;
using System.Collections.Generic;

namespace GRC.SalesVisitManager
{
    public interface ISalesCompaniesAppService : IApplicationService
    {
        Task<PagedResultDto<GetSalesCompanyForViewDto>> GetAll(GetAllSalesCompaniesInput input);

        Task<GetSalesCompanyForEditOutput> GetSalesCompanyForEdit(EntityDto input);

        Task CreateOrEdit(CreateOrEditSalesCompanyDto input);

        Task Delete(EntityDto input);

        Task<List<SalesCompanySalesAreaLookupTableDto>> GetAllSalesAreaForTableDropdown();

        Task<List<SalesCompanySalesCompanyTypeLookupTableDto>> GetAllSalesCompanyTypeForTableDropdown();

        Task<FileDto> GetSalesCompaniesToExcel();

        Task<ImportResultDto> ImportCompaniesFromExcel(byte[] fileBytes);

        Task<ParseImportResultDto> ParseImportFile(byte[] fileBytes);

        Task<ImportResultDto> ImportValidatedCompanies(BulkImportCompaniesInput input);

        FileDto GetImportTemplate();

        Task<List<CompanyNameSuggestionDto>> GetCompanyNameSuggestions(string filter);

    }
}