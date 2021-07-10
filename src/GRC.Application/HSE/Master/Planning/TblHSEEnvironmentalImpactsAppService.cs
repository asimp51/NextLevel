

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
//	[AbpAuthorize(AppPermissions.Pages_TblHSEEnvironmentalImpacts)]
//    public class TblHSEEnvironmentalImpactsAppService : GRCAppServiceBase, ITblHSEEnvironmentalImpactsAppService
//    {
//		 private readonly IRepository<TblHSEEnvironmentalImpact> _tblHSEEnvironmentalImpactRepository;
//		 private readonly ITblHSEEnvironmentalImpactsExcelExporter _tblHSEEnvironmentalImpactsExcelExporter;
		 

//		  public TblHSEEnvironmentalImpactsAppService(IRepository<TblHSEEnvironmentalImpact> tblHSEEnvironmentalImpactRepository, ITblHSEEnvironmentalImpactsExcelExporter tblHSEEnvironmentalImpactsExcelExporter ) 
//		  {
//			_tblHSEEnvironmentalImpactRepository = tblHSEEnvironmentalImpactRepository;
//			_tblHSEEnvironmentalImpactsExcelExporter = tblHSEEnvironmentalImpactsExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblHSEEnvironmentalImpactForViewDto>> GetAll(GetAllTblHSEEnvironmentalImpactsInput input)
//         {
			
//			var filteredTblHSEEnvironmentalImpacts = _tblHSEEnvironmentalImpactRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EnvironmentalImpactName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.EnvironmentalImpactNameFilter),  e => e.EnvironmentalImpactName == input.EnvironmentalImpactNameFilter);

//			var pagedAndFilteredTblHSEEnvironmentalImpacts = filteredTblHSEEnvironmentalImpacts
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblHSEEnvironmentalImpacts = from o in pagedAndFilteredTblHSEEnvironmentalImpacts
//                         select new GetTblHSEEnvironmentalImpactForViewDto() {
//							TblHSEEnvironmentalImpact = new TblHSEEnvironmentalImpactDto
//							{
//                                EnvironmentalImpactName = o.EnvironmentalImpactName,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblHSEEnvironmentalImpacts.CountAsync();

//            return new PagedResultDto<GetTblHSEEnvironmentalImpactForViewDto>(
//                totalCount,
//                await tblHSEEnvironmentalImpacts.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblHSEEnvironmentalImpactForViewDto> GetTblHSEEnvironmentalImpactForView(int id)
//         {
//            var tblHSEEnvironmentalImpact = await _tblHSEEnvironmentalImpactRepository.GetAsync(id);

//            var output = new GetTblHSEEnvironmentalImpactForViewDto { TblHSEEnvironmentalImpact = ObjectMapper.Map<TblHSEEnvironmentalImpactDto>(tblHSEEnvironmentalImpact) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblHSEEnvironmentalImpacts_Edit)]
//		 public async Task<GetTblHSEEnvironmentalImpactForEditOutput> GetTblHSEEnvironmentalImpactForEdit(EntityDto input)
//         {
//            var tblHSEEnvironmentalImpact = await _tblHSEEnvironmentalImpactRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblHSEEnvironmentalImpactForEditOutput {TblHSEEnvironmentalImpact = ObjectMapper.Map<CreateOrEditTblHSEEnvironmentalImpactDto>(tblHSEEnvironmentalImpact)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblHSEEnvironmentalImpactDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEEnvironmentalImpacts_Create)]
//		 protected virtual async Task Create(CreateOrEditTblHSEEnvironmentalImpactDto input)
//         {
//            var tblHSEEnvironmentalImpact = ObjectMapper.Map<TblHSEEnvironmentalImpact>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblHSEEnvironmentalImpact.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblHSEEnvironmentalImpactRepository.InsertAsync(tblHSEEnvironmentalImpact);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEEnvironmentalImpacts_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblHSEEnvironmentalImpactDto input)
//         {
//            var tblHSEEnvironmentalImpact = await _tblHSEEnvironmentalImpactRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblHSEEnvironmentalImpact);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEEnvironmentalImpacts_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblHSEEnvironmentalImpactRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblHSEEnvironmentalImpactsToExcel(GetAllTblHSEEnvironmentalImpactsForExcelInput input)
//         {
			
//			var filteredTblHSEEnvironmentalImpacts = _tblHSEEnvironmentalImpactRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EnvironmentalImpactName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.EnvironmentalImpactNameFilter),  e => e.EnvironmentalImpactName == input.EnvironmentalImpactNameFilter);

//			var query = (from o in filteredTblHSEEnvironmentalImpacts
//                         select new GetTblHSEEnvironmentalImpactForViewDto() { 
//							TblHSEEnvironmentalImpact = new TblHSEEnvironmentalImpactDto
//							{
//                                EnvironmentalImpactName = o.EnvironmentalImpactName,
//                                Id = o.Id
//							}
//						 });


//            var tblHSEEnvironmentalImpactListDtos = await query.ToListAsync();

//            return _tblHSEEnvironmentalImpactsExcelExporter.ExportToFile(tblHSEEnvironmentalImpactListDtos);
//         }


//    }
//}