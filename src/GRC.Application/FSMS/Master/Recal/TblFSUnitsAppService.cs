

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.FSMS.Master.Recal.Exporting;
using GRC.FSMS.Master.Recal.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.FSMS.Master.Recal
{
	[AbpAuthorize(AppPermissions.Pages_TblFSUnits)]
    public class TblFSUnitsAppService : GRCAppServiceBase, ITblFSUnitsAppService
    {
		 private readonly IRepository<TblFSUnit> _tblFSUnitRepository;
		 private readonly ITblFSUnitsExcelExporter _tblFSUnitsExcelExporter;
		 

		  public TblFSUnitsAppService(IRepository<TblFSUnit> tblFSUnitRepository, ITblFSUnitsExcelExporter tblFSUnitsExcelExporter ) 
		  {
			_tblFSUnitRepository = tblFSUnitRepository;
			_tblFSUnitsExcelExporter = tblFSUnitsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblFSUnitForViewDto>> GetAll(GetAllTblFSUnitsInput input)
         {
			
			var filteredTblFSUnits = _tblFSUnitRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Unit.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.UnitFilter),  e => e.Unit == input.UnitFilter);

			var pagedAndFilteredTblFSUnits = filteredTblFSUnits
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblFSUnits = from o in pagedAndFilteredTblFSUnits
                         select new GetTblFSUnitForViewDto() {
							TblFSUnit = new TblFSUnitDto
							{
                                Unit = o.Unit,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblFSUnits.CountAsync();

            return new PagedResultDto<GetTblFSUnitForViewDto>(
                totalCount,
                await tblFSUnits.ToListAsync()
            );
         }
		 
		 public async Task<GetTblFSUnitForViewDto> GetTblFSUnitForView(int id)
         {
            var tblFSUnit = await _tblFSUnitRepository.GetAsync(id);

            var output = new GetTblFSUnitForViewDto { TblFSUnit = ObjectMapper.Map<TblFSUnitDto>(tblFSUnit) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblFSUnits_Edit)]
		 public async Task<GetTblFSUnitForEditOutput> GetTblFSUnitForEdit(EntityDto input)
         {
            var tblFSUnit = await _tblFSUnitRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblFSUnitForEditOutput {TblFSUnit = ObjectMapper.Map<CreateOrEditTblFSUnitDto>(tblFSUnit)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblFSUnitDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSUnits_Create)]
		 protected virtual async Task Create(CreateOrEditTblFSUnitDto input)
         {
            var tblFSUnit = ObjectMapper.Map<TblFSUnit>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblFSUnit.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblFSUnitRepository.InsertAsync(tblFSUnit);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSUnits_Edit)]
		 protected virtual async Task Update(CreateOrEditTblFSUnitDto input)
         {
            var tblFSUnit = await _tblFSUnitRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblFSUnit);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSUnits_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblFSUnitRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblFSUnitsToExcel(GetAllTblFSUnitsForExcelInput input)
         {
			
			var filteredTblFSUnits = _tblFSUnitRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Unit.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.UnitFilter),  e => e.Unit == input.UnitFilter);

			var query = (from o in filteredTblFSUnits
                         select new GetTblFSUnitForViewDto() { 
							TblFSUnit = new TblFSUnitDto
							{
                                Unit = o.Unit,
                                Id = o.Id
							}
						 });


            var tblFSUnitListDtos = await query.ToListAsync();

            return _tblFSUnitsExcelExporter.ExportToFile(tblFSUnitListDtos);
         }


    }
}