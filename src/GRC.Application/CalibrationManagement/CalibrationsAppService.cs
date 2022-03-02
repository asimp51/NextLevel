using GRC.CalibrationManagement;
using System.Collections.Generic;


using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.CalibrationManagement.Dtos;
using GRC.Dto;
using Abp.Application.Services.Dto;
using GRC.Authorization;
using Abp.Extensions;
using Abp.Authorization;
using Microsoft.EntityFrameworkCore;

namespace GRC.CalibrationManagement
{
    [AbpAuthorize(AppPermissions.Pages_Calibrations)]
    public class CalibrationsAppService : GRCAppServiceBase, ICalibrationsAppService
    {
        private readonly IRepository<Calibration> _calibrationRepository;
        private readonly IRepository<Equipment, int> _lookup_equipmentRepository;


        public CalibrationsAppService(IRepository<Calibration> calibrationRepository, IRepository<Equipment, int> lookup_equipmentRepository)
        {
            _calibrationRepository = calibrationRepository;
            _lookup_equipmentRepository = lookup_equipmentRepository;

        }

        public async Task<PagedResultDto<GetCalibrationForViewDto>> GetAll(GetAllCalibrationsInput input)
        {

            var filteredCalibrations = _calibrationRepository.GetAll()
                        .Include(e => e.EquipmentFk)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false || e.CalibrationMethod.Contains(input.Filter) || e.VerificationDoneBy.Contains(input.Filter) || e.Comments.Contains(input.Filter))
                        .WhereIf(input.MinUsageFrequencyFilter != null, e => e.UsageFrequency >= input.MinUsageFrequencyFilter)
                        .WhereIf(input.MaxUsageFrequencyFilter != null, e => e.UsageFrequency <= input.MaxUsageFrequencyFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CalibrationMethodFilter), e => e.CalibrationMethod == input.CalibrationMethodFilter)
                        .WhereIf(input.MinVerificationDateFilter != null, e => e.VerificationDate >= input.MinVerificationDateFilter)
                        .WhereIf(input.MaxVerificationDateFilter != null, e => e.VerificationDate <= input.MaxVerificationDateFilter)
                        .WhereIf(input.MinResultFilter != null, e => e.Result >= input.MinResultFilter)
                        .WhereIf(input.MaxResultFilter != null, e => e.Result <= input.MaxResultFilter)
                        .WhereIf(input.MinCurrentStatusFilter != null, e => e.CurrentStatus >= input.MinCurrentStatusFilter)
                        .WhereIf(input.MaxCurrentStatusFilter != null, e => e.CurrentStatus <= input.MaxCurrentStatusFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.CommentsFilter), e => e.Comments == input.CommentsFilter)
                        .WhereIf(input.MinNextCalibrationDateFilter != null, e => e.NextCalibrationDate >= input.MinNextCalibrationDateFilter)
                        .WhereIf(input.MaxNextCalibrationDateFilter != null, e => e.NextCalibrationDate <= input.MaxNextCalibrationDateFilter)
                        .WhereIf(!string.IsNullOrWhiteSpace(input.EquipmentEquipmentNameFilter), e => e.EquipmentFk != null && e.EquipmentFk.EquipmentName == input.EquipmentEquipmentNameFilter);

            var pagedAndFilteredCalibrations = filteredCalibrations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

            var calibrations = from o in pagedAndFilteredCalibrations
                               join o1 in _lookup_equipmentRepository.GetAll() on o.EquipmentId equals o1.Id into j1
                               from s1 in j1.DefaultIfEmpty()

                               select new GetCalibrationForViewDto()
                               {
                                   Calibration = new CalibrationDto
                                   {
                                       UsageFrequency = o.UsageFrequency,
                                       CalibrationMethod = o.CalibrationMethod,
                                       VerificationDate = o.VerificationDate,
                                       Result = o.Result,
                                       CurrentStatus = o.CurrentStatus,
                                       Comments = o.Comments,
                                       NextCalibrationDate = o.NextCalibrationDate,
                                       Id = o.Id
                                   },
                                   EquipmentEquipmentName = s1 == null || s1.EquipmentName == null ? "" : s1.EquipmentName.ToString()
                               };

            var totalCount = await filteredCalibrations.CountAsync();

            return new PagedResultDto<GetCalibrationForViewDto>(
                totalCount,
                await calibrations.ToListAsync()
            );
        }

        public async Task<GetCalibrationForViewDto> GetCalibrationForView(int id)
        {
            var calibration = await _calibrationRepository.GetAsync(id);

            var output = new GetCalibrationForViewDto { Calibration = ObjectMapper.Map<CalibrationDto>(calibration) };

            if (output.Calibration.EquipmentId != null)
            {
                var _lookupEquipment = await _lookup_equipmentRepository.FirstOrDefaultAsync((int)output.Calibration.EquipmentId);
                output.EquipmentEquipmentName = _lookupEquipment?.EquipmentName?.ToString();
            }

            return output;
        }

        [AbpAuthorize(AppPermissions.Pages_Calibrations_Edit)]
        public async Task<GetCalibrationForEditOutput> GetCalibrationForEdit(EntityDto input)
        {
            var calibration = await _calibrationRepository.FirstOrDefaultAsync(input.Id);

            var output = new GetCalibrationForEditOutput { Calibration = ObjectMapper.Map<CreateOrEditCalibrationDto>(calibration) };

            if (output.Calibration.EquipmentId != null)
            {
                var _lookupEquipment = await _lookup_equipmentRepository.FirstOrDefaultAsync((int)output.Calibration.EquipmentId);
                output.EquipmentEquipmentName = _lookupEquipment?.EquipmentName?.ToString();
            }

            return output;
        }

        public async Task CreateOrEdit(CreateOrEditCalibrationDto input)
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

        [AbpAuthorize(AppPermissions.Pages_Calibrations_Create)]
        protected virtual async Task Create(CreateOrEditCalibrationDto input)
        {
            var calibration = ObjectMapper.Map<Calibration>(input);


            if (AbpSession.TenantId != null)
            {
                calibration.TenantId = (int?)AbpSession.TenantId;
            }


            await _calibrationRepository.InsertAsync(calibration);
        }

        [AbpAuthorize(AppPermissions.Pages_Calibrations_Edit)]
        protected virtual async Task Update(CreateOrEditCalibrationDto input)
        {
            var calibration = await _calibrationRepository.FirstOrDefaultAsync((int)input.Id);
            ObjectMapper.Map(input, calibration);
        }

        [AbpAuthorize(AppPermissions.Pages_Calibrations_Delete)]
        public async Task Delete(EntityDto input)
        {
            await _calibrationRepository.DeleteAsync(input.Id);
        }
        [AbpAuthorize(AppPermissions.Pages_Calibrations)]
        public async Task<List<CalibrationEquipmentLookupTableDto>> GetAllEquipmentForTableDropdown()
        {
            return await _lookup_equipmentRepository.GetAll()
                .Select(equipment => new CalibrationEquipmentLookupTableDto
                {
                    Id = equipment.Id,
                    DisplayName = equipment == null || equipment.EquipmentName == null ? "" : equipment.EquipmentName.ToString()
                }).ToListAsync();
        }

    }
}