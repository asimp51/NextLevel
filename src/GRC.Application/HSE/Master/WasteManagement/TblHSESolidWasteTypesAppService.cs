

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.HSE.Master.WasteManagement.Exporting;
using GRC.HSE.Master.WasteManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.HSE.Master.WasteManagement
{
	[AbpAuthorize(AppPermissions.Pages_TblHSESolidWasteTypes)]
    public class TblHSESolidWasteTypesAppService : GRCAppServiceBase, ITblHSESolidWasteTypesAppService
    {
		 private readonly IRepository<TblHSESolidWasteType> _tblHSESolidWasteTypeRepository;
		 private readonly ITblHSESolidWasteTypesExcelExporter _tblHSESolidWasteTypesExcelExporter;
		 

		  public TblHSESolidWasteTypesAppService(IRepository<TblHSESolidWasteType> tblHSESolidWasteTypeRepository, ITblHSESolidWasteTypesExcelExporter tblHSESolidWasteTypesExcelExporter ) 
		  {
			_tblHSESolidWasteTypeRepository = tblHSESolidWasteTypeRepository;
			_tblHSESolidWasteTypesExcelExporter = tblHSESolidWasteTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSESolidWasteTypeForViewDto>> GetAll(GetAllTblHSESolidWasteTypesInput input)
         {
			
			var filteredTblHSESolidWasteTypes = _tblHSESolidWasteTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SolidWasteTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SolidWasteTypeNameFilter),  e => e.SolidWasteTypeName == input.SolidWasteTypeNameFilter);

			var pagedAndFilteredTblHSESolidWasteTypes = filteredTblHSESolidWasteTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSESolidWasteTypes = from o in pagedAndFilteredTblHSESolidWasteTypes
                         select new GetTblHSESolidWasteTypeForViewDto() {
							TblHSESolidWasteType = new TblHSESolidWasteTypeDto
							{
                                SolidWasteTypeName = o.SolidWasteTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSESolidWasteTypes.CountAsync();

            return new PagedResultDto<GetTblHSESolidWasteTypeForViewDto>(
                totalCount,
                await tblHSESolidWasteTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSESolidWasteTypeForViewDto> GetTblHSESolidWasteTypeForView(int id)
         {
            var tblHSESolidWasteType = await _tblHSESolidWasteTypeRepository.GetAsync(id);

            var output = new GetTblHSESolidWasteTypeForViewDto { TblHSESolidWasteType = ObjectMapper.Map<TblHSESolidWasteTypeDto>(tblHSESolidWasteType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSESolidWasteTypes_Edit)]
		 public async Task<GetTblHSESolidWasteTypeForEditOutput> GetTblHSESolidWasteTypeForEdit(EntityDto input)
         {
            var tblHSESolidWasteType = await _tblHSESolidWasteTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSESolidWasteTypeForEditOutput {TblHSESolidWasteType = ObjectMapper.Map<CreateOrEditTblHSESolidWasteTypeDto>(tblHSESolidWasteType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSESolidWasteTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSESolidWasteTypes_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSESolidWasteTypeDto input)
         {
            var tblHSESolidWasteType = ObjectMapper.Map<TblHSESolidWasteType>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSESolidWasteType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSESolidWasteTypeRepository.InsertAsync(tblHSESolidWasteType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSESolidWasteTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSESolidWasteTypeDto input)
         {
            var tblHSESolidWasteType = await _tblHSESolidWasteTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSESolidWasteType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSESolidWasteTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSESolidWasteTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSESolidWasteTypesToExcel(GetAllTblHSESolidWasteTypesForExcelInput input)
         {
			
			var filteredTblHSESolidWasteTypes = _tblHSESolidWasteTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SolidWasteTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SolidWasteTypeNameFilter),  e => e.SolidWasteTypeName == input.SolidWasteTypeNameFilter);

			var query = (from o in filteredTblHSESolidWasteTypes
                         select new GetTblHSESolidWasteTypeForViewDto() { 
							TblHSESolidWasteType = new TblHSESolidWasteTypeDto
							{
                                SolidWasteTypeName = o.SolidWasteTypeName,
                                Id = o.Id
							}
						 });


            var tblHSESolidWasteTypeListDtos = await query.ToListAsync();

            return _tblHSESolidWasteTypesExcelExporter.ExportToFile(tblHSESolidWasteTypeListDtos);
         }


    }
}