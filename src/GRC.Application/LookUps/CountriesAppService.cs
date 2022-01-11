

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
	[AbpAuthorize(AppPermissions.Pages_Countries)]
    public class CountriesAppService : GRCAppServiceBase, ICountriesAppService
    {
		 private readonly IRepository<Country> _countryRepository;
		 private readonly ICountriesExcelExporter _countriesExcelExporter;
		 

		  public CountriesAppService(IRepository<Country> countryRepository, ICountriesExcelExporter countriesExcelExporter ) 
		  {
			_countryRepository = countryRepository;
			_countriesExcelExporter = countriesExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetCountryForViewDto>> GetAll(GetAllCountriesInput input)
         {
			
			var filteredCountries = _countryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.name.Contains(input.Filter) || e.code.Contains(input.Filter) || e.dial_code.Contains(input.Filter) || e.currency_name.Contains(input.Filter) || e.currency_symbol.Contains(input.Filter) || e.currency_code.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.nameFilter),  e => e.name == input.nameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.codeFilter),  e => e.code == input.codeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.dial_codeFilter),  e => e.dial_code == input.dial_codeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.currency_nameFilter),  e => e.currency_name == input.currency_nameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.currency_symbolFilter),  e => e.currency_symbol == input.currency_symbolFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.currency_codeFilter),  e => e.currency_code == input.currency_codeFilter);

			var pagedAndFilteredCountries = filteredCountries
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var countries = from o in pagedAndFilteredCountries
                         select new GetCountryForViewDto() {
							Country = new CountryDto
							{
                                name = o.name,
                                code = o.code,
                                dial_code = o.dial_code,
                                currency_name = o.currency_name,
                                currency_symbol = o.currency_symbol,
                                currency_code = o.currency_code,
                                Id = o.Id
							}
						};

            var totalCount = await filteredCountries.CountAsync();

            return new PagedResultDto<GetCountryForViewDto>(
                totalCount,
                await countries.ToListAsync()
            );
         }
		 
		 public async Task<GetCountryForViewDto> GetCountryForView(int id)
         {
            var country = await _countryRepository.GetAsync(id);

            var output = new GetCountryForViewDto { Country = ObjectMapper.Map<CountryDto>(country) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Countries_Edit)]
		 public async Task<GetCountryForEditOutput> GetCountryForEdit(EntityDto input)
         {
            var country = await _countryRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetCountryForEditOutput {Country = ObjectMapper.Map<CreateOrEditCountryDto>(country)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditCountryDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Countries_Create)]
		 protected virtual async Task Create(CreateOrEditCountryDto input)
         {
            var country = ObjectMapper.Map<Country>(input);

			
			if (AbpSession.TenantId != null)
			{
				country.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _countryRepository.InsertAsync(country);
         }

		 [AbpAuthorize(AppPermissions.Pages_Countries_Edit)]
		 protected virtual async Task Update(CreateOrEditCountryDto input)
         {
            var country = await _countryRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, country);
         }

		 [AbpAuthorize(AppPermissions.Pages_Countries_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _countryRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetCountriesToExcel(GetAllCountriesForExcelInput input)
         {
			
			var filteredCountries = _countryRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.name.Contains(input.Filter) || e.code.Contains(input.Filter) || e.dial_code.Contains(input.Filter) || e.currency_name.Contains(input.Filter) || e.currency_symbol.Contains(input.Filter) || e.currency_code.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.nameFilter),  e => e.name == input.nameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.codeFilter),  e => e.code == input.codeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.dial_codeFilter),  e => e.dial_code == input.dial_codeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.currency_nameFilter),  e => e.currency_name == input.currency_nameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.currency_symbolFilter),  e => e.currency_symbol == input.currency_symbolFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.currency_codeFilter),  e => e.currency_code == input.currency_codeFilter);

			var query = (from o in filteredCountries
                         select new GetCountryForViewDto() { 
							Country = new CountryDto
							{
                                name = o.name,
                                code = o.code,
                                dial_code = o.dial_code,
                                currency_name = o.currency_name,
                                currency_symbol = o.currency_symbol,
                                currency_code = o.currency_code,
                                Id = o.Id
							}
						 });


            var countryListDtos = await query.ToListAsync();

            return _countriesExcelExporter.ExportToFile(countryListDtos);
         }


    }
}