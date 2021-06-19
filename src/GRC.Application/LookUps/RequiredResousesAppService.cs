

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.LookUps.Exporting;
using GRC.LookUps.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.LookUps
{
	[AbpAuthorize(AppPermissions.Pages_RequiredResouses)]
    public class RequiredResousesAppService : GRCAppServiceBase, IRequiredResousesAppService
    {
		 private readonly IRepository<RequiredResouse> _requiredResouseRepository;
		 private readonly IRequiredResousesExcelExporter _requiredResousesExcelExporter;
		 

		  public RequiredResousesAppService(IRepository<RequiredResouse> requiredResouseRepository, IRequiredResousesExcelExporter requiredResousesExcelExporter ) 
		  {
			_requiredResouseRepository = requiredResouseRepository;
			_requiredResousesExcelExporter = requiredResousesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetRequiredResouseForViewDto>> GetAll(GetAllRequiredResousesInput input)
         {
			
			var filteredRequiredResouses = _requiredResouseRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var pagedAndFilteredRequiredResouses = filteredRequiredResouses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var requiredResouses = from o in pagedAndFilteredRequiredResouses
                         select new GetRequiredResouseForViewDto() {
							RequiredResouse = new RequiredResouseDto
							{
                                Title = o.Title,
                                Description = o.Description,
                                Id = o.Id
							}
						};

            var totalCount = await filteredRequiredResouses.CountAsync();

            return new PagedResultDto<GetRequiredResouseForViewDto>(
                totalCount,
                await requiredResouses.ToListAsync()
            );
         }
		 
		 public async Task<GetRequiredResouseForViewDto> GetRequiredResouseForView(int id)
         {
            var requiredResouse = await _requiredResouseRepository.GetAsync(id);

            var output = new GetRequiredResouseForViewDto { RequiredResouse = ObjectMapper.Map<RequiredResouseDto>(requiredResouse) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_RequiredResouses_Edit)]
		 public async Task<GetRequiredResouseForEditOutput> GetRequiredResouseForEdit(EntityDto input)
         {
            var requiredResouse = await _requiredResouseRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetRequiredResouseForEditOutput {RequiredResouse = ObjectMapper.Map<CreateOrEditRequiredResouseDto>(requiredResouse)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditRequiredResouseDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_RequiredResouses_Create)]
		 protected virtual async Task Create(CreateOrEditRequiredResouseDto input)
         {
            var requiredResouse = ObjectMapper.Map<RequiredResouse>(input);

			
			if (AbpSession.TenantId != null)
			{
				requiredResouse.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _requiredResouseRepository.InsertAsync(requiredResouse);
         }

		 [AbpAuthorize(AppPermissions.Pages_RequiredResouses_Edit)]
		 protected virtual async Task Update(CreateOrEditRequiredResouseDto input)
         {
            var requiredResouse = await _requiredResouseRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, requiredResouse);
         }

		 [AbpAuthorize(AppPermissions.Pages_RequiredResouses_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _requiredResouseRepository.DeleteAsync(input.Id);
         }
		public async Task<List<RequiredResouseDto>> GetAllRequiredResouseForTableDropdown()
		{
			return await _requiredResouseRepository.GetAll()
				.Select(tblTeam => new RequiredResouseDto
				{
					Id = tblTeam.Id,
					Title = tblTeam == null || tblTeam.Title == null ? "" : tblTeam.Title.ToString()
				}).ToListAsync();
		}
		public async Task<FileDto> GetRequiredResousesToExcel(GetAllRequiredResousesForExcelInput input)
         {
			
			var filteredRequiredResouses = _requiredResouseRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter),  e => e.Title == input.TitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredRequiredResouses
                         select new GetRequiredResouseForViewDto() { 
							RequiredResouse = new RequiredResouseDto
							{
                                Title = o.Title,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var requiredResouseListDtos = await query.ToListAsync();

            return _requiredResousesExcelExporter.ExportToFile(requiredResouseListDtos);
         }


    }
}