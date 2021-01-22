

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.FSMS.Master.PRP.Exporting;
using GRC.FSMS.Master.PRP.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.FSMS.Master.PRP
{
	[AbpAuthorize(AppPermissions.Pages_TblFSPRPCategories)]
    public class TblFSPRPCategoriesAppService : GRCAppServiceBase, ITblFSPRPCategoriesAppService
    {
		 private readonly IRepository<TblFSPRPCategory> _tblFSPRPCategoryRepository;
		 private readonly ITblFSPRPCategoriesExcelExporter _tblFSPRPCategoriesExcelExporter;
		 

		  public TblFSPRPCategoriesAppService(IRepository<TblFSPRPCategory> tblFSPRPCategoryRepository, ITblFSPRPCategoriesExcelExporter tblFSPRPCategoriesExcelExporter ) 
		  {
			_tblFSPRPCategoryRepository = tblFSPRPCategoryRepository;
			_tblFSPRPCategoriesExcelExporter = tblFSPRPCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblFSPRPCategoryForViewDto>> GetAll(GetAllTblFSPRPCategoriesInput input)
         {
			
			var filteredTblFSPRPCategories = _tblFSPRPCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.PRPCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.PRPCategoryNameFilter),  e => e.PRPCategoryName == input.PRPCategoryNameFilter);

			var pagedAndFilteredTblFSPRPCategories = filteredTblFSPRPCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblFSPRPCategories = from o in pagedAndFilteredTblFSPRPCategories
                         select new GetTblFSPRPCategoryForViewDto() {
							TblFSPRPCategory = new TblFSPRPCategoryDto
							{
                                PRPCategoryName = o.PRPCategoryName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblFSPRPCategories.CountAsync();

            return new PagedResultDto<GetTblFSPRPCategoryForViewDto>(
                totalCount,
                await tblFSPRPCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblFSPRPCategoryForViewDto> GetTblFSPRPCategoryForView(int id)
         {
            var tblFSPRPCategory = await _tblFSPRPCategoryRepository.GetAsync(id);

            var output = new GetTblFSPRPCategoryForViewDto { TblFSPRPCategory = ObjectMapper.Map<TblFSPRPCategoryDto>(tblFSPRPCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblFSPRPCategories_Edit)]
		 public async Task<GetTblFSPRPCategoryForEditOutput> GetTblFSPRPCategoryForEdit(EntityDto input)
         {
            var tblFSPRPCategory = await _tblFSPRPCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblFSPRPCategoryForEditOutput {TblFSPRPCategory = ObjectMapper.Map<CreateOrEditTblFSPRPCategoryDto>(tblFSPRPCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblFSPRPCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSPRPCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblFSPRPCategoryDto input)
         {
            var tblFSPRPCategory = ObjectMapper.Map<TblFSPRPCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblFSPRPCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblFSPRPCategoryRepository.InsertAsync(tblFSPRPCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSPRPCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblFSPRPCategoryDto input)
         {
            var tblFSPRPCategory = await _tblFSPRPCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblFSPRPCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblFSPRPCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblFSPRPCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblFSPRPCategoriesToExcel(GetAllTblFSPRPCategoriesForExcelInput input)
         {
			
			var filteredTblFSPRPCategories = _tblFSPRPCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.PRPCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.PRPCategoryNameFilter),  e => e.PRPCategoryName == input.PRPCategoryNameFilter);

			var query = (from o in filteredTblFSPRPCategories
                         select new GetTblFSPRPCategoryForViewDto() { 
							TblFSPRPCategory = new TblFSPRPCategoryDto
							{
                                PRPCategoryName = o.PRPCategoryName,
                                Id = o.Id
							}
						 });


            var tblFSPRPCategoryListDtos = await query.ToListAsync();

            return _tblFSPRPCategoriesExcelExporter.ExportToFile(tblFSPRPCategoryListDtos);
         }


    }
}