using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using GRC.SalesVisitManager.Dto;
using Abp.AutoMapper;
using GRC.Dto;

namespace GRC.SalesVisitManager
{
    public class SalesCompanyTypesAppService : GRCAppServiceBase, ISalesCompanyTypesAppService
    {
        private readonly IRepository<SalesCompanyType> _salesCompanyTypeRepository;
        private readonly IRepository<SalesCompany> _salesCompanyRepository;

        public SalesCompanyTypesAppService(
            IRepository<SalesCompanyType> salesCompanyTypeRepository,
            IRepository<SalesCompany> salesCompanyRepository)
        {
            _salesCompanyTypeRepository = salesCompanyTypeRepository;
            _salesCompanyRepository = salesCompanyRepository;
        }

        public async Task<PagedResultDto<SalesCompanyTypeDto>> GetAll(GetAllSalesCompanyTypesInput input)
        {
            var filteredCompanyTypes = _salesCompanyTypeRepository.GetAll()
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => 
                    e.Name.Contains(input.Filter) || 
                    e.Description.Contains(input.Filter))
                .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => 
                    e.Name.Contains(input.NameFilter))
                .WhereIf(input.IsActiveFilter.HasValue && input.IsActiveFilter > -1, e => 
                    (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive));

            var pagedAndFilteredCompanyTypes = filteredCompanyTypes
                .OrderBy(input.Sorting ?? "name asc")
                .PageBy(input);
            var companyTypes = await pagedAndFilteredCompanyTypes
              .Select(o => new
              {
                  o.Id,
                  o.Name,
                  o.Description,
                  o.IsActive
              }).ToListAsync();
            //var companyTypes = from o in pagedAndFilteredCompanyTypes
            //                  select new SalesCompanyTypeDto
            //                  {
            //                      Id = o.Id,
            //                      Name = o.Name,
            //                      Description = o.Description,
            //                      IsActive = o.IsActive,
            //                      CompanyCount = _salesCompanyRepository.Count(c => c.SalesCompanyTypeId == o.Id)
            //                  };

            var totalCount = await filteredCompanyTypes.CountAsync();
            //  var dbList = await companyTypes.ToListAsync();
            var dbList = companyTypes.Select(o => new SalesCompanyTypeDto
            {
                Id = o.Id,
                Name = o.Name,
                Description = o.Description,
                IsActive = o.IsActive,
                CompanyCount = _salesCompanyRepository.Count(c => c.SalesCompanyTypeId == o.Id)
            }).ToList();
            return new PagedResultDto<SalesCompanyTypeDto>(totalCount, dbList);
        }

        public async Task<SalesCompanyTypeDto> GetSalesCompanyTypeForView(int id)
        {
            var companyType = await _salesCompanyTypeRepository.GetAsync(id);
            var output = ObjectMapper.Map<SalesCompanyTypeDto>(companyType);
            output.CompanyCount = _salesCompanyRepository.Count(c => c.SalesCompanyTypeId == companyType.Id);
            return output;
        }

        public async Task<SalesCompanyTypeDto> GetSalesCompanyTypeForEdit(EntityDto input)
        {
            var companyType = await _salesCompanyTypeRepository.FirstOrDefaultAsync(input.Id);
            return ObjectMapper.Map<SalesCompanyTypeDto>(companyType);
        }

        public async Task CreateOrEdit(CreateOrEditSalesCompanyTypeDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        protected virtual async Task Create(CreateOrEditSalesCompanyTypeDto input)
        {
            var companyType = ObjectMapper.Map<SalesCompanyType>(input);

            if (AbpSession.TenantId != null)
            {
                companyType.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesCompanyTypeRepository.InsertAsync(companyType);
        }

        protected virtual async Task Update(CreateOrEditSalesCompanyTypeDto input)
        {
            var companyType = await _salesCompanyTypeRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, companyType);
            await _salesCompanyTypeRepository.UpdateAsync(companyType);
        }

        public async Task Delete(EntityDto input)
        {
            // Check if company type has companies
            var hasCompanies = await _salesCompanyRepository.CountAsync(c => c.SalesCompanyTypeId == input.Id) > 0;
            if (hasCompanies)
            {
                throw new Abp.UI.UserFriendlyException(L("CannotDeleteCompanyTypeWithCompanies"));
            }

            await _salesCompanyTypeRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetSalesCompanyTypesToExcel(GetAllSalesCompanyTypesInput input)
        {
            var filteredCompanyTypes = _salesCompanyTypeRepository.GetAll()
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => 
                    e.Name.Contains(input.Filter) || 
                    e.Description.Contains(input.Filter))
                .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => 
                    e.Name.Contains(input.NameFilter))
                .WhereIf(input.IsActiveFilter.HasValue && input.IsActiveFilter > -1, e => 
                    (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive));

            var query = from o in filteredCompanyTypes
                       select new SalesCompanyTypeDto
                       {
                           Id = o.Id,
                           Name = o.Name,
                           Description = o.Description,
                           IsActive = o.IsActive
                       };

            var companyTypeListDtos = await query.ToListAsync();

            return _salesCompanyTypesExcelExporter?.ExportToFile(companyTypeListDtos) ?? new FileDto("SalesCompanyTypes.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        // Note: _salesCompanyTypesExcelExporter would need to be injected if Excel export is needed
        // For now, returning null to avoid compilation errors
        private readonly ISalesCompanyTypesExcelExporter _salesCompanyTypesExcelExporter = null;

        public async Task<ListResultDto<SalesCompanyTypeDto>> GetSalesCompanyTypesLookup()
        {
            var companyTypes = await _salesCompanyTypeRepository.GetAll()
                .Where(ct => ct.IsActive)
                .OrderBy(ct => ct.Name)
                .Select(ct => new SalesCompanyTypeDto
                {
                    Id = ct.Id,
                    Name = ct.Name,
                    Description = ct.Description,
                    IsActive = ct.IsActive
                })
                .ToListAsync();

            return new ListResultDto<SalesCompanyTypeDto>(companyTypes);
        }
    }

    // Excel exporter interface - would need to be implemented
    public interface ISalesCompanyTypesExcelExporter
    {
        FileDto ExportToFile(System.Collections.Generic.List<SalesCompanyTypeDto> companyTypeListDtos);
    }
}