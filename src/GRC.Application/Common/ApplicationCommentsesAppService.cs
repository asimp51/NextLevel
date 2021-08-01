using GRC.Authorization.Users;
using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.Common.Exporting;
using GRC.Common.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;
using System.IO;
using Microsoft.Extensions.Hosting;
using GRC.Authorization.Users.Dto;

namespace GRC.Common
{
    [AbpAuthorize(AppPermissions.Pages_ApplicationCommentses)]
    public class ApplicationCommentsesAppService : GRCAppServiceBase, IApplicationCommentsesAppService
    {
        private readonly IRepository<ApplicationComments> _applicationCommentsRepository;
        private readonly IApplicationCommentsesExcelExporter _applicationCommentsesExcelExporter;
        private readonly IRepository<User, long> _lookup_userRepository;

        private readonly IHostEnvironment _env;

        public ApplicationCommentsesAppService(IHostEnvironment env, IRepository<ApplicationComments> applicationCommentsRepository, IApplicationCommentsesExcelExporter applicationCommentsesExcelExporter, IRepository<User, long> lookup_userRepository)
        {
            _applicationCommentsRepository = applicationCommentsRepository;
            _applicationCommentsesExcelExporter = applicationCommentsesExcelExporter;
            _lookup_userRepository = lookup_userRepository;
            _env = env;

        }

        public async Task<PagedResultDto<GetApplicationCommentsForViewDto>> GetAll(GetAllApplicationCommentsesInput input)
        {

            var filteredApplicationCommentses = _applicationCommentsRepository.GetAll()
                        .Include(e => e.UserFk)
                        .Include(e => e.TargetUserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Comment.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Coordinates.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CommentFilter), e => e.Comment == input.CommentFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LatitudeFilter), e => e.Latitude == input.LatitudeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LongitudeFilter), e => e.Longitude == input.LongitudeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CoordinatesFilter), e => e.Coordinates == input.CoordinatesFilter)
                        .WhereIf(input.MinReadStateFilter != null, e => e.ReadState >= input.MinReadStateFilter)
                        .WhereIf(input.MaxReadStateFilter != null, e => e.ReadState <= input.MaxReadStateFilter)
                        .WhereIf(input.MinReceiverReadStateFilter != null, e => e.ReceiverReadState >= input.MinReceiverReadStateFilter)
                        .WhereIf(input.MaxReceiverReadStateFilter != null, e => e.ReceiverReadState <= input.MaxReceiverReadStateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.TargetUserFk != null && e.TargetUserFk.Name == input.UserName2Filter);

            var pagedAndFilteredApplicationCommentses = filteredApplicationCommentses
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var applicationCommentses = from o in pagedAndFilteredApplicationCommentses
                                        join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                                        from s1 in j1.DefaultIfEmpty()

                                        join o2 in _lookup_userRepository.GetAll() on o.TargetUserId equals o2.Id into j2
                                        from s2 in j2.DefaultIfEmpty()

                                        select new GetApplicationCommentsForViewDto()
                                        {
                                            ApplicationComments = new ApplicationCommentsDto
                                            {
                                                Comment = o.Comment,
                                                MasterRecordId = o.MasterRecordId,
                                                ModuleName = o.ModuleName,
                                                ModuleId = o.ModuleId,
                                                FilePath = o.FilePath,
                                                ParentId = o.ParentId,
                                                Latitude = o.Latitude,
                                                Longitude = o.Longitude,
                                                Coordinates = o.Coordinates,
                                                ReadState = o.ReadState,
                                                ReceiverReadState = o.ReceiverReadState,
                                                Id = o.Id
                                            },
                                            UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString(),
                                        };

            var totalCount = await filteredApplicationCommentses.CountAsync();

            return new PagedResultDto<GetApplicationCommentsForViewDto>(
                totalCount,
                await applicationCommentses.ToListAsync()
            );
        }

        public async Task<GetApplicationCommentsForViewDto> GetApplicationCommentsForView(int id)
        {
            var applicationComments = await _applicationCommentsRepository.GetAsync(id);

            var output = new GetApplicationCommentsForViewDto { ApplicationComments = ObjectMapper.Map<ApplicationCommentsDto>(applicationComments) };

            if (output.ApplicationComments.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ApplicationComments.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.ApplicationComments.TargetUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ApplicationComments.TargetUserId);
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_ApplicationCommentses_Edit)]
        public async Task<GetApplicationCommentsForEditOutput> GetApplicationCommentsForEdit(EntityDto input)
        {
            var applicationComments = await _applicationCommentsRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetApplicationCommentsForEditOutput { ApplicationComments = ObjectMapper.Map<CreateOrEditApplicationCommentsDto>(applicationComments) };

            if (output.ApplicationComments.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ApplicationComments.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            if (output.ApplicationComments.TargetUserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.ApplicationComments.TargetUserId);
                output.UserName2 = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditApplicationCommentsDto input)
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

        [AbpAuthorize(AppPermissions.Pages_ApplicationCommentses_Create)]
        protected virtual async Task Create(CreateOrEditApplicationCommentsDto input)
        {
            var applicationComments = ObjectMapper.Map<ApplicationComments>(input);


            if (AbpSession.TenantId != null)
            {
                applicationComments.TenantId = (int?)AbpSession.TenantId;
            }
            applicationComments.UserId = AbpSession.UserId;
            await _applicationCommentsRepository.InsertAsync(applicationComments);
        }

        [AbpAuthorize(AppPermissions.Pages_ApplicationCommentses_Edit)]
        protected virtual async Task Update(CreateOrEditApplicationCommentsDto input)
        {
            var applicationComments = await _applicationCommentsRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, applicationComments);
        }

        [AbpAuthorize(AppPermissions.Pages_ApplicationCommentses_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _applicationCommentsRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetApplicationCommentsesToExcel(GetAllApplicationCommentsesForExcelInput input)
        {

            var filteredApplicationCommentses = _applicationCommentsRepository.GetAll()
                        .Include(e => e.UserFk)
                        .Include(e => e.TargetUserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.Comment.Contains(input.Filter) || e.ModuleName.Contains(input.Filter) || e.FilePath.Contains(input.Filter) || e.Latitude.Contains(input.Filter) || e.Longitude.Contains(input.Filter) || e.Coordinates.Contains(input.Filter))
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CommentFilter), e => e.Comment == input.CommentFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LatitudeFilter), e => e.Latitude == input.LatitudeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LongitudeFilter), e => e.Longitude == input.LongitudeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CoordinatesFilter), e => e.Coordinates == input.CoordinatesFilter)
                        .WhereIf(input.MinReadStateFilter != null, e => e.ReadState >= input.MinReadStateFilter)
                        .WhereIf(input.MaxReadStateFilter != null, e => e.ReadState <= input.MaxReadStateFilter)
                        .WhereIf(input.MinReceiverReadStateFilter != null, e => e.ReceiverReadState >= input.MinReceiverReadStateFilter)
                        .WhereIf(input.MaxReceiverReadStateFilter != null, e => e.ReceiverReadState <= input.MaxReceiverReadStateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserName2Filter), e => e.TargetUserFk != null && e.TargetUserFk.Name == input.UserName2Filter);

            var query = (from o in filteredApplicationCommentses
                         join o1 in _lookup_userRepository.GetAll() on o.UserId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_userRepository.GetAll() on o.TargetUserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         select new GetApplicationCommentsForViewDto()
                         {
                             ApplicationComments = new ApplicationCommentsDto
                             {
                                 Comment = o.Comment,
                                 MasterRecordId = o.MasterRecordId,
                                 ModuleName = o.ModuleName,
                                 ModuleId = o.ModuleId,
                                 FilePath = o.FilePath,
                                 ParentId = o.ParentId,
                                 Latitude = o.Latitude,
                                 Longitude = o.Longitude,
                                 Coordinates = o.Coordinates,
                                 ReadState = o.ReadState,
                                 ReceiverReadState = o.ReceiverReadState,
                                 Id = o.Id
                             },
                             UserName = s1 == null || s1.Name == null ? "" : s1.Name.ToString()
                         });


            var applicationCommentsListDtos = await query.ToListAsync();

            return _applicationCommentsesExcelExporter.ExportToFile(applicationCommentsListDtos);
        }


        [AbpAuthorize(AppPermissions.Pages_ApplicationCommentses)]
        public async Task<List<ApplicationCommentsUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new ApplicationCommentsUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }
        public async Task<object> GetAllComments(int? MasterRecordId, int ModuleId)
        {
            var UserComment = (from o in await _applicationCommentsRepository.GetAllListAsync()
                               join o1 in await _lookup_userRepository.GetAllListAsync() on o.UserId equals o1.Id into j1
                               from o1 in j1.DefaultIfEmpty()
                               where o.MasterRecordId == MasterRecordId && o.ModuleId == ModuleId
                               // select o).ToList();
                               select new GetApplicationCommentsForViewDto()
                               {
                                   ApplicationComments = new ApplicationCommentsDto
                                   {
                                       UserId = o.UserId,
                                       Comment = o.Comment,
                                       Id = o.Id,
                                       ParentId = o.ParentId,
                                       Coordinates = o.Coordinates,
                                       FilePath = Path.Combine(_env.ContentRootPath + o.FilePath),
                                       FileName = Path.GetFileName(Path.Combine(_env.ContentRootPath + o.FilePath)),
                                       FileExt = Path.GetExtension(Path.Combine(_env.ContentRootPath + o.FilePath)),
                                       Latitude = o.Latitude,
                                       Longitude = o.Longitude,
                                       CreationTime = o.CreationTime,
                                       MasterRecordId = o.MasterRecordId,

                                   },
                                   UserName = o1 == null || o1.FullName == null ? "" : o1.FullName.ToString(),
                                   Users= ObjectMapper.Map<UserListDto>(o1)
                               });
            return UserComment;

        }

    }
}