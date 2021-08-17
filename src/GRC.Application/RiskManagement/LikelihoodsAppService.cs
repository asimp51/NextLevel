

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.RiskManagement.Exporting;
using GRC.RiskManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;

namespace GRC.RiskManagement
{
	[AbpAuthorize(AppPermissions.Pages_Likelihoods)]
    public class LikelihoodsAppService : GRCAppServiceBase, ILikelihoodsAppService
    {
		 private readonly IRepository<Likelihood> _likelihoodRepository;
		 private readonly ILikelihoodsExcelExporter _likelihoodsExcelExporter;
		 

		  public LikelihoodsAppService(IRepository<Likelihood> likelihoodRepository, ILikelihoodsExcelExporter likelihoodsExcelExporter ) 
		  {
			_likelihoodRepository = likelihoodRepository;
			_likelihoodsExcelExporter = likelihoodsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetLikelihoodForViewDto>> GetAll(GetAllLikelihoodsInput input)
         {
			
			var filteredLikelihoods = _likelihoodRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredLikelihoods = filteredLikelihoods
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var likelihoods = from o in pagedAndFilteredLikelihoods
                         select new GetLikelihoodForViewDto() {
							Likelihood = new LikelihoodDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredLikelihoods.CountAsync();

            return new PagedResultDto<GetLikelihoodForViewDto>(
                totalCount,
                await likelihoods.ToListAsync()
            );
         }
		 
		 public async Task<GetLikelihoodForViewDto> GetLikelihoodForView(int id)
         {
            var likelihood = await _likelihoodRepository.GetAsync(id);

            var output = new GetLikelihoodForViewDto { Likelihood = ObjectMapper.Map<LikelihoodDto>(likelihood) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Likelihoods_Edit)]
		 public async Task<GetLikelihoodForEditOutput> GetLikelihoodForEdit(EntityDto input)
         {
            var likelihood = await _likelihoodRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetLikelihoodForEditOutput {Likelihood = ObjectMapper.Map<CreateOrEditLikelihoodDto>(likelihood)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditLikelihoodDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Likelihoods_Create)]
		 protected virtual async Task Create(CreateOrEditLikelihoodDto input)
         {
			var likelihoodCount = _likelihoodRepository.GetAll();
			if (likelihoodCount.Count() == 5)
			{
				throw new UserFriendlyException(L("YouCannotAddMore"));

			}
			var likelihood = ObjectMapper.Map<Likelihood>(input);

			
			if (AbpSession.TenantId != null)
			{
				likelihood.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _likelihoodRepository.InsertAsync(likelihood);
         }

		 [AbpAuthorize(AppPermissions.Pages_Likelihoods_Edit)]
		 protected virtual async Task Update(CreateOrEditLikelihoodDto input)
         {
            var likelihood = await _likelihoodRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, likelihood);
         }

		 [AbpAuthorize(AppPermissions.Pages_Likelihoods_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _likelihoodRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetLikelihoodsToExcel(GetAllLikelihoodsForExcelInput input)
         {
			
			var filteredLikelihoods = _likelihoodRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredLikelihoods
                         select new GetLikelihoodForViewDto() { 
							Likelihood = new LikelihoodDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var likelihoodListDtos = await query.ToListAsync();

            return _likelihoodsExcelExporter.ExportToFile(likelihoodListDtos);
         }


    }
}