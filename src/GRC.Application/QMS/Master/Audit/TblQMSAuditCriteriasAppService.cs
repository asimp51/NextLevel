//using GRC.LookUps;
//					using System.Collections.Generic;


//using System;
//using System.Linq;
//using System.Linq.Dynamic.Core;
//using Abp.Linq.Extensions;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using Abp.Domain.Repositories;
//using GRC.QMS.Master.Audit.Exporting;
//using GRC.QMS.Master.Audit.Dtos;
//using GRC.Dto;
//using Abp.Application.Services.Dto;
//using GRC.Authorization;
//using Abp.Extensions;
//using Abp.Authorization;
//using Microsoft.EntityFrameworkCore;

//namespace GRC.QMS.Master.Audit
//{
//	[AbpAuthorize(AppPermissions.Pages_Administration_TblQMSAuditCriterias)]
//    public class TblQMSAuditCriteriasAppService : GRCAppServiceBase, ITblQMSAuditCriteriasAppService
//    {
//		 private readonly IRepository<TblQMSAuditCriteria> _tblQMSAuditCriteriaRepository;
//		 private readonly ITblQMSAuditCriteriasExcelExporter _tblQMSAuditCriteriasExcelExporter;
//		 private readonly IRepository<LTAuditType,int> _lookup_ltAuditTypeRepository;
		 

//		  public TblQMSAuditCriteriasAppService(IRepository<TblQMSAuditCriteria> tblQMSAuditCriteriaRepository, ITblQMSAuditCriteriasExcelExporter tblQMSAuditCriteriasExcelExporter , IRepository<LTAuditType, int> lookup_ltAuditTypeRepository) 
//		  {
//			_tblQMSAuditCriteriaRepository = tblQMSAuditCriteriaRepository;
//			_tblQMSAuditCriteriasExcelExporter = tblQMSAuditCriteriasExcelExporter;
//			_lookup_ltAuditTypeRepository = lookup_ltAuditTypeRepository;
		
//		  }

//		 public async Task<PagedResultDto<GetTblQMSAuditCriteriaForViewDto>> GetAll(GetAllTblQMSAuditCriteriasInput input)
//         {
			
//			var filteredTblQMSAuditCriterias = _tblQMSAuditCriteriaRepository.GetAll()
//						.Include( e => e.AuditTypeFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AuditCriteriaName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.AuditCriteriaNameFilter),  e => e.AuditCriteriaName == input.AuditCriteriaNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.LTAuditTypeAuditTypeNameFilter), e => e.AuditTypeFk != null && e.AuditTypeFk.AuditTypeName == input.LTAuditTypeAuditTypeNameFilter);

//			var pagedAndFilteredTblQMSAuditCriterias = filteredTblQMSAuditCriterias
//                .OrderBy(input.Sorting ?? "id asc")
//                .PageBy(input);

//			var tblQMSAuditCriterias = from o in pagedAndFilteredTblQMSAuditCriterias
//                         join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.AuditTypeId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         select new GetTblQMSAuditCriteriaForViewDto() {
//							TblQMSAuditCriteria = new TblQMSAuditCriteriaDto
//							{
//                                AuditCriteriaName = o.AuditCriteriaName,
//                                Id = o.Id
//							},
//                         	LTAuditTypeAuditTypeName = s1 == null || s1.AuditTypeName == null ? "" : s1.AuditTypeName.ToString()
//						};

//            var totalCount = await filteredTblQMSAuditCriterias.CountAsync();

//            return new PagedResultDto<GetTblQMSAuditCriteriaForViewDto>(
//                totalCount,
//                await tblQMSAuditCriterias.ToListAsync()
//            );
//         }
		 
//		 public async Task<GetTblQMSAuditCriteriaForViewDto> GetTblQMSAuditCriteriaForView(int id)
//         {
//            var tblQMSAuditCriteria = await _tblQMSAuditCriteriaRepository.GetAsync(id);

//            var output = new GetTblQMSAuditCriteriaForViewDto { TblQMSAuditCriteria = ObjectMapper.Map<TblQMSAuditCriteriaDto>(tblQMSAuditCriteria) };

//		    if (output.TblQMSAuditCriteria.AuditTypeId != null)
//            {
//                var _lookupLTAuditType = await _lookup_ltAuditTypeRepository.FirstOrDefaultAsync((int)output.TblQMSAuditCriteria.AuditTypeId);
//                output.LTAuditTypeAuditTypeName = _lookupLTAuditType?.AuditTypeName?.ToString();
//            }
			
//            return output;
//         }
		 
//		 [AbpAuthorize(AppPermissions.Pages_Administration_TblQMSAuditCriterias_Edit)]
//		 public async Task<GetTblQMSAuditCriteriaForEditOutput> GetTblQMSAuditCriteriaForEdit(EntityDto input)
//         {
//            var tblQMSAuditCriteria = await _tblQMSAuditCriteriaRepository.FirstOrDefaultAsync(input.Id);
           
//		    var output = new GetTblQMSAuditCriteriaForEditOutput {TblQMSAuditCriteria = ObjectMapper.Map<CreateOrEditTblQMSAuditCriteriaDto>(tblQMSAuditCriteria)};

//		    if (output.TblQMSAuditCriteria.AuditTypeId != null)
//            {
//                var _lookupLTAuditType = await _lookup_ltAuditTypeRepository.FirstOrDefaultAsync((int)output.TblQMSAuditCriteria.AuditTypeId);
//                output.LTAuditTypeAuditTypeName = _lookupLTAuditType?.AuditTypeName?.ToString();
//            }
			
//            return output;
//         }

//		 public async Task CreateOrEdit(CreateOrEditTblQMSAuditCriteriaDto input)
//         {
//            if(input.Id == null){
//				await Create(input);
//			}
//			else{
//				await Update(input);
//			}
//         }

//		 [AbpAuthorize(AppPermissions.Pages_Administration_TblQMSAuditCriterias_Create)]
//		 protected virtual async Task Create(CreateOrEditTblQMSAuditCriteriaDto input)
//         {
//            var tblQMSAuditCriteria = ObjectMapper.Map<TblQMSAuditCriteria>(input);

			
//			if (AbpSession.TenantId != null)
//			{
//				tblQMSAuditCriteria.TenantId = (int?) AbpSession.TenantId;
//			}
		

//            await _tblQMSAuditCriteriaRepository.InsertAsync(tblQMSAuditCriteria);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_Administration_TblQMSAuditCriterias_Edit)]
//		 protected virtual async Task Update(CreateOrEditTblQMSAuditCriteriaDto input)
//         {
//            var tblQMSAuditCriteria = await _tblQMSAuditCriteriaRepository.FirstOrDefaultAsync((int)input.Id);
//             ObjectMapper.Map(input, tblQMSAuditCriteria);
//         }

//		 [AbpAuthorize(AppPermissions.Pages_Administration_TblQMSAuditCriterias_Delete)]
//         public async Task Delete(EntityDto input)
//         {
//            await _tblQMSAuditCriteriaRepository.DeleteAsync(input.Id);
//         } 

//		public async Task<FileDto> GetTblQMSAuditCriteriasToExcel(GetAllTblQMSAuditCriteriasForExcelInput input)
//         {
			
//			var filteredTblQMSAuditCriterias = _tblQMSAuditCriteriaRepository.GetAll()
//						.Include( e => e.AuditTypeFk)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AuditCriteriaName.Contains(input.Filter))
//						.WhereIf(!string.IsNullOrWhiteSpace(input.AuditCriteriaNameFilter),  e => e.AuditCriteriaName == input.AuditCriteriaNameFilter)
//						.WhereIf(!string.IsNullOrWhiteSpace(input.LTAuditTypeAuditTypeNameFilter), e => e.AuditTypeFk != null && e.AuditTypeFk.AuditTypeName == input.LTAuditTypeAuditTypeNameFilter);

//			var query = (from o in filteredTblQMSAuditCriterias
//                         join o1 in _lookup_ltAuditTypeRepository.GetAll() on o.AuditTypeId equals o1.Id into j1
//                         from s1 in j1.DefaultIfEmpty()
                         
//                         select new GetTblQMSAuditCriteriaForViewDto() { 
//							TblQMSAuditCriteria = new TblQMSAuditCriteriaDto
//							{
//                                AuditCriteriaName = o.AuditCriteriaName,
//                                Id = o.Id
//							},
//                         	LTAuditTypeAuditTypeName = s1 == null || s1.AuditTypeName == null ? "" : s1.AuditTypeName.ToString()
//						 });


//            var tblQMSAuditCriteriaListDtos = await query.ToListAsync();

//            return _tblQMSAuditCriteriasExcelExporter.ExportToFile(tblQMSAuditCriteriaListDtos);
//         }


//			[AbpAuthorize(AppPermissions.Pages_Administration_TblQMSAuditCriterias)]
//			public async Task<List<TblQMSAuditCriteriaLTAuditTypeLookupTableDto>> GetAllLTAuditTypeForTableDropdown()
//			{
//				return await _lookup_ltAuditTypeRepository.GetAll()
//					.Select(ltAuditType => new TblQMSAuditCriteriaLTAuditTypeLookupTableDto
//					{
//						Id = ltAuditType.Id,
//						DisplayName = ltAuditType == null || ltAuditType.AuditTypeName == null ? "" : ltAuditType.AuditTypeName.ToString()
//					}).ToListAsync();
//			}
							
//    }
//}