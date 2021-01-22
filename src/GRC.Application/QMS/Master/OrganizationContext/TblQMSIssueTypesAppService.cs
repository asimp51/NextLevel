

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.Master.OrganizationContext.Exporting;
using GRC.QMS.Master.OrganizationContext.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.QMS.Master.OrganizationContext
{
	[AbpAuthorize(AppPermissions.Pages_TblQMSIssueTypes)]
    public class TblQMSIssueTypesAppService : GRCAppServiceBase, ITblQMSIssueTypesAppService
    {
		 private readonly IRepository<TblQMSIssueType> _tblQMSIssueTypeRepository;
		 private readonly ITblQMSIssueTypesExcelExporter _tblQMSIssueTypesExcelExporter;
		 

		  public TblQMSIssueTypesAppService(IRepository<TblQMSIssueType> tblQMSIssueTypeRepository, ITblQMSIssueTypesExcelExporter tblQMSIssueTypesExcelExporter ) 
		  {
			_tblQMSIssueTypeRepository = tblQMSIssueTypeRepository;
			_tblQMSIssueTypesExcelExporter = tblQMSIssueTypesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblQMSIssueTypeForViewDto>> GetAll(GetAllTblQMSIssueTypesInput input)
         {
			
			var filteredTblQMSIssueTypes = _tblQMSIssueTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IssueTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IssueTypeNameFilter),  e => e.IssueTypeName == input.IssueTypeNameFilter);

			var pagedAndFilteredTblQMSIssueTypes = filteredTblQMSIssueTypes
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblQMSIssueTypes = from o in pagedAndFilteredTblQMSIssueTypes
                         select new GetTblQMSIssueTypeForViewDto() {
							TblQMSIssueType = new TblQMSIssueTypeDto
							{
                                IssueTypeName = o.IssueTypeName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblQMSIssueTypes.CountAsync();

            return new PagedResultDto<GetTblQMSIssueTypeForViewDto>(
                totalCount,
                await tblQMSIssueTypes.ToListAsync()
            );
         }
		 
		 public async Task<GetTblQMSIssueTypeForViewDto> GetTblQMSIssueTypeForView(int id)
         {
            var tblQMSIssueType = await _tblQMSIssueTypeRepository.GetAsync(id);

            var output = new GetTblQMSIssueTypeForViewDto { TblQMSIssueType = ObjectMapper.Map<TblQMSIssueTypeDto>(tblQMSIssueType) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblQMSIssueTypes_Edit)]
		 public async Task<GetTblQMSIssueTypeForEditOutput> GetTblQMSIssueTypeForEdit(EntityDto input)
         {
            var tblQMSIssueType = await _tblQMSIssueTypeRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblQMSIssueTypeForEditOutput {TblQMSIssueType = ObjectMapper.Map<CreateOrEditTblQMSIssueTypeDto>(tblQMSIssueType)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblQMSIssueTypeDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSIssueTypes_Create)]
		 protected virtual async Task Create(CreateOrEditTblQMSIssueTypeDto input)
         {
            var tblQMSIssueType = ObjectMapper.Map<TblQMSIssueType>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblQMSIssueType.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblQMSIssueTypeRepository.InsertAsync(tblQMSIssueType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSIssueTypes_Edit)]
		 protected virtual async Task Update(CreateOrEditTblQMSIssueTypeDto input)
         {
            var tblQMSIssueType = await _tblQMSIssueTypeRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblQMSIssueType);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSIssueTypes_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblQMSIssueTypeRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblQMSIssueTypesToExcel(GetAllTblQMSIssueTypesForExcelInput input)
         {
			
			var filteredTblQMSIssueTypes = _tblQMSIssueTypeRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IssueTypeName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IssueTypeNameFilter),  e => e.IssueTypeName == input.IssueTypeNameFilter);

			var query = (from o in filteredTblQMSIssueTypes
                         select new GetTblQMSIssueTypeForViewDto() { 
							TblQMSIssueType = new TblQMSIssueTypeDto
							{
                                IssueTypeName = o.IssueTypeName,
                                Id = o.Id
							}
						 });


            var tblQMSIssueTypeListDtos = await query.ToListAsync();

            return _tblQMSIssueTypesExcelExporter.ExportToFile(tblQMSIssueTypeListDtos);
         }


    }
}