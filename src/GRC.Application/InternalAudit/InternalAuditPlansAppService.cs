

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Abp.UI;
using Microsoft.Data.SqlClient;
using GRC.StoreProcedure;

namespace GRC.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_InternalAuditPlans)]
    public class InternalAuditPlansAppService : GRCAppServiceBase, IInternalAuditPlansAppService
    {
		 private readonly IRepository<InternalAuditPlan> _internalAuditPlanRepository;
		private readonly IRepository<InternalAuditPlanAuditor> _internalAuditPlanAuditorRepository;
		private readonly IRepository<InternalAuditPlanAuditTeam> _internalAuditPlanAuditTeamRepository;
		private readonly IRepository<InternalAuditSchedule> _internalAuditScheduleRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;

		public InternalAuditPlansAppService(IStoreProcedureRepository storeProcedureRepository,IRepository<InternalAuditSchedule> internalAuditScheduleRepository,IRepository<InternalAuditPlan> internalAuditPlanRepository , IRepository<InternalAuditPlanAuditor> internalAuditPlanAuditorRepository, IRepository<InternalAuditPlanAuditTeam> internalAuditPlanAuditTeamRepository) 
		  {
			_internalAuditPlanRepository = internalAuditPlanRepository;
			_internalAuditPlanAuditorRepository = internalAuditPlanAuditorRepository;
			_internalAuditPlanAuditTeamRepository = internalAuditPlanAuditTeamRepository;
			_internalAuditScheduleRepository = internalAuditScheduleRepository;
			_storeProcedureRepository = storeProcedureRepository;
		  }

		 public async Task<PagedResultDto<GetInternalAuditPlanForViewDto>> GetAll(GetAllInternalAuditPlansInput input)
         {
			
			var filteredInternalAuditPlans = _internalAuditPlanRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false )
						.WhereIf(input.MinInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId >= input.MinInternalAuditScheduleIdFilter)
						.WhereIf(input.MaxInternalAuditScheduleIdFilter != null, e => e.InternalAuditScheduleId <= input.MaxInternalAuditScheduleIdFilter)
						.WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
						.WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
						.WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
						.WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter);

			var pagedAndFilteredInternalAuditPlans = filteredInternalAuditPlans
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var internalAuditPlans = from o in pagedAndFilteredInternalAuditPlans
                         select new GetInternalAuditPlanForViewDto() {
							InternalAuditPlan = new InternalAuditPlanDto
							{
                                InternalAuditScheduleId = o.InternalAuditScheduleId,
                                StartDate = o.StartDate,
                                EndDate = o.EndDate,
                                Id = o.Id
							}
						};

            var totalCount = await filteredInternalAuditPlans.CountAsync();

            return new PagedResultDto<GetInternalAuditPlanForViewDto>(
                totalCount,
                await internalAuditPlans.ToListAsync()
            );
         }
		 
		 public async Task<GetInternalAuditPlanForViewDto> GetInternalAuditPlanForView(int id)
         {
            var internalAuditPlan = await _internalAuditPlanRepository.GetAsync(id);

            var output = new GetInternalAuditPlanForViewDto { InternalAuditPlan = ObjectMapper.Map<InternalAuditPlanDto>(internalAuditPlan) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlans_Edit)]
		 public async Task<GetInternalAuditPlanForEditOutput> GetInternalAuditPlanForEdit(EntityDto input)
         {
				var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetInternalAuditPlanForEditOutput {InternalAuditPlan = ObjectMapper.Map<CreateOrEditInternalAuditPlanDto>(internalAuditPlan)};
			
            return output;
         }
		[IgnoreAntiforgeryToken]
		public async Task<object> CreateOrEdit(CreateOrEditInternalAuditPlanDto input)
         {
			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
			//var IsPlanExist = (from a in _internalAuditPlanRepository.GetAll()
			//				   where a.InternalAuditScheduleId == input.InternalAuditScheduleId
			//				   select a).FirstOrDefault();
			//if(IsPlanExist!=null)
			//         {
			//	throw new UserFriendlyException(L("InternalPlanAlreadyExist"));

			//}
			if (input.Id == null)
			{
				var internalAuditSchedule = await _internalAuditScheduleRepository.FirstOrDefaultAsync(input.InternalAuditScheduleId);
				internalAuditSchedule.Status = 2;
				
				await _internalAuditScheduleRepository.InsertOrUpdateAsync(internalAuditSchedule);
			}
			var internalAuditPlan = ObjectMapper.Map<InternalAuditPlan>(input);
			if (AbpSession.TenantId != null)
			{
				internalAuditPlan.TenantId = (int?)AbpSession.TenantId;
			}
			var id = await _internalAuditPlanRepository.InsertOrUpdateAndGetIdAsync(internalAuditPlan);
            if (input.Id == null)
            {
                foreach (var item in input.MemberedAuditor)
				{
				//	var Auditor= await _internalAuditPlanAuditorRepository.FirstOrDefaultAsync((int)item);
					//if (Auditor == null)
					//{
						var InternalAuditPlanAuditor = new InternalAuditPlanAuditor();
						InternalAuditPlanAuditor.InternalAuditPlanId = id;
						InternalAuditPlanAuditor.AuditorId = Convert.ToInt64(item);

						await _internalAuditPlanAuditorRepository.InsertAsync(InternalAuditPlanAuditor);
				//	}
				}
				if (input.MemberedAuditTeam != null)
				{
					foreach (var item in input.MemberedAuditTeam)
					{
						//var AuditTeam = await _internalAuditPlanAuditTeamRepository.FirstOrDefaultAsync((int)item);
						//if (AuditTeam == null)
						//{
						var InternalAuditPlanAuditTeam = new InternalAuditPlanAuditTeam();
						InternalAuditPlanAuditTeam.InternalAuditPlanId = id;
						InternalAuditPlanAuditTeam.AuditTeamId = Convert.ToInt32(item);

						await _internalAuditPlanAuditTeamRepository.InsertAsync(InternalAuditPlanAuditTeam);
						//	}
					}
				}
            }
            else
            {

                var InternalAuditPlanAuditors = (from a in _internalAuditPlanAuditorRepository.GetAll()
                                                 join i in _internalAuditPlanRepository.GetAll() on a.InternalAuditPlanId equals i.Id
                                                 where a.InternalAuditPlanId == input.Id
                                                 select a).ToList();
                foreach (var item in InternalAuditPlanAuditors)
                {
                    _internalAuditPlanAuditorRepository.Delete(item);

                }
                var InternalAuditPlanAuditTeams = (from a in _internalAuditPlanAuditTeamRepository.GetAll()
                                                   join i in _internalAuditPlanRepository.GetAll() on a.InternalAuditPlanId equals i.Id
                                                   where a.InternalAuditPlanId == input.Id
                                                   select a).ToList();
                foreach (var item in InternalAuditPlanAuditTeams)
                {
                    _internalAuditPlanAuditTeamRepository.Delete(item);
                }
				if (input.MemberedAuditor != null)
				{
					foreach (var item in input.MemberedAuditor)
					{
						var InternalAuditPlanAuditor = new InternalAuditPlanAuditor();
						InternalAuditPlanAuditor.InternalAuditPlanId = id;
						InternalAuditPlanAuditor.AuditorId = Convert.ToInt64(item);

						await _internalAuditPlanAuditorRepository.InsertAsync(InternalAuditPlanAuditor);
					}
				}
				if (input.MemberedAuditTeam != null)
				{
					foreach (var item in input.MemberedAuditTeam)
					{
						var InternalAuditPlanAuditTeam = new InternalAuditPlanAuditTeam();
						InternalAuditPlanAuditTeam.InternalAuditPlanId = id;
						InternalAuditPlanAuditTeam.AuditTeamId = Convert.ToInt32(item);

						await _internalAuditPlanAuditTeamRepository.InsertAsync(InternalAuditPlanAuditTeam);
					}
				}
            }

            return id;
		}

		
		[AbpAuthorize(AppPermissions.Pages_InternalAuditPlans_Create)]
		 protected virtual async Task Create(CreateOrEditInternalAuditPlanDto input)
         {
            var internalAuditPlan = ObjectMapper.Map<InternalAuditPlan>(input);

			
			
		

            await _internalAuditPlanRepository.InsertOrUpdateAndGetIdAsync(internalAuditPlan);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlans_Edit)]
		 protected virtual async Task Update(CreateOrEditInternalAuditPlanDto input)
         {
            var internalAuditPlan = await _internalAuditPlanRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, internalAuditPlan);
         }

		 [AbpAuthorize(AppPermissions.Pages_InternalAuditPlans_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _internalAuditPlanRepository.DeleteAsync(input.Id);
         }

		public async Task<List<dynamic>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
			return await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters);


		}
	}
}