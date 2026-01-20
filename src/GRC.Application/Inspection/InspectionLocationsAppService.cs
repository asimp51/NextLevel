using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inspection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.Inspection
{
    [AbpAuthorize(AppPermissions.Pages_InspectionLocations)]
    public class InspectionLocationsAppService : GRCAppServiceBase, IInspectionLocationsAppService
    {
        private readonly IRepository<InspectionLocation> _inspectionLocationRepository;

        public InspectionLocationsAppService(IRepository<InspectionLocation> inspectionLocationRepository)
        {
            _inspectionLocationRepository = inspectionLocationRepository;

        }

        public async Task<PagedResultDto<GetInspectionLocationForViewDto>> GetAll(GetAllInspectionLocationsInput input)
        {

            var filteredInspectionLocations = _inspectionLocationRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredInspectionLocations = filteredInspectionLocations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var inspectionLocations = from o in pagedAndFilteredInspectionLocations
                                      select new
                                      {

                                          o.Title,
                                          o.Description,
                                          Id = o.Id
                                      };

            var totalCount = await filteredInspectionLocations.CountAsync();

            var dbList = await inspectionLocations.ToListAsync();
            var results = new List<GetInspectionLocationForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetInspectionLocationForViewDto()
                {
                    InspectionLocation = new InspectionLocationDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetInspectionLocationForViewDto>(
                totalCount,
                results
            );

        }

        [AbpAuthorize(AppPermissions.Pages_InspectionLocations_Edit)]
        public async Task<GetInspectionLocationForEditOutput> GetInspectionLocationForEdit(EntityDto input)
        {
            var inspectionLocation = await _inspectionLocationRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetInspectionLocationForEditOutput { InspectionLocation = ObjectMapper.Map<CreateOrEditInspectionLocationDto>(inspectionLocation) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditInspectionLocationDto input)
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

        [AbpAuthorize(AppPermissions.Pages_InspectionLocations_Create)]
        protected virtual async Task Create(CreateOrEditInspectionLocationDto input)
        {
            var inspectionLocation = ObjectMapper.Map<InspectionLocation>(input);

            if (AbpSession.TenantId != null)
            {
                inspectionLocation.TenantId = (int?)AbpSession.TenantId;
            }

            await _inspectionLocationRepository.InsertAsync(inspectionLocation);

        }

        [AbpAuthorize(AppPermissions.Pages_InspectionLocations_Edit)]
        protected virtual async Task Update(CreateOrEditInspectionLocationDto input)
        {
            var inspectionLocation = await _inspectionLocationRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, inspectionLocation);

        }

        [AbpAuthorize(AppPermissions.Pages_InspectionLocations_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _inspectionLocationRepository.DeleteAsync(input.Id);
        }

    }
}