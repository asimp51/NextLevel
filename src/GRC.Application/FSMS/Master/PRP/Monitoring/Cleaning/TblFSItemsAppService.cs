

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Exporting;
using GRC.FSMS.Master.PRP.Monitoring.Cleaning.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.FSMS.Master.PRP.Monitoring.Cleaning
{
	[AbpAuthorize(AppPermissions.Pages_TblFSItems)]
    public class TblFSItemsAppService : GRCAppServiceBase, ITblFSItemsAppService
    {
		 private readonly IRepository<TblFSItem> _tblFSItemRepository;
		 private readonly ITblFSItemsExcelExporter _tblFSItemsExcelExporter;
		 

		  public TblFSItemsAppService(IRepository<TblFSItem> tblFSItemRepository, ITblFSItemsExcelExporter tblFSItemsExcelExporter ) 
		  {
			_tblFSItemRepository = tblFSItemRepository;
			_tblFSItemsExcelExporter = tblFSItemsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblFSItemForViewDto>> GetAll(GetAllTblFSItemsInput input)
         {
			
			var filteredTblFSItems = _tblFSItemRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Item.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ItemFilter),  e => e.Item == input.ItemFilter);

			var pagedAndFilteredTblFSItems = filteredTblFSItems
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblFSItems = from o in pagedAndFilteredTblFSItems
                         select new GetTblFSItemForViewDto() {
							TblFSItem = new TblFSItemDto
							{
                                Item = o.Item,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblFSItems.CountAsync();

            return new PagedResultDto<GetTblFSItemForViewDto>(
                totalCount,
                await tblFSItems.ToListAsync()
            );
         }
		 
		 public async Task<GetTblFSItemForViewDto> GetTblFSItemForView(int id)
         {
            var tblFSItem = await _tblFSItemRepository.GetAsync(id);

            var output = new GetTblFSItemForViewDto { TblFSItem = ObjectMapper.Map<TblFSItemDto>(tblFSItem) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblFSItems_Edit)]
		 public async Task<GetTblFSItemForEditOutput> GetTblFSItemForEdit(EntityDto input)
         {
            var tblFSItem = await _tblFSItemRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblFSItemForEditOutput {TblFSItem = ObjectMapper.Map<CreateOrEditTblFSItemDto>(tblFSItem)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblFSItemDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSItems_Create)]
		 protected virtual async Task Create(CreateOrEditTblFSItemDto input)
         {
            var tblFSItem = ObjectMapper.Map<TblFSItem>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblFSItem.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblFSItemRepository.InsertAsync(tblFSItem);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSItems_Edit)]
		 protected virtual async Task Update(CreateOrEditTblFSItemDto input)
         {
            var tblFSItem = await _tblFSItemRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblFSItem);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSItems_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblFSItemRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblFSItemsToExcel(GetAllTblFSItemsForExcelInput input)
         {
			
			var filteredTblFSItems = _tblFSItemRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Item.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ItemFilter),  e => e.Item == input.ItemFilter);

			var query = (from o in filteredTblFSItems
                         select new GetTblFSItemForViewDto() { 
							TblFSItem = new TblFSItemDto
							{
                                Item = o.Item,
                                Id = o.Id
							}
						 });


            var tblFSItemListDtos = await query.ToListAsync();

            return _tblFSItemsExcelExporter.ExportToFile(tblFSItemListDtos);
         }


    }
}