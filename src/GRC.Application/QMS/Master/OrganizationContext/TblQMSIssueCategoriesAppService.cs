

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
	[AbpAuthorize(AppPermissions.Pages_TblQMSIssueCategories)]
    public class TblQMSIssueCategoriesAppService : GRCAppServiceBase, ITblQMSIssueCategoriesAppService
    {
		 private readonly IRepository<TblQMSIssueCategory> _tblQMSIssueCategoryRepository;
		 private readonly ITblQMSIssueCategoriesExcelExporter _tblQMSIssueCategoriesExcelExporter;
		 

		  public TblQMSIssueCategoriesAppService(IRepository<TblQMSIssueCategory> tblQMSIssueCategoryRepository, ITblQMSIssueCategoriesExcelExporter tblQMSIssueCategoriesExcelExporter ) 
		  {
			_tblQMSIssueCategoryRepository = tblQMSIssueCategoryRepository;
			_tblQMSIssueCategoriesExcelExporter = tblQMSIssueCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblQMSIssueCategoryForViewDto>> GetAll(GetAllTblQMSIssueCategoriesInput input)
         {
			
			var filteredTblQMSIssueCategories = _tblQMSIssueCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IssueCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IssueCategoryNameFilter),  e => e.IssueCategoryName == input.IssueCategoryNameFilter);

			var pagedAndFilteredTblQMSIssueCategories = filteredTblQMSIssueCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblQMSIssueCategories = from o in pagedAndFilteredTblQMSIssueCategories
                         select new GetTblQMSIssueCategoryForViewDto() {
							TblQMSIssueCategory = new TblQMSIssueCategoryDto
							{
                                IssueCategoryName = o.IssueCategoryName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblQMSIssueCategories.CountAsync();

            return new PagedResultDto<GetTblQMSIssueCategoryForViewDto>(
                totalCount,
                await tblQMSIssueCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblQMSIssueCategoryForViewDto> GetTblQMSIssueCategoryForView(int id)
         {
            var tblQMSIssueCategory = await _tblQMSIssueCategoryRepository.GetAsync(id);

            var output = new GetTblQMSIssueCategoryForViewDto { TblQMSIssueCategory = ObjectMapper.Map<TblQMSIssueCategoryDto>(tblQMSIssueCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblQMSIssueCategories_Edit)]
		 public async Task<GetTblQMSIssueCategoryForEditOutput> GetTblQMSIssueCategoryForEdit(EntityDto input)
         {
            var tblQMSIssueCategory = await _tblQMSIssueCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblQMSIssueCategoryForEditOutput {TblQMSIssueCategory = ObjectMapper.Map<CreateOrEditTblQMSIssueCategoryDto>(tblQMSIssueCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblQMSIssueCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSIssueCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblQMSIssueCategoryDto input)
         {
            var tblQMSIssueCategory = ObjectMapper.Map<TblQMSIssueCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblQMSIssueCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblQMSIssueCategoryRepository.InsertAsync(tblQMSIssueCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSIssueCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblQMSIssueCategoryDto input)
         {
            var tblQMSIssueCategory = await _tblQMSIssueCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblQMSIssueCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSIssueCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblQMSIssueCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblQMSIssueCategoriesToExcel(GetAllTblQMSIssueCategoriesForExcelInput input)
         {
			
			var filteredTblQMSIssueCategories = _tblQMSIssueCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IssueCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IssueCategoryNameFilter),  e => e.IssueCategoryName == input.IssueCategoryNameFilter);

			var query = (from o in filteredTblQMSIssueCategories
                         select new GetTblQMSIssueCategoryForViewDto() { 
							TblQMSIssueCategory = new TblQMSIssueCategoryDto
							{
                                IssueCategoryName = o.IssueCategoryName,
                                Id = o.Id
							}
						 });


            var tblQMSIssueCategoryListDtos = await query.ToListAsync();

            return _tblQMSIssueCategoriesExcelExporter.ExportToFile(tblQMSIssueCategoryListDtos);
         }


    }
}