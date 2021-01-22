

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyTypes)]
    public class TblHSEEmergencyTypesAppService : GRCAppServiceBase, ITblHSEEmergencyTypesAppService
    {
		 private readonly IRepository<TblHSEEmergencyType> _tblHSEEmergencyTypeRepository;
		 private readonly ITblHSEEmergencyTypesExcelExporter _tblHSEEmergencyTypesExcelExporter;
		 

		  public TblHSEEmergencyTypesAppService(IRepository<TblHSEEmergencyType> tblHSEEmergencyTypeRepository, ITblHSEEmergencyTypesExcelExporter tblHSEEmergencyTypesExcelExporter ) 
		  {
			_tblHSEEmergencyTypeRepository = tblHSEEmergencyTypeRepository;
			_tblHSEEmergencyTypesExcelExporter = tblHSEEmergencyTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEEmergencyTypeForViewDto>> GetAll(GetAllTblHSEEmergencyTypesInput input)
         {
			
			var filteredTblHSEEmergencyTypes = _tblHSEEmergencyTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyTypeNameFilter),  e => e.EmergencyTypeName == input.EmergencyTypeNameFilter);

			var pagedAndFilteredTblHSEEmergencyTypes = filteredTblHSEEmergencyTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEEmergencyTypes = from o in pagedAndFilteredTblHSEEmergencyTypes
                         select new GetTblHSEEmergencyTypeForViewDto() {
							TblHSEEmergencyType = new TblHSEEmergencyTypeDto
							{
                                EmergencyTypeName = o.EmergencyTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEEmergencyTypes.CountAsync();

            return new PagedResultDto<GetTblHSEEmergencyTypeForViewDto>(
                totalCount,
                await tblHSEEmergencyTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEEmergencyTypeForViewDto> GetTblHSEEmergencyTypeForView(int id)
         {
            var tblHSEEmergencyType = await _tblHSEEmergencyTypeRepository.GetAsync(id);

            var output = new GetTblHSEEmergencyTypeForViewDto { TblHSEEmergencyType = ObjectMapper.Map<TblHSEEmergencyTypeDto>(tblHSEEmergencyType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyTypes_Edit)]
		 public async Task<GetTblHSEEmergencyTypeForEditOutput> GetTblHSEEmergencyTypeForEdit(EntityDto input)
         {
            var tblHSEEmergencyType = await _tblHSEEmergencyTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEEmergencyTypeForEditOutput {TblHSEEmergencyType = ObjectMapper.Map<CreateOrEditTblHSEEmergencyTypeDto>(tblHSEEmergencyType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEEmergencyTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyTypes_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEEmergencyTypeDto input)
         {
            var tblHSEEmergencyType = ObjectMapper.Map<TblHSEEmergencyType>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEEmergencyType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEEmergencyTypeRepository.InsertAsync(tblHSEEmergencyType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEEmergencyTypeDto input)
         {
            var tblHSEEmergencyType = await _tblHSEEmergencyTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEEmergencyType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEEmergencyTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEEmergencyTypesToExcel(GetAllTblHSEEmergencyTypesForExcelInput input)
         {
			
			var filteredTblHSEEmergencyTypes = _tblHSEEmergencyTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyTypeNameFilter),  e => e.EmergencyTypeName == input.EmergencyTypeNameFilter);

			var query = (from o in filteredTblHSEEmergencyTypes
                         select new GetTblHSEEmergencyTypeForViewDto() { 
							TblHSEEmergencyType = new TblHSEEmergencyTypeDto
							{
                                EmergencyTypeName = o.EmergencyTypeName,
                                Id = o.Id
							}
						 });


            var tblHSEEmergencyTypeListDtos = await query.ToListAsync();

            return _tblHSEEmergencyTypesExcelExporter.ExportToFile(tblHSEEmergencyTypeListDtos);
         }


    }
}