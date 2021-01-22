

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.FSMS.Master.PRP.Monitoring.Exporting;
using GRC.FSMS.Master.PRP.Monitoring.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.FSMS.Master.PRP.Monitoring
{
	[AbpAuthorize(AppPermissions.Pages_TblPostOperationalChecks)]
    public class TblPostOperationalChecksAppService : GRCAppServiceBase, ITblPostOperationalChecksAppService
    {
		 private readonly IRepository<TblPostOperationalCheck> _tblPostOperationalCheckRepository;
		 private readonly ITblPostOperationalChecksExcelExporter _tblPostOperationalChecksExcelExporter;
		 

		  public TblPostOperationalChecksAppService(IRepository<TblPostOperationalCheck> tblPostOperationalCheckRepository, ITblPostOperationalChecksExcelExporter tblPostOperationalChecksExcelExporter ) 
		  {
			_tblPostOperationalCheckRepository = tblPostOperationalCheckRepository;
			_tblPostOperationalChecksExcelExporter = tblPostOperationalChecksExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblPostOperationalCheckForViewDto>> GetAll(GetAllTblPostOperationalChecksInput input)
         {
			
			var filteredTblPostOperationalChecks = _tblPostOperationalCheckRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ItemName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ItemNameFilter),  e => e.ItemName == input.ItemNameFilter);

			var pagedAndFilteredTblPostOperationalChecks = filteredTblPostOperationalChecks
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblPostOperationalChecks = from o in pagedAndFilteredTblPostOperationalChecks
                         select new GetTblPostOperationalCheckForViewDto() {
							TblPostOperationalCheck = new TblPostOperationalCheckDto
							{
                                ItemName = o.ItemName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblPostOperationalChecks.CountAsync();

            return new PagedResultDto<GetTblPostOperationalCheckForViewDto>(
                totalCount,
                await tblPostOperationalChecks.ToListAsync()
            );
         }
		 
		 public async Task<GetTblPostOperationalCheckForViewDto> GetTblPostOperationalCheckForView(int id)
         {
            var tblPostOperationalCheck = await _tblPostOperationalCheckRepository.GetAsync(id);

            var output = new GetTblPostOperationalCheckForViewDto { TblPostOperationalCheck = ObjectMapper.Map<TblPostOperationalCheckDto>(tblPostOperationalCheck) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblPostOperationalChecks_Edit)]
		 public async Task<GetTblPostOperationalCheckForEditOutput> GetTblPostOperationalCheckForEdit(EntityDto input)
         {
            var tblPostOperationalCheck = await _tblPostOperationalCheckRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblPostOperationalCheckForEditOutput {TblPostOperationalCheck = ObjectMapper.Map<CreateOrEditTblPostOperationalCheckDto>(tblPostOperationalCheck)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblPostOperationalCheckDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblPostOperationalChecks_Create)]
		 protected virtual async Task Create(CreateOrEditTblPostOperationalCheckDto input)
         {
            var tblPostOperationalCheck = ObjectMapper.Map<TblPostOperationalCheck>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblPostOperationalCheck.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblPostOperationalCheckRepository.InsertAsync(tblPostOperationalCheck);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblPostOperationalChecks_Edit)]
		 protected virtual async Task Update(CreateOrEditTblPostOperationalCheckDto input)
         {
            var tblPostOperationalCheck = await _tblPostOperationalCheckRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblPostOperationalCheck);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblPostOperationalChecks_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblPostOperationalCheckRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblPostOperationalChecksToExcel(GetAllTblPostOperationalChecksForExcelInput input)
         {
			
			var filteredTblPostOperationalChecks = _tblPostOperationalCheckRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ItemName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ItemNameFilter),  e => e.ItemName == input.ItemNameFilter);

			var query = (from o in filteredTblPostOperationalChecks
                         select new GetTblPostOperationalCheckForViewDto() { 
							TblPostOperationalCheck = new TblPostOperationalCheckDto
							{
                                ItemName = o.ItemName,
                                Id = o.Id
							}
						 });


            var tblPostOperationalCheckListDtos = await query.ToListAsync();

            return _tblPostOperationalChecksExcelExporter.ExportToFile(tblPostOperationalCheckListDtos);
         }


    }
}