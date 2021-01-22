

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.HSE.Master.Operations.Exporting;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.HSE.Master.Operations
{
	[AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyControlTypes)]
    public class TblHSEEmergencyControlTypesAppService : GRCAppServiceBase, ITblHSEEmergencyControlTypesAppService
    {
		 private readonly IRepository<TblHSEEmergencyControlType> _tblHSEEmergencyControlTypeRepository;
		 private readonly ITblHSEEmergencyControlTypesExcelExporter _tblHSEEmergencyControlTypesExcelExporter;
		 

		  public TblHSEEmergencyControlTypesAppService(IRepository<TblHSEEmergencyControlType> tblHSEEmergencyControlTypeRepository, ITblHSEEmergencyControlTypesExcelExporter tblHSEEmergencyControlTypesExcelExporter ) 
		  {
			_tblHSEEmergencyControlTypeRepository = tblHSEEmergencyControlTypeRepository;
			_tblHSEEmergencyControlTypesExcelExporter = tblHSEEmergencyControlTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEEmergencyControlTypeForViewDto>> GetAll(GetAllTblHSEEmergencyControlTypesInput input)
         {
			
			var filteredTblHSEEmergencyControlTypes = _tblHSEEmergencyControlTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyControlTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyControlTypeNameFilter),  e => e.EmergencyControlTypeName == input.EmergencyControlTypeNameFilter);

			var pagedAndFilteredTblHSEEmergencyControlTypes = filteredTblHSEEmergencyControlTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEEmergencyControlTypes = from o in pagedAndFilteredTblHSEEmergencyControlTypes
                         select new GetTblHSEEmergencyControlTypeForViewDto() {
							TblHSEEmergencyControlType = new TblHSEEmergencyControlTypeDto
							{
                                EmergencyControlTypeName = o.EmergencyControlTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEEmergencyControlTypes.CountAsync();

            return new PagedResultDto<GetTblHSEEmergencyControlTypeForViewDto>(
                totalCount,
                await tblHSEEmergencyControlTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEEmergencyControlTypeForViewDto> GetTblHSEEmergencyControlTypeForView(int id)
         {
            var tblHSEEmergencyControlType = await _tblHSEEmergencyControlTypeRepository.GetAsync(id);

            var output = new GetTblHSEEmergencyControlTypeForViewDto { TblHSEEmergencyControlType = ObjectMapper.Map<TblHSEEmergencyControlTypeDto>(tblHSEEmergencyControlType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyControlTypes_Edit)]
		 public async Task<GetTblHSEEmergencyControlTypeForEditOutput> GetTblHSEEmergencyControlTypeForEdit(EntityDto input)
         {
            var tblHSEEmergencyControlType = await _tblHSEEmergencyControlTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEEmergencyControlTypeForEditOutput {TblHSEEmergencyControlType = ObjectMapper.Map<CreateOrEditTblHSEEmergencyControlTypeDto>(tblHSEEmergencyControlType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEEmergencyControlTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyControlTypes_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEEmergencyControlTypeDto input)
         {
            var tblHSEEmergencyControlType = ObjectMapper.Map<TblHSEEmergencyControlType>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEEmergencyControlType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEEmergencyControlTypeRepository.InsertAsync(tblHSEEmergencyControlType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyControlTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEEmergencyControlTypeDto input)
         {
            var tblHSEEmergencyControlType = await _tblHSEEmergencyControlTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEEmergencyControlType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyControlTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEEmergencyControlTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEEmergencyControlTypesToExcel(GetAllTblHSEEmergencyControlTypesForExcelInput input)
         {
			
			var filteredTblHSEEmergencyControlTypes = _tblHSEEmergencyControlTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyControlTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyControlTypeNameFilter),  e => e.EmergencyControlTypeName == input.EmergencyControlTypeNameFilter);

			var query = (from o in filteredTblHSEEmergencyControlTypes
                         select new GetTblHSEEmergencyControlTypeForViewDto() { 
							TblHSEEmergencyControlType = new TblHSEEmergencyControlTypeDto
							{
                                EmergencyControlTypeName = o.EmergencyControlTypeName,
                                Id = o.Id
							}
						 });


            var tblHSEEmergencyControlTypeListDtos = await query.ToListAsync();

            return _tblHSEEmergencyControlTypesExcelExporter.ExportToFile(tblHSEEmergencyControlTypeListDtos);
         }


    }
}