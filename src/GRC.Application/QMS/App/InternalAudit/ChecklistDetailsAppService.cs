

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.App.InternalAudit.Exporting;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.QMS.App.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_ChecklistDetails)]
    public class ChecklistDetailsAppService : GRCAppServiceBase, IChecklistDetailsAppService
    {
		 private readonly IRepository<ChecklistDetail> _checklistDetailRepository;
		 private readonly IChecklistDetailsExcelExporter _checklistDetailsExcelExporter;
		 

		  public ChecklistDetailsAppService(IRepository<ChecklistDetail> checklistDetailRepository, IChecklistDetailsExcelExporter checklistDetailsExcelExporter ) 
		  {
			_checklistDetailRepository = checklistDetailRepository;
			_checklistDetailsExcelExporter = checklistDetailsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetChecklistDetailForViewDto>> GetAll(GetAllChecklistDetailsInput input)
         {
			
			var filteredChecklistDetails = _checklistDetailRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ChecklistName.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ChecklistNameFilter),  e => e.ChecklistName == input.ChecklistNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredChecklistDetails = filteredChecklistDetails
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var checklistDetails = from o in pagedAndFilteredChecklistDetails
                         select new GetChecklistDetailForViewDto() {
							ChecklistDetail = new ChecklistDetailDto
							{
                                ChecklistName = o.ChecklistName,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredChecklistDetails.CountAsync();

            return new PagedResultDto<GetChecklistDetailForViewDto>(
                totalCount,
                await checklistDetails.ToListAsync()
            );
         }
		 
		 public async Task<GetChecklistDetailForViewDto> GetChecklistDetailForView(int id)
         {
            var checklistDetail = await _checklistDetailRepository.GetAsync(id);

            var output = new GetChecklistDetailForViewDto { ChecklistDetail = ObjectMapper.Map<ChecklistDetailDto>(checklistDetail) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Edit)]
		 public async Task<GetChecklistDetailForEditOutput> GetChecklistDetailForEdit(EntityDto input)
         {
            var checklistDetail = await _checklistDetailRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetChecklistDetailForEditOutput {ChecklistDetail = ObjectMapper.Map<CreateOrEditChecklistDetailDto>(checklistDetail)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditChecklistDetailDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Create)]
		 protected virtual async Task Create(CreateOrEditChecklistDetailDto input)
         {
            var checklistDetail = ObjectMapper.Map<ChecklistDetail>(input);

			
			if (AbpSession.TenantId != null)
			{
				checklistDetail.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _checklistDetailRepository.InsertAsync(checklistDetail);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Edit)]
		 protected virtual async Task Update(CreateOrEditChecklistDetailDto input)
         {
            var checklistDetail = await _checklistDetailRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, checklistDetail);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _checklistDetailRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetChecklistDetailsToExcel(GetAllChecklistDetailsForExcelInput input)
         {
			
			var filteredChecklistDetails = _checklistDetailRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ChecklistName.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ChecklistNameFilter),  e => e.ChecklistName == input.ChecklistNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredChecklistDetails
                         select new GetChecklistDetailForViewDto() { 
							ChecklistDetail = new ChecklistDetailDto
							{
                                ChecklistName = o.ChecklistName,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var checklistDetailListDtos = await query.ToListAsync();

            return _checklistDetailsExcelExporter.ExportToFile(checklistDetailListDtos);
         }


    }
}