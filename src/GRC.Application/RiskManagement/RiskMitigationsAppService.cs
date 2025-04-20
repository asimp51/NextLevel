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
using GRC.MRM;

namespace GRC.RiskManagement
{
    public class RiskMitigationsAppService : GRCAppServiceBase, IRiskMitigationsAppService
    {
		 private readonly IRepository<RiskMitigation> _riskMitigationRepository;
		 private readonly IRiskMitigationsExcelExporter _riskMitigationsExcelExporter;
		 private readonly IRepository<RiskHazard,int> _lookup_riskHazardRepository;
		 

		  public RiskMitigationsAppService(IRepository<RiskMitigation> riskMitigationRepository, IRiskMitigationsExcelExporter riskMitigationsExcelExporter , IRepository<RiskHazard, int> lookup_riskHazardRepository) 
		  {
			_riskMitigationRepository = riskMitigationRepository;
			_riskMitigationsExcelExporter = riskMitigationsExcelExporter;
			_lookup_riskHazardRepository = lookup_riskHazardRepository;
		
		  }

		 public async Task<PagedResultDto<GetRiskMitigationForViewDto>> GetAll(GetAllRiskMitigationsInput input)
         {
			
			var filteredRiskMitigations = _riskMitigationRepository.GetAll()
						.Include( e => e.RiskHazardFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
						.WhereIf(input.MinControlIdFilter != null, e => e.ControlId >= input.MinControlIdFilter)
						.WhereIf(input.MaxControlIdFilter != null, e => e.ControlId <= input.MaxControlIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter);

			var pagedAndFilteredRiskMitigations = filteredRiskMitigations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var riskMitigations = from o in pagedAndFilteredRiskMitigations
                         join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetRiskMitigationForViewDto() {
							RiskMitigation = new RiskMitigationDto
							{
                                ControlId = o.ControlId,
                                Description = o.Description,
                                Id = o.Id
							},
                         	RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
						};

            var totalCount = await filteredRiskMitigations.CountAsync();

            return new PagedResultDto<GetRiskMitigationForViewDto>(
                totalCount,
                await riskMitigations.ToListAsync()
            );
         }
		 
		 public async Task<GetRiskMitigationForViewDto> GetRiskMitigationForView(int id)
         {
            var riskMitigation = await _riskMitigationRepository.GetAsync(id);

            var output = new GetRiskMitigationForViewDto { RiskMitigation = ObjectMapper.Map<RiskMitigationDto>(riskMitigation) };

		    if (output.RiskMitigation.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskMitigation.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }
			
            return output;
         }
		 
		 public async Task<GetRiskMitigationForEditOutput> GetRiskMitigationForEdit(EntityDto input)
         {
            var riskMitigation = await _riskMitigationRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetRiskMitigationForEditOutput {RiskMitigation = ObjectMapper.Map<CreateOrEditRiskMitigationDto>(riskMitigation)};

		    if (output.RiskMitigation.RiskHazardId != null)
            {
                var _lookupRiskHazard = await _lookup_riskHazardRepository.FirstOrDefaultAsync((int)output.RiskMitigation.RiskHazardId);
                output.RiskHazardDescription = _lookupRiskHazard?.Description?.ToString();
            }
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditRiskMitigationDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 protected virtual async Task Create(CreateOrEditRiskMitigationDto input)
         {
            var riskMitigation = ObjectMapper.Map<RiskMitigation>(input);

			
			if (AbpSession.TenantId != null)
			{
				riskMitigation.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _riskMitigationRepository.InsertAsync(riskMitigation);
         }

		 protected virtual async Task Update(CreateOrEditRiskMitigationDto input)
         {
            var riskMitigation = await _riskMitigationRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, riskMitigation);
         }

         public async Task Delete(EntityDto input)
         {
            //var mitigation = (from h in _riskHazardRepository.GetAll()
            //                  join m in _riskMitigationRepository.GetAll() on h.Id equals m.RiskHazardId
            //where h.Id == todolist.MasterRecordId && (string.Equals(m.Description, todolist.Description, StringComparison.OrdinalIgnoreCase) || string.Equals(m.Description, todolist.Title, StringComparison.OrdinalIgnoreCase))
            //select m).FirstOrDefault();
            //if (mitigation != null)
            //{
            //    mitigation.TaskAssigned = false;
            //    await _riskMitigationRepository.UpdateAsync(mitigation);
            //}
            await _riskMitigationRepository.DeleteAsync(input.Id);
        }
        public async Task<FileDto> GetRiskMitigationsToExcel(GetAllRiskMitigationsForExcelInput input)
        {
			
			var filteredRiskMitigations = _riskMitigationRepository.GetAll()
						.Include( e => e.RiskHazardFk)
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter))
						.WhereIf(input.MinControlIdFilter != null, e => e.ControlId >= input.MinControlIdFilter)
						.WhereIf(input.MaxControlIdFilter != null, e => e.ControlId <= input.MaxControlIdFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.RiskHazardDescriptionFilter), e => e.RiskHazardFk != null && e.RiskHazardFk.Description == input.RiskHazardDescriptionFilter);

			var query = (from o in filteredRiskMitigations
                         join o1 in _lookup_riskHazardRepository.GetAll() on o.RiskHazardId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()
                         
                         select new GetRiskMitigationForViewDto() { 
							RiskMitigation = new RiskMitigationDto
							{
                                ControlId = o.ControlId,
                                Description = o.Description,
                                Id = o.Id
							},
                         	RiskHazardDescription = s1 == null || s1.Description == null ? "" : s1.Description.ToString()
						 });


            var riskMitigationListDtos = await query.ToListAsync();

            return _riskMitigationsExcelExporter.ExportToFile(riskMitigationListDtos);
         }


			public async Task<List<RiskMitigationRiskHazardLookupTableDto>> GetAllRiskHazardForTableDropdown()
			{
				return await _lookup_riskHazardRepository.GetAll()
					.Select(riskHazard => new RiskMitigationRiskHazardLookupTableDto
					{
						Id = riskHazard.Id,
						DisplayName = riskHazard == null || riskHazard.Description == null ? "" : riskHazard.Description.ToString()
					}).ToListAsync();
			}
							
    }
}