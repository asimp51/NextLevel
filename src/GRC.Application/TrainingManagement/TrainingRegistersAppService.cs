using GRC.TrainingManagement;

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

namespace GRC.TrainingManagement
{
    public class TrainingRegistersAppService : GRCAppServiceBase, ITrainingRegistersAppService
    {
        private readonly IRepository<TrainingRegister> _trainingRegisterRepository;
        private readonly ITrainingRegistersExcelExporter _trainingRegistersExcelExporter;
        private readonly IRepository<Training, int> _lookup_trainingRepository;

        public TrainingRegistersAppService(IRepository<TrainingRegister> trainingRegisterRepository, ITrainingRegistersExcelExporter trainingRegistersExcelExporter, IRepository<Training, int> lookup_trainingRepository)
        {
            _trainingRegisterRepository = trainingRegisterRepository;
            _trainingRegistersExcelExporter = trainingRegistersExcelExporter;
            _lookup_trainingRepository = lookup_trainingRepository;

        }

        public async Task<PagedResultDto<GetTrainingRegisterForViewDto>> GetAll(GetAllTrainingRegistersInput input)
        {

            var filteredTrainingRegisters = _trainingRegisterRepository.GetAll()
                        .Include(e => e.TrainingFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.TrainerInfo.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.RenewalFrequency.Contains(input.Filter) || e.Notes.Contains(input.Filter) || e.TrainingProvider.Contains(input.Filter) || e.SelfNotes.Contains(input.Filter) || e.ManagerNoted.Contains(input.Filter))
                        .WhereIf(input.MinTypeFilter != null, e => e.Type >= input.MinTypeFilter)
                        .WhereIf(input.MaxTypeFilter != null, e => e.Type <= input.MaxTypeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainerInfoFilter), e => e.TrainerInfo == input.TrainerInfoFilter)
                        .WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
                        .WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
                        .WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
                        .WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter), e => e.Location == input.LocationFilter)
                        .WhereIf(input.MinExpiryFilter != null, e => e.Expiry >= input.MinExpiryFilter)
                        .WhereIf(input.MaxExpiryFilter != null, e => e.Expiry <= input.MaxExpiryFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RenewalFrequencyFilter), e => e.RenewalFrequency == input.RenewalFrequencyFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(input.MinBookingDateFilter != null, e => e.BookingDate >= input.MinBookingDateFilter)
                        .WhereIf(input.MaxBookingDateFilter != null, e => e.BookingDate <= input.MaxBookingDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainingProviderFilter), e => e.TrainingProvider == input.TrainingProviderFilter)
                        .WhereIf(input.MinSelfAssessmentIdFilter != null, e => e.SelfAssessmentId >= input.MinSelfAssessmentIdFilter)
                        .WhereIf(input.MaxSelfAssessmentIdFilter != null, e => e.SelfAssessmentId <= input.MaxSelfAssessmentIdFilter)
                        .WhereIf(input.MinManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId >= input.MinManagerAssessmentIdFilter)
                        .WhereIf(input.MaxManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId <= input.MaxManagerAssessmentIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SelfNotesFilter), e => e.SelfNotes == input.SelfNotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManagerNotedFilter), e => e.ManagerNoted == input.ManagerNotedFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainingTitleFilter), e => e.TrainingFk != null && e.TrainingFk.Title == input.TrainingTitleFilter);

            var pagedAndFilteredTrainingRegisters = filteredTrainingRegisters
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var trainingRegisters = from o in pagedAndFilteredTrainingRegisters
                                    join o1 in _lookup_trainingRepository.GetAll() on o.TrainingId equals o1.Id into j1
                                    from s1 in j1.DefaultIfEmpty()

                                    select new
                                    {

                                        o.Type,
                                        o.TrainerInfo,
                                        o.StartDate,
                                        o.EndDate,
                                        o.Location,
                                        o.Expiry,
                                        o.RenewalFrequency,
                                        o.Notes,
                                        o.BookingDate,
                                        o.TrainingProvider,
                                        o.SelfAssessmentId,
                                        o.ManagerAssessmentId,
                                        o.SelfNotes,
                                        o.ManagerNoted,
                                        Id = o.Id,
                                        TrainingTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                                    };

            var totalCount = await filteredTrainingRegisters.CountAsync();

            var dbList = await trainingRegisters.ToListAsync();
            var results = new List<GetTrainingRegisterForViewDto>();

            foreach (var o in dbList)
            {
                var res = new GetTrainingRegisterForViewDto()
                {
                    TrainingRegister = new TrainingRegisterDto
                    {

                        Type = o.Type,
                        TrainerInfo = o.TrainerInfo,
                        StartDate = o.StartDate,
                        EndDate = o.EndDate,
                        Location = o.Location,
                        Expiry = o.Expiry,
                        RenewalFrequency = o.RenewalFrequency,
                        Notes = o.Notes,
                        BookingDate = o.BookingDate,
                        TrainingProvider = o.TrainingProvider,
                        SelfAssessmentId = o.SelfAssessmentId,
                        ManagerAssessmentId = o.ManagerAssessmentId,
                        SelfNotes = o.SelfNotes,
                        ManagerNoted = o.ManagerNoted,
                        Id = o.Id,
                    },
                    TrainingTitle = o.TrainingTitle
                };

                results.Add(res);
            }

            return new PagedResultDto<GetTrainingRegisterForViewDto>(
                totalCount,
                results
            );

        }

        public async Task<GetTrainingRegisterForViewDto> GetTrainingRegisterForView(int id)
        {
            var trainingRegister = await _trainingRegisterRepository.GetAsync(id);

            var output = new GetTrainingRegisterForViewDto { TrainingRegister = ObjectMapper.Map<TrainingRegisterDto>(trainingRegister) };

            if (output.TrainingRegister.TrainingId != null)
            {
                var _lookupTraining = await _lookup_trainingRepository.FirstOrDefaultAsync((int)output.TrainingRegister.TrainingId);
                output.TrainingTitle = _lookupTraining?.Title?.ToString();
            }

            return output;
        }

        public async Task<GetTrainingRegisterForEditOutput> GetTrainingRegisterForEdit(EntityDto input)
        {
            var trainingRegister = await _trainingRegisterRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetTrainingRegisterForEditOutput { TrainingRegister = ObjectMapper.Map<CreateOrEditTrainingRegisterDto>(trainingRegister) };

            if (output.TrainingRegister.TrainingId != null)
            {
                var _lookupTraining = await _lookup_trainingRepository.FirstOrDefaultAsync((int)output.TrainingRegister.TrainingId);
                output.TrainingTitle = _lookupTraining?.Title?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditTrainingRegisterDto input)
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

        protected virtual async Task Create(CreateOrEditTrainingRegisterDto input)
        {
            var trainingRegister = ObjectMapper.Map<TrainingRegister>(input);

            if (AbpSession.TenantId != null)
            {
                trainingRegister.TenantId = (int?)AbpSession.TenantId;
            }

            await _trainingRegisterRepository.InsertAsync(trainingRegister);

        }

        protected virtual async Task Update(CreateOrEditTrainingRegisterDto input)
        {
            var trainingRegister = await _trainingRegisterRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, trainingRegister);

        }

        public async Task Delete(EntityDto input)
        {
            await _trainingRegisterRepository.DeleteAsync(input.Id);
        }

        public async Task<FileDto> GetTrainingRegistersToExcel(GetAllTrainingRegistersForExcelInput input)
        {

            var filteredTrainingRegisters = _trainingRegisterRepository.GetAll()
                        .Include(e => e.TrainingFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.TrainerInfo.Contains(input.Filter) || e.Location.Contains(input.Filter) || e.RenewalFrequency.Contains(input.Filter) || e.Notes.Contains(input.Filter) || e.TrainingProvider.Contains(input.Filter) || e.SelfNotes.Contains(input.Filter) || e.ManagerNoted.Contains(input.Filter))
                        .WhereIf(input.MinTypeFilter != null, e => e.Type >= input.MinTypeFilter)
                        .WhereIf(input.MaxTypeFilter != null, e => e.Type <= input.MaxTypeFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainerInfoFilter), e => e.TrainerInfo == input.TrainerInfoFilter)
                        .WhereIf(input.MinStartDateFilter != null, e => e.StartDate >= input.MinStartDateFilter)
                        .WhereIf(input.MaxStartDateFilter != null, e => e.StartDate <= input.MaxStartDateFilter)
                        .WhereIf(input.MinEndDateFilter != null, e => e.EndDate >= input.MinEndDateFilter)
                        .WhereIf(input.MaxEndDateFilter != null, e => e.EndDate <= input.MaxEndDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.LocationFilter), e => e.Location == input.LocationFilter)
                        .WhereIf(input.MinExpiryFilter != null, e => e.Expiry >= input.MinExpiryFilter)
                        .WhereIf(input.MaxExpiryFilter != null, e => e.Expiry <= input.MaxExpiryFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.RenewalFrequencyFilter), e => e.RenewalFrequency == input.RenewalFrequencyFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.NotesFilter), e => e.Notes == input.NotesFilter)
                        .WhereIf(input.MinBookingDateFilter != null, e => e.BookingDate >= input.MinBookingDateFilter)
                        .WhereIf(input.MaxBookingDateFilter != null, e => e.BookingDate <= input.MaxBookingDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainingProviderFilter), e => e.TrainingProvider == input.TrainingProviderFilter)
                        .WhereIf(input.MinSelfAssessmentIdFilter != null, e => e.SelfAssessmentId >= input.MinSelfAssessmentIdFilter)
                        .WhereIf(input.MaxSelfAssessmentIdFilter != null, e => e.SelfAssessmentId <= input.MaxSelfAssessmentIdFilter)
                        .WhereIf(input.MinManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId >= input.MinManagerAssessmentIdFilter)
                        .WhereIf(input.MaxManagerAssessmentIdFilter != null, e => e.ManagerAssessmentId <= input.MaxManagerAssessmentIdFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.SelfNotesFilter), e => e.SelfNotes == input.SelfNotesFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.ManagerNotedFilter), e => e.ManagerNoted == input.ManagerNotedFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.TrainingTitleFilter), e => e.TrainingFk != null && e.TrainingFk.Title == input.TrainingTitleFilter);

            var query = (from o in filteredTrainingRegisters
                         join o1 in _lookup_trainingRepository.GetAll() on o.TrainingId equals o1.Id into j1
                         from s1 in j1.DefaultIfEmpty()

                         select new GetTrainingRegisterForViewDto()
                         {
                             TrainingRegister = new TrainingRegisterDto
                             {
                                 Type = o.Type,
                                 TrainerInfo = o.TrainerInfo,
                                 StartDate = o.StartDate,
                                 EndDate = o.EndDate,
                                 Location = o.Location,
                                 Expiry = o.Expiry,
                                 RenewalFrequency = o.RenewalFrequency,
                                 Notes = o.Notes,
                                 BookingDate = o.BookingDate,
                                 TrainingProvider = o.TrainingProvider,
                                 SelfAssessmentId = o.SelfAssessmentId,
                                 ManagerAssessmentId = o.ManagerAssessmentId,
                                 SelfNotes = o.SelfNotes,
                                 ManagerNoted = o.ManagerNoted,
                                 Id = o.Id
                             },
                             TrainingTitle = s1 == null || s1.Title == null ? "" : s1.Title.ToString()
                         });

            var trainingRegisterListDtos = await query.ToListAsync();

            return _trainingRegistersExcelExporter.ExportToFile(trainingRegisterListDtos);
        }

        public async Task<List<TrainingRegisterTrainingLookupTableDto>> GetAllTrainingForTableDropdown()
        {
            return await _lookup_trainingRepository.GetAll()
                .Select(training => new TrainingRegisterTrainingLookupTableDto
                {
                    Id = training.Id,
                    DisplayName = training == null || training.Title == null ? "" : training.Title.ToString()
                }).ToListAsync();
        }

    }
}