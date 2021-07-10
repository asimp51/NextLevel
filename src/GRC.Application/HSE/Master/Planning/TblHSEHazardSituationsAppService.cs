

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
//	[AbpAuthorize(AppPermissions.Pages_TblHSEHazardSituations)]
//    public class TblHSEHazardSituationsAppService : GRCAppServiceBase, ITblHSEHazardSituationsAppService
//    {
//		 private readonly IRepository<TblHSEHazardSituation> _tblHSEHazardSituationRepository;
//		 private readonly ITblHSEHazardSituationsExcelExporter _tblHSEHazardSituationsExcelExporter;
		 

//		  public TblHSEHazardSituationsAppService(IRepository<TblHSEHazardSituation> tblHSEHazardSituationRepository, ITblHSEHazardSituationsExcelExporter tblHSEHazardSituationsExcelExporter ) 
//		  {
//			_tblHSEHazardSituationRepository = tblHSEHazardSituationRepository;
//			_tblHSEHazardSituationsExcelExporter = tblHSEHazardSituationsExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblHSEHazardSituationForViewDto>> GetAll(GetAllTblHSEHazardSituationsInput input)
//         {
			
//			var filteredTblHSEHazardSituations = _tblHSEHazardSituationRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HazardSituationName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HazardSituationNameFilter),  e => e.HazardSituationName == input.HazardSituationNameFilter);

//			var pagedAndFilteredTblHSEHazardSituations = filteredTblHSEHazardSituations
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblHSEHazardSituations = from o in pagedAndFilteredTblHSEHazardSituations
//                         select new GetTblHSEHazardSituationForViewDto() {
//							TblHSEHazardSituation = new TblHSEHazardSituationDto
//							{
//                                HazardSituationName = o.HazardSituationName,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblHSEHazardSituations.CountAsync();

//            return new PagedResultDto<GetTblHSEHazardSituationForViewDto>(
//                totalCount,
//                await tblHSEHazardSituations.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblHSEHazardSituationForViewDto> GetTblHSEHazardSituationForView(int id)
//         {
//            var tblHSEHazardSituation = await _tblHSEHazardSituationRepository.GetAsync(id);

//            var output = new GetTblHSEHazardSituationForViewDto { TblHSEHazardSituation = ObjectMapper.Map<TblHSEHazardSituationDto>(tblHSEHazardSituation) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSituations_Edit)]
//		 public async Task<GetTblHSEHazardSituationForEditOutput> GetTblHSEHazardSituationForEdit(EntityDto input)
//         {
//            var tblHSEHazardSituation = await _tblHSEHazardSituationRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblHSEHazardSituationForEditOutput {TblHSEHazardSituation = ObjectMapper.Map<CreateOrEditTblHSEHazardSituationDto>(tblHSEHazardSituation)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblHSEHazardSituationDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSituations_Create)]
//		 protected virtual async Task Create(CreateOrEditTblHSEHazardSituationDto input)
//         {
//            var tblHSEHazardSituation = ObjectMapper.Map<TblHSEHazardSituation>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblHSEHazardSituation.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblHSEHazardSituationRepository.InsertAsync(tblHSEHazardSituation);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSituations_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblHSEHazardSituationDto input)
//         {
//            var tblHSEHazardSituation = await _tblHSEHazardSituationRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblHSEHazardSituation);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHazardSituations_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblHSEHazardSituationRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblHSEHazardSituationsToExcel(GetAllTblHSEHazardSituationsForExcelInput input)
//         {
			
//			var filteredTblHSEHazardSituations = _tblHSEHazardSituationRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HazardSituationName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HazardSituationNameFilter),  e => e.HazardSituationName == input.HazardSituationNameFilter);

//			var query = (from o in filteredTblHSEHazardSituations
//                         select new GetTblHSEHazardSituationForViewDto() { 
//							TblHSEHazardSituation = new TblHSEHazardSituationDto
//							{
//                                HazardSituationName = o.HazardSituationName,
//                                Id = o.Id
//							}
//						 });


//            var tblHSEHazardSituationListDtos = await query.ToListAsync();

//            return _tblHSEHazardSituationsExcelExporter.ExportToFile(tblHSEHazardSituationListDtos);
//         }


//    }
//}