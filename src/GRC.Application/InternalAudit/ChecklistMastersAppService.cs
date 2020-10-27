

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.InternalAudit.Exporting;
using GRC.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_ChecklistMasters)]
    public class ChecklistMastersAppService : GRCAppServiceBase, IChecklistMastersAppService
    {
		 private readonly IRepository<ChecklistMaster> _checklistMasterRepository;
		private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
		private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
		private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;

		private readonly IChecklistMastersExcelExporter _checklistMastersExcelExporter;
		 

		  public ChecklistMastersAppService(IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository,IRepository<ChecklistQuestion> checklistQuestionRepository,IRepository<ChecklistSubClause> checklistSubClauseRepository, IRepository<ChecklistMaster> checklistMasterRepository, IChecklistMastersExcelExporter checklistMastersExcelExporter ) 
		  {
			_checklistMasterRepository = checklistMasterRepository;
			_checklistMastersExcelExporter = checklistMastersExcelExporter;
			_checklistSubClauseRepository = checklistSubClauseRepository;
			_checklistQuestionRepository = checklistQuestionRepository;
			_checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
		  }

		 public async Task<PagedResultDto<GetChecklistMasterForViewDto>> GetAll(GetAllChecklistMastersInput input)
         {
			
			var filteredChecklistMasters = _checklistMasterRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MainClauseTitle.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MainClauseTitleFilter),  e => e.MainClauseTitle == input.MainClauseTitleFilter)
						.WhereIf(input.MinManagementSystemTypeIdFilter != null, e => e.ManagementSystemTypeId >= input.MinManagementSystemTypeIdFilter)
						.WhereIf(input.MaxManagementSystemTypeIdFilter != null, e => e.ManagementSystemTypeId <= input.MaxManagementSystemTypeIdFilter);

			var pagedAndFilteredChecklistMasters = filteredChecklistMasters
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var checklistMasters = from o in pagedAndFilteredChecklistMasters
                         select new GetChecklistMasterForViewDto() {
							ChecklistMaster = new ChecklistMasterDto
							{
                                MainClauseTitle = o.MainClauseTitle,
                                ManagementSystemTypeId = o.ManagementSystemTypeId,
                                Id = o.Id
							}
						};

            var totalCount = await filteredChecklistMasters.CountAsync();

            return new PagedResultDto<GetChecklistMasterForViewDto>(
                totalCount,
                await checklistMasters.ToListAsync()
            );
         }
		 
		 public async Task<GetChecklistMasterForViewDto> GetChecklistMasterForView(int id)
         {
            var checklistMaster = await _checklistMasterRepository.GetAsync(id);

            var output = new GetChecklistMasterForViewDto { ChecklistMaster = ObjectMapper.Map<ChecklistMasterDto>(checklistMaster) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ChecklistMasters_Edit)]
		 public async Task<GetChecklistMasterForEditOutput> GetChecklistMasterForEdit(EntityDto input)
         {
            var checklistMaster = await _checklistMasterRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetChecklistMasterForEditOutput {ChecklistMaster = ObjectMapper.Map<CreateOrEditChecklistMasterDto>(checklistMaster)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditChecklistMasterDto input)
         {
			int clmId=0;
			int cIsd=0;
			int cIq=0;
		
			if (input.Id == null)
			{
				for (int i=0; i < input.ChecklistMasterList.Count;i++)
				{
					var checklistMaster = ObjectMapper.Map<ChecklistMaster>(input.ChecklistMasterList[i]);
					

					if (AbpSession.TenantId != null)
			 		{
						checklistMaster.TenantId = (int?)AbpSession.TenantId;
					}


					clmId = await _checklistMasterRepository.InsertOrUpdateAndGetIdAsync(checklistMaster);
					for(int j= 0 ; j < input.ChecklistMasterList[i].ChecklistSubClause.Count; j++)
					{

					
							var ChecklistSubClause = ObjectMapper.Map<ChecklistSubClause>(input.ChecklistMasterList[i].ChecklistSubClause[j]);
							ChecklistSubClause.ChecklistMasterId = clmId;

							cIsd = await _checklistSubClauseRepository.InsertOrUpdateAndGetIdAsync(ChecklistSubClause);

						for (int k = 0; k < input.ChecklistMasterList[i].ChecklistSubClause[j].ChecklistQuestion.Count; k++)
						{
							
								var ChecklistQuestion = ObjectMapper.Map<ChecklistQuestion>(input.ChecklistMasterList[i].ChecklistSubClause[j].ChecklistQuestion[k]);
								ChecklistQuestion.ChecklistSubClauseId = cIsd;

								cIq = await _checklistQuestionRepository.InsertOrUpdateAndGetIdAsync(ChecklistQuestion);
							if (input.ChecklistMasterList[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess != null)
							{
								for (int l = 0; l < input.ChecklistMasterList[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess.Count; l++)
								{

									var SelectedChecklistQuestionOrganizationProcess = ObjectMapper.Map<ChecklistQuestionOrganizationProcess>(input.ChecklistMasterList[i].ChecklistSubClause[j].ChecklistQuestion[k].SelectedChecklistQuestionOrganizationProcess[l]);
									SelectedChecklistQuestionOrganizationProcess.ChecklistQuestionId = cIq;

									await _checklistQuestionOrganizationProcessRepository.InsertOrUpdateAndGetIdAsync(SelectedChecklistQuestionOrganizationProcess);

								}
							}
						}
					}
				}
				//foreach (var item in input.MemberedAuditTeam)
				//{
				//	var InternalAuditPlanAuditTeam = new InternalAuditPlanAuditTeam();
				//	InternalAuditPlanAuditTeam.InternalAuditPlanId = id;
				//	InternalAuditPlanAuditTeam.AuditTeamId = Convert.ToInt32(item);

				//	await _internalAuditPlanAuditTeamRepository.InsertAsync(InternalAuditPlanAuditTeam);
				//}
			}
			//else
			//{

			//	var InternalAuditPlanAuditors = (from a in _internalAuditPlanAuditorRepository.GetAll()
			//									 join i in _internalAuditPlanRepository.GetAll() on a.InternalAuditPlanId equals i.Id
			//									 where a.InternalAuditPlanId == input.Id
			//									 select a).ToList();
			//	foreach (var item in InternalAuditPlanAuditors)
			//	{
			//		_internalAuditPlanAuditorRepository.Delete(item);

			//	}
			//	var InternalAuditPlanAuditTeams = (from a in _internalAuditPlanAuditTeamRepository.GetAll()
			//									   join i in _internalAuditPlanRepository.GetAll() on a.InternalAuditPlanId equals i.Id
			//									   where a.InternalAuditPlanId == input.Id
			//									   select a).ToList();
			//	foreach (var item in InternalAuditPlanAuditTeams)
			//	{
			//		_internalAuditPlanAuditTeamRepository.Delete(item);
			//	}
			//	foreach (var item in input.MemberedAuditor)
			//	{
			//		var InternalAuditPlanAuditor = new InternalAuditPlanAuditor();
			//		InternalAuditPlanAuditor.InternalAuditPlanId = id;
			//		InternalAuditPlanAuditor.AuditorId = Convert.ToInt64(item);

			//		await _internalAuditPlanAuditorRepository.InsertAsync(InternalAuditPlanAuditor);
			//	}
			//	foreach (var item in input.MemberedAuditTeam)
			//	{
			//		var InternalAuditPlanAuditTeam = new InternalAuditPlanAuditTeam();
			//		InternalAuditPlanAuditTeam.InternalAuditPlanId = id;
			//		InternalAuditPlanAuditTeam.AuditTeamId = Convert.ToInt32(item);

			//		await _internalAuditPlanAuditTeamRepository.InsertAsync(InternalAuditPlanAuditTeam);
			//	}
			//}

			//         if(input.Id == null){
			//	await Create(input);
			//}
			//else{
			//	await Update(input);
			//}
		}

		[AbpAuthorize(AppPermissions.Pages_ChecklistMasters_Create)]
		 protected virtual async Task Create(CreateOrEditChecklistMasterDto input)
         {
            var checklistMaster = ObjectMapper.Map<ChecklistMaster>(input);

			
			if (AbpSession.TenantId != null)
			{
				checklistMaster.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _checklistMasterRepository.InsertAsync(checklistMaster);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistMasters_Edit)]
		 protected virtual async Task Update(CreateOrEditChecklistMasterDto input)
         {
            var checklistMaster = await _checklistMasterRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, checklistMaster);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistMasters_Delete)]
         public async Task Delete(EntityDto input)
         {
            await _checklistMasterRepository.DeleteAsync(input.Id);
         } 

		public async Task<FileDto> GetChecklistMastersToExcel(GetAllChecklistMastersForExcelInput input)
         {
			
			var filteredChecklistMasters = _checklistMasterRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.MainClauseTitle.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.MainClauseTitleFilter),  e => e.MainClauseTitle == input.MainClauseTitleFilter)
						.WhereIf(input.MinManagementSystemTypeIdFilter != null, e => e.ManagementSystemTypeId >= input.MinManagementSystemTypeIdFilter)
						.WhereIf(input.MaxManagementSystemTypeIdFilter != null, e => e.ManagementSystemTypeId <= input.MaxManagementSystemTypeIdFilter);

			var query = (from o in filteredChecklistMasters
                         select new GetChecklistMasterForViewDto() { 
							ChecklistMaster = new ChecklistMasterDto
							{
                                MainClauseTitle = o.MainClauseTitle,
                                ManagementSystemTypeId = o.ManagementSystemTypeId,
                                Id = o.Id
							}
						 });


            var checklistMasterListDtos = await query.ToListAsync();

            return _checklistMastersExcelExporter.ExportToFile(checklistMasterListDtos);
         }


    }
}