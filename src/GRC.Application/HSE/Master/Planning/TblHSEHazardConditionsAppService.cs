

//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.HSE.Master.Planning.Exporting;
//using GRC.HSE.Master.Planning.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.HSE.Master.Planning
//{
//	[AbpAuthorize(AppPermissions.Pages_TblHSEHazardConditions)]
//    public class TblHSEHazardConditionsAppService : GRCAppServiceBase, ITblHSEHazardConditionsAppService
//    {
//		 private readonly IRepository<TblHSEHazardCondition> _tblHSEHazardConditionRepository;
//		 private readonly ITblHSEHazardConditionsExcelExporter _tblHSEHazardConditionsExcelExporter;
		 

//		  public TblHSEHazardConditionsAppService(IRepository<TblHSEHazardCondition> tblHSEHazardConditionRepository, ITblHSEHazardConditionsExcelExporter tblHSEHazardConditionsExcelExporter ) 
//		  {
//			_tblHSEHazardConditionRepository = tblHSEHazardConditionRepository;
//			_tblHSEHazardConditionsExcelExporter = tblHSEHazardConditionsExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblHSEHazardConditionForViewDto>> GetAll(GetAllTblHSEHazardConditionsInput input)
//         {
			
//			var filteredTblHSEHazardConditions = _tblHSEHazardConditionRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HazardConditionName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HazardConditionNameFilter),  e => e.HazardConditionName == input.HazardConditionNameFilter);

//			var pagedAndFilteredTblHSEHazardConditions = filteredTblHSEHazardConditions
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblHSEHazardConditions = from o in pagedAndFilteredTblHSEHazardConditions
//                         select new GetTblHSEHazardConditionForViewDto() {
//							TblHSEHazardCondition = new TblHSEHazardConditionDto
//							{
//                                HazardConditionName = o.HazardConditionName,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblHSEHazardConditions.CountAsync();

//            return new PagedResultDto<GetTblHSEHazardConditionForViewDto>(
//                totalCount,
//                await tblHSEHazardConditions.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblHSEHazardConditionForViewDto> GetTblHSEHazardConditionForView(int id)
//         {
//            var tblHSEHazardCondition = await _tblHSEHazardConditionRepository.GetAsync(id);

//            var output = new GetTblHSEHazardConditionForViewDto { TblHSEHazardCondition = ObjectMapper.Map<TblHSEHazardConditionDto>(tblHSEHazardCondition) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardConditions_Edit)]
//		 public async Task<GetTblHSEHazardConditionForEditOutput> GetTblHSEHazardConditionForEdit(EntityDto input)
//         {
//            var tblHSEHazardCondition = await _tblHSEHazardConditionRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblHSEHazardConditionForEditOutput {TblHSEHazardCondition = ObjectMapper.Map<CreateOrEditTblHSEHazardConditionDto>(tblHSEHazardCondition)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblHSEHazardConditionDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardConditions_Create)]
//		 protected virtual async Task Create(CreateOrEditTblHSEHazardConditionDto input)
//         {
//            var tblHSEHazardCondition = ObjectMapper.Map<TblHSEHazardCondition>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblHSEHazardCondition.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblHSEHazardConditionRepository.InsertAsync(tblHSEHazardCondition);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardConditions_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblHSEHazardConditionDto input)
//         {
//            var tblHSEHazardCondition = await _tblHSEHazardConditionRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblHSEHazardCondition);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardConditions_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblHSEHazardConditionRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblHSEHazardConditionsToExcel(GetAllTblHSEHazardConditionsForExcelInput input)
//         {
			
//			var filteredTblHSEHazardConditions = _tblHSEHazardConditionRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HazardConditionName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HazardConditionNameFilter),  e => e.HazardConditionName == input.HazardConditionNameFilter);

//			var query = (from o in filteredTblHSEHazardConditions
//                         select new GetTblHSEHazardConditionForViewDto() { 
//							TblHSEHazardCondition = new TblHSEHazardConditionDto
//							{
//                                HazardConditionName = o.HazardConditionName,
//                                Id = o.Id
//							}
//						 });


//            var tblHSEHazardConditionListDtos = await query.ToListAsync();

//            return _tblHSEHazardConditionsExcelExporter.ExportToFile(tblHSEHazardConditionListDtos);
//         }


//    }
//}