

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
using Abp.Zero.EntityFrameworkCore;
using GRC.EntityFrameworkCore;
using GRC.RiskManagement;
using NPOI.SS.Formula.Functions;
using Newtonsoft.Json;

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
					FilePath = input.Jsonstring

				};


			try
			{
				using (var unitOfWork = _unitOfWorkManager.Begin())
				{

					var checklisdetail = ObjectMapper.Map<ChecklistDetail>(checklistdetails);
					if (AbpSession.TenantId != null)
					{
						checklisdetail.TenantId = (int?)AbpSession.TenantId;
					}
                    cldId = await _checklistDetailRepository.InsertOrUpdateAndGetIdAsync(checklisdetail);

                //    var ChecklistMaster = new List<ChecklistMaster>();


                    foreach (var clm in input.ChecklistMasters)
					{
						if (clm.ChecklistSubClauses.Any(c => c.ChecklistQuestions != null))
                        {
                            
                            var checklistmaster = new ChecklistMaster
                            {
                                TenantId = (int?)AbpSession.TenantId,
                                ChecklistDetailId = cldId,
                                MainClauseTitle = clm.MainClauseTitle,

                            };
                            //	ChecklistMaster.Add(checklistmaster);
                            clmId = await _checklistMasterRepository.InsertOrUpdateAndGetIdAsync(checklistmaster);


                            checklistmaster.ChecklistSubClauses = new List<ChecklistSubClause>();
                            foreach (var cls in clm.ChecklistSubClauses)
							{

                                if (cls.ChecklistQuestions!= null)
                                {
                                    var checklistSub = new ChecklistSubClause
                                    {
                                        TenantId = (int?)AbpSession.TenantId,
                                        ChecklistMasterId = checklistmaster.Id,
                                        SubClause = cls.SubClause,

                                    };
                                    //    checklistmaster.ChecklistSubClauses.Add(checklistSub);

                                    cIsd = await _checklistSubClauseRepository.InsertOrUpdateAndGetIdAsync(checklistSub);

                                    //     checklistSub.ChecklistQuestions = new List<ChecklistQuestion>();

                                    foreach (var clq in cls.ChecklistQuestions)
									{

                                        var checklistQue = new ChecklistQuestion
                                        {
                                            TenantId = (int?)AbpSession.TenantId,
                                            ChecklistSubClauseId = checklistSub.Id,
                                            Question = clq.Question,
											IsClauseQuestion = clq.IsClauseQuestion,

                                        };
                                        //      checklistSub.ChecklistQuestions.Add(checklistQue);
                                        cIq = await _checklistQuestionRepository.InsertOrUpdateAndGetIdAsync(checklistQue);

                                        //      checklistQue.ChecklistQuestionOrganizationProcesses = new List<ChecklistQuestionOrganizationProcess>();


                                        if (clq.ChecklistQuestionOrganizationProcesses != null)
										{
											foreach(var clqo in clq.ChecklistQuestionOrganizationProcesses)
											{
                                                var checklistOr = new ChecklistQuestionOrganizationProcess
                                                {
                                                    TenantId = (int?)AbpSession.TenantId,
                                                    ChecklistQuestionId = checklistQue.Id,
                                                    OrganizationProcessId = clqo.OrganizationProcessId,

                                                };
                                                //    checklistSub.ChecklistQuestions.Add(checklistQue);
                                                await _checklistQuestionOrganizationProcessRepository.InsertOrUpdateAndGetIdAsync(checklistOr);


                                                //    var SelectedChecklistQuestionOrganizationProcess = ObjectMapper.Map<ChecklistQuestionOrganizationProcess>(clqo);
                                                //	SelectedChecklistQuestionOrganizationProcess.ChecklistQuestionId = cIq;


                                                //	await _checklistQuestionOrganizationProcessRepository.InsertOrUpdateAndGetIdAsync(SelectedChecklistQuestionOrganizationProcess);
                                                //	await CurrentUnitOfWork.SaveChangesAsync();

                                            }
                                        }
									}
							    }
						    }

                        }
                        await CurrentUnitOfWork.SaveChangesAsync();
                    }

                    unitOfWork.Complete();

                }
            }
			catch(Exception ex)
			{
				throw ex;
			}
			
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