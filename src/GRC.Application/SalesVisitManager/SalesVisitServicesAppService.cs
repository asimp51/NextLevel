using GRC.SalesVisitManager;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.SalesVisitManager.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.SalesVisitManager
{
    [AbpAuthorize(AppPermissions.Pages_SalesVisitServices)]
    public class SalesVisitServicesAppService : GRCAppServiceBase, ISalesVisitServicesAppService
    {
        private readonly IRepository<SalesVisitService> _salesVisitServiceRepository;
        private readonly IRepository<SalesVisit, int> _lookup_salesVisitRepository;
        private readonly IRepository<SalesService, int> _lookup_salesServiceRepository;

        public SalesVisitServicesAppService(IRepository<SalesVisitService> salesVisitServiceRepository, IRepository<SalesVisit, int> lookup_salesVisitRepository, IRepository<SalesService, int> lookup_salesServiceRepository)
        {
            _salesVisitServiceRepository = salesVisitServiceRepository;
            _lookup_salesVisitRepository = lookup_salesVisitRepository;
            _lookup_salesServiceRepository = lookup_salesServiceRepository;

        }

        public async Task<PagedResultDto<GetSalesVisitServiceForViewDto>> GetAll(GetAllSalesVisitServicesInput input)
        {

            var filteredSalesVisitServices = _salesVisitServiceRepository.GetAll()
                        .Include(e => e.SalesVisitFk)
                        .Include(e => e.SalesServiceFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Notes.Contains(input.Filter))
                        .WhereIf(input.IsDiscussedFilter.HasValue && input.IsDiscussedFilter > -1, e => (input.IsDiscussedFilter == 1 && e.IsDiscussed) || (input.IsDiscussedFilter == 0 && !e.IsDiscussed))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesVisitNotesFilter), e => e.SalesVisitFk != null && e.SalesVisitFk.Notes == input.SalesVisitNotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SalesServiceNameFilter), e => e.SalesServiceFk != null && e.SalesServiceFk.Name == input.SalesServiceNameFilter);

            var pagedAndFilteredSalesVisitServices = filteredSalesVisitServices
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var salesVisitServices = from o in pagedAndFilteredSalesVisitServices
                                     join o1 in _lookup_salesVisitRepository.GetAll() on o.SalesVisitId equals o1.Id into j1
                                     from s1 in j1.DefaultIfEmpty()

                                     join o2 in _lookup_salesServiceRepository.GetAll() on o.SalesServiceId equals o2.Id into j2
                                     from s2 in j2.DefaultIfEmpty()

                                     select new
                                     {

                                         o.IsDiscussed,
                                         o.Notes,
                                         Id = o.Id,
                                         SalesVisitNotes = s1 == null || s1.Notes == null ? "" : s1.Notes.ToString(),
                                         SalesServiceName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
                                     };

            var totalCount = await filteredSalesVisitServices.CountAsync();

            var dbList = await salesVisitServices.ToListAsync();
            var results = new List<GetSalesVisitServiceForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSalesVisitServiceForViewDto()
                {
                    SalesVisitService = new SalesVisitServiceDto
                    {

                        IsDiscussed = o.IsDiscussed,
                        Notes = o.Notes,
                        Id = o.Id,
                    },
                    SalesVisitNotes = o.SalesVisitNotes,
                    SalesServiceName = o.SalesServiceName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSalesVisitServiceForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_SalesVisitServices_Edit)]
        public async Task<GetSalesVisitServiceForEditOutput> GetSalesVisitServiceForEdit(EntityDto input)
        {
            var salesVisitService = await _salesVisitServiceRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSalesVisitServiceForEditOutput { SalesVisitService = ObjectMapper.Map<CreateOrEditSalesVisitServiceDto>(salesVisitService) };

            if (output.SalesVisitService.SalesVisitId != null)
            {
                var _lookupSalesVisit = await _lookup_salesVisitRepository.FirstOrDefaultAsync((int)output.SalesVisitService.SalesVisitId);
                output.SalesVisitNotes = _lookupSalesVisit?.Notes?.ToString();
            }

            if (output.SalesVisitService.SalesServiceId != null)
            {
                var _lookupSalesService = await _lookup_salesServiceRepository.FirstOrDefaultAsync((int)output.SalesVisitService.SalesServiceId);
                output.SalesServiceName = _lookupSalesService?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSalesVisitServiceDto input)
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

        [AbpAuthorize(AppPermissions.Pages_SalesVisitServices_Create)]
        protected virtual async Task Create(CreateOrEditSalesVisitServiceDto input)
        {
            var salesVisitService = ObjectMapper.Map<SalesVisitService>(input);

            if (AbpSession.TenantId != null)
            {
                salesVisitService.TenantId = (int?)AbpSession.TenantId;
            }

            await _salesVisitServiceRepository.InsertAsync(salesVisitService);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesVisitServices_Edit)]
        protected virtual async Task Update(CreateOrEditSalesVisitServiceDto input)
        {
            var salesVisitService = await _salesVisitServiceRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, salesVisitService);

        }

        [AbpAuthorize(AppPermissions.Pages_SalesVisitServices_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _salesVisitServiceRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_SalesVisitServices)]
        public async Task<List<SalesVisitServiceSalesVisitLookupTableDto>> GetAllSalesVisitForTableDropdown()
        {
            return await _lookup_salesVisitRepository.GetAll()
                .Select(salesVisit => new SalesVisitServiceSalesVisitLookupTableDto
                {
                    Id = salesVisit.Id,
                    DisplayName = salesVisit == null || salesVisit.Notes == null ? "" : salesVisit.Notes.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_SalesVisitServices)]
        public async Task<List<SalesVisitServiceSalesServiceLookupTableDto>> GetAllSalesServiceForTableDropdown()
        {
            return await _lookup_salesServiceRepository.GetAll()
                .Select(salesService => new SalesVisitServiceSalesServiceLookupTableDto
                {
                    Id = salesService.Id,
                    DisplayName = salesService == null || salesService.Name == null ? "" : salesService.Name.ToString()
                }).ToListAsync();
        }

    }
}