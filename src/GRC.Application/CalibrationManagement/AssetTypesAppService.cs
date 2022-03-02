

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.CalibrationManagement.Exporting;
using GRC.CalibrationManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.CalibrationManagement
{
    [AbpAuthorize(AppPermissions.Pages_AssetTypes)]
    public class AssetTypesAppService : GRCAppServiceBase, IAssetTypesAppService
    {
        private readonly IRepository<AssetType> _assetTypeRepository;
        private readonly IAssetTypesExcelExporter _assetTypesExcelExporter;


        public AssetTypesAppService(IRepository<AssetType> assetTypeRepository, IAssetTypesExcelExporter assetTypesExcelExporter)
        {
            _assetTypeRepository = assetTypeRepository;
            _assetTypesExcelExporter = assetTypesExcelExporter;

        }

        public async Task<PagedResultDto<GetAssetTypeForViewDto>> GetAll(GetAllAssetTypesInput input)
        {

            var filteredAssetTypes = _assetTypeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.AssetTypeName.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.AssetTypeNameFilter), e => e.AssetTypeName == input.AssetTypeNameFilter);

            var pagedAndFilteredAssetTypes = filteredAssetTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var assetTypes = from o in pagedAndFilteredAssetTypes
                             select new GetAssetTypeForViewDto()
                             {
                                 AssetType = new AssetTypeDto
                                 {
                                     AssetTypeName = o.AssetTypeName,
                                     Id = o.Id
                                 }
                             };

            var totalCount = await filteredAssetTypes.CountAsync();

            return new PagedResultDto<GetAssetTypeForViewDto>(
                totalCount,
                await assetTypes.ToListAsync()
            );
        }

        public async Task<GetAssetTypeForViewDto> GetAssetTypeForView(int id)
        {
            var assetType = await _assetTypeRepository.GetAsync(id);

            var output = new GetAssetTypeForViewDto { AssetType = ObjectMapper.Map<AssetTypeDto>(assetType) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_AssetTypes_Edit)]
        public async Task<GetAssetTypeForEditOutput> GetAssetTypeForEdit(EntityDto input)
        {
            var assetType = await _assetTypeRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetAssetTypeForEditOutput { AssetType = ObjectMapper.Map<CreateOrEditAssetTypeDto>(assetType) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditAssetTypeDto input)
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

        [AbpAuthorize(AppPermissions.Pages_AssetTypes_Create)]
        protected virtual async Task Create(CreateOrEditAssetTypeDto input)
        {
            var assetType = ObjectMapper.Map<AssetType>(input);


            if (AbpSession.TenantId != null)
            {
                assetType.TenantId = (int?)AbpSession.TenantId;
            }


            await _assetTypeRepository.InsertAsync(assetType);
        }

        [AbpAuthorize(AppPermissions.Pages_AssetTypes_Edit)]
        protected virtual async Task Update(CreateOrEditAssetTypeDto input)
        {
            var assetType = await _assetTypeRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, assetType);
        }

        [AbpAuthorize(AppPermissions.Pages_AssetTypes_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _assetTypeRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetAssetTypesToExcel(GetAllAssetTypesForExcelInput input)
        {

            var filteredAssetTypes = _assetTypeRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.AssetTypeName.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.AssetTypeNameFilter), e => e.AssetTypeName == input.AssetTypeNameFilter);

            var query = (from o in filteredAssetTypes
                         select new GetAssetTypeForViewDto()
                         {
                             AssetType = new AssetTypeDto
                             {
                                 AssetTypeName = o.AssetTypeName,
                                 Id = o.Id
                             }
                         });


            var assetTypeListDtos = await query.ToListAsync();

            return _assetTypesExcelExporter.ExportToFile(assetTypeListDtos);
        }


    }
}