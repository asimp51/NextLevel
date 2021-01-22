

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.HSE.Master.Operations.Exporting;
using GRC.HSE.Master.Operations.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.HSE.Master.Operations
{
	[AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactCategories)]
    public class TblHSEEmergencyContactCategoriesAppService : GRCAppServiceBase, ITblHSEEmergencyContactCategoriesAppService
    {
		 private readonly IRepository<TblHSEEmergencyContactCategory> _tblHSEEmergencyContactCategoryRepository;
		 private readonly ITblHSEEmergencyContactCategoriesExcelExporter _tblHSEEmergencyContactCategoriesExcelExporter;
		 

		  public TblHSEEmergencyContactCategoriesAppService(IRepository<TblHSEEmergencyContactCategory> tblHSEEmergencyContactCategoryRepository, ITblHSEEmergencyContactCategoriesExcelExporter tblHSEEmergencyContactCategoriesExcelExporter ) 
		  {
			_tblHSEEmergencyContactCategoryRepository = tblHSEEmergencyContactCategoryRepository;
			_tblHSEEmergencyContactCategoriesExcelExporter = tblHSEEmergencyContactCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEEmergencyContactCategoryForViewDto>> GetAll(GetAllTblHSEEmergencyContactCategoriesInput input)
         {
			
			var filteredTblHSEEmergencyContactCategories = _tblHSEEmergencyContactCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyContactCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyContactCategoryNameFilter),  e => e.EmergencyContactCategoryName == input.EmergencyContactCategoryNameFilter)
						.WhereIf(input.IsActiveFilter > -1,  e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive) );

			var pagedAndFilteredTblHSEEmergencyContactCategories = filteredTblHSEEmergencyContactCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEEmergencyContactCategories = from o in pagedAndFilteredTblHSEEmergencyContactCategories
                         select new GetTblHSEEmergencyContactCategoryForViewDto() {
							TblHSEEmergencyContactCategory = new TblHSEEmergencyContactCategoryDto
							{
                                EmergencyContactCategoryName = o.EmergencyContactCategoryName,
                                IsActive = o.IsActive,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEEmergencyContactCategories.CountAsync();

            return new PagedResultDto<GetTblHSEEmergencyContactCategoryForViewDto>(
                totalCount,
                await tblHSEEmergencyContactCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEEmergencyContactCategoryForViewDto> GetTblHSEEmergencyContactCategoryForView(int id)
         {
            var tblHSEEmergencyContactCategory = await _tblHSEEmergencyContactCategoryRepository.GetAsync(id);

            var output = new GetTblHSEEmergencyContactCategoryForViewDto { TblHSEEmergencyContactCategory = ObjectMapper.Map<TblHSEEmergencyContactCategoryDto>(tblHSEEmergencyContactCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactCategories_Edit)]
		 public async Task<GetTblHSEEmergencyContactCategoryForEditOutput> GetTblHSEEmergencyContactCategoryForEdit(EntityDto input)
         {
            var tblHSEEmergencyContactCategory = await _tblHSEEmergencyContactCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEEmergencyContactCategoryForEditOutput {TblHSEEmergencyContactCategory = ObjectMapper.Map<CreateOrEditTblHSEEmergencyContactCategoryDto>(tblHSEEmergencyContactCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEEmergencyContactCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEEmergencyContactCategoryDto input)
         {
            var tblHSEEmergencyContactCategory = ObjectMapper.Map<TblHSEEmergencyContactCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEEmergencyContactCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEEmergencyContactCategoryRepository.InsertAsync(tblHSEEmergencyContactCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEEmergencyContactCategoryDto input)
         {
            var tblHSEEmergencyContactCategory = await _tblHSEEmergencyContactCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEEmergencyContactCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmergencyContactCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEEmergencyContactCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEEmergencyContactCategoriesToExcel(GetAllTblHSEEmergencyContactCategoriesForExcelInput input)
         {
			
			var filteredTblHSEEmergencyContactCategories = _tblHSEEmergencyContactCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmergencyContactCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmergencyContactCategoryNameFilter),  e => e.EmergencyContactCategoryName == input.EmergencyContactCategoryNameFilter)
						.WhereIf(input.IsActiveFilter > -1,  e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive) );

			var query = (from o in filteredTblHSEEmergencyContactCategories
                         select new GetTblHSEEmergencyContactCategoryForViewDto() { 
							TblHSEEmergencyContactCategory = new TblHSEEmergencyContactCategoryDto
							{
                                EmergencyContactCategoryName = o.EmergencyContactCategoryName,
                                IsActive = o.IsActive,
                                Id = o.Id
							}
						 });


            var tblHSEEmergencyContactCategoryListDtos = await query.ToListAsync();

            return _tblHSEEmergencyContactCategoriesExcelExporter.ExportToFile(tblHSEEmergencyContactCategoryListDtos);
         }


    }
}