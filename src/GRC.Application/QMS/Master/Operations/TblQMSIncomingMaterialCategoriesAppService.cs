

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.Master.Operations.Exporting;
using GRC.QMS.Master.Operations.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.QMS.Master.Operations
{
	[AbpAuthorize(AppPermissions.Pages_TblQMSIncomingMaterialCategories)]
    public class TblQMSIncomingMaterialCategoriesAppService : GRCAppServiceBase, ITblQMSIncomingMaterialCategoriesAppService
    {
		 private readonly IRepository<TblQMSIncomingMaterialCategory> _tblQMSIncomingMaterialCategoryRepository;
		 private readonly ITblQMSIncomingMaterialCategoriesExcelExporter _tblQMSIncomingMaterialCategoriesExcelExporter;
		 

		  public TblQMSIncomingMaterialCategoriesAppService(IRepository<TblQMSIncomingMaterialCategory> tblQMSIncomingMaterialCategoryRepository, ITblQMSIncomingMaterialCategoriesExcelExporter tblQMSIncomingMaterialCategoriesExcelExporter ) 
		  {
			_tblQMSIncomingMaterialCategoryRepository = tblQMSIncomingMaterialCategoryRepository;
			_tblQMSIncomingMaterialCategoriesExcelExporter = tblQMSIncomingMaterialCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetTblQMSIncomingMaterialCategoryForViewDto>> GetAll(GetAllTblQMSIncomingMaterialCategoriesInput input)
         {
			
			var filteredTblQMSIncomingMaterialCategories = _tblQMSIncomingMaterialCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncomingMaterialCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncomingMaterialCategoryNameFilter),  e => e.IncomingMaterialCategoryName == input.IncomingMaterialCategoryNameFilter);

			var pagedAndFilteredTblQMSIncomingMaterialCategories = filteredTblQMSIncomingMaterialCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var tblQMSIncomingMaterialCategories = from o in pagedAndFilteredTblQMSIncomingMaterialCategories
                         select new GetTblQMSIncomingMaterialCategoryForViewDto() {
							TblQMSIncomingMaterialCategory = new TblQMSIncomingMaterialCategoryDto
							{
                                IncomingMaterialCategoryName = o.IncomingMaterialCategoryName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredTblQMSIncomingMaterialCategories.CountAsync();

            return new PagedResultDto<GetTblQMSIncomingMaterialCategoryForViewDto>(
                totalCount,
                await tblQMSIncomingMaterialCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetTblQMSIncomingMaterialCategoryForViewDto> GetTblQMSIncomingMaterialCategoryForView(int id)
         {
            var tblQMSIncomingMaterialCategory = await _tblQMSIncomingMaterialCategoryRepository.GetAsync(id);

            var output = new GetTblQMSIncomingMaterialCategoryForViewDto { TblQMSIncomingMaterialCategory = ObjectMapper.Map<TblQMSIncomingMaterialCategoryDto>(tblQMSIncomingMaterialCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_TblQMSIncomingMaterialCategories_Edit)]
		 public async Task<GetTblQMSIncomingMaterialCategoryForEditOutput> GetTblQMSIncomingMaterialCategoryForEdit(EntityDto input)
         {
            var tblQMSIncomingMaterialCategory = await _tblQMSIncomingMaterialCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetTblQMSIncomingMaterialCategoryForEditOutput {TblQMSIncomingMaterialCategory = ObjectMapper.Map<CreateOrEditTblQMSIncomingMaterialCategoryDto>(tblQMSIncomingMaterialCategory)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditTblQMSIncomingMaterialCategoryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSIncomingMaterialCategories_Create)]
		 protected virtual async Task Create(CreateOrEditTblQMSIncomingMaterialCategoryDto input)
         {
            var tblQMSIncomingMaterialCategory = ObjectMapper.Map<TblQMSIncomingMaterialCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				tblQMSIncomingMaterialCategory.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _tblQMSIncomingMaterialCategoryRepository.InsertAsync(tblQMSIncomingMaterialCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSIncomingMaterialCategories_Edit)]
		 protected virtual async Task Update(CreateOrEditTblQMSIncomingMaterialCategoryDto input)
         {
            var tblQMSIncomingMaterialCategory = await _tblQMSIncomingMaterialCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, tblQMSIncomingMaterialCategory);
         }

		 [AbpAuthorize(AppPermissions.Pages_TblQMSIncomingMaterialCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _tblQMSIncomingMaterialCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetTblQMSIncomingMaterialCategoriesToExcel(GetAllTblQMSIncomingMaterialCategoriesForExcelInput input)
         {
			
			var filteredTblQMSIncomingMaterialCategories = _tblQMSIncomingMaterialCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.IncomingMaterialCategoryName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.IncomingMaterialCategoryNameFilter),  e => e.IncomingMaterialCategoryName == input.IncomingMaterialCategoryNameFilter);

			var query = (from o in filteredTblQMSIncomingMaterialCategories
                         select new GetTblQMSIncomingMaterialCategoryForViewDto() { 
							TblQMSIncomingMaterialCategory = new TblQMSIncomingMaterialCategoryDto
							{
                                IncomingMaterialCategoryName = o.IncomingMaterialCategoryName,
                                Id = o.Id
							}
						 });


            var tblQMSIncomingMaterialCategoryListDtos = await query.ToListAsync();

            return _tblQMSIncomingMaterialCategoriesExcelExporter.ExportToFile(tblQMSIncomingMaterialCategoryListDtos);
         }


    }
}