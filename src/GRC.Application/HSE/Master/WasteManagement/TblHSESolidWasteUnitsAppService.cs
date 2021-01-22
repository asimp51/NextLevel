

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
	[AbpAuthorize(AppPermissions.Pages_TblHSESolidWasteUnits)]
    public class TblHSESolidWasteUnitsAppService : GRCAppServiceBase, ITblHSESolidWasteUnitsAppService
    {
		 private readonly IRepository<TblHSESolidWasteUnit> _tblHSESolidWasteUnitRepository;
		 private readonly ITblHSESolidWasteUnitsExcelExporter _tblHSESolidWasteUnitsExcelExporter;
		 

		  public TblHSESolidWasteUnitsAppService(IRepository<TblHSESolidWasteUnit> tblHSESolidWasteUnitRepository, ITblHSESolidWasteUnitsExcelExporter tblHSESolidWasteUnitsExcelExporter ) 
		  {
			_tblHSESolidWasteUnitRepository = tblHSESolidWasteUnitRepository;
			_tblHSESolidWasteUnitsExcelExporter = tblHSESolidWasteUnitsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSESolidWasteUnitForViewDto>> GetAll(GetAllTblHSESolidWasteUnitsInput input)
         {
			
			var filteredTblHSESolidWasteUnits = _tblHSESolidWasteUnitRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SolidWasteUnitName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SolidWasteUnitNameFilter),  e => e.SolidWasteUnitName == input.SolidWasteUnitNameFilter);

			var pagedAndFilteredTblHSESolidWasteUnits = filteredTblHSESolidWasteUnits
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSESolidWasteUnits = from o in pagedAndFilteredTblHSESolidWasteUnits
                         select new GetTblHSESolidWasteUnitForViewDto() {
							TblHSESolidWasteUnit = new TblHSESolidWasteUnitDto
							{
                                SolidWasteUnitName = o.SolidWasteUnitName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSESolidWasteUnits.CountAsync();

            return new PagedResultDto<GetTblHSESolidWasteUnitForViewDto>(
                totalCount,
                await tblHSESolidWasteUnits.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSESolidWasteUnitForViewDto> GetTblHSESolidWasteUnitForView(int id)
         {
            var tblHSESolidWasteUnit = await _tblHSESolidWasteUnitRepository.GetAsync(id);

            var output = new GetTblHSESolidWasteUnitForViewDto { TblHSESolidWasteUnit = ObjectMapper.Map<TblHSESolidWasteUnitDto>(tblHSESolidWasteUnit) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSESolidWasteUnits_Edit)]
		 public async Task<GetTblHSESolidWasteUnitForEditOutput> GetTblHSESolidWasteUnitForEdit(EntityDto input)
         {
            var tblHSESolidWasteUnit = await _tblHSESolidWasteUnitRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSESolidWasteUnitForEditOutput {TblHSESolidWasteUnit = ObjectMapper.Map<CreateOrEditTblHSESolidWasteUnitDto>(tblHSESolidWasteUnit)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSESolidWasteUnitDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSESolidWasteUnits_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSESolidWasteUnitDto input)
         {
            var tblHSESolidWasteUnit = ObjectMapper.Map<TblHSESolidWasteUnit>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSESolidWasteUnit.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSESolidWasteUnitRepository.InsertAsync(tblHSESolidWasteUnit);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSESolidWasteUnits_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSESolidWasteUnitDto input)
         {
            var tblHSESolidWasteUnit = await _tblHSESolidWasteUnitRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSESolidWasteUnit);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSESolidWasteUnits_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSESolidWasteUnitRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSESolidWasteUnitsToExcel(GetAllTblHSESolidWasteUnitsForExcelInput input)
         {
			
			var filteredTblHSESolidWasteUnits = _tblHSESolidWasteUnitRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.SolidWasteUnitName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.SolidWasteUnitNameFilter),  e => e.SolidWasteUnitName == input.SolidWasteUnitNameFilter);

			var query = (from o in filteredTblHSESolidWasteUnits
                         select new GetTblHSESolidWasteUnitForViewDto() { 
							TblHSESolidWasteUnit = new TblHSESolidWasteUnitDto
							{
                                SolidWasteUnitName = o.SolidWasteUnitName,
                                Id = o.Id
							}
						 });


            var tblHSESolidWasteUnitListDtos = await query.ToListAsync();

            return _tblHSESolidWasteUnitsExcelExporter.ExportToFile(tblHSESolidWasteUnitListDtos);
         }


    }
}