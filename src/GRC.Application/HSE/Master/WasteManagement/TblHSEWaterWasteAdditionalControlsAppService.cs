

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls)]
    public class TblHSEWaterWasteAdditionalControlsAppService : GRCAppServiceBase, ITblHSEWaterWasteAdditionalControlsAppService
    {
		 private readonly IRepository<TblHSEWaterWasteAdditionalControl> _tblHSEWaterWasteAdditionalControlRepository;
		 private readonly ITblHSEWaterWasteAdditionalControlsExcelExporter _tblHSEWaterWasteAdditionalControlsExcelExporter;
		 

		  public TblHSEWaterWasteAdditionalControlsAppService(IRepository<TblHSEWaterWasteAdditionalControl> tblHSEWaterWasteAdditionalControlRepository, ITblHSEWaterWasteAdditionalControlsExcelExporter tblHSEWaterWasteAdditionalControlsExcelExporter ) 
		  {
			_tblHSEWaterWasteAdditionalControlRepository = tblHSEWaterWasteAdditionalControlRepository;
			_tblHSEWaterWasteAdditionalControlsExcelExporter = tblHSEWaterWasteAdditionalControlsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEWaterWasteAdditionalControlForViewDto>> GetAll(GetAllTblHSEWaterWasteAdditionalControlsInput input)
         {
			
			var filteredTblHSEWaterWasteAdditionalControls = _tblHSEWaterWasteAdditionalControlRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.WaterWasteAdditionalControlName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.WaterWasteAdditionalControlNameFilter),  e => e.WaterWasteAdditionalControlName == input.WaterWasteAdditionalControlNameFilter);

			var pagedAndFilteredTblHSEWaterWasteAdditionalControls = filteredTblHSEWaterWasteAdditionalControls
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEWaterWasteAdditionalControls = from o in pagedAndFilteredTblHSEWaterWasteAdditionalControls
                         select new GetTblHSEWaterWasteAdditionalControlForViewDto() {
							TblHSEWaterWasteAdditionalControl = new TblHSEWaterWasteAdditionalControlDto
							{
                                WaterWasteAdditionalControlName = o.WaterWasteAdditionalControlName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEWaterWasteAdditionalControls.CountAsync();

            return new PagedResultDto<GetTblHSEWaterWasteAdditionalControlForViewDto>(
                totalCount,
                await tblHSEWaterWasteAdditionalControls.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEWaterWasteAdditionalControlForViewDto> GetTblHSEWaterWasteAdditionalControlForView(int id)
         {
            var tblHSEWaterWasteAdditionalControl = await _tblHSEWaterWasteAdditionalControlRepository.GetAsync(id);

            var output = new GetTblHSEWaterWasteAdditionalControlForViewDto { TblHSEWaterWasteAdditionalControl = ObjectMapper.Map<TblHSEWaterWasteAdditionalControlDto>(tblHSEWaterWasteAdditionalControl) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls_Edit)]
		 public async Task<GetTblHSEWaterWasteAdditionalControlForEditOutput> GetTblHSEWaterWasteAdditionalControlForEdit(EntityDto input)
         {
            var tblHSEWaterWasteAdditionalControl = await _tblHSEWaterWasteAdditionalControlRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEWaterWasteAdditionalControlForEditOutput {TblHSEWaterWasteAdditionalControl = ObjectMapper.Map<CreateOrEditTblHSEWaterWasteAdditionalControlDto>(tblHSEWaterWasteAdditionalControl)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEWaterWasteAdditionalControlDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEWaterWasteAdditionalControlDto input)
         {
            var tblHSEWaterWasteAdditionalControl = ObjectMapper.Map<TblHSEWaterWasteAdditionalControl>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEWaterWasteAdditionalControl.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEWaterWasteAdditionalControlRepository.InsertAsync(tblHSEWaterWasteAdditionalControl);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEWaterWasteAdditionalControlDto input)
         {
            var tblHSEWaterWasteAdditionalControl = await _tblHSEWaterWasteAdditionalControlRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEWaterWasteAdditionalControl);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEWaterWasteAdditionalControls_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEWaterWasteAdditionalControlRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEWaterWasteAdditionalControlsToExcel(GetAllTblHSEWaterWasteAdditionalControlsForExcelInput input)
         {
			
			var filteredTblHSEWaterWasteAdditionalControls = _tblHSEWaterWasteAdditionalControlRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.WaterWasteAdditionalControlName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.WaterWasteAdditionalControlNameFilter),  e => e.WaterWasteAdditionalControlName == input.WaterWasteAdditionalControlNameFilter);

			var query = (from o in filteredTblHSEWaterWasteAdditionalControls
                         select new GetTblHSEWaterWasteAdditionalControlForViewDto() { 
							TblHSEWaterWasteAdditionalControl = new TblHSEWaterWasteAdditionalControlDto
							{
                                WaterWasteAdditionalControlName = o.WaterWasteAdditionalControlName,
                                Id = o.Id
							}
						 });


            var tblHSEWaterWasteAdditionalControlListDtos = await query.ToListAsync();

            return _tblHSEWaterWasteAdditionalControlsExcelExporter.ExportToFile(tblHSEWaterWasteAdditionalControlListDtos);
         }


    }
}