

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
	[AbpAuthorize(AppPermissions.Pages_LegendKeys)]
    public class LegendKeysAppService : GRCAppServiceBase, ILegendKeysAppService
    {
		 private readonly IRepository<LegendKey> _legendKeyRepository;
		 private readonly ILegendKeysExcelExporter _legendKeysExcelExporter;
		 

		  public LegendKeysAppService(IRepository<LegendKey> legendKeyRepository, ILegendKeysExcelExporter legendKeysExcelExporter ) 
		  {
			_legendKeyRepository = legendKeyRepository;
			_legendKeysExcelExporter = legendKeysExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetLegendKeyForViewDto>> GetAll(GetAllLegendKeysInput input)
         {
			
			var filteredLegendKeys = _legendKeyRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter)
						.WhereIf(input.IsActiveFilter > -1,  e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive) )
						.WhereIf(input.MinMinFilter != null, e => e.Min >= input.MinMinFilter)
						.WhereIf(input.MaxMinFilter != null, e => e.Min <= input.MaxMinFilter)
						.WhereIf(input.MinMaxFilter != null, e => e.Max >= input.MinMaxFilter)
						.WhereIf(input.MaxMaxFilter != null, e => e.Max <= input.MaxMaxFilter);

			var pagedAndFilteredLegendKeys = filteredLegendKeys
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var legendKeys = from o in pagedAndFilteredLegendKeys
                         select new GetLegendKeyForViewDto() {
							LegendKey = new LegendKeyDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Color = o.Color,
                                IsActive = o.IsActive,
                                Min = o.Min,
                                Max = o.Max,
                                Id = o.Id
							}
						};

            var totalCount = await filteredLegendKeys.CountAsync();

            return new PagedResultDto<GetLegendKeyForViewDto>(
                totalCount,
                await legendKeys.ToListAsync()
            );
         }
		 
		 public async Task<GetLegendKeyForViewDto> GetLegendKeyForView(int id)
         {
            var legendKey = await _legendKeyRepository.GetAsync(id);

            var output = new GetLegendKeyForViewDto { LegendKey = ObjectMapper.Map<LegendKeyDto>(legendKey) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_LegendKeys_Edit)]
		 public async Task<GetLegendKeyForEditOutput> GetLegendKeyForEdit(EntityDto input)
         {
            var legendKey = await _legendKeyRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetLegendKeyForEditOutput {LegendKey = ObjectMapper.Map<CreateOrEditLegendKeyDto>(legendKey)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditLegendKeyDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_LegendKeys_Create)]
		 protected virtual async Task Create(CreateOrEditLegendKeyDto input)
         {
			var legendKeyCount = _legendKeyRepository.GetAll();
			if (legendKeyCount.Count() == 5)
			{
				throw new UserFriendlyException(L("YouCannotAddMore"));

			}
			var legendKey = ObjectMapper.Map<LegendKey>(input);

			
			if (AbpSession.TenantId != null)
			{
				legendKey.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _legendKeyRepository.InsertAsync(legendKey);
         }

		 //[AbpAuthorize(AppPermissions.Pages_LegendKeys_Edit)]
		 //protected virtual async Task Update(CreateOrEditLegendKeyDto input)
   //      {
   //         var legendKey = await _legendKeyRepository.FirstOrDefaultAsync((int)input.Id);
   //          ObjectMapper.Map(input, legendKey);
   //      }

		 [AbpAuthorize(AppPermissions.Pages_LegendKeys_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _legendKeyRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetLegendKeysToExcel(GetAllLegendKeysForExcelInput input)
         {
			
			var filteredLegendKeys = _legendKeyRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Name.Contains(input.Filter) || e.Description.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.NameFilter),  e => e.Name == input.NameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter)
						.WhereIf(input.IsActiveFilter > -1,  e => (input.IsActiveFilter == 1 && e.IsActive) || (input.IsActiveFilter == 0 && !e.IsActive) )
						.WhereIf(input.MinMinFilter != null, e => e.Min >= input.MinMinFilter)
						.WhereIf(input.MaxMinFilter != null, e => e.Min <= input.MaxMinFilter)
						.WhereIf(input.MinMaxFilter != null, e => e.Max >= input.MinMaxFilter)
						.WhereIf(input.MaxMaxFilter != null, e => e.Max <= input.MaxMaxFilter);

			var query = (from o in filteredLegendKeys
                         select new GetLegendKeyForViewDto() { 
							LegendKey = new LegendKeyDto
							{
                                Name = o.Name,
                                Description = o.Description,
                                Color = o.Color,
                                IsActive = o.IsActive,
                                Min = o.Min,
                                Max = o.Max,
                                Id = o.Id
							}
						 });


            var legendKeyListDtos = await query.ToListAsync();

            return _legendKeysExcelExporter.ExportToFile(legendKeyListDtos);
         }

		public async Task Update(CreateOrEditLegendKeyDto input)
		{
			if (input.IsReset)
			{
				var LK =await _legendKeyRepository.GetAllListAsync();
				foreach (var itm in LK)
				{
					if (itm.Id == 1)
					{
						var legendKey = await _legendKeyRepository.FirstOrDefaultAsync(itm.Id);
						legendKey.IsActive = true;
						legendKey.Min = 1;
						legendKey.Max = 4;
						await _legendKeyRepository.InsertOrUpdateAsync(legendKey);

					}
					else if (itm.Id == 2)
					{
						var legendKey = await _legendKeyRepository.FirstOrDefaultAsync(itm.Id);
						legendKey.IsActive = true;
						legendKey.Min = 5;
						legendKey.Max = 11;
						await _legendKeyRepository.InsertOrUpdateAsync(legendKey);

					}
					else if (itm.Id == 3)
					{
						var legendKey = await _legendKeyRepository.FirstOrDefaultAsync(itm.Id);
						legendKey.IsActive = true;
						legendKey.Min = 12;
						legendKey.Max = 15;
						await _legendKeyRepository.InsertOrUpdateAsync(legendKey);

					}
					else if (itm.Id == 4)
					{
						var legendKey = await _legendKeyRepository.FirstOrDefaultAsync(itm.Id);
						legendKey.IsActive = true;
						legendKey.Min = 16;
						legendKey.Max = 19;
						await _legendKeyRepository.InsertOrUpdateAsync(legendKey);

					}
					else
					{
						var legendKey = await _legendKeyRepository.FirstOrDefaultAsync(itm.Id);
						legendKey.IsActive = true;
						legendKey.Min = 20;
						legendKey.Max = 25;
						await _legendKeyRepository.InsertOrUpdateAsync(legendKey);
					}

				}

			}


			if (input.Id == 1 && !input.IsActive)
					{
						var legendKey = await _legendKeyRepository.FirstOrDefaultAsync((int)input.Id);
						legendKey.IsActive = input.IsActive;
						await _legendKeyRepository.InsertOrUpdateAsync(legendKey);
				var legendKeys = (from lk in _legendKeyRepository.GetAll()
								  where lk.Id ==2
								  select lk).FirstOrDefault();
				var data = await _legendKeyRepository.FirstOrDefaultAsync((int)legendKeys.Id);
				data.Min = 1;
				await _legendKeyRepository.InsertOrUpdateAsync(data);



			        }

			     else if (input.Id == 1 && input.IsActive)
			{
						var legendKey = await _legendKeyRepository.FirstOrDefaultAsync((int)input.Id);
						legendKey.Min = 1;
						legendKey.Max = 2;
				        legendKey.IsActive =input.IsActive ;
				await _legendKeyRepository.InsertOrUpdateAsync(legendKey);
				var legendKeys = (from lk in _legendKeyRepository.GetAll()
								  where lk.Id == 2
								  select lk).FirstOrDefault();
				var data = await _legendKeyRepository.FirstOrDefaultAsync((int)legendKeys.Id);
				data.Min = 3;
				data.Max = 11;

				await _legendKeyRepository.InsertOrUpdateAsync(data);
			}

		     	else if(input.Id == 2 && !input.IsActive)
			{
				var legendKey = await _legendKeyRepository.FirstOrDefaultAsync((int)input.Id);
				legendKey.IsActive = input.IsActive;
				await _legendKeyRepository.InsertOrUpdateAsync(legendKey);
				var legendKeys = (from lk in _legendKeyRepository.GetAll()
								  where lk.Id == 3
								  select lk).FirstOrDefault();
				var data = await _legendKeyRepository.FirstOrDefaultAsync((int)legendKeys.Id);
				data.Min = legendKey.Min;
				await _legendKeyRepository.InsertOrUpdateAsync(data);



			}

				else if (input.Id == 2 && input.IsActive)
			{
				var legendKey = await _legendKeyRepository.FirstOrDefaultAsync((int)input.Id);
				legendKey.Max = legendKey.Min.Value;
				legendKey.IsActive = input.IsActive;
				await _legendKeyRepository.InsertOrUpdateAsync(legendKey);
				var legendKeys = (from lk in _legendKeyRepository.GetAll()
								  where lk.Id == 3
								  select lk).FirstOrDefault();
				var data = await _legendKeyRepository.FirstOrDefaultAsync((int)legendKeys.Id);
				data.Min = legendKey.Min +1;

				await _legendKeyRepository.InsertOrUpdateAsync(data);
			}


				else if (input.Id == 3 && !input.IsActive)
			{
				var legendKey = await _legendKeyRepository.FirstOrDefaultAsync((int)input.Id);
				legendKey.IsActive = input.IsActive;
				await _legendKeyRepository.InsertOrUpdateAsync(legendKey);
				var legendKeys = (from lk in _legendKeyRepository.GetAll()
								  where lk.Id == 4
								  select lk).FirstOrDefault();
				var data = await _legendKeyRepository.FirstOrDefaultAsync((int)legendKeys.Id);
				data.Min = legendKey.Min;
				await _legendKeyRepository.InsertOrUpdateAsync(data);



			}

				else if (input.Id == 3 && input.IsActive)
			{
				var legendKey = await _legendKeyRepository.FirstOrDefaultAsync((int)input.Id);
				legendKey.Max = legendKey.Min.Value;
				legendKey.IsActive = input.IsActive;
				await _legendKeyRepository.InsertOrUpdateAsync(legendKey);
				var legendKeys = (from lk in _legendKeyRepository.GetAll()
								  where lk.Id == 4
								  select lk).FirstOrDefault();
				var data = await _legendKeyRepository.FirstOrDefaultAsync((int)legendKeys.Id);
				data.Min = legendKey.Min + 1;

				await _legendKeyRepository.InsertOrUpdateAsync(data);
			}

				else if (input.Id == 4 && !input.IsActive)
			{
				var legendKey = await _legendKeyRepository.FirstOrDefaultAsync((int)input.Id);
				legendKey.IsActive = input.IsActive;
				await _legendKeyRepository.InsertOrUpdateAsync(legendKey);
				var legendKeys = (from lk in _legendKeyRepository.GetAll()
								  where lk.Id == 5
								  select lk).FirstOrDefault();
				var data = await _legendKeyRepository.FirstOrDefaultAsync((int)legendKeys.Id);
				data.Min = legendKey.Min;
				await _legendKeyRepository.InsertOrUpdateAsync(data);



			}

				else if (input.Id == 4 && input.IsActive)
			{
				var legendKey = await _legendKeyRepository.FirstOrDefaultAsync((int)input.Id);
				legendKey.Max = legendKey.Min.Value;
				legendKey.IsActive = input.IsActive;
				await _legendKeyRepository.InsertOrUpdateAsync(legendKey);
				var legendKeys = (from lk in _legendKeyRepository.GetAll()
								  where lk.Id == 5
								  select lk).FirstOrDefault();
				var data = await _legendKeyRepository.FirstOrDefaultAsync((int)legendKeys.Id);
				data.Min = legendKey.Min + 1;

				await _legendKeyRepository.InsertOrUpdateAsync(data);
			}

		}

		
	}
}