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
using System.Collections.Generic;

namespace GRC.SalesVisitManager
{
    public class SalesServicesAppService : GRCAppServiceBase, ISalesServicesAppService
    {
        private readonly IRepository<SalesService> _salesServiceRepository;

        public SalesServicesAppService(
            IRepository<SalesService> salesServiceRepository)
        {
            _salesServiceRepository = salesServiceRepository;
        }

        public async Task<PagedResultDto<SalesServiceDto>> GetAll(GetAllSalesServicesInput input)
        {
            var filteredServices = _salesServiceRepository.GetAll()
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => 
                    e.Name.Contains(input.Filter) || 
                    e.Description.Contains(input.Filter))
                .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => 
                    e.Name.Contains(input.NameFilter))
                .WhereIf(!string.IsNullOrWhiteSpace(input.CategoryFilter), e => 
                    e.Category.Contains(input.CategoryFilter))
                .WhereIf(input.IsActiveFilter.HasValue && input.IsActiveFilter > -1, e => 
                    (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive));

            var pagedAndFilteredServices = filteredServices
                .OrderBy(input.Sorting ?? "name asc")
                .PageBy(input);

            var services = from o in pagedAndFilteredServices
                          select new SalesServiceDto
                          {
                              Id = o.Id,
                              Name = o.Name,
                              Description = o.Description,
                              Category = o.Category,
                              IsActive = o.IsActive
                          };

            var totalCount = await filteredServices.CountAsync();
            var dbList = await services.ToListAsync();

            return new PagedResultDto<SalesServiceDto>(totalCount, dbList);
        }

        public async Task<SalesServiceDto> GetSalesServiceForView(int id)
        {
            var service = await _salesServiceRepository.GetAsync(id);
            return ObjectMapper.Map<SalesServiceDto>(service);
        }

        public async Task<SalesServiceDto> GetSalesServiceForEdit(EntityDto input)
        {
            var service = await _salesServiceRepository.FirstOrDefaultAsync(input.Id);
            return ObjectMapper.Map<SalesServiceDto>(service);
        }

        public async Task CreateOrEdit(CreateOrEditSalesServiceDto input)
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

        protected virtual async Task Create(CreateOrEditSalesServiceDto input)
        {
            var service = ObjectMapper.Map<SalesService>(input);

            if (AbpSession.TenantId != null)
            {
                service.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesServiceRepository.InsertAsync(service);
        }

        protected virtual async Task Update(CreateOrEditSalesServiceDto input)
        {
            var service = await _salesServiceRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, service);
            await _salesServiceRepository.UpdateAsync(service);
        }

        public async Task Delete(EntityDto input)
        {
            await _salesServiceRepository.DeleteAsync(input.Id);
        }

        //public async Task<FileDto> GetSalesServicesToExcel(GetAllSalesServicesInput input)
        //{
        //    var filteredServices = _salesServiceRepository.GetAll()
        //        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => 
        //            e.Name.Contains(input.Filter) || 
        //            e.Description.Contains(input.Filter))
        //        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => 
        //            e.Name.Contains(input.NameFilter))
        //        .WhereIf(!string.IsNullOrWhiteSpace(input.CategoryFilter), e => 
        //            e.Category.Contains(input.CategoryFilter))
        //        .WhereIf(input.IsActiveFilter.HasValue && input.IsActiveFilter > -1, e => 
        //            (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive));

        //    var query = from o in filteredServices
        //               select new SalesServiceDto
        //               {
        //                   Id = o.Id,
        //                   Name = o.Name,
        //                   Description = o.Description,
        //                   Category = o.Category,
        //                   IsActive = o.IsActive
        //               };

        //    var serviceListDtos = await query.ToListAsync();

        //    return _salesServicesExcelExporter?.ExportToFile(serviceListDtos) ?? new FileDto("SalesServices.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
        //}

        public async Task<ListResultDto<SalesServiceDto>> GetSalesServicesLookup()
        {
            var services = await _salesServiceRepository.GetAll()
                .Where(s => s.IsActive)
                .OrderBy(s => s.Name)
                .Select(s => new SalesServiceDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description,
                    IsActive = s.IsActive
                })
                .ToListAsync();

            return new ListResultDto<SalesServiceDto>(services);
        }
    }
}