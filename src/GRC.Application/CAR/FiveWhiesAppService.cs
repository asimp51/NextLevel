

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.CAR.Exporting;
using GRC.CAR.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.CAR
{
	[AbpAuthorize(AppPermissions.Pages_FiveWhies)]
    public class FiveWhiesAppService : GRCAppServiceBase, IFiveWhiesAppService
    {
		 private readonly IRepository<FiveWhy> _fiveWhyRepository;
		 private readonly IFiveWhiesExcelExporter _fiveWhiesExcelExporter;
		 

		  public FiveWhiesAppService(IRepository<FiveWhy> fiveWhyRepository, IFiveWhiesExcelExporter fiveWhiesExcelExporter ) 
		  {
			_fiveWhyRepository = fiveWhyRepository;
			_fiveWhiesExcelExporter = fiveWhiesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetFiveWhyForViewDto>> GetAll(GetAllFiveWhiesInput input)
         {
			
			var filteredFiveWhies = _fiveWhyRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Question.Contains(input.Filter) || e.Code.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.QuestionFilter),  e => e.Question == input.QuestionFilter)
						.WhereIf(input.MinParentIdFilter != null, e => e.ParentId >= input.MinParentIdFilter)
						.WhereIf(input.MaxParentIdFilter != null, e => e.ParentId <= input.MaxParentIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CodeFilter),  e => e.Code == input.CodeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter);

			var pagedAndFilteredFiveWhies = filteredFiveWhies
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var fiveWhies = from o in pagedAndFilteredFiveWhies
                         select new GetFiveWhyForViewDto() {
							FiveWhy = new FiveWhyDto
							{
                                Question = o.Question,
                                ParentId = o.ParentId,
                                Code = o.Code,
                                Color = o.Color,
                                Id = o.Id
							}
						};

            var totalCount = await filteredFiveWhies.CountAsync();

            return new PagedResultDto<GetFiveWhyForViewDto>(
                totalCount,
                await fiveWhies.ToListAsync()
            );
         }
		 
		 public async Task<GetFiveWhyForViewDto> GetFiveWhyForView(int id)
         {
            var fiveWhy = await _fiveWhyRepository.GetAsync(id);

            var output = new GetFiveWhyForViewDto { FiveWhy = ObjectMapper.Map<FiveWhyDto>(fiveWhy) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_FiveWhies_Edit)]
		 public async Task<GetFiveWhyForEditOutput> GetFiveWhyForEdit(EntityDto input)
         {
            var fiveWhy = await _fiveWhyRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetFiveWhyForEditOutput {FiveWhy = ObjectMapper.Map<CreateOrEditFiveWhyDto>(fiveWhy)};
			
            return output;
         }

		 public async Task<object> CreateOrEdit(CreateOrEditFiveWhyDto input)
         {
            if(input.Id == null){
			return	await Create(input);
			}
			else{
				await Update(input);
				return input.Id;
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_FiveWhies_Create)]
		 protected virtual async Task<int> Create(CreateOrEditFiveWhyDto input)
         {
            var fiveWhy = ObjectMapper.Map<FiveWhy>(input);

			
			if (AbpSession.TenantId != null)
			{
				fiveWhy.TenantId = (int?) AbpSession.TenantId;
			}
		

           var Id= await _fiveWhyRepository.InsertAndGetIdAsync(fiveWhy);
			foreach(var itm in input.Whys)
            {
				var fiveWhy1 = ObjectMapper.Map<FiveWhy>(itm);
				fiveWhy1.ParentId = Id;

				if (AbpSession.TenantId != null)
				{
					fiveWhy1.TenantId = (int?)AbpSession.TenantId;
				}
				await _fiveWhyRepository.InsertAsync(fiveWhy1);
			}
			return Id;
         }

		 [AbpAuthorize(AppPermissions.Pages_FiveWhies_Edit)]
		 protected virtual async Task Update(CreateOrEditFiveWhyDto input)
         {
            var fiveWhy = await _fiveWhyRepository.FirstOrDefaultAsync((int)input.Id);
			//input.ParentId = fiveWhy.ParentId;
			foreach (var itm in input.Whys)
			{
				var fiveWhy1 = ObjectMapper.Map<FiveWhy>(itm);
				fiveWhy1.ParentId = input.Id;

				if (AbpSession.TenantId != null)
				{
					fiveWhy1.TenantId = (int?)AbpSession.TenantId;
				}
				await _fiveWhyRepository.InsertAsync(fiveWhy1);
			}
			ObjectMapper.Map(input, fiveWhy);
         }

		 [AbpAuthorize(AppPermissions.Pages_FiveWhies_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _fiveWhyRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetFiveWhiesToExcel(GetAllFiveWhiesForExcelInput input)
         {
			
			var filteredFiveWhies = _fiveWhyRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Question.Contains(input.Filter) || e.Code.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.QuestionFilter),  e => e.Question == input.QuestionFilter)
						.WhereIf(input.MinParentIdFilter != null, e => e.ParentId >= input.MinParentIdFilter)
						.WhereIf(input.MaxParentIdFilter != null, e => e.ParentId <= input.MaxParentIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CodeFilter),  e => e.Code == input.CodeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter);

			var query = (from o in filteredFiveWhies
                         select new GetFiveWhyForViewDto() { 
							FiveWhy = new FiveWhyDto
							{
                                Question = o.Question,
                                ParentId = o.ParentId,
                                Code = o.Code,
                                Color = o.Color,
                                Id = o.Id
							}
						 });


            var fiveWhyListDtos = await query.ToListAsync();

            return _fiveWhiesExcelExporter.ExportToFile(fiveWhyListDtos);
         }


    }
}