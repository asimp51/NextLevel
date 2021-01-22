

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionCompositions)]
    public class TblHSEAirEmissionCompositionsAppService : GRCAppServiceBase, ITblHSEAirEmissionCompositionsAppService
    {
		 private readonly IRepository<TblHSEAirEmissionComposition> _tblHSEAirEmissionCompositionRepository;
		 private readonly ITblHSEAirEmissionCompositionsExcelExporter _tblHSEAirEmissionCompositionsExcelExporter;
		 

		  public TblHSEAirEmissionCompositionsAppService(IRepository<TblHSEAirEmissionComposition> tblHSEAirEmissionCompositionRepository, ITblHSEAirEmissionCompositionsExcelExporter tblHSEAirEmissionCompositionsExcelExporter ) 
		  {
			_tblHSEAirEmissionCompositionRepository = tblHSEAirEmissionCompositionRepository;
			_tblHSEAirEmissionCompositionsExcelExporter = tblHSEAirEmissionCompositionsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEAirEmissionCompositionForViewDto>> GetAll(GetAllTblHSEAirEmissionCompositionsInput input)
         {
			
			var filteredTblHSEAirEmissionCompositions = _tblHSEAirEmissionCompositionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AirEmissionCompositionName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AirEmissionCompositionNameFilter),  e => e.AirEmissionCompositionName == input.AirEmissionCompositionNameFilter);

			var pagedAndFilteredTblHSEAirEmissionCompositions = filteredTblHSEAirEmissionCompositions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEAirEmissionCompositions = from o in pagedAndFilteredTblHSEAirEmissionCompositions
                         select new GetTblHSEAirEmissionCompositionForViewDto() {
							TblHSEAirEmissionComposition = new TblHSEAirEmissionCompositionDto
							{
                                AirEmissionCompositionName = o.AirEmissionCompositionName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEAirEmissionCompositions.CountAsync();

            return new PagedResultDto<GetTblHSEAirEmissionCompositionForViewDto>(
                totalCount,
                await tblHSEAirEmissionCompositions.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEAirEmissionCompositionForViewDto> GetTblHSEAirEmissionCompositionForView(int id)
         {
            var tblHSEAirEmissionComposition = await _tblHSEAirEmissionCompositionRepository.GetAsync(id);

            var output = new GetTblHSEAirEmissionCompositionForViewDto { TblHSEAirEmissionComposition = ObjectMapper.Map<TblHSEAirEmissionCompositionDto>(tblHSEAirEmissionComposition) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionCompositions_Edit)]
		 public async Task<GetTblHSEAirEmissionCompositionForEditOutput> GetTblHSEAirEmissionCompositionForEdit(EntityDto input)
         {
            var tblHSEAirEmissionComposition = await _tblHSEAirEmissionCompositionRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEAirEmissionCompositionForEditOutput {TblHSEAirEmissionComposition = ObjectMapper.Map<CreateOrEditTblHSEAirEmissionCompositionDto>(tblHSEAirEmissionComposition)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEAirEmissionCompositionDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionCompositions_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEAirEmissionCompositionDto input)
         {
            var tblHSEAirEmissionComposition = ObjectMapper.Map<TblHSEAirEmissionComposition>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEAirEmissionComposition.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEAirEmissionCompositionRepository.InsertAsync(tblHSEAirEmissionComposition);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionCompositions_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEAirEmissionCompositionDto input)
         {
            var tblHSEAirEmissionComposition = await _tblHSEAirEmissionCompositionRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEAirEmissionComposition);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionCompositions_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEAirEmissionCompositionRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEAirEmissionCompositionsToExcel(GetAllTblHSEAirEmissionCompositionsForExcelInput input)
         {
			
			var filteredTblHSEAirEmissionCompositions = _tblHSEAirEmissionCompositionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AirEmissionCompositionName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AirEmissionCompositionNameFilter),  e => e.AirEmissionCompositionName == input.AirEmissionCompositionNameFilter);

			var query = (from o in filteredTblHSEAirEmissionCompositions
                         select new GetTblHSEAirEmissionCompositionForViewDto() { 
							TblHSEAirEmissionComposition = new TblHSEAirEmissionCompositionDto
							{
                                AirEmissionCompositionName = o.AirEmissionCompositionName,
                                Id = o.Id
							}
						 });


            var tblHSEAirEmissionCompositionListDtos = await query.ToListAsync();

            return _tblHSEAirEmissionCompositionsExcelExporter.ExportToFile(tblHSEAirEmissionCompositionListDtos);
         }


    }
}