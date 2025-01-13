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
    [AbpAuthorize(AppPermissions.Pages_Vendors)]
    public class VendorsAppService : GRCAppServiceBase, IVendorsAppService
    {
        private readonly IRepository<Vendor> _vendorRepository;

        public VendorsAppService(IRepository<Vendor> vendorRepository)
        {
            _vendorRepository = vendorRepository;

        }

        public async Task<PagedResultDto<GetVendorForViewDto>> GetAll(GetAllVendorsInput input)
        {

            var filteredVendors = _vendorRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.SupplierName.Contains(input.Filter) || e.Services.Contains(input.Filter) || e.PrimaryAddress.Contains(input.Filter) || e.SecondaryAddress.Contains(input.Filter) || e.PrimaryContactPerson.Contains(input.Filter) || e.SecondaryContactPerson.Contains(input.Filter) || e.PrimaryPhone.Contains(input.Filter) || e.SecondaryPhone.Contains(input.Filter) || e.PrimaryEmail.Contains(input.Filter) || e.SecondaryEmail.Contains(input.Filter) || e.TaxId.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SupplierNameFilter), e => e.SupplierName == input.SupplierNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ServicesFilter), e => e.Services == input.ServicesFilter)
                       // .WhereIf(input.MinLocationFilter != null, e => e.Location >= input.MinLocationFilter)
                       // .WhereIf(input.MaxLocationFilter != null, e => e.Location <= input.MaxLocationFilter)
                        .WhereIf(input.MinIsCriticalFilter != null, e => e.IsCritical >= input.MinIsCriticalFilter)
                        .WhereIf(input.MaxIsCriticalFilter != null, e => e.IsCritical <= input.MaxIsCriticalFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PrimaryAddressFilter), e => e.PrimaryAddress == input.PrimaryAddressFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SecondaryAddressFilter), e => e.SecondaryAddress == input.SecondaryAddressFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PrimaryContactPersonFilter), e => e.PrimaryContactPerson == input.PrimaryContactPersonFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SecondaryContactPersonFilter), e => e.SecondaryContactPerson == input.SecondaryContactPersonFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PrimaryPhoneFilter), e => e.PrimaryPhone == input.PrimaryPhoneFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SecondaryPhoneFilter), e => e.SecondaryPhone == input.SecondaryPhoneFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.PrimaryEmailFilter), e => e.PrimaryEmail == input.PrimaryEmailFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SecondaryEmailFilter), e => e.SecondaryEmail == input.SecondaryEmailFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TaxIdFilter), e => e.TaxId == input.TaxIdFilter);

            var pagedAndFilteredVendors = filteredVendors
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var vendors = from o in pagedAndFilteredVendors
                          select new
                          {

                              o.SupplierName,
                              o.Services,
                              o.Location,
                              o.IsCritical,
                              o.PrimaryAddress,
                              o.SecondaryAddress,
                              o.PrimaryContactPerson,
                              o.SecondaryContactPerson,
                              o.PrimaryPhone,
                              o.SecondaryPhone,
                              o.PrimaryEmail,
                              o.SecondaryEmail,
                              o.TaxId,
                              Id = o.Id
                          };

            var totalCount = await filteredVendors.CountAsync();

            var dbList = await vendors.ToListAsync();
            var results = new List<GetVendorForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetVendorForViewDto()
                {
                    Vendor = new VendorDto
                    {

                        SupplierName = o.SupplierName,
                        Services = o.Services,
                        Location = o.Location,
                        IsCritical = o.IsCritical,
                        PrimaryAddress = o.PrimaryAddress,
                        SecondaryAddress = o.SecondaryAddress,
                        PrimaryContactPerson = o.PrimaryContactPerson,
                        SecondaryContactPerson = o.SecondaryContactPerson,
                        PrimaryPhone = o.PrimaryPhone,
                        SecondaryPhone = o.SecondaryPhone,
                        PrimaryEmail = o.PrimaryEmail,
                        SecondaryEmail = o.SecondaryEmail,
                        TaxId = o.TaxId,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetVendorForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_Vendors_Edit)]
        public async Task<GetVendorForEditOutput> GetVendorForEdit(EntityDto input)
        {
            var vendor = await _vendorRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetVendorForEditOutput { Vendor = ObjectMapper.Map<CreateOrEditVendorDto>(vendor) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditVendorDto input)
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

        [AbpAuthorize(AppPermissions.Pages_Vendors_Create)]
        protected virtual async Task Create(CreateOrEditVendorDto input)
        {
            var vendor = ObjectMapper.Map<Vendor>(input);

            if (AbpSession.TenantId != null)
            {
                vendor.TenantId = (int?)AbpSession.TenantId;
            }

            await _vendorRepository.InsertAsync(vendor);

        }

        [AbpAuthorize(AppPermissions.Pages_Vendors_Edit)]
        protected virtual async Task Update(CreateOrEditVendorDto input)
        {
            var vendor = await _vendorRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, vendor);

        }

        [AbpAuthorize(AppPermissions.Pages_Vendors_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _vendorRepository.DeleteAsync(input.Id);
        }

    }
}