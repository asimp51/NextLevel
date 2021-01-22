

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.HSE.Master.Planning.Exporting;
using GRC.HSE.Master.Planning.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.HSE.Master.Planning
{
	[AbpAuthorize(AppPermissions.Pages_TblHSEAspectConditions)]
    public class TblHSEAspectConditionsAppService : GRCAppServiceBase, ITblHSEAspectConditionsAppService
    {
		 private readonly IRepository<TblHSEAspectCondition> _tblHSEAspectConditionRepository;
		 private readonly ITblHSEAspectConditionsExcelExporter _tblHSEAspectConditionsExcelExporter;
		 

		  public TblHSEAspectConditionsAppService(IRepository<TblHSEAspectCondition> tblHSEAspectConditionRepository, ITblHSEAspectConditionsExcelExporter tblHSEAspectConditionsExcelExporter ) 
		  {
			_tblHSEAspectConditionRepository = tblHSEAspectConditionRepository;
			_tblHSEAspectConditionsExcelExporter = tblHSEAspectConditionsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEAspectConditionForViewDto>> GetAll(GetAllTblHSEAspectConditionsInput input)
         {
			
			var filteredTblHSEAspectConditions = _tblHSEAspectConditionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AspectConditionName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AspectConditionNameFilter),  e => e.AspectConditionName == input.AspectConditionNameFilter);

			var pagedAndFilteredTblHSEAspectConditions = filteredTblHSEAspectConditions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEAspectConditions = from o in pagedAndFilteredTblHSEAspectConditions
                         select new GetTblHSEAspectConditionForViewDto() {
							TblHSEAspectCondition = new TblHSEAspectConditionDto
							{
                                AspectConditionName = o.AspectConditionName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEAspectConditions.CountAsync();

            return new PagedResultDto<GetTblHSEAspectConditionForViewDto>(
                totalCount,
                await tblHSEAspectConditions.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEAspectConditionForViewDto> GetTblHSEAspectConditionForView(int id)
         {
            var tblHSEAspectCondition = await _tblHSEAspectConditionRepository.GetAsync(id);

            var output = new GetTblHSEAspectConditionForViewDto { TblHSEAspectCondition = ObjectMapper.Map<TblHSEAspectConditionDto>(tblHSEAspectCondition) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectConditions_Edit)]
		 public async Task<GetTblHSEAspectConditionForEditOutput> GetTblHSEAspectConditionForEdit(EntityDto input)
         {
            var tblHSEAspectCondition = await _tblHSEAspectConditionRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEAspectConditionForEditOutput {TblHSEAspectCondition = ObjectMapper.Map<CreateOrEditTblHSEAspectConditionDto>(tblHSEAspectCondition)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEAspectConditionDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectConditions_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEAspectConditionDto input)
         {
            var tblHSEAspectCondition = ObjectMapper.Map<TblHSEAspectCondition>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEAspectCondition.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEAspectConditionRepository.InsertAsync(tblHSEAspectCondition);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectConditions_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEAspectConditionDto input)
         {
            var tblHSEAspectCondition = await _tblHSEAspectConditionRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEAspectCondition);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEAspectConditions_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEAspectConditionRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEAspectConditionsToExcel(GetAllTblHSEAspectConditionsForExcelInput input)
         {
			
			var filteredTblHSEAspectConditions = _tblHSEAspectConditionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AspectConditionName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AspectConditionNameFilter),  e => e.AspectConditionName == input.AspectConditionNameFilter);

			var query = (from o in filteredTblHSEAspectConditions
                         select new GetTblHSEAspectConditionForViewDto() { 
							TblHSEAspectCondition = new TblHSEAspectConditionDto
							{
                                AspectConditionName = o.AspectConditionName,
                                Id = o.Id
							}
						 });


            var tblHSEAspectConditionListDtos = await query.ToListAsync();

            return _tblHSEAspectConditionsExcelExporter.ExportToFile(tblHSEAspectConditionListDtos);
         }


    }
}