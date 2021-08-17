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
	[AbpAuthorize(AppPermissions.Pages_RiskHazards)]
    public class RiskHazardsAppService : GRCAppServiceBase, IRiskHazardsAppService
    {
		 private readonly IRepository<RiskHazard> _riskHazardRepository;
		 private readonly IRiskHazardsExcelExporter _riskHazardsExcelExporter;
		 private readonly IRepository<RiskImpact,int> _lookup_riskImpactRepository;
		 private readonly IRepository<RiskType,int> _lookup_riskTypeRepository;
		 

		  public RiskHazardsAppService(IRepository<RiskHazard> riskHazardRepository, IRiskHazardsExcelExporter riskHazardsExcelExporter , IRepository<RiskImpact, int> lookup_riskImpactRepository, IRepository<RiskType, int> lookup_riskTypeRepository) 
		  {
			_riskHazardRepository = riskHazardRepository;
			_riskHazardsExcelExporter = riskHazardsExcelExporter;
			_lookup_riskImpactRepository = lookup_riskImpactRepository;
		_lookup_riskTypeRepository = lookup_riskTypeRepository;
		
		  }

		 public async Task<PagedResultDto<GetRiskHazardForViewDto>> GetAll(GetAllRiskHazardsInput input)
         {
			
			var filteredRiskHazards = _riskHazardRepository.GetAll()
						.Include( e => e.RiskImpactFk)
						.Include( e => e.RiskTypeFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.ExistingControls.Contains(input.Filter) || e.BaseRiskRatingName.Contains(input.Filter) || e.BaseRiskRatingColor.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.ContigencyPlan.Contains(input.Filter) || e.ResidualRiskRatingName.Contains(input.Filter) || e.ResidualRiskRatingColor.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinIsLegelConcernFilter != null, e => e.IsLegelConcern >= input.MinIsLegelConcernFilter)
						.WhereIf(input.MaxIsLegelConcernFilter != null, e => e.IsLegelConcern <= input.MaxIsLegelConcernFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ExistingControlsFilter),  e => e.ExistingControls == input.ExistingControlsFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BaseRiskRatingNameFilter),  e => e.BaseRiskRatingName == input.BaseRiskRatingNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BaseRiskRatingColorFilter),  e => e.BaseRiskRatingColor == input.BaseRiskRatingColorFilter)
						.WhereIf(input.MinBaseRiskMatrixToolIdFilter != null, e => e.BaseRiskMatrixToolId >= input.MinBaseRiskMatrixToolIdFilter)
						.WhereIf(input.MaxBaseRiskMatrixToolIdFilter != null, e => e.BaseRiskMatrixToolId <= input.MaxBaseRiskMatrixToolIdFilter)
						.WhereIf(input.MinIsBaseRiskAcceptableFilter != null, e => e.IsBaseRiskAcceptable >= input.MinIsBaseRiskAcceptableFilter)
						.WhereIf(input.MaxIsBaseRiskAcceptableFilter != null, e => e.IsBaseRiskAcceptable <= input.MaxIsBaseRiskAcceptableFilter)
						.WhereIf(input.MinIsContigencyPlanFilter != null, e => e.IsContigencyPlan >= input.MinIsContigencyPlanFilter)
						.WhereIf(input.MaxIsContigencyPlanFilter != null, e => e.IsContigencyPlan <= input.MaxIsContigencyPlanFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ContigencyPlanFilter),  e => e.ContigencyPlan == input.ContigencyPlanFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResidualRiskRatingNameFilter),  e => e.ResidualRiskRatingName == input.ResidualRiskRatingNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResidualRiskRatingColorFilter),  e => e.ResidualRiskRatingColor == input.ResidualRiskRatingColorFilter)
						.WhereIf(input.MinResidualRiskMatrixToolIdFilter != null, e => e.ResidualRiskMatrixToolId >= input.MinResidualRiskMatrixToolIdFilter)
						.WhereIf(input.MaxResidualRiskMatrixToolIdFilter != null, e => e.ResidualRiskMatrixToolId <= input.MaxResidualRiskMatrixToolIdFilter)
						.WhereIf(input.MinIsResidualRiskAcceptableFilter != null, e => e.IsResidualRiskAcceptable >= input.MinIsResidualRiskAcceptableFilter)
						.WhereIf(input.MaxIsResidualRiskAcceptableFilter != null, e => e.IsResidualRiskAcceptable <= input.MaxIsResidualRiskAcceptableFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskImpactTitleFilter), e => e.RiskImpactFk != null && e.RiskImpactFk.Title == input.RiskImpactTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskTypeTitleFilter), e => e.RiskTypeFk != null && e.RiskTypeFk.Title == input.RiskTypeTitleFilter);

			var pagedAndFilteredRiskHazards = filteredRiskHazards
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var riskHazards = from o in pagedAndFilteredRiskHazards
                         join o1 in _lookup_riskImpactRepository.GetAll() on o.RiskImpactId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_riskTypeRepository.GetAll() on o.RiskTypeId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetRiskHazardForViewDto() {
							RiskHazard = new RiskHazardDto
							{
                                Description = o.Description,
                                IsLegelConcern = o.IsLegelConcern,
                                ExistingControls = o.ExistingControls,
                                BaseRiskRatingName = o.BaseRiskRatingName,
                                BaseRiskRatingColor = o.BaseRiskRatingColor,
                                BaseRiskMatrixToolId = o.BaseRiskMatrixToolId,
                                IsBaseRiskAcceptable = o.IsBaseRiskAcceptable,
                                IsContigencyPlan = o.IsContigencyPlan,
                                FilePath = o.FilePath,
                                ContigencyPlan = o.ContigencyPlan,
                                ResidualRiskRatingName = o.ResidualRiskRatingName,
                                ResidualRiskRatingColor = o.ResidualRiskRatingColor,
                                ResidualRiskMatrixToolId = o.ResidualRiskMatrixToolId,
                                IsResidualRiskAcceptable = o.IsResidualRiskAcceptable,
                                Id = o.Id
							},
                         	RiskImpactTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                         	RiskTypeTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
						};

            var totalCount = await filteredRiskHazards.CountAsync();

            return new PagedResultDto<GetRiskHazardForViewDto>(
                totalCount,
                await riskHazards.ToListAsync()
            );
         }
		 
		 public async Task<GetRiskHazardForViewDto> GetRiskHazardForView(int id)
         {
            var riskHazard = await _riskHazardRepository.GetAsync(id);

            var output = new GetRiskHazardForViewDto { RiskHazard = ObjectMapper.Map<RiskHazardDto>(riskHazard) };

		    if (output.RiskHazard.RiskImpactId != null)
            {
                var _lookupRiskImpact = await _lookup_riskImpactRepository.FirstOrDefaultAsync((int)output.RiskHazard.RiskImpactId);
                output.RiskImpactTitle = _lookupRiskImpact?.Title?.ToString();
            }

		    if (output.RiskHazard.RiskTypeId != null)
            {
                var _lookupRiskType = await _lookup_riskTypeRepository.FirstOrDefaultAsync((int)output.RiskHazard.RiskTypeId);
                output.RiskTypeTitle = _lookupRiskType?.Title?.ToString();
            }
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_RiskHazards_Edit)]
		 public async Task<GetRiskHazardForEditOutput> GetRiskHazardForEdit(EntityDto input)
         {
            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetRiskHazardForEditOutput {RiskHazard = ObjectMapper.Map<CreateOrEditRiskHazardDto>(riskHazard)};

		    if (output.RiskHazard.RiskImpactId != null)
            {
                var _lookupRiskImpact = await _lookup_riskImpactRepository.FirstOrDefaultAsync((int)output.RiskHazard.RiskImpactId);
                output.RiskImpactTitle = _lookupRiskImpact?.Title?.ToString();
            }

		    if (output.RiskHazard.RiskTypeId != null)
            {
                var _lookupRiskType = await _lookup_riskTypeRepository.FirstOrDefaultAsync((int)output.RiskHazard.RiskTypeId);
                output.RiskTypeTitle = _lookupRiskType?.Title?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditRiskHazardDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskHazards_Create)]
		 protected virtual async Task Create(CreateOrEditRiskHazardDto input)
         {
            var riskHazard = ObjectMapper.Map<RiskHazard>(input);

			
			if (AbpSession.TenantId != null)
			{
				riskHazard.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _riskHazardRepository.InsertAsync(riskHazard);
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskHazards_Edit)]
		 protected virtual async Task Update(CreateOrEditRiskHazardDto input)
         {
            var riskHazard = await _riskHazardRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, riskHazard);
         }

		 [AbpAuthorize(AppPermissions.Pages_RiskHazards_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _riskHazardRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetRiskHazardsToExcel(GetAllRiskHazardsForExcelInput input)
         {
			
			var filteredRiskHazards = _riskHazardRepository.GetAll()
						.Include( e => e.RiskImpactFk)
						.Include( e => e.RiskTypeFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.ExistingControls.Contains(input.Filter) || e.BaseRiskRatingName.Contains(input.Filter) || e.BaseRiskRatingColor.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.ContigencyPlan.Contains(input.Filter) || e.ResidualRiskRatingName.Contains(input.Filter) || e.ResidualRiskRatingColor.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(input.MinIsLegelConcernFilter != null, e => e.IsLegelConcern >= input.MinIsLegelConcernFilter)
						.WhereIf(input.MaxIsLegelConcernFilter != null, e => e.IsLegelConcern <= input.MaxIsLegelConcernFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ExistingControlsFilter),  e => e.ExistingControls == input.ExistingControlsFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BaseRiskRatingNameFilter),  e => e.BaseRiskRatingName == input.BaseRiskRatingNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.BaseRiskRatingColorFilter),  e => e.BaseRiskRatingColor == input.BaseRiskRatingColorFilter)
						.WhereIf(input.MinBaseRiskMatrixToolIdFilter != null, e => e.BaseRiskMatrixToolId >= input.MinBaseRiskMatrixToolIdFilter)
						.WhereIf(input.MaxBaseRiskMatrixToolIdFilter != null, e => e.BaseRiskMatrixToolId <= input.MaxBaseRiskMatrixToolIdFilter)
						.WhereIf(input.MinIsBaseRiskAcceptableFilter != null, e => e.IsBaseRiskAcceptable >= input.MinIsBaseRiskAcceptableFilter)
						.WhereIf(input.MaxIsBaseRiskAcceptableFilter != null, e => e.IsBaseRiskAcceptable <= input.MaxIsBaseRiskAcceptableFilter)
						.WhereIf(input.MinIsContigencyPlanFilter != null, e => e.IsContigencyPlan >= input.MinIsContigencyPlanFilter)
						.WhereIf(input.MaxIsContigencyPlanFilter != null, e => e.IsContigencyPlan <= input.MaxIsContigencyPlanFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.FilePathFilter),  e => e.FilePath == input.FilePathFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ContigencyPlanFilter),  e => e.ContigencyPlan == input.ContigencyPlanFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResidualRiskRatingNameFilter),  e => e.ResidualRiskRatingName == input.ResidualRiskRatingNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ResidualRiskRatingColorFilter),  e => e.ResidualRiskRatingColor == input.ResidualRiskRatingColorFilter)
						.WhereIf(input.MinResidualRiskMatrixToolIdFilter != null, e => e.ResidualRiskMatrixToolId >= input.MinResidualRiskMatrixToolIdFilter)
						.WhereIf(input.MaxResidualRiskMatrixToolIdFilter != null, e => e.ResidualRiskMatrixToolId <= input.MaxResidualRiskMatrixToolIdFilter)
						.WhereIf(input.MinIsResidualRiskAcceptableFilter != null, e => e.IsResidualRiskAcceptable >= input.MinIsResidualRiskAcceptableFilter)
						.WhereIf(input.MaxIsResidualRiskAcceptableFilter != null, e => e.IsResidualRiskAcceptable <= input.MaxIsResidualRiskAcceptableFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskImpactTitleFilter), e => e.RiskImpactFk != null && e.RiskImpactFk.Title == input.RiskImpactTitleFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskTypeTitleFilter), e => e.RiskTypeFk != null && e.RiskTypeFk.Title == input.RiskTypeTitleFilter);

			var query = (from o in filteredRiskHazards
                         join o1 in _lookup_riskImpactRepository.GetAll() on o.RiskImpactId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         join o2 in _lookup_riskTypeRepository.GetAll() on o.RiskTypeId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()
                         
                         select new GetRiskHazardForViewDto() { 
							RiskHazard = new RiskHazardDto
							{
                                Description = o.Description,
                                IsLegelConcern = o.IsLegelConcern,
                                ExistingControls = o.ExistingControls,
                                BaseRiskRatingName = o.BaseRiskRatingName,
                                BaseRiskRatingColor = o.BaseRiskRatingColor,
                                BaseRiskMatrixToolId = o.BaseRiskMatrixToolId,
                                IsBaseRiskAcceptable = o.IsBaseRiskAcceptable,
                                IsContigencyPlan = o.IsContigencyPlan,
                                FilePath = o.FilePath,
                                ContigencyPlan = o.ContigencyPlan,
                                ResidualRiskRatingName = o.ResidualRiskRatingName,
                                ResidualRiskRatingColor = o.ResidualRiskRatingColor,
                                ResidualRiskMatrixToolId = o.ResidualRiskMatrixToolId,
                                IsResidualRiskAcceptable = o.IsResidualRiskAcceptable,
                                Id = o.Id
							},
                         	RiskImpactTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString(),
                         	RiskTypeTitle = s2 == null || s2.Title == null ? "" : s2.Title.ToString()
						 });


            var riskHazardListDtos = await query.ToListAsync();

            return _riskHazardsExcelExporter.ExportToFile(riskHazardListDtos);
         }


			[AbpAuthorize(AppPermissions.Pages_RiskHazards)]
			public async Task<List<RiskHazardRiskImpactLookupTableDto>> GetAllRiskImpactForTableDropdown()
			{
				return await _lookup_riskImpactRepository.GetAll()
					.Select(riskImpact => new RiskHazardRiskImpactLookupTableDto
					{
						Id = riskImpact.Id,
						DisplayName = riskImpact == null || riskImpact.Title == null ? "" : riskImpact.Title.ToString()
					}).ToListAsync();
			}
							
			[AbpAuthorize(AppPermissions.Pages_RiskHazards)]
			public async Task<List<RiskHazardRiskTypeLookupTableDto>> GetAllRiskTypeForTableDropdown()
			{
				return await _lookup_riskTypeRepository.GetAll()
					.Select(riskType => new RiskHazardRiskTypeLookupTableDto
					{
						Id = riskType.Id,
						DisplayName = riskType == null || riskType.Title == null ? "" : riskType.Title.ToString()
					}).ToListAsync();
			}
							
    }
}