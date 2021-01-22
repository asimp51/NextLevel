

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.Master.Audit.Exporting;
using GRC.QMS.Master.Audit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.QMS.Master.Audit
{
	[AbpAuthorize(AppPermissions.Pages_Administration_TblQMSAuditTypes)]
    public class TblQMSAuditTypesAppService : GRCAppServiceBase, ITblQMSAuditTypesAppService
    {
		 private readonly IRepository<TblQMSAuditType> _tblQMSAuditTypeRepository;
		 private readonly ITblQMSAuditTypesExcelExporter _tblQMSAuditTypesExcelExporter;
		 

		  public TblQMSAuditTypesAppService(IRepository<TblQMSAuditType> tblQMSAuditTypeRepository, ITblQMSAuditTypesExcelExporter tblQMSAuditTypesExcelExporter ) 
		  {
			_tblQMSAuditTypeRepository = tblQMSAuditTypeRepository;
			_tblQMSAuditTypesExcelExporter = tblQMSAuditTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblQMSAuditTypeForViewDto>> GetAll(GetAllTblQMSAuditTypesInput input)
         {
			
			var filteredTblQMSAuditTypes = _tblQMSAuditTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AuditTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AuditTypeNameFilter),  e => e.AuditTypeName == input.AuditTypeNameFilter);

			var pagedAndFilteredTblQMSAuditTypes = filteredTblQMSAuditTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblQMSAuditTypes = from o in pagedAndFilteredTblQMSAuditTypes
                         select new GetTblQMSAuditTypeForViewDto() {
							TblQMSAuditType = new TblQMSAuditTypeDto
							{
                                AuditTypeName = o.AuditTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblQMSAuditTypes.CountAsync();

            return new PagedResultDto<GetTblQMSAuditTypeForViewDto>(
                totalCount,
                await tblQMSAuditTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblQMSAuditTypeForViewDto> GetTblQMSAuditTypeForView(int id)
         {
            var tblQMSAuditType = await _tblQMSAuditTypeRepository.GetAsync(id);

            var output = new GetTblQMSAuditTypeForViewDto { TblQMSAuditType = ObjectMapper.Map<TblQMSAuditTypeDto>(tblQMSAuditType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Administration_TblQMSAuditTypes_Edit)]
		 public async Task<GetTblQMSAuditTypeForEditOutput> GetTblQMSAuditTypeForEdit(EntityDto input)
         {
            var tblQMSAuditType = await _tblQMSAuditTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblQMSAuditTypeForEditOutput {TblQMSAuditType = ObjectMapper.Map<CreateOrEditTblQMSAuditTypeDto>(tblQMSAuditType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblQMSAuditTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_TblQMSAuditTypes_Create)]
		 protected virtual async Task Create(CreateOrEditTblQMSAuditTypeDto input)
         {
            var tblQMSAuditType = ObjectMapper.Map<TblQMSAuditType>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblQMSAuditType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblQMSAuditTypeRepository.InsertAsync(tblQMSAuditType);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_TblQMSAuditTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblQMSAuditTypeDto input)
         {
            var tblQMSAuditType = await _tblQMSAuditTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblQMSAuditType);
         }

		 [AbpAuthorize(AppPermissions.Pages_Administration_TblQMSAuditTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblQMSAuditTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblQMSAuditTypesToExcel(GetAllTblQMSAuditTypesForExcelInput input)
         {
			
			var filteredTblQMSAuditTypes = _tblQMSAuditTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.AuditTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.AuditTypeNameFilter),  e => e.AuditTypeName == input.AuditTypeNameFilter);

			var query = (from o in filteredTblQMSAuditTypes
                         select new GetTblQMSAuditTypeForViewDto() { 
							TblQMSAuditType = new TblQMSAuditTypeDto
							{
                                AuditTypeName = o.AuditTypeName,
                                Id = o.Id
							}
						 });


            var tblQMSAuditTypeListDtos = await query.ToListAsync();

            return _tblQMSAuditTypesExcelExporter.ExportToFile(tblQMSAuditTypeListDtos);
         }


    }
}