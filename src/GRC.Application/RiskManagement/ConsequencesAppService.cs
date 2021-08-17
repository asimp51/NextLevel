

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
	[AbpAuthorize(AppPermissions.Pages_Consequences)]
    public class ConsequencesAppService : GRCAppServiceBase, IConsequencesAppService
    {
		 private readonly IRepository<Consequence> _consequenceRepository;
		 private readonly IConsequencesExcelExporter _consequencesExcelExporter;
		 

		  public ConsequencesAppService(IRepository<Consequence> consequenceRepository, IConsequencesExcelExporter consequencesExcelExporter ) 
		  {
			_consequenceRepository = consequenceRepository;
			_consequencesExcelExporter = consequencesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetConsequenceForViewDto>> GetAll(GetAllConsequencesInput input)
         {
			
			var filteredConsequences = _consequenceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredConsequences = filteredConsequences
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var consequences = from o in pagedAndFilteredConsequences
                         select new GetConsequenceForViewDto() {
							Consequence = new ConsequenceDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredConsequences.CountAsync();

            return new PagedResultDto<GetConsequenceForViewDto>(
                totalCount,
                await consequences.ToListAsync()
            );
         }
		 
		 public async Task<GetConsequenceForViewDto> GetConsequenceForView(int id)
         {
            var consequence = await _consequenceRepository.GetAsync(id);

            var output = new GetConsequenceForViewDto { Consequence = ObjectMapper.Map<ConsequenceDto>(consequence) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Consequences_Edit)]
		 public async Task<GetConsequenceForEditOutput> GetConsequenceForEdit(EntityDto input)
         {
            var consequence = await _consequenceRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetConsequenceForEditOutput {Consequence = ObjectMapper.Map<CreateOrEditConsequenceDto>(consequence)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditConsequenceDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Consequences_Create)]
		 protected virtual async Task Create(CreateOrEditConsequenceDto input)
         {
			var consequenceCount =  _consequenceRepository.GetAll();
			if(consequenceCount.Count() ==5)
            {
				throw new UserFriendlyException(L("YouCannotAddMore"));

			}

			var consequence = ObjectMapper.Map<Consequence>(input);

			
			if (AbpSession.TenantId != null)
			{
				consequence.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _consequenceRepository.InsertAsync(consequence);
         }

		 [AbpAuthorize(AppPermissions.Pages_Consequences_Edit)]
		 protected virtual async Task Update(CreateOrEditConsequenceDto input)
         {
            var consequence = await _consequenceRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, consequence);
         }

		 [AbpAuthorize(AppPermissions.Pages_Consequences_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _consequenceRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetConsequencesToExcel(GetAllConsequencesForExcelInput input)
         {
			
			var filteredConsequences = _consequenceRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredConsequences
                         select new GetConsequenceForViewDto() { 
							Consequence = new ConsequenceDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var consequenceListDtos = await query.ToListAsync();

            return _consequencesExcelExporter.ExportToFile(consequenceListDtos);
         }


    }
}