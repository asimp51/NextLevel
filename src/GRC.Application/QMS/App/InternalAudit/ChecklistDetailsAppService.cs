

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.QMS.App.InternalAudit.Exporting;
using GRC.QMS.App.InternalAudit.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using GRC.InternalAudit;
using Abp.Domain.Uow;
using Abp.UI;

namespace GRC.QMS.App.InternalAudit
{
	[AbpAuthorize(AppPermissions.Pages_ChecklistDetails)]
    public class ChecklistDetailsAppService : GRCAppServiceBase, IChecklistDetailsAppService
    {
		 private readonly IRepository<ChecklistDetail> _checklistDetailRepository;
		 private readonly IChecklistDetailsExcelExporter _checklistDetailsExcelExporter;
		private readonly IRepository<ChecklistMaster> _checklistMasterRepository;
		private readonly IRepository<ChecklistSubClause> _checklistSubClauseRepository;
		private readonly IRepository<ChecklistQuestion> _checklistQuestionRepository;
		private readonly IRepository<ChecklistQuestionOrganizationProcess> _checklistQuestionOrganizationProcessRepository;
		private readonly IRepository<OrganizationProcess> _organizationProcessRepository;
		private readonly IUnitOfWorkManager _unitOfWorkManager;
		private readonly IRepository<InternalAuditPlanChecklist> _internalAuditPlanChecklistRepository;

		public ChecklistDetailsAppService(IRepository<InternalAuditPlanChecklist> internalAuditPlanChecklistRepository,IUnitOfWorkManager unitOfWorkManager,IRepository<OrganizationProcess> organizationProcessRepository,IRepository<ChecklistQuestionOrganizationProcess> checklistQuestionOrganizationProcessRepository, IRepository<ChecklistQuestion> checklistQuestionRepository, IRepository<ChecklistSubClause> checklistSubClauseRepository, IRepository<ChecklistMaster> checklistMasterRepository, IRepository<ChecklistDetail> checklistDetailRepository, IChecklistDetailsExcelExporter checklistDetailsExcelExporter ) 
		  {
			_checklistDetailRepository = checklistDetailRepository;
			_checklistDetailsExcelExporter = checklistDetailsExcelExporter;
			_checklistMasterRepository = checklistMasterRepository;
			_checklistSubClauseRepository = checklistSubClauseRepository;
			_checklistQuestionRepository = checklistQuestionRepository;
			_checklistQuestionOrganizationProcessRepository = checklistQuestionOrganizationProcessRepository;
			_organizationProcessRepository = organizationProcessRepository;
			_unitOfWorkManager = unitOfWorkManager;
			_internalAuditPlanChecklistRepository = internalAuditPlanChecklistRepository;
		}

		 public async Task<PagedResultDto<GetChecklistDetailForViewDto>> GetAll(GetAllChecklistDetailsInput input)
         {
			IQueryable<ChecklistDetail> filteredChecklistDetails = null ;
			if (input.Filter == "1")
			{
				filteredChecklistDetails = (from cld in _checklistDetailRepository.GetAll()
											where cld.IsClause == true
											select cld).AsQueryable();
						
			}
			else if(input.Filter == "2")

			{
				filteredChecklistDetails = (from cld in _checklistDetailRepository.GetAll()
											where cld.IsProcess == true
											select cld).AsQueryable();
			}
            else
            {
				filteredChecklistDetails = _checklistDetailRepository.GetAll();

			}
			var pagedAndFilteredChecklistDetails = filteredChecklistDetails
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var checklistDetails = from o in pagedAndFilteredChecklistDetails
                         select new GetChecklistDetailForViewDto() {
							ChecklistDetail = new ChecklistDetailDto
							{
                                ChecklistName = o.ChecklistName,
                                Description = o.Description,
                                Id = o.Id,
								CreationTime=o.CreationTime

							}
						};

            var totalCount = await filteredChecklistDetails.CountAsync();

            return new PagedResultDto<GetChecklistDetailForViewDto>(
                totalCount,
                await checklistDetails.ToListAsync()
            );
         }
		 
		 public async Task<GetChecklistDetailForViewDto> GetChecklistDetailForView(int id)
         {
            var checklistDetail = await _checklistDetailRepository.GetAsync(id);

            var output = new GetChecklistDetailForViewDto { ChecklistDetail = ObjectMapper.Map<ChecklistDetailDto>(checklistDetail) };
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Edit)]
		 public async Task<GetChecklistDetailForEditOutput> GetChecklistDetailForEdit(EntityDto input)
         {
            var checklistDetail = await _checklistDetailRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetChecklistDetailForEditOutput {ChecklistDetail = ObjectMapper.Map<CreateOrEditChecklistDetailDto>(checklistDetail)};
			
            return output;
         }
		[UnitOfWork]
		public async Task CreateOrEdit(CreateOrEditChecklistDetailDto input)
		{
			int cldId = 0;
			int clmId = 0;
			int cIsd = 0;
			int cIq = 0;
			
				//if (input.Id == null)
				//{
				var checklistdetails = new ChecklistDetailDto
				{
					ChecklistName = input.ChecklistName,
					Description = input.Description,
					IsClause = input.IsClause,
					IsProcess = input.IsProcess,
					FilePath = input.FilePath

				};
			using (var unitOfWork = _unitOfWorkManager.Begin())
			{

				var checklisdetail = ObjectMapper.Map<ChecklistDetail>(checklistdetails);
				if (AbpSession.TenantId != null)
				{
					checklisdetail.TenantId = (int?)AbpSession.TenantId;
				}
				cldId = await _checklistDetailRepository.InsertOrUpdateAndGetIdAsync(checklisdetail);

				for (int i = 0; i < input.ChecklistMasters.Count; i++)
				{
					var checklistMaster = ObjectMapper.Map<ChecklistMaster>(input.ChecklistMasters[i]);
					checklistMaster.ChecklistDetailId = cldId;
					if (AbpSession.TenantId != null)
					{
						checklistMaster.TenantId = (int?)AbpSession.TenantId;
					}
					clmId = await _checklistMasterRepository.InsertOrUpdateAndGetIdAsync(checklistMaster);
					for (int j = 0; j < input.ChecklistMasters[i].ChecklistSubClauses.Count; j++)
					{


						var ChecklistSubClause = ObjectMapper.Map<ChecklistSubClause>(input.ChecklistMasters[i].ChecklistSubClauses[j]);
						ChecklistSubClause.ChecklistMasterId = clmId;
						if (AbpSession.TenantId != null)
						{
							ChecklistSubClause.TenantId = (int?)AbpSession.TenantId;
						}
						cIsd = await _checklistSubClauseRepository.InsertOrUpdateAndGetIdAsync(ChecklistSubClause);
						await CurrentUnitOfWork.SaveChangesAsync();

						for (int k = 0; k < input.ChecklistMasters[i].ChecklistSubClauses[j].ChecklistQuestions.Count; k++)
						{

							var ChecklistQuestion = ObjectMapper.Map<ChecklistQuestion>(input.ChecklistMasters[i].ChecklistSubClauses[j].ChecklistQuestions[k]);
							ChecklistQuestion.ChecklistSubClauseId = cIsd;
							if (AbpSession.TenantId != null)
							{
								ChecklistQuestion.TenantId = (int?)AbpSession.TenantId;
							}
							cIq = await _checklistQuestionRepository.InsertOrUpdateAndGetIdAsync(ChecklistQuestion);
							await CurrentUnitOfWork.SaveChangesAsync();

							if (input.ChecklistMasters[i].ChecklistSubClauses[j].ChecklistQuestions[k].ChecklistQuestionOrganizationProcesses != null)
							{
								for (int l = 0; l < input.ChecklistMasters[i].ChecklistSubClauses[j].ChecklistQuestions[k].ChecklistQuestionOrganizationProcesses.Count; l++)
								{

									var SelectedChecklistQuestionOrganizationProcess = ObjectMapper.Map<ChecklistQuestionOrganizationProcess>(input.ChecklistMasters[i].ChecklistSubClauses[j].ChecklistQuestions[k].ChecklistQuestionOrganizationProcesses[l]);
									SelectedChecklistQuestionOrganizationProcess.ChecklistQuestionId = cIq;

									if (AbpSession.TenantId != null)
									{
										SelectedChecklistQuestionOrganizationProcess.TenantId = (int?)AbpSession.TenantId;
									}
									await _checklistQuestionOrganizationProcessRepository.InsertOrUpdateAndGetIdAsync(SelectedChecklistQuestionOrganizationProcess);
									await CurrentUnitOfWork.SaveChangesAsync();

								}
							}
						}
					}
				}
				await _unitOfWorkManager.Current.SaveChangesAsync();

				unitOfWork.Complete();
			}
				//foreach (var item in input.MemberedAuditTeam)
				//{
				//	var InternalAuditPlanAuditTeam = new InternalAuditPlanAuditTeam();
				//	InternalAuditPlanAuditTeam.InternalAuditPlanId = id;
				//	InternalAuditPlanAuditTeam.AuditTeamId = Convert.ToInt32(item);

				//	await _internalAuditPlanAuditTeamRepository.InsertAsync(InternalAuditPlanAuditTeam);
				//}
				//}

				//         if(input.Id == null){
				//	await Create(input);
				//}
				//else{
				//	await Update(input);
				//}
			
		}
		[AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Create)]
		 protected virtual async Task Create(CreateOrEditChecklistDetailDto input)
         {
            var checklistDetail = ObjectMapper.Map<ChecklistDetail>(input);

			
			if (AbpSession.TenantId != null)
			{
				checklistDetail.TenantId = (int?) AbpSession.TenantId;
			}
		

            await _checklistDetailRepository.InsertAsync(checklistDetail);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Edit)]
		 protected virtual async Task Update(CreateOrEditChecklistDetailDto input)
         {
            var checklistDetail = await _checklistDetailRepository.FirstOrDefaultAsync((int)input.Id);
             ObjectMapper.Map(input, checklistDetail);
         }

		 [AbpAuthorize(AppPermissions.Pages_ChecklistDetails_Delete)]
         public async Task Delete(EntityDto input)
         {
			var ACK = (from ck in _internalAuditPlanChecklistRepository.GetAll()
					   where ck.ChecklistId == input.Id
					   select ck).FirstOrDefault();
			if(ACK==null)
            await _checklistDetailRepository.DeleteAsync(input.Id);
			else
             throw new UserFriendlyException(L("ThisChecklistisLinkedWithSomeAudit"));

		}

		public async Task<FileDto> GetChecklistDetailsToExcel(GetAllChecklistDetailsForExcelInput input)
         {
			
			var filteredChecklistDetails = _checklistDetailRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.ChecklistName.Contains(input.Filter) || e.Description.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.ChecklistNameFilter),  e => e.ChecklistName == input.ChecklistNameFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter);

			var query = (from o in filteredChecklistDetails
                         select new GetChecklistDetailForViewDto() { 
							ChecklistDetail = new ChecklistDetailDto
							{
                                ChecklistName = o.ChecklistName,
                                Description = o.Description,
                                Id = o.Id
							}
						 });


            var checklistDetailListDtos = await query.ToListAsync();

            return _checklistDetailsExcelExporter.ExportToFile(checklistDetailListDtos);
         }


    }
}