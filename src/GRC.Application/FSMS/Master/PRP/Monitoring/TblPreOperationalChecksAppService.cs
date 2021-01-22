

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
	[AbpAuthorize(AppPermissions.Pages_TblPreOperationalChecks)]
    public class TblPreOperationalChecksAppService : GRCAppServiceBase, ITblPreOperationalChecksAppService
    {
		 private readonly IRepository<TblPreOperationalCheck> _tblPreOperationalCheckRepository;
		 private readonly ITblPreOperationalChecksExcelExporter _tblPreOperationalChecksExcelExporter;
		 

		  public TblPreOperationalChecksAppService(IRepository<TblPreOperationalCheck> tblPreOperationalCheckRepository, ITblPreOperationalChecksExcelExporter tblPreOperationalChecksExcelExporter ) 
		  {
			_tblPreOperationalCheckRepository = tblPreOperationalCheckRepository;
			_tblPreOperationalChecksExcelExporter = tblPreOperationalChecksExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblPreOperationalCheckForViewDto>> GetAll(GetAllTblPreOperationalChecksInput input)
         {
			
			var filteredTblPreOperationalChecks = _tblPreOperationalCheckRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Itemname.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ItemnameFilter),  e => e.Itemname == input.ItemnameFilter);

			var pagedAndFilteredTblPreOperationalChecks = filteredTblPreOperationalChecks
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblPreOperationalChecks = from o in pagedAndFilteredTblPreOperationalChecks
                         select new GetTblPreOperationalCheckForViewDto() {
							TblPreOperationalCheck = new TblPreOperationalCheckDto
							{
                                Itemname = o.Itemname,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblPreOperationalChecks.CountAsync();

            return new PagedResultDto<GetTblPreOperationalCheckForViewDto>(
                totalCount,
                await tblPreOperationalChecks.ToListAsync()
            );
         }
		 
		 public async Task<GetTblPreOperationalCheckForViewDto> GetTblPreOperationalCheckForView(int id)
         {
            var tblPreOperationalCheck = await _tblPreOperationalCheckRepository.GetAsync(id);

            var output = new GetTblPreOperationalCheckForViewDto { TblPreOperationalCheck = ObjectMapper.Map<TblPreOperationalCheckDto>(tblPreOperationalCheck) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblPreOperationalChecks_Edit)]
		 public async Task<GetTblPreOperationalCheckForEditOutput> GetTblPreOperationalCheckForEdit(EntityDto input)
         {
            var tblPreOperationalCheck = await _tblPreOperationalCheckRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblPreOperationalCheckForEditOutput {TblPreOperationalCheck = ObjectMapper.Map<CreateOrEditTblPreOperationalCheckDto>(tblPreOperationalCheck)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblPreOperationalCheckDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblPreOperationalChecks_Create)]
		 protected virtual async Task Create(CreateOrEditTblPreOperationalCheckDto input)
         {
            var tblPreOperationalCheck = ObjectMapper.Map<TblPreOperationalCheck>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblPreOperationalCheck.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblPreOperationalCheckRepository.InsertAsync(tblPreOperationalCheck);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblPreOperationalChecks_Edit)]
		 protected virtual async Task Update(CreateOrEditTblPreOperationalCheckDto input)
         {
            var tblPreOperationalCheck = await _tblPreOperationalCheckRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblPreOperationalCheck);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblPreOperationalChecks_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblPreOperationalCheckRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblPreOperationalChecksToExcel(GetAllTblPreOperationalChecksForExcelInput input)
         {
			
			var filteredTblPreOperationalChecks = _tblPreOperationalCheckRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Itemname.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ItemnameFilter),  e => e.Itemname == input.ItemnameFilter);

			var query = (from o in filteredTblPreOperationalChecks
                         select new GetTblPreOperationalCheckForViewDto() { 
							TblPreOperationalCheck = new TblPreOperationalCheckDto
							{
                                Itemname = o.Itemname,
                                Id = o.Id
							}
						 });


            var tblPreOperationalCheckListDtos = await query.ToListAsync();

            return _tblPreOperationalChecksExcelExporter.ExportToFile(tblPreOperationalCheckListDtos);
         }


    }
}