using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Common.Exporting;
using GRC.Common.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.RiskManagement.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace GRC.Common
{
    [AbpAuthorize(AppPermissions.Pages_Administration_Sectors)]
    public class SectorsAppService : GRCAppServiceBase, ISectorsAppService
    {
        private readonly IRepository<Sector> _sectorRepository;
        private readonly ISectorsExcelExporter _sectorsExcelExporter;

        public SectorsAppService(IRepository<Sector> sectorRepository, ISectorsExcelExporter sectorsExcelExporter)
        {
            _sectorRepository = sectorRepository;
            _sectorsExcelExporter = sectorsExcelExporter;

        }

        [AbpAllowAnonymous]
        public async Task<List<RiskHazardRiskTypeLookupTableDto>> GetAllSector()
        {
            return await _sectorRepository.GetAll()
                .Select(analyticReport => new RiskHazardRiskTypeLookupTableDto
                {
                    Id = analyticReport.Id,
                    DisplayName = analyticReport == null || analyticReport.Title == null ? "" : analyticReport.Title.ToString()
                }).ToListAsync();
        }
        public async Task<PagedResultDto<GetSectorForViewDto>> GetAll(GetAllSectorsInput input)
        {

            var filteredSectors = _sectorRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredSectors = filteredSectors
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var sectors = from o in pagedAndFilteredSectors
                          select new
                          {

                              o.Title,
                              o.Description,
                              Id = o.Id
                          };

            var totalCount = await filteredSectors.CountAsync();

            var dbList = await sectors.ToListAsync();
            var results = new List<GetSectorForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSectorForViewDto()
                {
                    Sector = new SectorDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSectorForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetSectorForViewDto> GetSectorForView(int id)
        {
            var sector = await _sectorRepository.GetAsync(id);

            var output = new GetSectorForViewDto { Sector = ObjectMapper.Map<SectorDto>(sector) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Administration_Sectors_Edit)]
        public async Task<GetSectorForEditOutput> GetSectorForEdit(EntityDto input)
        {
            var sector = await _sectorRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSectorForEditOutput { Sector = ObjectMapper.Map<CreateOrEditSectorDto>(sector) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSectorDto input)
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
        [AbpAuthorize(AppPermissions.Pages_Administration_Sectors_Create)]
        protected virtual async Task Create(CreateOrEditSectorDto input)
        {
            var sector = ObjectMapper.Map<Sector>(input);

            await _sectorRepository.InsertAsync(sector);

        }
        [AbpAuthorize(AppPermissions.Pages_Administration_Sectors_Edit)]
        protected virtual async Task Update(CreateOrEditSectorDto input)
        {
            var sector = await _sectorRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, sector);

        }

        [AbpAuthorize(AppPermissions.Pages_Administration_Sectors_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _sectorRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetSectorsToExcel(GetAllSectorsForExcelInput input)
        {

            var filteredSectors = _sectorRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var query = (from o in filteredSectors
                         select new GetSectorForViewDto()
                         {
                             Sector = new SectorDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 Id = o.Id
                             }
                         });

            var sectorListDtos = await query.ToListAsync();

            return _sectorsExcelExporter.ExportToFile(sectorListDtos);
        }

    }
}