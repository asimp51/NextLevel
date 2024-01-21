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
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GRC.TrainingManagement
{
    [AbpAuthorize(AppPermissions.Pages_SkillSets)]
    public class SkillSetsAppService : GRCAppServiceBase, ISkillSetsAppService
    {
        private readonly IRepository<SkillSet> _skillSetRepository;
        private readonly ISkillSetsExcelExporter _skillSetsExcelExporter;
        private readonly IStoreProcedureRepository _storeProcedureRepository;
        private readonly IRepository<SkillSetRole> _skillSetRoleRepository;
        private readonly IRepository<SkillSetTraining> _skillSetTrainingRepository;

        public SkillSetsAppService(IRepository<SkillSetTraining> skillSetTrainingRepository,IRepository<SkillSetRole> skillSetRoleRepository,IStoreProcedureRepository storeProcedureRepository, IRepository<SkillSet> skillSetRepository, ISkillSetsExcelExporter skillSetsExcelExporter)
        {
            _skillSetRepository = skillSetRepository;
            _skillSetsExcelExporter = skillSetsExcelExporter;
            _storeProcedureRepository = storeProcedureRepository;
            _skillSetRoleRepository = skillSetRoleRepository;
            _skillSetTrainingRepository = skillSetTrainingRepository;
        }

        public async Task<PagedResultDto<GetSkillSetForViewDto>> GetAll(GetAllSkillSetsInput input)
        {

            var filteredSkillSets = _skillSetRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(input.MinTargetFilter != null, e => e.Target >= input.MinTargetFilter)
                        .WhereIf(input.MaxTargetFilter != null, e => e.Target <= input.MaxTargetFilter)
                        .WhereIf(input.MinTrainToFilter != null, e => e.TrainTo >= input.MinTrainToFilter)
                        .WhereIf(input.MaxTrainToFilter != null, e => e.TrainTo <= input.MaxTrainToFilter);

            var pagedAndFilteredSkillSets = filteredSkillSets
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var skillSets = from o in pagedAndFilteredSkillSets
                            select new
                            {

                                o.Title,
                                o.Target,
                                o.TrainTo,
                                Id = o.Id
                            };

            var totalCount = await filteredSkillSets.CountAsync();

            var dbList = await skillSets.ToListAsync();
            var results = new List<GetSkillSetForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetSkillSetForViewDto()
                {
                    SkillSet = new SkillSetDto
                    {

                        Title = o.Title,
                        Target = o.Target,
                        TrainTo = o.TrainTo,
                        Id = o.Id,
                    }
                };

                results.Add(res);
            }

            return new PagedResultDto<GetSkillSetForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetSkillSetForViewDto> GetSkillSetForView(int id)
        {
            var skillSet = await _skillSetRepository.GetAsync(id);

            var output = new GetSkillSetForViewDto { SkillSet = ObjectMapper.Map<SkillSetDto>(skillSet) };

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_SkillSets_Edit)]
        public async Task<GetSkillSetForEditOutput> GetSkillSetForEdit(EntityDto input)
        {
            var skillSet = await _skillSetRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetSkillSetForEditOutput { SkillSet = ObjectMapper.Map<CreateOrEditSkillSetDto>(skillSet) };

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditSkillSetDto input)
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

        [AbpAuthorize(AppPermissions.Pages_SkillSets_Create)]
        protected virtual async Task Create(CreateOrEditSkillSetDto input)
        {
            var skillSet = ObjectMapper.Map<SkillSet>(input);

            if (AbpSession.TenantId != null)
            {
                skillSet.TenantId = (int?)AbpSession.TenantId;
            }

            await _skillSetRepository.InsertAsync(skillSet);

        }

        [AbpAuthorize(AppPermissions.Pages_SkillSets_Edit)]
        protected virtual async Task Update(CreateOrEditSkillSetDto input)
        {
            var skillSet = await _skillSetRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, skillSet);

        }

        [AbpAuthorize(AppPermissions.Pages_SkillSets_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _skillSetRepository.DeleteAsync(input.Id);
        }

        public async Task<IEnumerable<SelectListItem>> UserListWithDesignation()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDesignation", parameters);
            var selectListGroups = data
                  .Select(i => i.Designation)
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
                           Group = selectListGroups[user.Designation],
                           Disabled = !user.ActivateLogin
                       });


        }

        public async Task<IEnumerable<SelectListItem>> UserListWithRole()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithRole", parameters);
            var selectListGroups = data
                  .Select(i => i.Role)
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
                           Group = selectListGroups[user.Role],
                           Disabled = !user.ActivateLogin
                       });


        }

        public async Task<IEnumerable<SelectListItem>> UserList()
        {
            var parameters = new SqlParameter[] {
                new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
            };
            var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUser", parameters);
            return  data
                       .Select(user => new SelectListItem
                       {
                           Value = user.Id.ToString(),
                           Text = user == null || user.FullName == null ? "" : user.FullName.ToString(),
                           Disabled = !user.ActivateLogin
                       });


        }

        public async Task<List<long?>> GetAllUserForTableDropdown(int skillId)
        {
                return await (from ssr in _skillSetRoleRepository.GetAll()
                    where ssr.SkillSetId== skillId
               select ssr.UserId).ToListAsync();
       
        }


        public async Task<FileDto> GetSkillSetsToExcel(GetAllSkillSetsForExcelInput input)
        {

            var filteredSkillSets = _skillSetRepository.GetAll()
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(input.MinTargetFilter != null, e => e.Target >= input.MinTargetFilter)
                        .WhereIf(input.MaxTargetFilter != null, e => e.Target <= input.MaxTargetFilter)
                        .WhereIf(input.MinTrainToFilter != null, e => e.TrainTo >= input.MinTrainToFilter)
                        .WhereIf(input.MaxTrainToFilter != null, e => e.TrainTo <= input.MaxTrainToFilter);

            var query = (from o in filteredSkillSets
                         select new GetSkillSetForViewDto()
                         {
                             SkillSet = new SkillSetDto
                             {
                                 Title = o.Title,
                                 Target = o.Target,
                                 TrainTo = o.TrainTo,
                                 Id = o.Id
                             }
                         });

            var skillSetListDtos = await query.ToListAsync();

            return _skillSetsExcelExporter.ExportToFile(skillSetListDtos);
        }

    }
}