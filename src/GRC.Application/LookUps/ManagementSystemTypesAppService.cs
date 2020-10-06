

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

namespace GRC.LookUps
{
	[AbpAuthorize(AppPermissions.Pages_ManagementSystemTypes)]
    public class ManagementSystemTypesAppService : GRCAppServiceBase, IManagementSystemTypesAppService
    {
		 private readonly IRepository<ManagementSystemType> _managementSystemTypeRepository;
		 private readonly IManagementSystemTypesExcelExporter _managementSystemTypesExcelExporter;
		 

		  public ManagementSystemTypesAppService(IRepository<ManagementSystemType> managementSystemTypeRepository, IManagementSystemTypesExcelExporter managementSystemTypesExcelExporter ) 
		  {
			_managementSystemTypeRepository = managementSystemTypeRepository;
			_managementSystemTypesExcelExporter = managementSystemTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetManagementSystemTypeForViewDto>> GetAll(GetAllManagementSystemTypesInput input)
         {
			
			var filteredManagementSystemTypes = _managementSystemTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ManagementSystemName.Contains(input.Filter) || e.ManagementSystemShortName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ManagementSystemNameFilter),  e => e.ManagementSystemName == input.ManagementSystemNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ManagementSystemShortNameFilter),  e => e.ManagementSystemShortName == input.ManagementSystemShortNameFilter);

			var pagedAndFilteredManagementSystemTypes = filteredManagementSystemTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var managementSystemTypes = from o in pagedAndFilteredManagementSystemTypes
                         select new GetManagementSystemTypeForViewDto() {
							ManagementSystemType = new ManagementSystemTypeDto
							{
                                ManagementSystemName = o.ManagementSystemName,
                                ManagementSystemShortName = o.ManagementSystemShortName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredManagementSystemTypes.CountAsync();

            return new PagedResultDto<GetManagementSystemTypeForViewDto>(
                totalCount,
                await managementSystemTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetManagementSystemTypeForViewDto> GetManagementSystemTypeForView(int id)
         {
            var managementSystemType = await _managementSystemTypeRepository.GetAsync(id);

            var output = new GetManagementSystemTypeForViewDto { ManagementSystemType = ObjectMapper.Map<ManagementSystemTypeDto>(managementSystemType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ManagementSystemTypes_Edit)]
		 public async Task<GetManagementSystemTypeForEditOutput> GetManagementSystemTypeForEdit(EntityDto input)
         {
            var managementSystemType = await _managementSystemTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetManagementSystemTypeForEditOutput {ManagementSystemType = ObjectMapper.Map<CreateOrEditManagementSystemTypeDto>(managementSystemType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditManagementSystemTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ManagementSystemTypes_Create)]
		 protected virtual async Task Create(CreateOrEditManagementSystemTypeDto input)
         {
            var managementSystemType = ObjectMapper.Map<ManagementSystemType>(input);

			
			if (AbpSession.TenantId != null)
			{
				managementSystemType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _managementSystemTypeRepository.InsertAsync(managementSystemType);
         }

		 [AbpAuthorize(AppPermissions.Pages_ManagementSystemTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditManagementSystemTypeDto input)
         {
            var managementSystemType = await _managementSystemTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, managementSystemType);
         }

		 [AbpAuthorize(AppPermissions.Pages_ManagementSystemTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _managementSystemTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetManagementSystemTypesToExcel(GetAllManagementSystemTypesForExcelInput input)
         {
			
			var filteredManagementSystemTypes = _managementSystemTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ManagementSystemName.Contains(input.Filter) || e.ManagementSystemShortName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ManagementSystemNameFilter),  e => e.ManagementSystemName == input.ManagementSystemNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ManagementSystemShortNameFilter),  e => e.ManagementSystemShortName == input.ManagementSystemShortNameFilter);

			var query = (from o in filteredManagementSystemTypes
                         select new GetManagementSystemTypeForViewDto() { 
							ManagementSystemType = new ManagementSystemTypeDto
							{
                                ManagementSystemName = o.ManagementSystemName,
                                ManagementSystemShortName = o.ManagementSystemShortName,
                                Id = o.Id
							}
						 });


            var managementSystemTypeListDtos = await query.ToListAsync();

            return _managementSystemTypesExcelExporter.ExportToFile(managementSystemTypeListDtos);
         }


    }
}