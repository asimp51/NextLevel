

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes)]
    public class TblHSEEmergencyImpactMagnitudesAppService : GRCAppServiceBase, ITblHSEEmergencyImpactMagnitudesAppService
    {
		 private readonly IRepository<TblHSEEmergencyImpactMagnitude> _tblHSEEmergencyImpactMagnitudeRepository;
		 private readonly ITblHSEEmergencyImpactMagnitudesExcelExporter _tblHSEEmergencyImpactMagnitudesExcelExporter;
		 

		  public TblHSEEmergencyImpactMagnitudesAppService(IRepository<TblHSEEmergencyImpactMagnitude> tblHSEEmergencyImpactMagnitudeRepository, ITblHSEEmergencyImpactMagnitudesExcelExporter tblHSEEmergencyImpactMagnitudesExcelExporter ) 
		  {
			_tblHSEEmergencyImpactMagnitudeRepository = tblHSEEmergencyImpactMagnitudeRepository;
			_tblHSEEmergencyImpactMagnitudesExcelExporter = tblHSEEmergencyImpactMagnitudesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEEmergencyImpactMagnitudeForViewDto>> GetAll(GetAllTblHSEEmergencyImpactMagnitudesInput input)
         {
			
			var filteredTblHSEEmergencyImpactMagnitudes = _tblHSEEmergencyImpactMagnitudeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyImpactMagnitudeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyImpactMagnitudeNameFilter),  e => e.EmergencyImpactMagnitudeName == input.EmergencyImpactMagnitudeNameFilter);

			var pagedAndFilteredTblHSEEmergencyImpactMagnitudes = filteredTblHSEEmergencyImpactMagnitudes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEEmergencyImpactMagnitudes = from o in pagedAndFilteredTblHSEEmergencyImpactMagnitudes
                         select new GetTblHSEEmergencyImpactMagnitudeForViewDto() {
							TblHSEEmergencyImpactMagnitude = new TblHSEEmergencyImpactMagnitudeDto
							{
                                EmergencyImpactMagnitudeName = o.EmergencyImpactMagnitudeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEEmergencyImpactMagnitudes.CountAsync();

            return new PagedResultDto<GetTblHSEEmergencyImpactMagnitudeForViewDto>(
                totalCount,
                await tblHSEEmergencyImpactMagnitudes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEEmergencyImpactMagnitudeForViewDto> GetTblHSEEmergencyImpactMagnitudeForView(int id)
         {
            var tblHSEEmergencyImpactMagnitude = await _tblHSEEmergencyImpactMagnitudeRepository.GetAsync(id);

            var output = new GetTblHSEEmergencyImpactMagnitudeForViewDto { TblHSEEmergencyImpactMagnitude = ObjectMapper.Map<TblHSEEmergencyImpactMagnitudeDto>(tblHSEEmergencyImpactMagnitude) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes_Edit)]
		 public async Task<GetTblHSEEmergencyImpactMagnitudeForEditOutput> GetTblHSEEmergencyImpactMagnitudeForEdit(EntityDto input)
         {
            var tblHSEEmergencyImpactMagnitude = await _tblHSEEmergencyImpactMagnitudeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEEmergencyImpactMagnitudeForEditOutput {TblHSEEmergencyImpactMagnitude = ObjectMapper.Map<CreateOrEditTblHSEEmergencyImpactMagnitudeDto>(tblHSEEmergencyImpactMagnitude)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEEmergencyImpactMagnitudeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEEmergencyImpactMagnitudeDto input)
         {
            var tblHSEEmergencyImpactMagnitude = ObjectMapper.Map<TblHSEEmergencyImpactMagnitude>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEEmergencyImpactMagnitude.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEEmergencyImpactMagnitudeRepository.InsertAsync(tblHSEEmergencyImpactMagnitude);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEEmergencyImpactMagnitudeDto input)
         {
            var tblHSEEmergencyImpactMagnitude = await _tblHSEEmergencyImpactMagnitudeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEEmergencyImpactMagnitude);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyImpactMagnitudes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEEmergencyImpactMagnitudeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEEmergencyImpactMagnitudesToExcel(GetAllTblHSEEmergencyImpactMagnitudesForExcelInput input)
         {
			
			var filteredTblHSEEmergencyImpactMagnitudes = _tblHSEEmergencyImpactMagnitudeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyImpactMagnitudeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyImpactMagnitudeNameFilter),  e => e.EmergencyImpactMagnitudeName == input.EmergencyImpactMagnitudeNameFilter);

			var query = (from o in filteredTblHSEEmergencyImpactMagnitudes
                         select new GetTblHSEEmergencyImpactMagnitudeForViewDto() { 
							TblHSEEmergencyImpactMagnitude = new TblHSEEmergencyImpactMagnitudeDto
							{
                                EmergencyImpactMagnitudeName = o.EmergencyImpactMagnitudeName,
                                Id = o.Id
							}
						 });


            var tblHSEEmergencyImpactMagnitudeListDtos = await query.ToListAsync();

            return _tblHSEEmergencyImpactMagnitudesExcelExporter.ExportToFile(tblHSEEmergencyImpactMagnitudeListDtos);
         }


    }
}