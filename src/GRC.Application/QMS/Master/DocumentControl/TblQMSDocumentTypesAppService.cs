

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
//	[AbpAuthorize(AppPermissions.Pages_TblQMSDocumentTypes)]
//    public class TblQMSDocumentTypesAppService : GRCAppServiceBase, ITblQMSDocumentTypesAppService
//    {
//		 private readonly IRepository<TblQMSDocumentType> _tblQMSDocumentTypeRepository;
//		 private readonly ITblQMSDocumentTypesExcelExporter _tblQMSDocumentTypesExcelExporter;
		 

//		  public TblQMSDocumentTypesAppService(IRepository<TblQMSDocumentType> tblQMSDocumentTypeRepository, ITblQMSDocumentTypesExcelExporter tblQMSDocumentTypesExcelExporter ) 
//		  {
//			_tblQMSDocumentTypeRepository = tblQMSDocumentTypeRepository;
//			_tblQMSDocumentTypesExcelExporter = tblQMSDocumentTypesExcelExporter;
			
//		  }

//		 public async Task<PagedResultDto<GetTblQMSDocumentTypeForViewDto>> GetAll(GetAllTblQMSDocumentTypesInput input)
//         {
			
//			var filteredTblQMSDocumentTypes = _tblQMSDocumentTypeRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DocumentTypeName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentTypeNameFilter),  e => e.DocumentTypeName == input.DocumentTypeNameFilter);

//			var pagedAndFilteredTblQMSDocumentTypes = filteredTblQMSDocumentTypes
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblQMSDocumentTypes = from o in pagedAndFilteredTblQMSDocumentTypes
//                         select new GetTblQMSDocumentTypeForViewDto() {
//							TblQMSDocumentType = new TblQMSDocumentTypeDto
//							{
//                                DocumentTypeName = o.DocumentTypeName,
//                                Id = o.Id
//							}
//						};

//            var totalCount = await filteredTblQMSDocumentTypes.CountAsync();

//            return new PagedResultDto<GetTblQMSDocumentTypeForViewDto>(
//                totalCount,
//                await tblQMSDocumentTypes.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblQMSDocumentTypeForViewDto> GetTblQMSDocumentTypeForView(int id)
//         {
//            var tblQMSDocumentType = await _tblQMSDocumentTypeRepository.GetAsync(id);

//            var output = new GetTblQMSDocumentTypeForViewDto { TblQMSDocumentType = ObjectMapper.Map<TblQMSDocumentTypeDto>(tblQMSDocumentType) };
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_TblQMSDocumentTypes_Edit)]
//		 public async Task<GetTblQMSDocumentTypeForEditOutput> GetTblQMSDocumentTypeForEdit(EntityDto input)
//         {
//            var tblQMSDocumentType = await _tblQMSDocumentTypeRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblQMSDocumentTypeForEditOutput {TblQMSDocumentType = ObjectMapper.Map<CreateOrEditTblQMSDocumentTypeDto>(tblQMSDocumentType)};
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblQMSDocumentTypeDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblQMSDocumentTypes_Create)]
//		 protected virtual async Task Create(CreateOrEditTblQMSDocumentTypeDto input)
//         {
//            var tblQMSDocumentType = ObjectMapper.Map<TblQMSDocumentType>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblQMSDocumentType.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblQMSDocumentTypeRepository.InsertAsync(tblQMSDocumentType);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblQMSDocumentTypes_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblQMSDocumentTypeDto input)
//         {
//            var tblQMSDocumentType = await _tblQMSDocumentTypeRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblQMSDocumentType);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_TblQMSDocumentTypes_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblQMSDocumentTypeRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblQMSDocumentTypesToExcel(GetAllTblQMSDocumentTypesForExcelInput input)
//         {
			
//			var filteredTblQMSDocumentTypes = _tblQMSDocumentTypeRepository.GetAll()
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DocumentTypeName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.DocumentTypeNameFilter),  e => e.DocumentTypeName == input.DocumentTypeNameFilter);

//			var query = (from o in filteredTblQMSDocumentTypes
//                         select new GetTblQMSDocumentTypeForViewDto() { 
//							TblQMSDocumentType = new TblQMSDocumentTypeDto
//							{
//                                DocumentTypeName = o.DocumentTypeName,
//                                Id = o.Id
//							}
//						 });


//            var tblQMSDocumentTypeListDtos = await query.ToListAsync();

//            return _tblQMSDocumentTypesExcelExporter.ExportToFile(tblQMSDocumentTypeListDtos);
//         }


//    }
//}