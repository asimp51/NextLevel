using GRC.Authorization.Users;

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
using Abp.Timing;
using Microsoft.AspNetCore.Http;
using Microsoft.WindowsAzure.Storage.Blob;
using System.IO;
using GRC.FileStorage;

namespace GRC.TrainingManagement
{
    public class TrainingRequiredsAppService : GRCAppServiceBase, ITrainingRequiredsAppService
    {
        private readonly IRepository<TrainingRequired> _trainingRequiredRepository;
        private readonly ITrainingRequiredsExcelExporter _trainingRequiredsExcelExporter;
        private readonly IRepository<User, long> _lookup_userRepository;
		private readonly IStoreProcedureRepository _storeProcedureRepository;
		private readonly IBlobMethods _blobMethods;

		public TrainingRequiredsAppService(IBlobMethods blobMethods,IStoreProcedureRepository storeProcedureRepository,IRepository<TrainingRequired> trainingRequiredRepository, ITrainingRequiredsExcelExporter trainingRequiredsExcelExporter, IRepository<User, long> lookup_userRepository)
        {
            _trainingRequiredRepository = trainingRequiredRepository;
            _trainingRequiredsExcelExporter = trainingRequiredsExcelExporter;
            _lookup_userRepository = lookup_userRepository;
            _storeProcedureRepository = storeProcedureRepository;
            _blobMethods = blobMethods;
		}

        public async Task<PagedResultDto<GetTrainingRequiredForViewDto>> GetAll(GetAllTrainingRequiredsInput input)
        {

            var filteredTrainingRequireds = _trainingRequiredRepository.GetAll()
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                       .Where(c => c.UserId == input.UserId);
            var pagedAndFilteredTrainingRequireds = filteredTrainingRequireds
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var trainingRequireds = from o in pagedAndFilteredTrainingRequireds
                                    join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                    from s1 in j1.DefaultIfEmpty()

                                    select new
                                    {

                                        o.Title,
                                        o.Description,
                                        Id = o.Id,
                                        UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                                    };

            var totalCount = await filteredTrainingRequireds.CountAsync();

            var dbList = await trainingRequireds.ToListAsync();
            var results = new List<GetTrainingRequiredForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetTrainingRequiredForViewDto()
                {
                    TrainingRequired = new TrainingRequiredDto
                    {

                        Title = o.Title,
                        Description = o.Description,
                        Id = o.Id,
                    },
                    UserName = o.UserName
                };

                results.Add(res);
            }

            return new PagedResultDto<GetTrainingRequiredForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetTrainingRequiredForViewDto> GetTrainingRequiredForView(int id)
        {
            var trainingRequired = await _trainingRequiredRepository.GetAsync(id);

            var output = new GetTrainingRequiredForViewDto { TrainingRequired = ObjectMapper.Map<TrainingRequiredDto>(trainingRequired) };

            if (output.TrainingRequired.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.TrainingRequired.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

		public async Task<IEnumerable<SelectListItem>> UserListWithDepartment()
		{
			var parameters = new SqlParameter[] {
				new  SqlParameter("@TenantId", AbpSession.TenantId ?? 0)
			};
			var data = await _storeProcedureRepository.GetStoreProcedureService("GetAllUserWithDepartmentOld", parameters);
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

		public async Task<GetTrainingRequiredForEditOutput> GetTrainingRequiredForEdit(EntityDto input)
        {
            var trainingRequired = await _trainingRequiredRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetTrainingRequiredForEditOutput { TrainingRequired = ObjectMapper.Map<CreateOrEditTrainingRequiredDto>(trainingRequired) };

            if (output.TrainingRequired.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.TrainingRequired.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditTrainingRequiredDto input)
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

        protected virtual async Task Create(CreateOrEditTrainingRequiredDto input)
        {
            var trainingRequired = ObjectMapper.Map<TrainingRequired>(input);

            if (AbpSession.TenantId != null)
            {
                trainingRequired.TenantId = (int?)AbpSession.TenantId;
            }

            await _trainingRequiredRepository.InsertAsync(trainingRequired);

        }

        protected virtual async Task Update(CreateOrEditTrainingRequiredDto input)
        {
            var trainingRequired = await _trainingRequiredRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, trainingRequired);

        }

        public async Task<GetTrainingRequiredForViewDto> GetTrainingRequired(int? id)
        {
            var filteredRiskActivities = _trainingRequiredRepository
                .GetAll()
                .Where(e => e.SkillSetResultId == id);
            //filteredRiskActivities= filteredRiskActivities.GroupBy(c => c.TrainingId).i;

            var output = new GetTrainingRequiredForViewDto { TrainingRequireds = ObjectMapper.Map<List<TrainingRequiredDto>>(filteredRiskActivities) };
            return output;
        }

		public async Task Delete(EntityDto input)
        {
            await _trainingRequiredRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetTrainingRequiredsToExcel(GetAllTrainingRequiredsForExcelInput input)
        {

            var filteredTrainingRequireds = _trainingRequiredRepository.GetAll()
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Title.Contains(input.Filter) || e.Description.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TitleFilter), e => e.Title == input.TitleFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter), e => e.Description == input.DescriptionFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

            var query = (from o in filteredTrainingRequireds
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetTrainingRequiredForViewDto()
                         {
                             TrainingRequired = new TrainingRequiredDto
                             {
                                 Title = o.Title,
                                 Description = o.Description,
                                 Id = o.Id
                             },
                             UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                         });

            var trainingRequiredListDtos = await query.ToListAsync();

            return _trainingRequiredsExcelExporter.ExportToFile(trainingRequiredListDtos);
        }

        public async Task<List<TrainingRequiredUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new TrainingRequiredUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

    }
}