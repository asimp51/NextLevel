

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
//	[AbpAuthorize(AppPermissions.Pages_TblHSEHazardSources)]
//    public class TblHSEHazardSourcesAppService : GRCAppServiceBase, ITblHSEHazardSourcesAppService
//    {
//		 private readonly IRepository<TblHSEHazardSource> _tblHSEHazardSourceRepository;
//		 private readonly ITblHSEHazardSourcesExcelExporter _tblHSEHazardSourcesExcelExporter;
		 

//		  public TblHSEHazardSourcesAppService(IRepository<TblHSEHazardSource> tblHSEHazardSourceRepository, ITblHSEHazardSourcesExcelExporter tblHSEHazardSourcesExcelExporter ) 
//		  {
//			_tblHSEHazardSourceRepository = tblHSEHazardSourceRepository;
//			_tblHSEHazardSourcesExcelExporter = tblHSEHazardSourcesExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblHSEHazardSourceForViewDto>> GetAll(GetAllTblHSEHazardSourcesInput input)
//         {
			
//			var filteredTblHSEHazardSources = _tblHSEHazardSourceRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HazardSourceName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HazardSourceNameFilter),  e => e.HazardSourceName == input.HazardSourceNameFilter);

//			var pagedAndFilteredTblHSEHazardSources = filteredTblHSEHazardSources
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblHSEHazardSources = from o in pagedAndFilteredTblHSEHazardSources
//                         select new GetTblHSEHazardSourceForViewDto() {
//							TblHSEHazardSource = new TblHSEHazardSourceDto
//							{
//                                HazardSourceName = o.HazardSourceName,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblHSEHazardSources.CountAsync();

//            return new PagedResultDto<GetTblHSEHazardSourceForViewDto>(
//                totalCount,
//                await tblHSEHazardSources.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblHSEHazardSourceForViewDto> GetTblHSEHazardSourceForView(int id)
//         {
//            var tblHSEHazardSource = await _tblHSEHazardSourceRepository.GetAsync(id);

//            var output = new GetTblHSEHazardSourceForViewDto { TblHSEHazardSource = ObjectMapper.Map<TblHSEHazardSourceDto>(tblHSEHazardSource) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSources_Edit)]
//		 public async Task<GetTblHSEHazardSourceForEditOutput> GetTblHSEHazardSourceForEdit(EntityDto input)
//         {
//            var tblHSEHazardSource = await _tblHSEHazardSourceRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblHSEHazardSourceForEditOutput {TblHSEHazardSource = ObjectMapper.Map<CreateOrEditTblHSEHazardSourceDto>(tblHSEHazardSource)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblHSEHazardSourceDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSources_Create)]
//		 protected virtual async Task Create(CreateOrEditTblHSEHazardSourceDto input)
//         {
//            var tblHSEHazardSource = ObjectMapper.Map<TblHSEHazardSource>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblHSEHazardSource.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblHSEHazardSourceRepository.InsertAsync(tblHSEHazardSource);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSources_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblHSEHazardSourceDto input)
//         {
//            var tblHSEHazardSource = await _tblHSEHazardSourceRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblHSEHazardSource);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSources_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblHSEHazardSourceRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblHSEHazardSourcesToExcel(GetAllTblHSEHazardSourcesForExcelInput input)
//         {
			
//			var filteredTblHSEHazardSources = _tblHSEHazardSourceRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HazardSourceName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HazardSourceNameFilter),  e => e.HazardSourceName == input.HazardSourceNameFilter);

//			var query = (from o in filteredTblHSEHazardSources
//                         select new GetTblHSEHazardSourceForViewDto() { 
//							TblHSEHazardSource = new TblHSEHazardSourceDto
//							{
//                                HazardSourceName = o.HazardSourceName,
//                                Id = o.Id
//							}
//						 });


//            var tblHSEHazardSourceListDtos = await query.ToListAsync();

//            return _tblHSEHazardSourcesExcelExporter.ExportToFile(tblHSEHazardSourceListDtos);
//         }


//    }
//}