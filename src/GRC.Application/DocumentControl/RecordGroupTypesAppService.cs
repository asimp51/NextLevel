using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.DocumentControl.Exporting;
using GRC.DocumentControl.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;

namespace GRC.DocumentControl
{
    [AbpAuthorize(AppPermissions.Pages_RecordGroupTypes)]
    public class RecordGroupTypesAppService : GRCAppServiceBase, IRecordGroupTypesAppService
    {
        private readonly IRepository<RecordGroupType> _recordGroupTypeRepository;
        private readonly IRecordGroupTypesExcelExporter _recordGroupTypesExcelExporter;

        public RecordGroupTypesAppService(IRepository<RecordGroupType> recordGroupTypeRepository, IRecordGroupTypesExcelExporter recordGroupTypesExcelExporter)
        {
            _recordGroupTypeRepository = recordGroupTypeRepository;
            _recordGroupTypesExcelExporter = recordGroupTypesExcelExporter;

        }

        public async Task<PagedResultDto<GetRecordGroupTypeForViewDto>> GetAll(GetAllRecordGroupTypesInput input)
        {

            var filteredRecordGroupTypes = _recordGroupTypeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var pagedAndFilteredRecordGroupTypes = filteredRecordGroupTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var recordGroupTypes = from o in pagedAndFilteredRecordGroupTypes
                                   select new
                                   {

                                       o.Name,
                                       o.Description,
                                       Id = o.Id
                                   };

            var totalCount = await filteredRecordGroupTypes.CountAsync();

            var dbList = await recordGroupTypes.ToListAsync();
            var results = new List<GetRecordGroupTypeForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetRecordGroupTypeForViewDto()
                {
                    RecordGroupType = new RecordGroupTypeDto
                    {

                        Name = o.Name,
                        Description = o.Description,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetRecordGroupTypeForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetRecordGroupTypeForViewDto> GetRecordGroupTypeForView(int id)
        {
            var recordGroupType = await _recordGroupTypeRepository.GetAsync(id);

            var output = new GetRecordGroupTypeForViewDto { RecordGroupType = ObjectMapper.Map<RecordGroupTypeDto>(recordGroupType) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_RecordGroupTypes_Edit)]
        public async Task<GetRecordGroupTypeForEditOutput> GetRecordGroupTypeForEdit(EntityDto input)
        {
            var recordGroupType = await _recordGroupTypeRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetRecordGroupTypeForEditOutput { RecordGroupType = ObjectMapper.Map<CreateOrEditRecordGroupTypeDto>(recordGroupType) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditRecordGroupTypeDto input)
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

        [AbpAuthorize(AppPermissions.Pages_RecordGroupTypes_Create)]
        protected virtual async Task Create(CreateOrEditRecordGroupTypeDto input)
        {
            var recordGroupType = ObjectMapper.Map<RecordGroupType>(input);

            if (AbpSession.TenantId != null)
            {
                recordGroupType.TenantId = (int?)AbpSession.TenantId;
            }

            await _recordGroupTypeRepository.InsertAsync(recordGroupType);

        }

        [AbpAuthorize(AppPermissions.Pages_RecordGroupTypes_Edit)]
        protected virtual async Task Update(CreateOrEditRecordGroupTypeDto input)
        {
            var recordGroupType = await _recordGroupTypeRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, recordGroupType);

        }

        [AbpAuthorize(AppPermissions.Pages_RecordGroupTypes_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _recordGroupTypeRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetRecordGroupTypesToExcel(GetAllRecordGroupTypesForExcelInput input)
        {

            var filteredRecordGroupTypes = _recordGroupTypeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter), e => e.Name == input.NameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter);

            var query = (from o in filteredRecordGroupTypes
                         select new GetRecordGroupTypeForViewDto()
                         {
                             RecordGroupType = new RecordGroupTypeDto
                             {
                                 Name = o.Name,
                                 Description = o.Description,
                                 Id = o.Id
                             }
                         });

            var recordGroupTypeListDtos = await query.ToListAsync();

            return _recordGroupTypesExcelExporter.ExportToFile(recordGroupTypeListDtos);
        }

    }
}