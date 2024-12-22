using GRC.BCM;

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.BCM.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.BCM
{
    [AbpAuthorize(AppPermissions.Pages_BCSoftwares)]
    public class BCSoftwaresAppService : GRCAppServiceBase, IBCSoftwaresAppService
    {
        private readonly IRepository<BCSoftware> _bcSoftwareRepository;
        private readonly IRepository<Vendor, int> _lookup_vendorRepository;

        public BCSoftwaresAppService(IRepository<BCSoftware> bcSoftwareRepository, IRepository<Vendor, int> lookup_vendorRepository)
        {
            _bcSoftwareRepository = bcSoftwareRepository;
            _lookup_vendorRepository = lookup_vendorRepository;

        }

        public async Task<PagedResultDto<GetBCSoftwareForViewDto>> GetAll(GetAllBCSoftwaresInput input)
        {

            var filteredBCSoftwares = _bcSoftwareRepository.GetAll()
                        .Include(e => e.VendorFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.ApplicationName.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ApplicationNameFilter), e => e.ApplicationName == input.ApplicationNameFilter)
                        .WhereIf(input.MinIsCriticalFilter != null, e => e.IsCritical >= input.MinIsCriticalFilter)
                        .WhereIf(input.MaxIsCriticalFilter != null, e => e.IsCritical <= input.MaxIsCriticalFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.VendorSupplierNameFilter), e => e.VendorFk != null && e.VendorFk.SupplierName == input.VendorSupplierNameFilter);

            var pagedAndFilteredBCSoftwares = filteredBCSoftwares
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var bcSoftwares = from o in pagedAndFilteredBCSoftwares
                              join o1 in _lookup_vendorRepository.GetAll() on o.VendorId equals o1.Id into j1
                              from s1 in j1.DefaultIfEmpty()

                              select new
                              {

                                  o.ApplicationName,
                                  o.IsCritical,
                                  Id = o.Id,
                                  VendorSupplierName = s1 == null || s1.SupplierName == null ? "" : s1.SupplierName.ToString()
                              };

            var totalCount = await filteredBCSoftwares.CountAsync();

            var dbList = await bcSoftwares.ToListAsync();
            var results = new List<GetBCSoftwareForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBCSoftwareForViewDto()
                {
                    BCSoftware = new BCSoftwareDto
                    {

                        ApplicationName = o.ApplicationName,
                        IsCritical = o.IsCritical,
                        Id = o.Id,
                    },
                    VendorSupplierName = o.VendorSupplierName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBCSoftwareForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BCSoftwares_Edit)]
        public async Task<GetBCSoftwareForEditOutput> GetBCSoftwareForEdit(EntityDto input)
        {
            var bcSoftware = await _bcSoftwareRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBCSoftwareForEditOutput { BCSoftware = ObjectMapper.Map<CreateOrEditBCSoftwareDto>(bcSoftware) };

            if (output.BCSoftware.VendorId != null)
            {
                var _lookupVendor = await _lookup_vendorRepository.FirstOrDefaultAsync((int)output.BCSoftware.VendorId);
                output.VendorSupplierName = _lookupVendor?.SupplierName?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBCSoftwareDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BCSoftwares_Create)]
        protected virtual async Task Create(CreateOrEditBCSoftwareDto input)
        {
            var bcSoftware = ObjectMapper.Map<BCSoftware>(input);

            if (AbpSession.TenantId != null)
            {
                bcSoftware.TenantId = (int?)AbpSession.TenantId;
            }

            await _bcSoftwareRepository.InsertAsync(bcSoftware);

        }

        [AbpAuthorize(AppPermissions.Pages_BCSoftwares_Edit)]
        protected virtual async Task Update(CreateOrEditBCSoftwareDto input)
        {
            var bcSoftware = await _bcSoftwareRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, bcSoftware);

        }

        [AbpAuthorize(AppPermissions.Pages_BCSoftwares_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _bcSoftwareRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_BCSoftwares)]
        public async Task<List<BCSoftwareVendorLookupTableDto>> GetAllVendorForTableDropdown()
        {
            return await _lookup_vendorRepository.GetAll()
                .Select(vendor => new BCSoftwareVendorLookupTableDto
                {
                    Id = vendor.Id,
                    DisplayName = vendor == null || vendor.SupplierName == null ? "" : vendor.SupplierName.ToString()
                }).ToListAsync();
        }

    }
}