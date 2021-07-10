

//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.QMS.Master.DocumentControl.Exporting;
//using GRC.QMS.Master.DocumentControl.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.QMS.Master.DocumentControl
//{
//	[AbpAuthorize(AppPermissions.Pages_TblQMSDisposalMethods)]
//    public class TblQMSDisposalMethodsAppService : GRCAppServiceBase, ITblQMSDisposalMethodsAppService
//    {
//		 private readonly IRepository<TblQMSDisposalMethod> _tblQMSDisposalMethodRepository;
//		 private readonly ITblQMSDisposalMethodsExcelExporter _tblQMSDisposalMethodsExcelExporter;
		 

//		  public TblQMSDisposalMethodsAppService(IRepository<TblQMSDisposalMethod> tblQMSDisposalMethodRepository, ITblQMSDisposalMethodsExcelExporter tblQMSDisposalMethodsExcelExporter ) 
//		  {
//			_tblQMSDisposalMethodRepository = tblQMSDisposalMethodRepository;
//			_tblQMSDisposalMethodsExcelExporter = tblQMSDisposalMethodsExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblQMSDisposalMethodForViewDto>> GetAll(GetAllTblQMSDisposalMethodsInput input)
//         {
			
//			var filteredTblQMSDisposalMethods = _tblQMSDisposalMethodRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DisposalMethodName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.DisposalMethodNameFilter),  e => e.DisposalMethodName == input.DisposalMethodNameFilter);

//			var pagedAndFilteredTblQMSDisposalMethods = filteredTblQMSDisposalMethods
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblQMSDisposalMethods = from o in pagedAndFilteredTblQMSDisposalMethods
//                         select new GetTblQMSDisposalMethodForViewDto() {
//							TblQMSDisposalMethod = new TblQMSDisposalMethodDto
//							{
//                                DisposalMethodName = o.DisposalMethodName,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblQMSDisposalMethods.CountAsync();

//            return new PagedResultDto<GetTblQMSDisposalMethodForViewDto>(
//                totalCount,
//                await tblQMSDisposalMethods.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblQMSDisposalMethodForViewDto> GetTblQMSDisposalMethodForView(int id)
//         {
//            var tblQMSDisposalMethod = await _tblQMSDisposalMethodRepository.GetAsync(id);

//            var output = new GetTblQMSDisposalMethodForViewDto { TblQMSDisposalMethod = ObjectMapper.Map<TblQMSDisposalMethodDto>(tblQMSDisposalMethod) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblQMSDisposalMethods_Edit)]
//		 public async Task<GetTblQMSDisposalMethodForEditOutput> GetTblQMSDisposalMethodForEdit(EntityDto input)
//         {
//            var tblQMSDisposalMethod = await _tblQMSDisposalMethodRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblQMSDisposalMethodForEditOutput {TblQMSDisposalMethod = ObjectMapper.Map<CreateOrEditTblQMSDisposalMethodDto>(tblQMSDisposalMethod)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblQMSDisposalMethodDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblQMSDisposalMethods_Create)]
//		 protected virtual async Task Create(CreateOrEditTblQMSDisposalMethodDto input)
//         {
//            var tblQMSDisposalMethod = ObjectMapper.Map<TblQMSDisposalMethod>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblQMSDisposalMethod.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblQMSDisposalMethodRepository.InsertAsync(tblQMSDisposalMethod);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblQMSDisposalMethods_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblQMSDisposalMethodDto input)
//         {
//            var tblQMSDisposalMethod = await _tblQMSDisposalMethodRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblQMSDisposalMethod);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblQMSDisposalMethods_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblQMSDisposalMethodRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblQMSDisposalMethodsToExcel(GetAllTblQMSDisposalMethodsForExcelInput input)
//         {
			
//			var filteredTblQMSDisposalMethods = _tblQMSDisposalMethodRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DisposalMethodName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.DisposalMethodNameFilter),  e => e.DisposalMethodName == input.DisposalMethodNameFilter);

//			var query = (from o in filteredTblQMSDisposalMethods
//                         select new GetTblQMSDisposalMethodForViewDto() { 
//							TblQMSDisposalMethod = new TblQMSDisposalMethodDto
//							{
//                                DisposalMethodName = o.DisposalMethodName,
//                                Id = o.Id
//							}
//						 });


//            var tblQMSDisposalMethodListDtos = await query.ToListAsync();

//            return _tblQMSDisposalMethodsExcelExporter.ExportToFile(tblQMSDisposalMethodListDtos);
//         }


//    }
//}