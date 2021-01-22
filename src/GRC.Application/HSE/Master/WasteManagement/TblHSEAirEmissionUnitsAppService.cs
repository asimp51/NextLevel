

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionUnits)]
    public class TblHSEAirEmissionUnitsAppService : GRCAppServiceBase, ITblHSEAirEmissionUnitsAppService
    {
		 private readonly IRepository<TblHSEAirEmissionUnit> _tblHSEAirEmissionUnitRepository;
		 private readonly ITblHSEAirEmissionUnitsExcelExporter _tblHSEAirEmissionUnitsExcelExporter;
		 

		  public TblHSEAirEmissionUnitsAppService(IRepository<TblHSEAirEmissionUnit> tblHSEAirEmissionUnitRepository, ITblHSEAirEmissionUnitsExcelExporter tblHSEAirEmissionUnitsExcelExporter ) 
		  {
			_tblHSEAirEmissionUnitRepository = tblHSEAirEmissionUnitRepository;
			_tblHSEAirEmissionUnitsExcelExporter = tblHSEAirEmissionUnitsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEAirEmissionUnitForViewDto>> GetAll(GetAllTblHSEAirEmissionUnitsInput input)
         {
			
			var filteredTblHSEAirEmissionUnits = _tblHSEAirEmissionUnitRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AirEmissionUnitName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AirEmissionUnitNameFilter),  e => e.AirEmissionUnitName == input.AirEmissionUnitNameFilter);

			var pagedAndFilteredTblHSEAirEmissionUnits = filteredTblHSEAirEmissionUnits
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEAirEmissionUnits = from o in pagedAndFilteredTblHSEAirEmissionUnits
                         select new GetTblHSEAirEmissionUnitForViewDto() {
							TblHSEAirEmissionUnit = new TblHSEAirEmissionUnitDto
							{
                                AirEmissionUnitName = o.AirEmissionUnitName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEAirEmissionUnits.CountAsync();

            return new PagedResultDto<GetTblHSEAirEmissionUnitForViewDto>(
                totalCount,
                await tblHSEAirEmissionUnits.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEAirEmissionUnitForViewDto> GetTblHSEAirEmissionUnitForView(int id)
         {
            var tblHSEAirEmissionUnit = await _tblHSEAirEmissionUnitRepository.GetAsync(id);

            var output = new GetTblHSEAirEmissionUnitForViewDto { TblHSEAirEmissionUnit = ObjectMapper.Map<TblHSEAirEmissionUnitDto>(tblHSEAirEmissionUnit) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionUnits_Edit)]
		 public async Task<GetTblHSEAirEmissionUnitForEditOutput> GetTblHSEAirEmissionUnitForEdit(EntityDto input)
         {
            var tblHSEAirEmissionUnit = await _tblHSEAirEmissionUnitRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEAirEmissionUnitForEditOutput {TblHSEAirEmissionUnit = ObjectMapper.Map<CreateOrEditTblHSEAirEmissionUnitDto>(tblHSEAirEmissionUnit)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEAirEmissionUnitDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionUnits_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEAirEmissionUnitDto input)
         {
            var tblHSEAirEmissionUnit = ObjectMapper.Map<TblHSEAirEmissionUnit>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEAirEmissionUnit.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEAirEmissionUnitRepository.InsertAsync(tblHSEAirEmissionUnit);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionUnits_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEAirEmissionUnitDto input)
         {
            var tblHSEAirEmissionUnit = await _tblHSEAirEmissionUnitRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEAirEmissionUnit);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionUnits_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEAirEmissionUnitRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEAirEmissionUnitsToExcel(GetAllTblHSEAirEmissionUnitsForExcelInput input)
         {
			
			var filteredTblHSEAirEmissionUnits = _tblHSEAirEmissionUnitRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AirEmissionUnitName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AirEmissionUnitNameFilter),  e => e.AirEmissionUnitName == input.AirEmissionUnitNameFilter);

			var query = (from o in filteredTblHSEAirEmissionUnits
                         select new GetTblHSEAirEmissionUnitForViewDto() { 
							TblHSEAirEmissionUnit = new TblHSEAirEmissionUnitDto
							{
                                AirEmissionUnitName = o.AirEmissionUnitName,
                                Id = o.Id
							}
						 });


            var tblHSEAirEmissionUnitListDtos = await query.ToListAsync();

            return _tblHSEAirEmissionUnitsExcelExporter.ExportToFile(tblHSEAirEmissionUnitListDtos);
         }


    }
}