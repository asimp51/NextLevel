using GRC.RiskManagement;
					using System.Collections.Generic;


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

namespace GRC.RiskManagement
{
	[AbpAuthorize(AppPermissions.Pages_RiskControls)]
    public class RiskControlsAppService : GRCAppServiceBase, IRiskControlsAppService
    {
		 private readonly IRepository<RiskControl> _riskControlRepository;
		 private readonly IRiskControlsExcelExporter _riskControlsExcelExporter;
		 private readonly IRepository<RiskHazard,int> _lookup_riskHazardRepository;
		 

		  public RiskControlsAppService(IRepository<RiskControl> riskControlRepository, IRiskControlsExcelExporter riskControlsExcelExporter , IRepository<RiskHazard, int> lookup_riskHazardRepository) 
		  {
			_riskControlRepository = riskControlRepository;
			_riskControlsExcelExporter = riskControlsExcelExporter;
			_lookup_riskHazardRepository = lookup_riskHazardRepository;
		
		  }

		 public async Task<PagedResultDto<GetRiskControlForViewDto>> GetAll(GetAllRiskControlsInput input)
         {
			
			var filteredRiskControls = _riskControlRepository.GetAll()
						.Include( e => e.RiskHazardFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter)
						.WhereIf(input.MinControlLimitFilter != null, e => e.ControlLimit >= input.MinControlLimitFilter)
						.WhereIf(input.MaxControlLimitFilter != null, e => e.ControlLimit <= input.MaxControlLimitFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter);

			var pagedAndFilteredRiskControls = filteredRiskControls
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var riskControls = from o in pagedAndFilteredRiskControls
                         join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetRiskControlForViewDto() {
							RiskControl = new RiskControlDto
							{
                                Description = o.Description,
                                Color = o.Color,
                                ControlLimit = o.ControlLimit,
                                Id = o.Id
							},
                         	RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
						};

            var totalCount = await filteredRiskControls.CountAsync();

            return new PagedResultDto<GetRiskControlForViewDto>(
                totalCount,
                await riskControls.ToListAsync()
            );
         }
		 
		 public async Task<GetRiskControlForViewDto> GetRiskControlForView(int id)
         {
            var riskControl = await _riskControlRepository.GetAsync(id);

            var output = new GetRiskControlForViewDto { RiskControl = ObjectMapper.Map<RiskControlDto>(riskControl) };

		    if (output.RiskControl.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskControl.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_RiskControls_Edit)]
		 public async Task<GetRiskControlForEditOutput> GetRiskControlForEdit(EntityDto input)
         {
            var riskControl = await _riskControlRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetRiskControlForEditOutput {RiskControl = ObjectMapper.Map<CreateOrEditRiskControlDto>(riskControl)};

		    if (output.RiskControl.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskControl.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditRiskControlDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskControls_Create)]
		 protected virtual async Task Create(CreateOrEditRiskControlDto input)
         {
            var riskControl = ObjectMapper.Map<RiskControl>(input);

			
			if (AbpSession.TenantId != null)
			{
				riskControl.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _riskControlRepository.InsertAsync(riskControl);
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskControls_Edit)]
		 protected virtual async Task Update(CreateOrEditRiskControlDto input)
         {
            var riskControl = await _riskControlRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, riskControl);
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskControls_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _riskControlRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetRiskControlsToExcel(GetAllRiskControlsForExcelInput input)
         {
			
			var filteredRiskControls = _riskControlRepository.GetAll()
						.Include( e => e.RiskHazardFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.Color.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ColorFilter),  e => e.Color == input.ColorFilter)
						.WhereIf(input.MinControlLimitFilter != null, e => e.ControlLimit >= input.MinControlLimitFilter)
						.WhereIf(input.MaxControlLimitFilter != null, e => e.ControlLimit <= input.MaxControlLimitFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter);

			var query = (from o in filteredRiskControls
                         join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetRiskControlForViewDto() { 
							RiskControl = new RiskControlDto
							{
                                Description = o.Description,
                                Color = o.Color,
                                ControlLimit = o.ControlLimit,
                                Id = o.Id
							},
                         	RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
						 });


            var riskControlListDtos = await query.ToListAsync();

            return _riskControlsExcelExporter.ExportToFile(riskControlListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_RiskControls)]
			public async Task<List<RiskControlRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown()
			{
				return await _lookup_riskHazardRepository.GetAll()
					.Select(riskHazard => new RiskControlRiskHazardLookupTableDto
					{
						Id = riskHazard.Id,
						DisplayName = riskHazard == null || riskHazard.Description == null ? "" : riskHazard.Description.ToString()
					}).ToListAsync();
			}
							
    }
}