

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.FSMS.Master.Planning.Exporting;
using GRC.FSMS.Master.Planning.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.FSMS.Master.Planning
{
	[AbpAuthorize(AppPermissions.Pages_TblFSCompositionUnits)]
    public class TblFSCompositionUnitsAppService : GRCAppServiceBase, ITblFSCompositionUnitsAppService
    {
		 private readonly IRepository<TblFSCompositionUnit> _tblFSCompositionUnitRepository;
		 private readonly ITblFSCompositionUnitsExcelExporter _tblFSCompositionUnitsExcelExporter;
		 

		  public TblFSCompositionUnitsAppService(IRepository<TblFSCompositionUnit> tblFSCompositionUnitRepository, ITblFSCompositionUnitsExcelExporter tblFSCompositionUnitsExcelExporter ) 
		  {
			_tblFSCompositionUnitRepository = tblFSCompositionUnitRepository;
			_tblFSCompositionUnitsExcelExporter = tblFSCompositionUnitsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblFSCompositionUnitForViewDto>> GetAll(GetAllTblFSCompositionUnitsInput input)
         {
			
			var filteredTblFSCompositionUnits = _tblFSCompositionUnitRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.CompositionUnitName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.CompositionUnitNameFilter),  e => e.CompositionUnitName == input.CompositionUnitNameFilter);

			var pagedAndFilteredTblFSCompositionUnits = filteredTblFSCompositionUnits
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblFSCompositionUnits = from o in pagedAndFilteredTblFSCompositionUnits
                         select new GetTblFSCompositionUnitForViewDto() {
							TblFSCompositionUnit = new TblFSCompositionUnitDto
							{
                                CompositionUnitName = o.CompositionUnitName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblFSCompositionUnits.CountAsync();

            return new PagedResultDto<GetTblFSCompositionUnitForViewDto>(
                totalCount,
                await tblFSCompositionUnits.ToListAsync()
            );
         }
		 
		 public async Task<GetTblFSCompositionUnitForViewDto> GetTblFSCompositionUnitForView(int id)
         {
            var tblFSCompositionUnit = await _tblFSCompositionUnitRepository.GetAsync(id);

            var output = new GetTblFSCompositionUnitForViewDto { TblFSCompositionUnit = ObjectMapper.Map<TblFSCompositionUnitDto>(tblFSCompositionUnit) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblFSCompositionUnits_Edit)]
		 public async Task<GetTblFSCompositionUnitForEditOutput> GetTblFSCompositionUnitForEdit(EntityDto input)
         {
            var tblFSCompositionUnit = await _tblFSCompositionUnitRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblFSCompositionUnitForEditOutput {TblFSCompositionUnit = ObjectMapper.Map<CreateOrEditTblFSCompositionUnitDto>(tblFSCompositionUnit)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblFSCompositionUnitDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSCompositionUnits_Create)]
		 protected virtual async Task Create(CreateOrEditTblFSCompositionUnitDto input)
         {
            var tblFSCompositionUnit = ObjectMapper.Map<TblFSCompositionUnit>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblFSCompositionUnit.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblFSCompositionUnitRepository.InsertAsync(tblFSCompositionUnit);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSCompositionUnits_Edit)]
		 protected virtual async Task Update(CreateOrEditTblFSCompositionUnitDto input)
         {
            var tblFSCompositionUnit = await _tblFSCompositionUnitRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblFSCompositionUnit);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSCompositionUnits_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblFSCompositionUnitRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblFSCompositionUnitsToExcel(GetAllTblFSCompositionUnitsForExcelInput input)
         {
			
			var filteredTblFSCompositionUnits = _tblFSCompositionUnitRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.CompositionUnitName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.CompositionUnitNameFilter),  e => e.CompositionUnitName == input.CompositionUnitNameFilter);

			var query = (from o in filteredTblFSCompositionUnits
                         select new GetTblFSCompositionUnitForViewDto() { 
							TblFSCompositionUnit = new TblFSCompositionUnitDto
							{
                                CompositionUnitName = o.CompositionUnitName,
                                Id = o.Id
							}
						 });


            var tblFSCompositionUnitListDtos = await query.ToListAsync();

            return _tblFSCompositionUnitsExcelExporter.ExportToFile(tblFSCompositionUnitListDtos);
         }


    }
}