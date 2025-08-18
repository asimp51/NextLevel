using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using GRC.SalesVisitManager.Dto;
using GRC.Dto;
using Abp.AutoMapper;

namespace GRC.SalesVisitManager
{
    public class SalesAreasAppService : GRCAppServiceBase, ISalesAreasAppService
    {
        private readonly IRepository<SalesArea> _salesAreaRepository;
        private readonly IRepository<SalesCompany> _salesCompanyRepository;

        public SalesAreasAppService(
            IRepository<SalesArea> salesAreaRepository,
            IRepository<SalesCompany> salesCompanyRepository)
        {
            _salesAreaRepository = salesAreaRepository;
            _salesCompanyRepository = salesCompanyRepository;
        }

        public async Task<PagedResultDto<SalesAreaDto>> GetAll(GetAllSalesAreasInput input)
        {
            var filteredSalesAreas = _salesAreaRepository.GetAll()
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => 
                    e.Name.Contains(input.Filter) || 
                    e.Description.Contains(input.Filter))
                .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => 
                    e.Name.Contains(input.NameFilter))
                .WhereIf(input.IsActiveFilter.HasValue && input.IsActiveFilter > -1, e => 
                    (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive));

            var pagedAndFilteredSalesAreas = filteredSalesAreas
                .OrderBy(input.Sorting ?? "name asc")
                .PageBy(input);
            var salesAreas = await pagedAndFilteredSalesAreas
                .Select(o => new
                {
                 o.Id,
                 o.Name,
                 o.Description,
                 o.IsActive
                }).ToListAsync();
            //var salesAreas = from o in pagedAndFilteredSalesAreas
            //               select new SalesAreaDto
            //               {
            //                   Id = o.Id,
            //                   Name = o.Name,
            //                   Description = o.Description,
            //                   IsActive = o.IsActive,
            //                   CompanyCount = _salesCompanyRepository.Count(c => c.SalesAreaId == o.Id)
            //               };

            var totalCount = await filteredSalesAreas.CountAsync();
            // var dbList = await salesAreas.ToListAsync();
            var dbList = salesAreas.Select(o => new SalesAreaDto
            {
                Id = o.Id,
                Name = o.Name,
                Description = o.Description,
                IsActive = o.IsActive,
                CompanyCount = _salesCompanyRepository.Count(c => c.SalesAreaId == o.Id)
            }).ToList();
            return new PagedResultDto<SalesAreaDto>(totalCount, dbList);
        }

        public async Task<SalesAreaDto> GetSalesAreaForView(int id)
        {
            var salesArea = await _salesAreaRepository.GetAsync(id);
            var output = ObjectMapper.Map<SalesAreaDto>(salesArea);
            output.CompanyCount = _salesCompanyRepository.Count(c => c.SalesAreaId == salesArea.Id);
            return output;
        }

        public async Task<SalesAreaDto> GetSalesAreaForEdit(EntityDto input)
        {
            var salesArea = await _salesAreaRepository.FirstOrDefaultAsync(input.Id);
            return ObjectMapper.Map<SalesAreaDto>(salesArea);
        }

        public async Task CreateOrEdit(CreateOrEditSalesAreaDto input)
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

        protected virtual async Task Create(CreateOrEditSalesAreaDto input)
        {
            var salesArea = ObjectMapper.Map<SalesArea>(input);

            if (AbpSession.TenantId != null)
            {
                salesArea.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesAreaRepository.InsertAsync(salesArea);
        }

        protected virtual async Task Update(CreateOrEditSalesAreaDto input)
        {
            var salesArea = await _salesAreaRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesArea);
            await _salesAreaRepository.UpdateAsync(salesArea);
        }

        public async Task Delete(EntityDto input)
        {
            // Check if area has companies
            var hasCompanies = await _salesCompanyRepository.CountAsync(c => c.SalesAreaId == input.Id) > 0;
            if (hasCompanies)
            {
                throw new Abp.UI.UserFriendlyException(L("CannotDeleteAreaWithCompanies"));
            }

            await _salesAreaRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetSalesAreasToExcel(GetAllSalesAreasInput input)
        {
            var filteredSalesAreas = _salesAreaRepository.GetAll()
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => 
                    e.Name.Contains(input.Filter) || 
                    e.Description.Contains(input.Filter))
                .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => 
                    e.Name.Contains(input.NameFilter))
                .WhereIf(input.IsActiveFilter.HasValue && input.IsActiveFilter > -1, e => 
                    (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive));

            var query = from o in filteredSalesAreas
                       select new SalesAreaDto
                       {
                           Id = o.Id,
                           Name = o.Name,
                           Description = o.Description,
                           IsActive = o.IsActive
                       };

            var salesAreaListDtos = await query.ToListAsync();

            return _salesAreasExcelExporter?.ExportToFile(salesAreaListDtos) ?? new FileDto("SalesAreas.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        }

        public async Task<ListResultDto<SalesAreaDto>> GetSalesAreasLookup()
        {
            var salesAreas = await _salesAreaRepository.GetAll()
                .Where(a => a.IsActive)
                .OrderBy(a => a.Name)
                .Select(a => new SalesAreaDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    IsActive = a.IsActive
                })
                .ToListAsync();

            return new ListResultDto<SalesAreaDto>(salesAreas);
        }

        // Note: _salesAreasExcelExporter would need to be injected if Excel export is needed
        // For now, returning null to avoid compilation errors
        private readonly ISalesAreasExcelExporter _salesAreasExcelExporter = null;
    }

    // Excel exporter interface - would need to be implemented
    public interface ISalesAreasExcelExporter
    {
        FileDto ExportToFile(System.Collections.Generic.List<SalesAreaDto> salesAreaListDtos);
    }
}