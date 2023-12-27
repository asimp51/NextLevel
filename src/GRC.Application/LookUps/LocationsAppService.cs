using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.LookUps.Exporting;
using GRC.LookUps.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.LookUps
{
    [AbpAuthorize(AppPermissions.Pages_Locations)]
    public class LocationsAppService : GRCAppServiceBase, ILocationsAppService
    {
        private readonly IRepository<Location> _locationRepository;
        private readonly ILocationsExcelExporter _locationsExcelExporter;

        public LocationsAppService(IRepository<Location> locationRepository, ILocationsExcelExporter locationsExcelExporter)
        {
            _locationRepository = locationRepository;
            _locationsExcelExporter = locationsExcelExporter;

        }

        public async Task<PagedResultDto<GetLocationForViewDto>> GetAll(GetAllLocationsInput input)
        {

            var filteredLocations = _locationRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Address.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.AddressFilter), e => e.Address == input.AddressFilter);

            var pagedAndFilteredLocations = filteredLocations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var locations = from o in pagedAndFilteredLocations
                            select new
                            {

                                o.Title,
                                o.Description,
                                o.Address,
                                Id = o.Id
                            };

            var totalCount = await filteredLocations.CountAsync();

            var dbList = await locations.ToListAsync();
            var results = new List<GetLocationForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetLocationForViewDto()
                {
                    Location = new LocationDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Address = o.Address,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetLocationForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetLocationForViewDto> GetLocationForView(int id)
        {
            var location = await _locationRepository.GetAsync(id);

            var output = new GetLocationForViewDto { Location = ObjectMapper.Map<LocationDto>(location) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Locations_Edit)]
        public async Task<GetLocationForEditOutput> GetLocationForEdit(EntityDto input)
        {
            var location = await _locationRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetLocationForEditOutput { Location = ObjectMapper.Map<CreateOrEditLocationDto>(location) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditLocationDto input)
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

        [AbpAuthorize(AppPermissions.Pages_Locations_Create)]
        protected virtual async Task Create(CreateOrEditLocationDto input)
        {
            var location = ObjectMapper.Map<Location>(input);

            if (AbpSession.TenantId != null)
            {
                location.TenantId = (int?)AbpSession.TenantId;
            }

            await _locationRepository.InsertAsync(location);

        }

        [AbpAuthorize(AppPermissions.Pages_Locations_Edit)]
        protected virtual async Task Update(CreateOrEditLocationDto input)
        {
            var location = await _locationRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, location);

        }

        [AbpAuthorize(AppPermissions.Pages_Locations_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _locationRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetLocationsToExcel(GetAllLocationsForExcelInput input)
        {

            var filteredLocations = _locationRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Address.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.AddressFilter), e => e.Address == input.AddressFilter);

            var query = (from o in filteredLocations
                         select new GetLocationForViewDto()
                         {
                             Location = new LocationDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 Address = o.Address,
                                 Id = o.Id
                             }
                         });

            var locationListDtos = await query.ToListAsync();

            return _locationsExcelExporter.ExportToFile(locationListDtos);
        }

    }
}