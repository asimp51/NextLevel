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
    [AbpAuthorize(AppPermissions.Pages_BIVendors)]
    public class BIVendorsAppService : GRCAppServiceBase, IBIVendorsAppService
    {
        private readonly IRepository<BIVendor> _biVendorRepository;
        private readonly IRepository<BIProcess, int> _lookup_biProcessRepository;
        private readonly IRepository<Vendor, int> _lookup_vendorRepository;

        public BIVendorsAppService(IRepository<BIVendor> biVendorRepository, IRepository<BIProcess, int> lookup_biProcessRepository, IRepository<Vendor, int> lookup_vendorRepository)
        {
            _biVendorRepository = biVendorRepository;
            _lookup_biProcessRepository = lookup_biProcessRepository;
            _lookup_vendorRepository = lookup_vendorRepository;

        }

        public async Task<PagedResultDto<GetBIVendorForViewDto>> GetAll(GetAllBIVendorsInput input)
        {

            var filteredBIVendors = _biVendorRepository.GetAll()
                        .Include(e => e.BIProcessFk)
                        .Include(e => e.VendorFk)
                        .Include(e => e.BackUpVendorFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.NondeliveryConsequences.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NondeliveryConsequencesFilter), e => e.NondeliveryConsequences == input.NondeliveryConsequencesFilter)
                        .WhereIf(input.MinSLAFilter != null, e => e.SLA >= input.MinSLAFilter)
                        .WhereIf(input.MaxSLAFilter != null, e => e.SLA <= input.MaxSLAFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.BIProcessTitleFilter), e => e.BIProcessFk != null && e.BIProcessFk.Title == input.BIProcessTitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.VendorSupplierNameFilter), e => e.VendorFk != null && e.VendorFk.SupplierName == input.VendorSupplierNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.VendorSupplierName2Filter), e => e.BackUpVendorFk != null && e.BackUpVendorFk.SupplierName == input.VendorSupplierName2Filter);

            var pagedAndFilteredBIVendors = filteredBIVendors
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var biVendors = from o in pagedAndFilteredBIVendors
                            join o1 in _lookup_biProcessRepository.GetAll() on o.BIProcessId equals o1.Id into j1
                            from s1 in j1.DefaultIfEmpty()

                            join o2 in _lookup_vendorRepository.GetAll() on o.VendorId equals o2.Id into j2
                            from s2 in j2.DefaultIfEmpty()

                            join o3 in _lookup_vendorRepository.GetAll() on o.BackUpVendorId equals o3.Id into j3
                            from s3 in j3.DefaultIfEmpty()

                            select new
                            {

                                o.NondeliveryConsequences,
                                o.SLA,
                                Id = o.Id,
                                BIProcessTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                                VendorSupplierName = s2 == null || s2.SupplierName == null ? "" : s2.SupplierName.ToString(),
                                VendorSupplierName2 = s3 == null || s3.SupplierName == null ? "" : s3.SupplierName.ToString()
                            };

            var totalCount = await filteredBIVendors.CountAsync();

            var dbList = await biVendors.ToListAsync();
            var results = new List<GetBIVendorForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetBIVendorForViewDto()
                {
                    BIVendor = new BIVendorDto
                    {

                        NondeliveryConsequences = o.NondeliveryConsequences,
                        SLA = o.SLA,
                        Id = o.Id,
                    },
                    BIProcessTitle = o.BIProcessTitle,
                    VendorSupplierName = o.VendorSupplierName,
                    VendorSupplierName2 = o.VendorSupplierName2
                };

                results.Add(res);
            }

            return new PagedResultDto<GetBIVendorForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_BIVendors_Edit)]
        public async Task<GetBIVendorForEditOutput> GetBIVendorForEdit(EntityDto input)
        {
            var biVendor = await _biVendorRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetBIVendorForEditOutput { BIVendor = ObjectMapper.Map<CreateOrEditBIVendorDto>(biVendor) };

            if (output.BIVendor.BIProcessId != null)
            {
                var _lookupBIProcess = await _lookup_biProcessRepository.FirstOrDefaultAsync((int)output.BIVendor.BIProcessId);
                output.BIProcessTitle = _lookupBIProcess?.Title?.ToString();
            }

            if (output.BIVendor.VendorId != null)
            {
                var _lookupVendor = await _lookup_vendorRepository.FirstOrDefaultAsync((int)output.BIVendor.VendorId);
                output.VendorSupplierName = _lookupVendor?.SupplierName?.ToString();
            }

            if (output.BIVendor.BackUpVendorId != null)
            {
                var _lookupVendor = await _lookup_vendorRepository.FirstOrDefaultAsync((int)output.BIVendor.BackUpVendorId);
                output.VendorSupplierName2 = _lookupVendor?.SupplierName?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditBIVendorDto input)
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

        [AbpAuthorize(AppPermissions.Pages_BIVendors_Create)]
        protected virtual async Task Create(CreateOrEditBIVendorDto input)
        {
            var biVendor = ObjectMapper.Map<BIVendor>(input);

            if (AbpSession.TenantId != null)
            {
                biVendor.TenantId = (int?)AbpSession.TenantId;
            }

            await _biVendorRepository.InsertAsync(biVendor);

        }

        [AbpAuthorize(AppPermissions.Pages_BIVendors_Edit)]
        protected virtual async Task Update(CreateOrEditBIVendorDto input)
        {
            var biVendor = await _biVendorRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, biVendor);

        }

        [AbpAuthorize(AppPermissions.Pages_BIVendors_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _biVendorRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_BIVendors)]
        public async Task<List<BIVendorBIProcessLookupTableDto>> GetAllBIProcessForTableDropdown()
        {
            return await _lookup_biProcessRepository.GetAll()
                .Select(biProcess => new BIVendorBIProcessLookupTableDto
                {
                    Id = biProcess.Id,
                    DisplayName = biProcess == null || biProcess.Title == null ? "" : biProcess.Title.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_BIVendors)]
        public async Task<List<BIVendorVendorLookupTableDto>> GetAllVendorForTableDropdown()
        {
            return await _lookup_vendorRepository.GetAll()
                .Select(vendor => new BIVendorVendorLookupTableDto
                {
                    Id = vendor.Id,
                    DisplayName = vendor == null || vendor.SupplierName == null ? "" : vendor.SupplierName.ToString()
                }).ToListAsync();
        }

    }
}