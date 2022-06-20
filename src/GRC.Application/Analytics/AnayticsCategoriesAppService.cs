

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Analytics.Exporting;
using GRC.Analytics.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.Linq;

namespace GRC.Analytics
{
	[AbpAuthorize(AppPermissions.Pages_AnayticsCategories)]
    public class AnayticsCategoriesAppService : GRCAppServiceBase, IAnayticsCategoriesAppService
    {
		 private readonly IRepository<AnayticsCategory> _anayticsCategoryRepository;
		 private readonly IAnayticsCategoriesExcelExporter _anayticsCategoriesExcelExporter;
		public IAsyncQueryableExecuter AsyncQueryableExecuter
		{
			get;
			set;
		}

		public AnayticsCategoriesAppService(IRepository<AnayticsCategory> anayticsCategoryRepository, IAnayticsCategoriesExcelExporter anayticsCategoriesExcelExporter ) 
		  {
			_anayticsCategoryRepository = anayticsCategoryRepository;
			_anayticsCategoriesExcelExporter = anayticsCategoriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetAnayticsCategoryForViewDto>> GetAll(GetAllAnayticsCategoriesInput input)
         {
			
			var filteredAnayticsCategories = _anayticsCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DisplayName.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DisplayNameFilter),  e => e.DisplayName == input.DisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredAnayticsCategories = filteredAnayticsCategories
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var anayticsCategories = from o in pagedAndFilteredAnayticsCategories
                         select new GetAnayticsCategoryForViewDto() {
							AnayticsCategory = new AnayticsCategoryDto
							{
                                DisplayName = o.DisplayName,
                                Description = o.Description,
                                Id = o.Id,
								Unit=o.Unit,
								UnitName=o.UnitName
							}
						};

            var totalCount = await filteredAnayticsCategories.CountAsync();

            return new PagedResultDto<GetAnayticsCategoryForViewDto>(
                totalCount,
                await anayticsCategories.ToListAsync()
            );
         }
		 
		 public async Task<GetAnayticsCategoryForViewDto> GetAnayticsCategoryForView(int id)
         {
            var anayticsCategory = await _anayticsCategoryRepository.GetAsync(id);

            var output = new GetAnayticsCategoryForViewDto { AnayticsCategory = ObjectMapper.Map<AnayticsCategoryDto>(anayticsCategory) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_AnayticsCategories_Edit)]
		 public async Task<GetAnayticsCategoryForEditOutput> GetAnayticsCategoryForEdit(EntityDto input)
         {
            var anayticsCategory = await _anayticsCategoryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetAnayticsCategoryForEditOutput {AnayticsCategory = ObjectMapper.Map<CreateOrEditAnayticsCategoryDto>(anayticsCategory)};
			
            return output;
         }

        public async Task<ListResultDto<AnayticsCategoryDto>> GetAnayticsCategories()
        {
            var anayticsCategory = await _anayticsCategoryRepository.GetAllListAsync();

          
            return new ListResultDto<AnayticsCategoryDto>(
                anayticsCategory.Select(ou =>
                {
                    var anayticsCategoryDto = ObjectMapper.Map<AnayticsCategoryDto>(ou);
                 
                    return anayticsCategoryDto;
                }).ToList());
        }


        public async Task<AnayticsCategoryDto> CreateOrEdit(CreateOrEditAnayticsCategoryDto input)
         {
           var anayticsCategoryDto=new AnayticsCategoryDto();
            if (input.Id == null){
                anayticsCategoryDto=await Create(input);
			}
			else{
                anayticsCategoryDto=await Update(input);
			}

            return anayticsCategoryDto;

        }

        [AbpAuthorize(AppPermissions.Pages_AnayticsCategories_Create)]
		 protected virtual async Task<AnayticsCategoryDto> Create(CreateOrEditAnayticsCategoryDto input)
         {
            var anayticsCategory = ObjectMapper.Map<AnayticsCategory>(input);

			
			if (AbpSession.TenantId != null)
			{
				anayticsCategory.TenantId = (int?) AbpSession.TenantId;
			}

			anayticsCategory.Code = await GetNextChildCodeAsync(anayticsCategory.ParentId);

			await _anayticsCategoryRepository.InsertAsync(anayticsCategory);
            await CurrentUnitOfWork.SaveChangesAsync();

            return ObjectMapper.Map<AnayticsCategoryDto>(anayticsCategory);
        }

		 [AbpAuthorize(AppPermissions.Pages_AnayticsCategories_Edit)]
		 protected virtual async Task<AnayticsCategoryDto> Update(CreateOrEditAnayticsCategoryDto input)
         {
            var anayticsCategory = await _anayticsCategoryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, anayticsCategory);
            return ObjectMapper.Map<AnayticsCategoryDto>(anayticsCategory);
        }

		public virtual async Task<string> GetNextChildCodeAsync(int? parentId)
		{
			AnayticsCategory anayticsCategory = await GetLastChildOrNullAsync(parentId);
			if (anayticsCategory == null)
			{
				string parentCode = (!parentId.HasValue) ? null : (await GetCodeAsync(parentId.Value));
				return AnayticsCategory.AppendCode(parentCode, AnayticsCategory.CreateCode(1));
			}

			return AnayticsCategory.CalculateNextCode(anayticsCategory.Code);
		}


		public virtual string GetNextChildCode(int? parentId)
		{
			AnayticsCategory lastChildOrNull = GetLastChildOrNull(parentId);
			if (lastChildOrNull == null)
			{
				return AnayticsCategory.AppendCode(parentId.HasValue ? GetCode(parentId.Value) : null, AnayticsCategory.CreateCode(1));
			}

			return AnayticsCategory.CalculateNextCode(lastChildOrNull.Code);
		}

		public virtual async Task<AnayticsCategory> GetLastChildOrNullAsync(int? parentId)
		{
			IOrderedQueryable<AnayticsCategory> queryable = from ou in _anayticsCategoryRepository.GetAll()
												   where ou.ParentId == parentId
												   orderby ou.Code descending
												   select ou;
			return await AsyncQueryableExecuter.FirstOrDefaultAsync(queryable);
		}

		public virtual AnayticsCategory GetLastChildOrNull(int? parentId)
		{
			return (from ou in _anayticsCategoryRepository.GetAll()
					where ou.ParentId == parentId
					orderby ou.Code descending
					select ou).FirstOrDefault();
		}

		public virtual async Task<string> GetCodeAsync(int id)
		{
			return (await _anayticsCategoryRepository.GetAsync(id)).Code;
		}

		public virtual string GetCode(int id)
		{
			return _anayticsCategoryRepository.Get(id).Code;
		}
		[AbpAuthorize(AppPermissions.Pages_AnayticsCategories_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _anayticsCategoryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetAnayticsCategoriesToExcel(GetAllAnayticsCategoriesForExcelInput input)
         {
			
			var filteredAnayticsCategories = _anayticsCategoryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.DisplayName.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DisplayNameFilter),  e => e.DisplayName == input.DisplayNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredAnayticsCategories
                         select new GetAnayticsCategoryForViewDto() { 
							AnayticsCategory = new AnayticsCategoryDto
							{
                                DisplayName = o.DisplayName,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var anayticsCategoryListDtos = await query.ToListAsync();

            return _anayticsCategoriesExcelExporter.ExportToFile(anayticsCategoryListDtos);
         }


    }
}