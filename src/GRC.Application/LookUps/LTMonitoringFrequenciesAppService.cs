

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
	[AbpAuthorize(AppPermissions.Pages_LTMonitoringFrequencies)]
    public class LTMonitoringFrequenciesAppService : GRCAppServiceBase, ILTMonitoringFrequenciesAppService
    {
		 private readonly IRepository<LTMonitoringFrequency> _ltMonitoringFrequencyRepository;
		 private readonly ILTMonitoringFrequenciesExcelExporter _ltMonitoringFrequenciesExcelExporter;
		 

		  public LTMonitoringFrequenciesAppService(IRepository<LTMonitoringFrequency> ltMonitoringFrequencyRepository, ILTMonitoringFrequenciesExcelExporter ltMonitoringFrequenciesExcelExporter ) 
		  {
			_ltMonitoringFrequencyRepository = ltMonitoringFrequencyRepository;
			_ltMonitoringFrequenciesExcelExporter = ltMonitoringFrequenciesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetLTMonitoringFrequencyForViewDto>> GetAll(GetAllLTMonitoringFrequenciesInput input)
         {
			
			var filteredLTMonitoringFrequencies = _ltMonitoringFrequencyRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.FrequencyName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.FrequencyNameFilter),  e => e.FrequencyName == input.FrequencyNameFilter);

			var pagedAndFilteredLTMonitoringFrequencies = filteredLTMonitoringFrequencies
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var ltMonitoringFrequencies = from o in pagedAndFilteredLTMonitoringFrequencies
                         select new GetLTMonitoringFrequencyForViewDto() {
							LTMonitoringFrequency = new LTMonitoringFrequencyDto
							{
                                FrequencyName = o.FrequencyName,
                                Id = o.Id
							}
						};

            var totalCount = await filteredLTMonitoringFrequencies.CountAsync();

            return new PagedResultDto<GetLTMonitoringFrequencyForViewDto>(
                totalCount,
                await ltMonitoringFrequencies.ToListAsync()
            );
         }
		 
		 public async Task<GetLTMonitoringFrequencyForViewDto> GetLTMonitoringFrequencyForView(int id)
         {
            var ltMonitoringFrequency = await _ltMonitoringFrequencyRepository.GetAsync(id);

            var output = new GetLTMonitoringFrequencyForViewDto { LTMonitoringFrequency = ObjectMapper.Map<LTMonitoringFrequencyDto>(ltMonitoringFrequency) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_LTMonitoringFrequencies_Edit)]
		 public async Task<GetLTMonitoringFrequencyForEditOutput> GetLTMonitoringFrequencyForEdit(EntityDto input)
         {
            var ltMonitoringFrequency = await _ltMonitoringFrequencyRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetLTMonitoringFrequencyForEditOutput {LTMonitoringFrequency = ObjectMapper.Map<CreateOrEditLTMonitoringFrequencyDto>(ltMonitoringFrequency)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditLTMonitoringFrequencyDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_LTMonitoringFrequencies_Create)]
		 protected virtual async Task Create(CreateOrEditLTMonitoringFrequencyDto input)
         {
            var ltMonitoringFrequency = ObjectMapper.Map<LTMonitoringFrequency>(input);

			
			if (AbpSession.TenantId != null)
			{
				ltMonitoringFrequency.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _ltMonitoringFrequencyRepository.InsertAsync(ltMonitoringFrequency);
         }

		 [AbpAuthorize(AppPermissions.Pages_LTMonitoringFrequencies_Edit)]
		 protected virtual async Task Update(CreateOrEditLTMonitoringFrequencyDto input)
         {
            var ltMonitoringFrequency = await _ltMonitoringFrequencyRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, ltMonitoringFrequency);
         }

		 [AbpAuthorize(AppPermissions.Pages_LTMonitoringFrequencies_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _ltMonitoringFrequencyRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetLTMonitoringFrequenciesToExcel(GetAllLTMonitoringFrequenciesForExcelInput input)
         {
			
			var filteredLTMonitoringFrequencies = _ltMonitoringFrequencyRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.FrequencyName.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.FrequencyNameFilter),  e => e.FrequencyName == input.FrequencyNameFilter);

			var query = (from o in filteredLTMonitoringFrequencies
                         select new GetLTMonitoringFrequencyForViewDto() { 
							LTMonitoringFrequency = new LTMonitoringFrequencyDto
							{
                                FrequencyName = o.FrequencyName,
                                Id = o.Id
							}
						 });


            var ltMonitoringFrequencyListDtos = await query.ToListAsync();

            return _ltMonitoringFrequenciesExcelExporter.ExportToFile(ltMonitoringFrequencyListDtos);
         }


    }
}