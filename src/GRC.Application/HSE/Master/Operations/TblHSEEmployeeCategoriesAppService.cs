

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
	[AbpAuthorize(AppPermissions.Pages_TblHSEEmployeeCategories)]
    public class TblHSEEmployeeCategoriesAppService : GRCAppServiceBase, ITblHSEEmployeeCategoriesAppService
    {
		 private readonly IRepository<TblHSEEmployeeCategory> _tblHSEEmployeeCategoryRepository;
		 private readonly ITblHSEEmployeeCategoriesExcelExporter _tblHSEEmployeeCategoriesExcelExporter;
		 

		  public TblHSEEmployeeCategoriesAppService(IRepository<TblHSEEmployeeCategory> tblHSEEmployeeCategoryRepository, ITblHSEEmployeeCategoriesExcelExporter tblHSEEmployeeCategoriesExcelExporter ) 
		  {
			_tblHSEEmployeeCategoryRepository = tblHSEEmployeeCategoryRepository;
			_tblHSEEmployeeCategoriesExcelExporter = tblHSEEmployeeCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblHSEEmployeeCategoryForViewDto>> GetAll(GetAllTblHSEEmployeeCategoriesInput input)
         {
			
			var filteredTblHSEEmployeeCategories = _tblHSEEmployeeCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmployeeCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmployeeCategoryNameFilter),  e => e.EmployeeCategoryName == input.EmployeeCategoryNameFilter);

			var pagedAndFilteredTblHSEEmployeeCategories = filteredTblHSEEmployeeCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblHSEEmployeeCategories = from o in pagedAndFilteredTblHSEEmployeeCategories
                         select new GetTblHSEEmployeeCategoryForViewDto() {
							TblHSEEmployeeCategory = new TblHSEEmployeeCategoryDto
							{
                                EmployeeCategoryName = o.EmployeeCategoryName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblHSEEmployeeCategories.CountAsync();

            return new PagedResultDto<GetTblHSEEmployeeCategoryForViewDto>(
                totalCount,
                await tblHSEEmployeeCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblHSEEmployeeCategoryForViewDto> GetTblHSEEmployeeCategoryForView(int id)
         {
            var tblHSEEmployeeCategory = await _tblHSEEmployeeCategoryRepository.GetAsync(id);

            var output = new GetTblHSEEmployeeCategoryForViewDto { TblHSEEmployeeCategory = ObjectMapper.Map<TblHSEEmployeeCategoryDto>(tblHSEEmployeeCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmployeeCategories_Edit)]
		 public async Task<GetTblHSEEmployeeCategoryForEditOutput> GetTblHSEEmployeeCategoryForEdit(EntityDto input)
         {
            var tblHSEEmployeeCategory = await _tblHSEEmployeeCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblHSEEmployeeCategoryForEditOutput {TblHSEEmployeeCategory = ObjectMapper.Map<CreateOrEditTblHSEEmployeeCategoryDto>(tblHSEEmployeeCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblHSEEmployeeCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmployeeCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblHSEEmployeeCategoryDto input)
         {
            var tblHSEEmployeeCategory = ObjectMapper.Map<TblHSEEmployeeCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblHSEEmployeeCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblHSEEmployeeCategoryRepository.InsertAsync(tblHSEEmployeeCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmployeeCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblHSEEmployeeCategoryDto input)
         {
            var tblHSEEmployeeCategory = await _tblHSEEmployeeCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblHSEEmployeeCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblHSEEmployeeCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblHSEEmployeeCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblHSEEmployeeCategoriesToExcel(GetAllTblHSEEmployeeCategoriesForExcelInput input)
         {
			
			var filteredTblHSEEmployeeCategories = _tblHSEEmployeeCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.EmployeeCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.EmployeeCategoryNameFilter),  e => e.EmployeeCategoryName == input.EmployeeCategoryNameFilter);

			var query = (from o in filteredTblHSEEmployeeCategories
                         select new GetTblHSEEmployeeCategoryForViewDto() { 
							TblHSEEmployeeCategory = new TblHSEEmployeeCategoryDto
							{
                                EmployeeCategoryName = o.EmployeeCategoryName,
                                Id = o.Id
							}
						 });


            var tblHSEEmployeeCategoryListDtos = await query.ToListAsync();

            return _tblHSEEmployeeCategoriesExcelExporter.ExportToFile(tblHSEEmployeeCategoryListDtos);
         }


    }
}