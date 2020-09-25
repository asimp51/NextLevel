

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
	[AbpAuthorize(AppPermissions.Pages_Administration_LTAuditTypes)]
    public class LTAuditTypesAppService : GRCAppServiceBase, ILTAuditTypesAppService
    {
		 private readonly IRepository<LTAuditType> _ltAuditTypeRepository;
		 private readonly ILTAuditTypesExcelExporter _ltAuditTypesExcelExporter;
		 

		  public LTAuditTypesAppService(IRepository<LTAuditType> ltAuditTypeRepository, ILTAuditTypesExcelExporter ltAuditTypesExcelExporter ) 
		  {
			_ltAuditTypeRepository = ltAuditTypeRepository;
			_ltAuditTypesExcelExporter = ltAuditTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetLTAuditTypeForViewDto>> GetAll(GetAllLTAuditTypesInput input)
         {
			
			var filteredLTAuditTypes = _ltAuditTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AuditTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AuditTypeNameFilter),  e => e.AuditTypeName == input.AuditTypeNameFilter);

			var pagedAndFilteredLTAuditTypes = filteredLTAuditTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var ltAuditTypes = from o in pagedAndFilteredLTAuditTypes
                         select new GetLTAuditTypeForViewDto() {
							LTAuditType = new LTAuditTypeDto
							{
                                AuditTypeName = o.AuditTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredLTAuditTypes.CountAsync();

            return new PagedResultDto<GetLTAuditTypeForViewDto>(
                totalCount,
                await ltAuditTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetLTAuditTypeForViewDto> GetLTAuditTypeForView(int id)
         {
            var ltAuditType = await _ltAuditTypeRepository.GetAsync(id);

            var output = new GetLTAuditTypeForViewDto { LTAuditType = ObjectMapper.Map<LTAuditTypeDto>(ltAuditType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Administration_LTAuditTypes_Edit)]
		 public async Task<GetLTAuditTypeForEditOutput> GetLTAuditTypeForEdit(EntityDto input)
         {
            var ltAuditType = await _ltAuditTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetLTAuditTypeForEditOutput {LTAuditType = ObjectMapper.Map<CreateOrEditLTAuditTypeDto>(ltAuditType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditLTAuditTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTAuditTypes_Create)]
		 protected virtual async Task Create(CreateOrEditLTAuditTypeDto input)
         {
            var ltAuditType = ObjectMapper.Map<LTAuditType>(input);

			
			if (AbpSession.TenantId != null)
			{
				ltAuditType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _ltAuditTypeRepository.InsertAsync(ltAuditType);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTAuditTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditLTAuditTypeDto input)
         {
            var ltAuditType = await _ltAuditTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, ltAuditType);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_LTAuditTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _ltAuditTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetLTAuditTypesToExcel(GetAllLTAuditTypesForExcelInput input)
         {
			
			var filteredLTAuditTypes = _ltAuditTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AuditTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AuditTypeNameFilter),  e => e.AuditTypeName == input.AuditTypeNameFilter);

			var query = (from o in filteredLTAuditTypes
                         select new GetLTAuditTypeForViewDto() { 
							LTAuditType = new LTAuditTypeDto
							{
                                AuditTypeName = o.AuditTypeName,
                                Id = o.Id
							}
						 });


            var ltAuditTypeListDtos = await query.ToListAsync();

            return _ltAuditTypesExcelExporter.ExportToFile(ltAuditTypeListDtos);
         }


    }
}