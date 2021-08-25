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
	[AbpAuthorize(AppPermissions.Pages_RiskActivities)]
    public class RiskActivitiesAppService : GRCAppServiceBase, IRiskActivitiesAppService
    {
		 private readonly IRepository<RiskActivity> _riskActivityRepository;
		 private readonly IRiskActivitiesExcelExporter _riskActivitiesExcelExporter;
		 private readonly IRepository<Risk,int> _lookup_riskRepository;
		 

		  public RiskActivitiesAppService(IRepository<RiskActivity> riskActivityRepository, IRiskActivitiesExcelExporter riskActivitiesExcelExporter , IRepository<Risk, int> lookup_riskRepository) 
		  {
			_riskActivityRepository = riskActivityRepository;
			_riskActivitiesExcelExporter = riskActivitiesExcelExporter;
			_lookup_riskRepository = lookup_riskRepository;
		
		  }

		 public async Task<PagedResultDto<GetRiskActivityForViewDto>> GetAll(GetAllRiskActivitiesInput input)
         {
			
			var filteredRiskActivities = _riskActivityRepository.GetAll()
						.Include( e => e.RiskFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Activity.Contains(input.Filter) || e.Impact.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ActivityFilter),  e => e.Activity == input.ActivityFilter)
						.WhereIf(input.MinActiviyTypeFilter != null, e => e.ActiviyType >= input.MinActiviyTypeFilter)
						.WhereIf(input.MaxActiviyTypeFilter != null, e => e.ActiviyType <= input.MaxActiviyTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ImpactFilter),  e => e.Impact == input.ImpactFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskTitleFilter), e => e.RiskFk != null && e.RiskFk.Title == input.RiskTitleFilter);

			var pagedAndFilteredRiskActivities = filteredRiskActivities
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var riskActivities = from o in pagedAndFilteredRiskActivities
                         join o1 in _lookup_riskRepository.GetAll() on o.RiskId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetRiskActivityForViewDto() {
							RiskActivity = new RiskActivityDto
							{
                                Activity = o.Activity,
                                ActiviyType = o.ActiviyType,
                                Impact = o.Impact,
                                Id = o.Id
							},
                         	RiskTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
						};

            var totalCount = await filteredRiskActivities.CountAsync();

            return new PagedResultDto<GetRiskActivityForViewDto>(
                totalCount,
                await riskActivities.ToListAsync()
            );
         }
		 
		 public async Task<GetRiskActivityForViewDto> GetRiskActivityForView(int id)
         {
            var riskActivity = await _riskActivityRepository.GetAsync(id);

            var output = new GetRiskActivityForViewDto { RiskActivity = ObjectMapper.Map<RiskActivityDto>(riskActivity) };

		    if (output.RiskActivity.RiskId != null)
            {
                var _lookupRisk = await _lookup_riskRepository.FirstOrDefaultAsync((int)output.RiskActivity.RiskId);
                output.RiskTitle = _lookupRisk?.Title?.ToString();
            }
			
            return output;
         }

		public async Task<GetRiskActivityForViewDto> GetRiskActivity(int id)
		{

			var output = new GetRiskActivityForViewDto { RiskActivities = ObjectMapper.Map<List<RiskActivityDto>>((from ra in _riskActivityRepository.GetAll()
																												   where ra.RiskId == id
																												   select ra).ToList())
		                                               };
			return output;
		}

		[AbpAuthorize(AppPermissions.Pages_RiskActivities_Edit)]
		 public async Task<GetRiskActivityForEditOutput> GetRiskActivityForEdit(EntityDto input)
         {
            var riskActivity = await _riskActivityRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetRiskActivityForEditOutput {RiskActivity = ObjectMapper.Map<CreateOrEditRiskActivityDto>(riskActivity)};

		    if (output.RiskActivity.RiskId != null)
            {
                var _lookupRisk = await _lookup_riskRepository.FirstOrDefaultAsync((int)output.RiskActivity.RiskId);
                output.RiskTitle = _lookupRisk?.Title?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditRiskActivityDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskActivities_Create)]
		 protected virtual async Task Create(CreateOrEditRiskActivityDto input)
         {
            var riskActivity = ObjectMapper.Map<RiskActivity>(input);

			
			if (AbpSession.TenantId != null)
			{
				riskActivity.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _riskActivityRepository.InsertAsync(riskActivity);
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskActivities_Edit)]
		 protected virtual async Task Update(CreateOrEditRiskActivityDto input)
         {
            var riskActivity = await _riskActivityRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, riskActivity);
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskActivities_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _riskActivityRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetRiskActivitiesToExcel(GetAllRiskActivitiesForExcelInput input)
         {
			
			var filteredRiskActivities = _riskActivityRepository.GetAll()
						.Include( e => e.RiskFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Activity.Contains(input.Filter) || e.Impact.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ActivityFilter),  e => e.Activity == input.ActivityFilter)
						.WhereIf(input.MinActiviyTypeFilter != null, e => e.ActiviyType >= input.MinActiviyTypeFilter)
						.WhereIf(input.MaxActiviyTypeFilter != null, e => e.ActiviyType <= input.MaxActiviyTypeFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ImpactFilter),  e => e.Impact == input.ImpactFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskTitleFilter), e => e.RiskFk != null && e.RiskFk.Title == input.RiskTitleFilter);

			var query = (from o in filteredRiskActivities
                         join o1 in _lookup_riskRepository.GetAll() on o.RiskId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetRiskActivityForViewDto() { 
							RiskActivity = new RiskActivityDto
							{
                                Activity = o.Activity,
                                ActiviyType = o.ActiviyType,
                                Impact = o.Impact,
                                Id = o.Id
							},
                         	RiskTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
						 });


            var riskActivityListDtos = await query.ToListAsync();

            return _riskActivitiesExcelExporter.ExportToFile(riskActivityListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_RiskActivities)]
			public async Task<List<RiskActivityRiskLookupTableDto>> GetAllRiskForTableDropdown()
			{
				return await _lookup_riskRepository.GetAll()
					.Select(risk => new RiskActivityRiskLookupTableDto
					{
						Id = risk.Id,
						DisplayName = risk == null || risk.Title == null ? "" : risk.Title.ToString()
					}).ToListAsync();
			}
							
    }
}