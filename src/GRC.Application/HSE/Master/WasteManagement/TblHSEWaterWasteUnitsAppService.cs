

//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.HSE.Master.WasteManagement.Exporting;
//using GRC.HSE.Master.WasteManagement.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.HSE.Master.WasteManagement
//{
//	[AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteUnits)]
//    public class TblHSEWaterWasteUnitsAppService : GRCAppServiceBase, ITblHSEWaterWasteUnitsAppService
//    {
//		 private readonly IRepository<TblHSEWaterWasteUnit> _tblHSEWaterWasteUnitRepository;
//		 private readonly ITblHSEWaterWasteUnitsExcelExporter _tblHSEWaterWasteUnitsExcelExporter;
		 

//		  public TblHSEWaterWasteUnitsAppService(IRepository<TblHSEWaterWasteUnit> tblHSEWaterWasteUnitRepository, ITblHSEWaterWasteUnitsExcelExporter tblHSEWaterWasteUnitsExcelExporter ) 
//		  {
//			_tblHSEWaterWasteUnitRepository = tblHSEWaterWasteUnitRepository;
//			_tblHSEWaterWasteUnitsExcelExporter = tblHSEWaterWasteUnitsExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblHSEWaterWasteUnitForViewDto>> GetAll(GetAllTblHSEWaterWasteUnitsInput input)
//         {
			
//			var filteredTblHSEWaterWasteUnits = _tblHSEWaterWasteUnitRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.WaterWasteUnitName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.WaterWasteUnitNameFilter),  e => e.WaterWasteUnitName == input.WaterWasteUnitNameFilter);

//			var pagedAndFilteredTblHSEWaterWasteUnits = filteredTblHSEWaterWasteUnits
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblHSEWaterWasteUnits = from o in pagedAndFilteredTblHSEWaterWasteUnits
//                         select new GetTblHSEWaterWasteUnitForViewDto() {
//							TblHSEWaterWasteUnit = new TblHSEWaterWasteUnitDto
//							{
//                                WaterWasteUnitName = o.WaterWasteUnitName,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblHSEWaterWasteUnits.CountAsync();

//            return new PagedResultDto<GetTblHSEWaterWasteUnitForViewDto>(
//                totalCount,
//                await tblHSEWaterWasteUnits.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblHSEWaterWasteUnitForViewDto> GetTblHSEWaterWasteUnitForView(int id)
//         {
//            var tblHSEWaterWasteUnit = await _tblHSEWaterWasteUnitRepository.GetAsync(id);

//            var output = new GetTblHSEWaterWasteUnitForViewDto { TblHSEWaterWasteUnit = ObjectMapper.Map<TblHSEWaterWasteUnitDto>(tblHSEWaterWasteUnit) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteUnits_Edit)]
//		 public async Task<GetTblHSEWaterWasteUnitForEditOutput> GetTblHSEWaterWasteUnitForEdit(EntityDto input)
//         {
//            var tblHSEWaterWasteUnit = await _tblHSEWaterWasteUnitRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblHSEWaterWasteUnitForEditOutput {TblHSEWaterWasteUnit = ObjectMapper.Map<CreateOrEditTblHSEWaterWasteUnitDto>(tblHSEWaterWasteUnit)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblHSEWaterWasteUnitDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteUnits_Create)]
//		 protected virtual async Task Create(CreateOrEditTblHSEWaterWasteUnitDto input)
//         {
//            var tblHSEWaterWasteUnit = ObjectMapper.Map<TblHSEWaterWasteUnit>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblHSEWaterWasteUnit.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblHSEWaterWasteUnitRepository.InsertAsync(tblHSEWaterWasteUnit);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteUnits_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblHSEWaterWasteUnitDto input)
//         {
//            var tblHSEWaterWasteUnit = await _tblHSEWaterWasteUnitRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblHSEWaterWasteUnit);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteUnits_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblHSEWaterWasteUnitRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblHSEWaterWasteUnitsToExcel(GetAllTblHSEWaterWasteUnitsForExcelInput input)
//         {
			
//			var filteredTblHSEWaterWasteUnits = _tblHSEWaterWasteUnitRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.WaterWasteUnitName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.WaterWasteUnitNameFilter),  e => e.WaterWasteUnitName == input.WaterWasteUnitNameFilter);

//			var query = (from o in filteredTblHSEWaterWasteUnits
//                         select new GetTblHSEWaterWasteUnitForViewDto() { 
//							TblHSEWaterWasteUnit = new TblHSEWaterWasteUnitDto
//							{
//                                WaterWasteUnitName = o.WaterWasteUnitName,
//                                Id = o.Id
//							}
//						 });


//            var tblHSEWaterWasteUnitListDtos = await query.ToListAsync();

//            return _tblHSEWaterWasteUnitsExcelExporter.ExportToFile(tblHSEWaterWasteUnitListDtos);
//         }


//    }
//}