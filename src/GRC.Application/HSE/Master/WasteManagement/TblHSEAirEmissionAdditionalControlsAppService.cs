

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls)]
    public class TblHSEAirEmissionAdditionalControlsAppService : GRCAppServiceBase, ITblHSEAirEmissionAdditionalControlsAppService
    {
		 private readonly IRepository<TblHSEAirEmissionAdditionalControl> _tblHSEAirEmissionAdditionalControlRepository;
		 private readonly ITblHSEAirEmissionAdditionalControlsExcelExporter _tblHSEAirEmissionAdditionalControlsExcelExporter;
		 

		  public TblHSEAirEmissionAdditionalControlsAppService(IRepository<TblHSEAirEmissionAdditionalControl> tblHSEAirEmissionAdditionalControlRepository, ITblHSEAirEmissionAdditionalControlsExcelExporter tblHSEAirEmissionAdditionalControlsExcelExporter ) 
		  {
			_tblHSEAirEmissionAdditionalControlRepository = tblHSEAirEmissionAdditionalControlRepository;
			_tblHSEAirEmissionAdditionalControlsExcelExporter = tblHSEAirEmissionAdditionalControlsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEAirEmissionAdditionalControlForViewDto>> GetAll(GetAllTblHSEAirEmissionAdditionalControlsInput input)
         {
			
			var filteredTblHSEAirEmissionAdditionalControls = _tblHSEAirEmissionAdditionalControlRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AirEmissionAdditionalControlName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AirEmissionAdditionalControlNameFilter),  e => e.AirEmissionAdditionalControlName == input.AirEmissionAdditionalControlNameFilter);

			var pagedAndFilteredTblHSEAirEmissionAdditionalControls = filteredTblHSEAirEmissionAdditionalControls
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEAirEmissionAdditionalControls = from o in pagedAndFilteredTblHSEAirEmissionAdditionalControls
                         select new GetTblHSEAirEmissionAdditionalControlForViewDto() {
							TblHSEAirEmissionAdditionalControl = new TblHSEAirEmissionAdditionalControlDto
							{
                                AirEmissionAdditionalControlName = o.AirEmissionAdditionalControlName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEAirEmissionAdditionalControls.CountAsync();

            return new PagedResultDto<GetTblHSEAirEmissionAdditionalControlForViewDto>(
                totalCount,
                await tblHSEAirEmissionAdditionalControls.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEAirEmissionAdditionalControlForViewDto> GetTblHSEAirEmissionAdditionalControlForView(int id)
         {
            var tblHSEAirEmissionAdditionalControl = await _tblHSEAirEmissionAdditionalControlRepository.GetAsync(id);

            var output = new GetTblHSEAirEmissionAdditionalControlForViewDto { TblHSEAirEmissionAdditionalControl = ObjectMapper.Map<TblHSEAirEmissionAdditionalControlDto>(tblHSEAirEmissionAdditionalControl) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls_Edit)]
		 public async Task<GetTblHSEAirEmissionAdditionalControlForEditOutput> GetTblHSEAirEmissionAdditionalControlForEdit(EntityDto input)
         {
            var tblHSEAirEmissionAdditionalControl = await _tblHSEAirEmissionAdditionalControlRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEAirEmissionAdditionalControlForEditOutput {TblHSEAirEmissionAdditionalControl = ObjectMapper.Map<CreateOrEditTblHSEAirEmissionAdditionalControlDto>(tblHSEAirEmissionAdditionalControl)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEAirEmissionAdditionalControlDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEAirEmissionAdditionalControlDto input)
         {
            var tblHSEAirEmissionAdditionalControl = ObjectMapper.Map<TblHSEAirEmissionAdditionalControl>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEAirEmissionAdditionalControl.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEAirEmissionAdditionalControlRepository.InsertAsync(tblHSEAirEmissionAdditionalControl);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEAirEmissionAdditionalControlDto input)
         {
            var tblHSEAirEmissionAdditionalControl = await _tblHSEAirEmissionAdditionalControlRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEAirEmissionAdditionalControl);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAirEmissionAdditionalControls_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEAirEmissionAdditionalControlRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEAirEmissionAdditionalControlsToExcel(GetAllTblHSEAirEmissionAdditionalControlsForExcelInput input)
         {
			
			var filteredTblHSEAirEmissionAdditionalControls = _tblHSEAirEmissionAdditionalControlRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AirEmissionAdditionalControlName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AirEmissionAdditionalControlNameFilter),  e => e.AirEmissionAdditionalControlName == input.AirEmissionAdditionalControlNameFilter);

			var query = (from o in filteredTblHSEAirEmissionAdditionalControls
                         select new GetTblHSEAirEmissionAdditionalControlForViewDto() { 
							TblHSEAirEmissionAdditionalControl = new TblHSEAirEmissionAdditionalControlDto
							{
                                AirEmissionAdditionalControlName = o.AirEmissionAdditionalControlName,
                                Id = o.Id
							}
						 });


            var tblHSEAirEmissionAdditionalControlListDtos = await query.ToListAsync();

            return _tblHSEAirEmissionAdditionalControlsExcelExporter.ExportToFile(tblHSEAirEmissionAdditionalControlListDtos);
         }


    }
}