using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.TrainingManagement.Exporting;
using GRC.TrainingManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using Abp.UI;
using GRC.Storage;
using GRC.StoreProcedure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace GRC.TrainingManagement
{
    public class SkillSetResultsAppService : GRCAppServiceBase, ISkillSetResultsAppService
    {
        private readonly IRepository<SkillSetResult> _skillSetResultRepository;
        private readonly ISkillSetResultsExcelExporter _skillSetResultsExcelExporter;
		private readonly IStoreProcedureRepository _storeProcedureRepository;

		public SkillSetResultsAppService(IStoreProcedureRepository storeProcedureRepository,IRepository<SkillSetResult> skillSetResultRepository, ISkillSetResultsExcelExporter skillSetResultsExcelExporter)
        {
            _skillSetResultRepository = skillSetResultRepository;
            _skillSetResultsExcelExporter = skillSetResultsExcelExporter;
            _storeProcedureRepository = storeProcedureRepository;

		}

        public async Task<PagedResultDto<GetSkillSetResultForViewDto>> GetAll(GetAllSkillSetResultsInput input)
        {

            var filteredSkillSetResults = _skillSetResultRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.SelfNotes.Contains(input.Filter) || e.ManagerNotes.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SelfNotesFilter), e => e.SelfNotes == input.SelfNotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManagerNotesFilter), e => e.ManagerNotes == input.ManagerNotesFilter)
                        .WhereIf(input.MinSelfAssessmentIdFilter != null, e => e.SelfAssessmentId >= input.MinSelfAssessmentIdFilter)
                        .WhereIf(input.MaxSelfAssessmentIdFilter != null, e => e.SelfAssessmentId <= input.MaxSelfAssessmentIdFilter)
                        .WhereIf(input.MinManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId >= input.MinManagerAssessmentIdFilter)
                        .WhereIf(input.MaxManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId <= input.MaxManagerAssessmentIdFilter);

            var pagedAndFilteredSkillSetResults = filteredSkillSetResults
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var skillSetResults = from o in pagedAndFilteredSkillSetResults
                                  select new
                                  {

                                      o.SelfNotes,
                                      o.ManagerNotes,
                                      o.SelfAssessmentId,
                                      o.ManagerAssessmentId,
                                      Id = o.Id
                                  };

            var totalCount = await filteredSkillSetResults.CountAsync();

            var dbList = await skillSetResults.ToListAsync();
            var results = new List<GetSkillSetResultForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSkillSetResultForViewDto()
                {
                    SkillSetResult = new SkillSetResultDto
                    {

                        SelfNotes = o.SelfNotes,
                        ManagerNotes = o.ManagerNotes,
                        SelfAssessmentId = o.SelfAssessmentId,
                        ManagerAssessmentId = o.ManagerAssessmentId,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSkillSetResultForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetSkillSetResultForViewDto> GetSkillSetResultForView(int id)
        {
            var skillSetResult = await _skillSetResultRepository.GetAsync(id);

            var output = new GetSkillSetResultForViewDto { SkillSetResult = ObjectMapper.Map<SkillSetResultDto>(skillSetResult) };

            return output;
        }

		public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
			var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartment", parameters);
			var selectListGroups = data
					.Select(i => i.Department)
					.Distinct()
					.ToDictionary(i => i,
						i => new SelectListGroup
						{
							Name = i
						});
			return data
					   .Select(user => new SelectListItem
					   {
						   Value = user.Id.ToString(),
						   Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
						   Group = selectListGroups[user.Department],
						   Disabled = !user.ActivateLogin
					   });

		}

		public async Task<long?> GetUserManagerId(long userId)
		{
			var UserData = await UserManager.FindByIdAsync(userId.ToString());


			return UserData.ManagerId;
		}
		public async Task<GetSkillSetResultForEditOutput> GetSkillSetResultForEdit(EntityDto input)
        {
            var skillSetResult = await _skillSetResultRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSkillSetResultForEditOutput { SkillSetResult = ObjectMapper.Map<CreateOrEditSkillSetResultDto>(skillSetResult) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSkillSetResultDto input)
        {
            if (input.Id == null)
            {
                await Create(input);
            }
            else
            {
                await Update(input);
            }
        }

        protected virtual async Task Create(CreateOrEditSkillSetResultDto input)
        {
            var skillSetResult = ObjectMapper.Map<SkillSetResult>(input);

            if (AbpSession.TenantId != null)
            {
                skillSetResult.TenantId = (int?)AbpSession.TenantId;
            }

            await _skillSetResultRepository.InsertAsync(skillSetResult);

        }

        protected virtual async Task Update(CreateOrEditSkillSetResultDto input)
        {
            var skillSetResult = await _skillSetResultRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, skillSetResult);

        }



		public async Task<GetSkillSetResultForViewDto> GetSkillSetResult(int? id)
		{
			var filteredRiskActivities = _skillSetResultRepository.GetAll()
				.Where(e => e.SkillSetId == id);
			//filteredRiskActivities= filteredRiskActivities.GroupBy(c => c.TrainingId).i;

			var output = new GetSkillSetResultForViewDto { SkillSetResults = ObjectMapper.Map<List<SkillSetResultDto>>(filteredRiskActivities) };
			return output;
		}


		public async Task Delete(EntityDto input)
        {
            await _skillSetResultRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetSkillSetResultsToExcel(GetAllSkillSetResultsForExcelInput input)
        {

            var filteredSkillSetResults = _skillSetResultRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.SelfNotes.Contains(input.Filter) || e.ManagerNotes.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SelfNotesFilter), e => e.SelfNotes == input.SelfNotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManagerNotesFilter), e => e.ManagerNotes == input.ManagerNotesFilter)
                        .WhereIf(input.MinSelfAssessmentIdFilter != null, e => e.SelfAssessmentId >= input.MinSelfAssessmentIdFilter)
                        .WhereIf(input.MaxSelfAssessmentIdFilter != null, e => e.SelfAssessmentId <= input.MaxSelfAssessmentIdFilter)
                        .WhereIf(input.MinManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId >= input.MinManagerAssessmentIdFilter)
                        .WhereIf(input.MaxManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId <= input.MaxManagerAssessmentIdFilter);

            var query = (from o in filteredSkillSetResults
                         select new GetSkillSetResultForViewDto()
                         {
                             SkillSetResult = new SkillSetResultDto
                             {
                                 SelfNotes = o.SelfNotes,
                                 ManagerNotes = o.ManagerNotes,
                                 SelfAssessmentId = o.SelfAssessmentId,
                                 ManagerAssessmentId = o.ManagerAssessmentId,
                                 Id = o.Id
                             }
                         });

            var skillSetResultListDtos = await query.ToListAsync();

            return _skillSetResultsExcelExporter.ExportToFile(skillSetResultListDtos);
        }

    }
}