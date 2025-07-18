using System.Linq;
using System.Threading.Tasks;
using System.Linq.Dynamic.Core;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using GRC.SalesVisitManager.Dto;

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

        public async Task<PagedResultDto<SalesAreaDto>> GetSalesAreas(PagedAndSortedResultRequestDto input)
        {
            var query = _salesAreaRepository.GetAll()
                .Where(a => a.IsActive);

            var totalCount = await query.CountAsync();

            var areas = await query
                .OrderBy(input.Sorting ?? "Name")
                .PageBy(input)
                .ToListAsync();

            var areaDtos = areas.Select(area => new SalesAreaDto
            {
                Id = area.Id,
                Name = area.Name,
                Description = area.Description,
                IsActive = area.IsActive,
                CompanyCount = _salesCompanyRepository.Count(c => c.SalesAreaId == area.Id),
                // CreationTime = area.CreationTime,
                // CreatorUserId = area.CreatorUserId,
                // LastModificationTime = area.LastModificationTime,
                // LastModifierUserId = area.LastModifierUserId
            }).ToList();

            return new PagedResultDto<SalesAreaDto>(totalCount, areaDtos);
        }

        public async Task<SalesAreaDto> GetSalesArea(int id)
        {
            var area = await _salesAreaRepository.GetAsync(id);

            return new SalesAreaDto
            {
                Id = area.Id,
                Name = area.Name,
                Description = area.Description,
                IsActive = area.IsActive,
                CompanyCount = _salesCompanyRepository.Count(c => c.SalesAreaId == area.Id),
                // CreationTime = area.CreationTime,
                // CreatorUserId = area.CreatorUserId,
                // LastModificationTime = area.LastModificationTime,
                // LastModifierUserId = area.LastModifierUserId
            };
        }

        public async Task<SalesAreaDto> CreateSalesArea(SalesAreaDto input)
        {
            var area = new SalesArea
            {
                Name = input.Name,
                Description = input.Description,
                IsActive = input.IsActive
            };

            var createdArea = await _salesAreaRepository.InsertAsync(area);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesArea(createdArea.Id);
        }

        public async Task<SalesAreaDto> UpdateSalesArea(SalesAreaDto input)
        {
            var area = await _salesAreaRepository.GetAsync(input.Id);
            
            area.Name = input.Name;
            area.Description = input.Description;
            area.IsActive = input.IsActive;

            await _salesAreaRepository.UpdateAsync(area);
            await CurrentUnitOfWork.SaveChangesAsync();

            return await GetSalesArea(input.Id);
        }

        public async Task DeleteSalesArea(int id)
        {
            var area = await _salesAreaRepository.GetAsync(id);
            
            // Check if area has companies
            var hasCompanies = await _salesCompanyRepository.CountAsync(c => c.SalesAreaId == id) > 0;
            if (hasCompanies)
            {
                throw new Abp.UI.UserFriendlyException("Cannot delete area with companies");
            }

            await _salesAreaRepository.DeleteAsync(id);
        }

        public async Task<ListResultDto<SalesAreaDto>> GetSalesAreasLookup()
        {
            var areas = await _salesAreaRepository.GetAll()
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

            return new ListResultDto<SalesAreaDto>(areas);
        }
    }
}