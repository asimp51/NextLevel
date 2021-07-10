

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
//	[AbpAuthorize(AppPermissions.Pages_TblHSEHealthRisks)]
//    public class TblHSEHealthRisksAppService : GRCAppServiceBase, ITblHSEHealthRisksAppService
//    {
//		 private readonly IRepository<TblHSEHealthRisk> _tblHSEHealthRiskRepository;
//		 private readonly ITblHSEHealthRisksExcelExporter _tblHSEHealthRisksExcelExporter;
		 

//		  public TblHSEHealthRisksAppService(IRepository<TblHSEHealthRisk> tblHSEHealthRiskRepository, ITblHSEHealthRisksExcelExporter tblHSEHealthRisksExcelExporter ) 
//		  {
//			_tblHSEHealthRiskRepository = tblHSEHealthRiskRepository;
//			_tblHSEHealthRisksExcelExporter = tblHSEHealthRisksExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblHSEHealthRiskForViewDto>> GetAll(GetAllTblHSEHealthRisksInput input)
//         {
			
//			var filteredTblHSEHealthRisks = _tblHSEHealthRiskRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HealthRisk.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HealthRiskFilter),  e => e.HealthRisk == input.HealthRiskFilter);

//			var pagedAndFilteredTblHSEHealthRisks = filteredTblHSEHealthRisks
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblHSEHealthRisks = from o in pagedAndFilteredTblHSEHealthRisks
//                         select new GetTblHSEHealthRiskForViewDto() {
//							TblHSEHealthRisk = new TblHSEHealthRiskDto
//							{
//                                HealthRisk = o.HealthRisk,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblHSEHealthRisks.CountAsync();

//            return new PagedResultDto<GetTblHSEHealthRiskForViewDto>(
//                totalCount,
//                await tblHSEHealthRisks.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblHSEHealthRiskForViewDto> GetTblHSEHealthRiskForView(int id)
//         {
//            var tblHSEHealthRisk = await _tblHSEHealthRiskRepository.GetAsync(id);

//            var output = new GetTblHSEHealthRiskForViewDto { TblHSEHealthRisk = ObjectMapper.Map<TblHSEHealthRiskDto>(tblHSEHealthRisk) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHealthRisks_Edit)]
//		 public async Task<GetTblHSEHealthRiskForEditOutput> GetTblHSEHealthRiskForEdit(EntityDto input)
//         {
//            var tblHSEHealthRisk = await _tblHSEHealthRiskRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblHSEHealthRiskForEditOutput {TblHSEHealthRisk = ObjectMapper.Map<CreateOrEditTblHSEHealthRiskDto>(tblHSEHealthRisk)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblHSEHealthRiskDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHealthRisks_Create)]
//		 protected virtual async Task Create(CreateOrEditTblHSEHealthRiskDto input)
//         {
//            var tblHSEHealthRisk = ObjectMapper.Map<TblHSEHealthRisk>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblHSEHealthRisk.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblHSEHealthRiskRepository.InsertAsync(tblHSEHealthRisk);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHealthRisks_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblHSEHealthRiskDto input)
//         {
//            var tblHSEHealthRisk = await _tblHSEHealthRiskRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblHSEHealthRisk);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEHealthRisks_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblHSEHealthRiskRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblHSEHealthRisksToExcel(GetAllTblHSEHealthRisksForExcelInput input)
//         {
			
//			var filteredTblHSEHealthRisks = _tblHSEHealthRiskRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.HealthRisk.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.HealthRiskFilter),  e => e.HealthRisk == input.HealthRiskFilter);

//			var query = (from o in filteredTblHSEHealthRisks
//                         select new GetTblHSEHealthRiskForViewDto() { 
//							TblHSEHealthRisk = new TblHSEHealthRiskDto
//							{
//                                HealthRisk = o.HealthRisk,
//                                Id = o.Id
//							}
//						 });


//            var tblHSEHealthRiskListDtos = await query.ToListAsync();

//            return _tblHSEHealthRisksExcelExporter.ExportToFile(tblHSEHealthRiskListDtos);
//         }


//    }
//}