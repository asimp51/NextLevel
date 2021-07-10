

//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.HSE.Master.Operations.Exporting;
//using GRC.HSE.Master.Operations.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.HSE.Master.Operations
//{
//	[AbpAuthorize(AppPermissions.Pages_TblHSEWorkPermitStatuses)]
//    public class TblHSEWorkPermitStatusesAppService : GRCAppServiceBase, ITblHSEWorkPermitStatusesAppService
//    {
//		 private readonly IRepository<TblHSEWorkPermitStatus> _tblHSEWorkPermitStatusRepository;
//		 private readonly ITblHSEWorkPermitStatusesExcelExporter _tblHSEWorkPermitStatusesExcelExporter;
		 

//		  public TblHSEWorkPermitStatusesAppService(IRepository<TblHSEWorkPermitStatus> tblHSEWorkPermitStatusRepository, ITblHSEWorkPermitStatusesExcelExporter tblHSEWorkPermitStatusesExcelExporter ) 
//		  {
//			_tblHSEWorkPermitStatusRepository = tblHSEWorkPermitStatusRepository;
//			_tblHSEWorkPermitStatusesExcelExporter = tblHSEWorkPermitStatusesExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblHSEWorkPermitStatusForViewDto>> GetAll(GetAllTblHSEWorkPermitStatusesInput input)
//         {
			
//			var filteredTblHSEWorkPermitStatuses = _tblHSEWorkPermitStatusRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.WorkPermitStatusName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.WorkPermitStatusNameFilter),  e => e.WorkPermitStatusName == input.WorkPermitStatusNameFilter);

//			var pagedAndFilteredTblHSEWorkPermitStatuses = filteredTblHSEWorkPermitStatuses
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblHSEWorkPermitStatuses = from o in pagedAndFilteredTblHSEWorkPermitStatuses
//                         select new GetTblHSEWorkPermitStatusForViewDto() {
//							TblHSEWorkPermitStatus = new TblHSEWorkPermitStatusDto
//							{
//                                WorkPermitStatusName = o.WorkPermitStatusName,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblHSEWorkPermitStatuses.CountAsync();

//            return new PagedResultDto<GetTblHSEWorkPermitStatusForViewDto>(
//                totalCount,
//                await tblHSEWorkPermitStatuses.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblHSEWorkPermitStatusForViewDto> GetTblHSEWorkPermitStatusForView(int id)
//         {
//            var tblHSEWorkPermitStatus = await _tblHSEWorkPermitStatusRepository.GetAsync(id);

//            var output = new GetTblHSEWorkPermitStatusForViewDto { TblHSEWorkPermitStatus = ObjectMapper.Map<TblHSEWorkPermitStatusDto>(tblHSEWorkPermitStatus) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblHSEWorkPermitStatuses_Edit)]
//		 public async Task<GetTblHSEWorkPermitStatusForEditOutput> GetTblHSEWorkPermitStatusForEdit(EntityDto input)
//         {
//            var tblHSEWorkPermitStatus = await _tblHSEWorkPermitStatusRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblHSEWorkPermitStatusForEditOutput {TblHSEWorkPermitStatus = ObjectMapper.Map<CreateOrEditTblHSEWorkPermitStatusDto>(tblHSEWorkPermitStatus)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblHSEWorkPermitStatusDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEWorkPermitStatuses_Create)]
//		 protected virtual async Task Create(CreateOrEditTblHSEWorkPermitStatusDto input)
//         {
//            var tblHSEWorkPermitStatus = ObjectMapper.Map<TblHSEWorkPermitStatus>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblHSEWorkPermitStatus.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblHSEWorkPermitStatusRepository.InsertAsync(tblHSEWorkPermitStatus);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEWorkPermitStatuses_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblHSEWorkPermitStatusDto input)
//         {
//            var tblHSEWorkPermitStatus = await _tblHSEWorkPermitStatusRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblHSEWorkPermitStatus);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblHSEWorkPermitStatuses_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblHSEWorkPermitStatusRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblHSEWorkPermitStatusesToExcel(GetAllTblHSEWorkPermitStatusesForExcelInput input)
//         {
			
//			var filteredTblHSEWorkPermitStatuses = _tblHSEWorkPermitStatusRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.WorkPermitStatusName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.WorkPermitStatusNameFilter),  e => e.WorkPermitStatusName == input.WorkPermitStatusNameFilter);

//			var query = (from o in filteredTblHSEWorkPermitStatuses
//                         select new GetTblHSEWorkPermitStatusForViewDto() { 
//							TblHSEWorkPermitStatus = new TblHSEWorkPermitStatusDto
//							{
//                                WorkPermitStatusName = o.WorkPermitStatusName,
//                                Id = o.Id
//							}
//						 });


//            var tblHSEWorkPermitStatusListDtos = await query.ToListAsync();

//            return _tblHSEWorkPermitStatusesExcelExporter.ExportToFile(tblHSEWorkPermitStatusListDtos);
//         }


//    }
//}