using GRC.MRM;
using System.Collections.Generic;
using GRC.Authorization.Users;
using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.MRM.Exporting;
using GRC.MRM.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.MRM
{
    [AbpAuthorize(AppPermissions.Pages_MeetingAttendees)]
    public class MeetingAttendeesAppService : GRCAppServiceBase, IMeetingAttendeesAppService
    {
        private readonly IRepository<MeetingAttendee> _meetingAttendeeRepository;
        private readonly IMeetingAttendeesExcelExporter _meetingAttendeesExcelExporter;
        private readonly IRepository<ManagementReview, int> _lookup_managementReviewRepository;
        private readonly IRepository<User, long> _lookup_userRepository;


        public MeetingAttendeesAppService(IRepository<MeetingAttendee> meetingAttendeeRepository, IMeetingAttendeesExcelExporter meetingAttendeesExcelExporter, IRepository<ManagementReview, int> lookup_managementReviewRepository, IRepository<User, long> lookup_userRepository)
        {
            _meetingAttendeeRepository = meetingAttendeeRepository;
            _meetingAttendeesExcelExporter = meetingAttendeesExcelExporter;
            _lookup_managementReviewRepository = lookup_managementReviewRepository;
            _lookup_userRepository = lookup_userRepository;

        }

        public async Task<PagedResultDto<GetMeetingAttendeeForViewDto>> GetAll(GetAllMeetingAttendeesInput input)
        {

            var filteredMeetingAttendees = _meetingAttendeeRepository.GetAll()
                        .Include(e => e.ManagementReviewFk)
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManagementReviewMeetingLocationFilter), e => e.ManagementReviewFk != null && e.ManagementReviewFk.MeetingLocation == input.ManagementReviewMeetingLocationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

            var pagedAndFilteredMeetingAttendees = filteredMeetingAttendees
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var meetingAttendees = from o in pagedAndFilteredMeetingAttendees
                                   join o1 in _lookup_managementReviewRepository.GetAll() on o.ManagementReviewId equals o1.Id into j1
                                   from s1 in j1.DefaultIfEmpty()

                                   join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                                   from s2 in j2.DefaultIfEmpty()

                                   select new GetMeetingAttendeeForViewDto()
                                   {
                                       MeetingAttendee = new MeetingAttendeeDto
                                       {
                                           Id = o.Id
                                       },
                                       ManagementReviewMeetingLocation = s1 == null || s1.MeetingLocation == null ? "" : s1.MeetingLocation.ToString(),
                                       UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
                                   };

            var totalCount = await filteredMeetingAttendees.CountAsync();

            return new PagedResultDto<GetMeetingAttendeeForViewDto>(
                totalCount,
                await meetingAttendees.ToListAsync()
            );
        }

        public async Task<GetMeetingAttendeeForViewDto> GetMeetingAttendeeForView(int id)
        {
            var meetingAttendee = await _meetingAttendeeRepository.GetAsync(id);

            var output = new GetMeetingAttendeeForViewDto { MeetingAttendee = ObjectMapper.Map<MeetingAttendeeDto>(meetingAttendee) };

            if (output.MeetingAttendee.ManagementReviewId != null)
            {
                var _lookupManagementReview = await _lookup_managementReviewRepository.FirstOrDefaultAsync((int)output.MeetingAttendee.ManagementReviewId);
                output.ManagementReviewMeetingLocation = _lookupManagementReview?.MeetingLocation?.ToString();
            }

            if (output.MeetingAttendee.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.MeetingAttendee.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_MeetingAttendees_Edit)]
        public async Task<GetMeetingAttendeeForEditOutput> GetMeetingAttendeeForEdit(EntityDto input)
        {
            var meetingAttendee = await _meetingAttendeeRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetMeetingAttendeeForEditOutput { MeetingAttendee = ObjectMapper.Map<CreateOrEditMeetingAttendeeDto>(meetingAttendee) };

            if (output.MeetingAttendee.ManagementReviewId != null)
            {
                var _lookupManagementReview = await _lookup_managementReviewRepository.FirstOrDefaultAsync((int)output.MeetingAttendee.ManagementReviewId);
                output.ManagementReviewMeetingLocation = _lookupManagementReview?.MeetingLocation?.ToString();
            }

            if (output.MeetingAttendee.UserId != null)
            {
                var _lookupUser = await _lookup_userRepository.FirstOrDefaultAsync((long)output.MeetingAttendee.UserId);
                output.UserName = _lookupUser?.Name?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditMeetingAttendeeDto input)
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

        [AbpAuthorize(AppPermissions.Pages_MeetingAttendees_Create)]
        protected virtual async Task Create(CreateOrEditMeetingAttendeeDto input)
        {
            var meetingAttendee = ObjectMapper.Map<MeetingAttendee>(input);


            if (AbpSession.TenantId != null)
            {
                meetingAttendee.TenantId = (int?)AbpSession.TenantId;
            }


            await _meetingAttendeeRepository.InsertAsync(meetingAttendee);
        }

        [AbpAuthorize(AppPermissions.Pages_MeetingAttendees_Edit)]
        protected virtual async Task Update(CreateOrEditMeetingAttendeeDto input)
        {
            var meetingAttendee = await _meetingAttendeeRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, meetingAttendee);
        }

        [AbpAuthorize(AppPermissions.Pages_MeetingAttendees_Delete)]
        public async Task Delete(EntityDto input)
        {
            var filteredMeetingAttendees = (from a in _meetingAttendeeRepository.GetAll()
                                            where a.UserId == input.Id
                                            select a).FirstOrDefault();

            await _meetingAttendeeRepository.DeleteAsync(filteredMeetingAttendees.Id);
        }

        public async Task<FileDto> GetMeetingAttendeesToExcel(GetAllMeetingAttendeesForExcelInput input)
        {

            var filteredMeetingAttendees = _meetingAttendeeRepository.GetAll()
                        .Include(e => e.ManagementReviewFk)
                        .Include(e => e.UserFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManagementReviewMeetingLocationFilter), e => e.ManagementReviewFk != null && e.ManagementReviewFk.MeetingLocation == input.ManagementReviewMeetingLocationFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.UserNameFilter), e => e.UserFk != null && e.UserFk.Name == input.UserNameFilter);

            var query = (from o in filteredMeetingAttendees
                         join o1 in _lookup_managementReviewRepository.GetAll() on o.ManagementReviewId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         join o2 in _lookup_userRepository.GetAll() on o.UserId equals o2.Id into j2
                         from s2 in j2.DefaultIfEmpty()

                         select new GetMeetingAttendeeForViewDto()
                         {
                             MeetingAttendee = new MeetingAttendeeDto
                             {
                                 Id = o.Id
                             },
                             ManagementReviewMeetingLocation = s1 == null || s1.MeetingLocation == null ? "" : s1.MeetingLocation.ToString(),
                             UserName = s2 == null || s2.Name == null ? "" : s2.Name.ToString()
                         });


            var meetingAttendeeListDtos = await query.ToListAsync();

            return _meetingAttendeesExcelExporter.ExportToFile(meetingAttendeeListDtos);
        }


        [AbpAuthorize(AppPermissions.Pages_MeetingAttendees)]
        public async Task<List<MeetingAttendeeManagementReviewLookupTableDto>> GetAllManagementReviewForTableDropdown()
        {
            return await _lookup_managementReviewRepository.GetAll()
                .Select(managementReview => new MeetingAttendeeManagementReviewLookupTableDto
                {
                    Id = managementReview.Id,
                    DisplayName = managementReview == null || managementReview.MeetingLocation == null ? "" : managementReview.MeetingLocation.ToString()
                }).ToListAsync();
        }

        [AbpAuthorize(AppPermissions.Pages_MeetingAttendees)]
        public async Task<List<MeetingAttendeeUserLookupTableDto>> GetAllUserForTableDropdown()
        {
            return await _lookup_userRepository.GetAll()
                .Select(user => new MeetingAttendeeUserLookupTableDto
                {
                    Id = user.Id,
                    DisplayName = user == null || user.Name == null ? "" : user.Name.ToString()
                }).ToListAsync();
        }

    }
}