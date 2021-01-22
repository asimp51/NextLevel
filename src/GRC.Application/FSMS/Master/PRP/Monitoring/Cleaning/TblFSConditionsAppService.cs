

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
	[AbpAuthorize(AppPermissions.Pages_TblFSConditions)]
    public class TblFSConditionsAppService : GRCAppServiceBase, ITblFSConditionsAppService
    {
		 private readonly IRepository<TblFSCondition> _tblFSConditionRepository;
		 private readonly ITblFSConditionsExcelExporter _tblFSConditionsExcelExporter;
		 

		  public TblFSConditionsAppService(IRepository<TblFSCondition> tblFSConditionRepository, ITblFSConditionsExcelExporter tblFSConditionsExcelExporter ) 
		  {
			_tblFSConditionRepository = tblFSConditionRepository;
			_tblFSConditionsExcelExporter = tblFSConditionsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblFSConditionForViewDto>> GetAll(GetAllTblFSConditionsInput input)
         {
			
			var filteredTblFSConditions = _tblFSConditionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Condition.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ConditionFilter),  e => e.Condition == input.ConditionFilter);

			var pagedAndFilteredTblFSConditions = filteredTblFSConditions
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblFSConditions = from o in pagedAndFilteredTblFSConditions
                         select new GetTblFSConditionForViewDto() {
							TblFSCondition = new TblFSConditionDto
							{
                                Condition = o.Condition,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblFSConditions.CountAsync();

            return new PagedResultDto<GetTblFSConditionForViewDto>(
                totalCount,
                await tblFSConditions.ToListAsync()
            );
         }
		 
		 public async Task<GetTblFSConditionForViewDto> GetTblFSConditionForView(int id)
         {
            var tblFSCondition = await _tblFSConditionRepository.GetAsync(id);

            var output = new GetTblFSConditionForViewDto { TblFSCondition = ObjectMapper.Map<TblFSConditionDto>(tblFSCondition) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblFSConditions_Edit)]
		 public async Task<GetTblFSConditionForEditOutput> GetTblFSConditionForEdit(EntityDto input)
         {
            var tblFSCondition = await _tblFSConditionRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblFSConditionForEditOutput {TblFSCondition = ObjectMapper.Map<CreateOrEditTblFSConditionDto>(tblFSCondition)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblFSConditionDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSConditions_Create)]
		 protected virtual async Task Create(CreateOrEditTblFSConditionDto input)
         {
            var tblFSCondition = ObjectMapper.Map<TblFSCondition>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblFSCondition.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblFSConditionRepository.InsertAsync(tblFSCondition);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSConditions_Edit)]
		 protected virtual async Task Update(CreateOrEditTblFSConditionDto input)
         {
            var tblFSCondition = await _tblFSConditionRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblFSCondition);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSConditions_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblFSConditionRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblFSConditionsToExcel(GetAllTblFSConditionsForExcelInput input)
         {
			
			var filteredTblFSConditions = _tblFSConditionRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Condition.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ConditionFilter),  e => e.Condition == input.ConditionFilter);

			var query = (from o in filteredTblFSConditions
                         select new GetTblFSConditionForViewDto() { 
							TblFSCondition = new TblFSConditionDto
							{
                                Condition = o.Condition,
                                Id = o.Id
							}
						 });


            var tblFSConditionListDtos = await query.ToListAsync();

            return _tblFSConditionsExcelExporter.ExportToFile(tblFSConditionListDtos);
         }


    }
}