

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteCompositions)]
    public class TblHSEWaterWasteCompositionsAppService : GRCAppServiceBase, ITblHSEWaterWasteCompositionsAppService
    {
		 private readonly IRepository<TblHSEWaterWasteComposition> _tblHSEWaterWasteCompositionRepository;
		 private readonly ITblHSEWaterWasteCompositionsExcelExporter _tblHSEWaterWasteCompositionsExcelExporter;
		 

		  public TblHSEWaterWasteCompositionsAppService(IRepository<TblHSEWaterWasteComposition> tblHSEWaterWasteCompositionRepository, ITblHSEWaterWasteCompositionsExcelExporter tblHSEWaterWasteCompositionsExcelExporter ) 
		  {
			_tblHSEWaterWasteCompositionRepository = tblHSEWaterWasteCompositionRepository;
			_tblHSEWaterWasteCompositionsExcelExporter = tblHSEWaterWasteCompositionsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEWaterWasteCompositionForViewDto>> GetAll(GetAllTblHSEWaterWasteCompositionsInput input)
         {
			
			var filteredTblHSEWaterWasteCompositions = _tblHSEWaterWasteCompositionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.WaterWasteCompositionName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.WaterWasteCompositionNameFilter),  e => e.WaterWasteCompositionName == input.WaterWasteCompositionNameFilter);

			var pagedAndFilteredTblHSEWaterWasteCompositions = filteredTblHSEWaterWasteCompositions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEWaterWasteCompositions = from o in pagedAndFilteredTblHSEWaterWasteCompositions
                         select new GetTblHSEWaterWasteCompositionForViewDto() {
							TblHSEWaterWasteComposition = new TblHSEWaterWasteCompositionDto
							{
                                WaterWasteCompositionName = o.WaterWasteCompositionName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEWaterWasteCompositions.CountAsync();

            return new PagedResultDto<GetTblHSEWaterWasteCompositionForViewDto>(
                totalCount,
                await tblHSEWaterWasteCompositions.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEWaterWasteCompositionForViewDto> GetTblHSEWaterWasteCompositionForView(int id)
         {
            var tblHSEWaterWasteComposition = await _tblHSEWaterWasteCompositionRepository.GetAsync(id);

            var output = new GetTblHSEWaterWasteCompositionForViewDto { TblHSEWaterWasteComposition = ObjectMapper.Map<TblHSEWaterWasteCompositionDto>(tblHSEWaterWasteComposition) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteCompositions_Edit)]
		 public async Task<GetTblHSEWaterWasteCompositionForEditOutput> GetTblHSEWaterWasteCompositionForEdit(EntityDto input)
         {
            var tblHSEWaterWasteComposition = await _tblHSEWaterWasteCompositionRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEWaterWasteCompositionForEditOutput {TblHSEWaterWasteComposition = ObjectMapper.Map<CreateOrEditTblHSEWaterWasteCompositionDto>(tblHSEWaterWasteComposition)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEWaterWasteCompositionDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteCompositions_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEWaterWasteCompositionDto input)
         {
            var tblHSEWaterWasteComposition = ObjectMapper.Map<TblHSEWaterWasteComposition>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEWaterWasteComposition.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEWaterWasteCompositionRepository.InsertAsync(tblHSEWaterWasteComposition);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteCompositions_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEWaterWasteCompositionDto input)
         {
            var tblHSEWaterWasteComposition = await _tblHSEWaterWasteCompositionRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEWaterWasteComposition);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteCompositions_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEWaterWasteCompositionRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEWaterWasteCompositionsToExcel(GetAllTblHSEWaterWasteCompositionsForExcelInput input)
         {
			
			var filteredTblHSEWaterWasteCompositions = _tblHSEWaterWasteCompositionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.WaterWasteCompositionName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.WaterWasteCompositionNameFilter),  e => e.WaterWasteCompositionName == input.WaterWasteCompositionNameFilter);

			var query = (from o in filteredTblHSEWaterWasteCompositions
                         select new GetTblHSEWaterWasteCompositionForViewDto() { 
							TblHSEWaterWasteComposition = new TblHSEWaterWasteCompositionDto
							{
                                WaterWasteCompositionName = o.WaterWasteCompositionName,
                                Id = o.Id
							}
						 });


            var tblHSEWaterWasteCompositionListDtos = await query.ToListAsync();

            return _tblHSEWaterWasteCompositionsExcelExporter.ExportToFile(tblHSEWaterWasteCompositionListDtos);
         }


    }
}