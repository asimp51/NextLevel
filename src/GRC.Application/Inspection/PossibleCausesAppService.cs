

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Inspection.Exporting;
using GRC.Inspection.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.Inspection
{
	[AbpAuthorize(AppPermissions.Pages_PossibleCauses)]
    public class PossibleCausesAppService : GRCAppServiceBase, IPossibleCausesAppService
    {
		 private readonly IRepository<PossibleCause> _possibleCauseRepository;
		 private readonly IPossibleCausesExcelExporter _possibleCausesExcelExporter;
		 

		  public PossibleCausesAppService(IRepository<PossibleCause> possibleCauseRepository, IPossibleCausesExcelExporter possibleCausesExcelExporter ) 
		  {
			_possibleCauseRepository = possibleCauseRepository;
			_possibleCausesExcelExporter = possibleCausesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetPossibleCauseForViewDto>> GetAll(GetAllPossibleCausesInput input)
         {
			
			var filteredPossibleCauses = _possibleCauseRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredPossibleCauses = filteredPossibleCauses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var possibleCauses = from o in pagedAndFilteredPossibleCauses
                         select new GetPossibleCauseForViewDto() {
							PossibleCause = new PossibleCauseDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredPossibleCauses.CountAsync();

            return new PagedResultDto<GetPossibleCauseForViewDto>(
                totalCount,
                await possibleCauses.ToListAsync()
            );
         }
		 
		 public async Task<GetPossibleCauseForViewDto> GetPossibleCauseForView(int id)
         {
            var possibleCause = await _possibleCauseRepository.GetAsync(id);

            var output = new GetPossibleCauseForViewDto { PossibleCause = ObjectMapper.Map<PossibleCauseDto>(possibleCause) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_PossibleCauses_Edit)]
		 public async Task<GetPossibleCauseForEditOutput> GetPossibleCauseForEdit(EntityDto input)
         {
            var possibleCause = await _possibleCauseRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetPossibleCauseForEditOutput {PossibleCause = ObjectMapper.Map<CreateOrEditPossibleCauseDto>(possibleCause)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditPossibleCauseDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_PossibleCauses_Create)]
		 protected virtual async Task Create(CreateOrEditPossibleCauseDto input)
         {
            var possibleCause = ObjectMapper.Map<PossibleCause>(input);

			
			if (AbpSession.TenantId != null)
			{
				possibleCause.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _possibleCauseRepository.InsertAsync(possibleCause);
         }

		 [AbpAuthorize(AppPermissions.Pages_PossibleCauses_Edit)]
		 protected virtual async Task Update(CreateOrEditPossibleCauseDto input)
         {
            var possibleCause = await _possibleCauseRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, possibleCause);
         }

		 [AbpAuthorize(AppPermissions.Pages_PossibleCauses_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _possibleCauseRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetPossibleCausesToExcel(GetAllPossibleCausesForExcelInput input)
         {
			
			var filteredPossibleCauses = _possibleCauseRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredPossibleCauses
                         select new GetPossibleCauseForViewDto() { 
							PossibleCause = new PossibleCauseDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var possibleCauseListDtos = await query.ToListAsync();

            return _possibleCausesExcelExporter.ExportToFile(possibleCauseListDtos);
         }


    }
}