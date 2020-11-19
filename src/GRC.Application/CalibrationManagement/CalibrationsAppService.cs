

using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using Abp.Linq.Extensions;
using System.Collections.Generic;
using System.Threading.Tasks;
using Abp.Domain.Repositories;
using GRC.CalibrationManagement.Exporting;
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
		 private readonly ICalibrationsExcelExporter _calibrationsExcelExporter;
		 

		  public CalibrationsAppService(IRepository<Calibration> calibrationRepository, ICalibrationsExcelExporter calibrationsExcelExporter ) 
		  {
			_calibrationRepository = calibrationRepository;
			_calibrationsExcelExporter = calibrationsExcelExporter;
			
		  }

		 public async Task<PagedResultDto<GetCalibrationForViewDto>> GetAll(GetAllCalibrationsInput input)
         {
			
			var filteredCalibrations = _calibrationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.ModelNo.Contains(input.Filter) || e.Manufacturer.Contains(input.Filter) || e.ManufacturerSerial.Contains(input.Filter) || e.CalibrationFrequency.Contains(input.Filter) || e.CalibrationMethod.Contains(input.Filter) || e.Comments.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ModelNoFilter),  e => e.ModelNo == input.ModelNoFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ManufacturerFilter),  e => e.Manufacturer == input.ManufacturerFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ManufacturerSerialFilter),  e => e.ManufacturerSerial == input.ManufacturerSerialFilter)
						.WhereIf(input.MinDateReceivedFilter != null, e => e.DateReceived >= input.MinDateReceivedFilter)
						.WhereIf(input.MaxDateReceivedFilter != null, e => e.DateReceived <= input.MaxDateReceivedFilter)
						.WhereIf(input.MinCurrentLocationFilter != null, e => e.CurrentLocation >= input.MinCurrentLocationFilter)
						.WhereIf(input.MaxCurrentLocationFilter != null, e => e.CurrentLocation <= input.MaxCurrentLocationFilter)
						.WhereIf(input.MinUsageFrequencyFilter != null, e => e.UsageFrequency >= input.MinUsageFrequencyFilter)
						.WhereIf(input.MaxUsageFrequencyFilter != null, e => e.UsageFrequency <= input.MaxUsageFrequencyFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CalibrationFrequencyFilter),  e => e.CalibrationFrequency == input.CalibrationFrequencyFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CalibrationMethodFilter),  e => e.CalibrationMethod == input.CalibrationMethodFilter)
						.WhereIf(input.MinVerificationDateFilter != null, e => e.VerificationDate >= input.MinVerificationDateFilter)
						.WhereIf(input.MaxVerificationDateFilter != null, e => e.VerificationDate <= input.MaxVerificationDateFilter)
						.WhereIf(input.MinVerificationDoneByFilter != null, e => e.VerificationDoneBy >= input.MinVerificationDoneByFilter)
						.WhereIf(input.MaxVerificationDoneByFilter != null, e => e.VerificationDoneBy <= input.MaxVerificationDoneByFilter)
						.WhereIf(input.MinResultFilter != null, e => e.Result >= input.MinResultFilter)
						.WhereIf(input.MaxResultFilter != null, e => e.Result <= input.MaxResultFilter)
						.WhereIf(input.MinCurrentStatusFilter != null, e => e.CurrentStatus >= input.MinCurrentStatusFilter)
						.WhereIf(input.MaxCurrentStatusFilter != null, e => e.CurrentStatus <= input.MaxCurrentStatusFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentsFilter),  e => e.Comments == input.CommentsFilter)
						.WhereIf(input.MinNextCalibrationDateFilter != null, e => e.NextCalibrationDate >= input.MinNextCalibrationDateFilter)
						.WhereIf(input.MaxNextCalibrationDateFilter != null, e => e.NextCalibrationDate <= input.MaxNextCalibrationDateFilter);

			var pagedAndFilteredCalibrations = filteredCalibrations
                .OrderBy(input.Sorting ?? "id asc")
                .PageBy(input);

			var calibrations = from o in pagedAndFilteredCalibrations
                         select new GetCalibrationForViewDto() {
							Calibration = new CalibrationDto
							{
                                Description = o.Description,
                                ModelNo = o.ModelNo,
                                Manufacturer = o.Manufacturer,
                                ManufacturerSerial = o.ManufacturerSerial,
                                DateReceived = o.DateReceived,
                                CurrentLocation = o.CurrentLocation,
                                UsageFrequency = o.UsageFrequency,
                                CalibrationFrequency = o.CalibrationFrequency,
                                CalibrationMethod = o.CalibrationMethod,
                                VerificationDate = o.VerificationDate,
                                VerificationDoneBy = o.VerificationDoneBy,
                                Result = o.Result,
                                CurrentStatus = o.CurrentStatus,
                                Comments = o.Comments,
                                NextCalibrationDate = o.NextCalibrationDate,
                                Id = o.Id
							}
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
			
            return output;
         }
		 
		 [AbpAuthorize(AppPermissions.Pages_Calibrations_Edit)]
		 public async Task<GetCalibrationForEditOutput> GetCalibrationForEdit(EntityDto input)
         {
            var calibration = await _calibrationRepository.FirstOrDefaultAsync(input.Id);
           
		    var output = new GetCalibrationForEditOutput {Calibration = ObjectMapper.Map<CreateOrEditCalibrationDto>(calibration)};
			
            return output;
         }

		 public async Task CreateOrEdit(CreateOrEditCalibrationDto input)
         {
            if(input.Id == null){
				await Create(input);
			}
			else{
				await Update(input);
			}
         }

		 [AbpAuthorize(AppPermissions.Pages_Calibrations_Create)]
		 protected virtual async Task Create(CreateOrEditCalibrationDto input)
         {
            var calibration = ObjectMapper.Map<Calibration>(input);

			
			if (AbpSession.TenantId != null)
			{
				calibration.TenantId = (int?) AbpSession.TenantId;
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

		public async Task<FileDto> GetCalibrationsToExcel(GetAllCalibrationsForExcelInput input)
         {
			
			var filteredCalibrations = _calibrationRepository.GetAll()
						.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), e => false  || e.Description.Contains(input.Filter) || e.ModelNo.Contains(input.Filter) || e.Manufacturer.Contains(input.Filter) || e.ManufacturerSerial.Contains(input.Filter) || e.CalibrationFrequency.Contains(input.Filter) || e.CalibrationMethod.Contains(input.Filter) || e.Comments.Contains(input.Filter))
						.WhereIf(!string.IsNullOrWhiteSpace(input.DescriptionFilter),  e => e.Description == input.DescriptionFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ModelNoFilter),  e => e.ModelNo == input.ModelNoFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ManufacturerFilter),  e => e.Manufacturer == input.ManufacturerFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.ManufacturerSerialFilter),  e => e.ManufacturerSerial == input.ManufacturerSerialFilter)
						.WhereIf(input.MinDateReceivedFilter != null, e => e.DateReceived >= input.MinDateReceivedFilter)
						.WhereIf(input.MaxDateReceivedFilter != null, e => e.DateReceived <= input.MaxDateReceivedFilter)
						.WhereIf(input.MinCurrentLocationFilter != null, e => e.CurrentLocation >= input.MinCurrentLocationFilter)
						.WhereIf(input.MaxCurrentLocationFilter != null, e => e.CurrentLocation <= input.MaxCurrentLocationFilter)
						.WhereIf(input.MinUsageFrequencyFilter != null, e => e.UsageFrequency >= input.MinUsageFrequencyFilter)
						.WhereIf(input.MaxUsageFrequencyFilter != null, e => e.UsageFrequency <= input.MaxUsageFrequencyFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CalibrationFrequencyFilter),  e => e.CalibrationFrequency == input.CalibrationFrequencyFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CalibrationMethodFilter),  e => e.CalibrationMethod == input.CalibrationMethodFilter)
						.WhereIf(input.MinVerificationDateFilter != null, e => e.VerificationDate >= input.MinVerificationDateFilter)
						.WhereIf(input.MaxVerificationDateFilter != null, e => e.VerificationDate <= input.MaxVerificationDateFilter)
						.WhereIf(input.MinVerificationDoneByFilter != null, e => e.VerificationDoneBy >= input.MinVerificationDoneByFilter)
						.WhereIf(input.MaxVerificationDoneByFilter != null, e => e.VerificationDoneBy <= input.MaxVerificationDoneByFilter)
						.WhereIf(input.MinResultFilter != null, e => e.Result >= input.MinResultFilter)
						.WhereIf(input.MaxResultFilter != null, e => e.Result <= input.MaxResultFilter)
						.WhereIf(input.MinCurrentStatusFilter != null, e => e.CurrentStatus >= input.MinCurrentStatusFilter)
						.WhereIf(input.MaxCurrentStatusFilter != null, e => e.CurrentStatus <= input.MaxCurrentStatusFilter)
						.WhereIf(!string.IsNullOrWhiteSpace(input.CommentsFilter),  e => e.Comments == input.CommentsFilter)
						.WhereIf(input.MinNextCalibrationDateFilter != null, e => e.NextCalibrationDate >= input.MinNextCalibrationDateFilter)
						.WhereIf(input.MaxNextCalibrationDateFilter != null, e => e.NextCalibrationDate <= input.MaxNextCalibrationDateFilter);

			var query = (from o in filteredCalibrations
                         select new GetCalibrationForViewDto() { 
							Calibration = new CalibrationDto
							{
                                Description = o.Description,
                                ModelNo = o.ModelNo,
                                Manufacturer = o.Manufacturer,
                                ManufacturerSerial = o.ManufacturerSerial,
                                DateReceived = o.DateReceived,
                                CurrentLocation = o.CurrentLocation,
                                UsageFrequency = o.UsageFrequency,
                                CalibrationFrequency = o.CalibrationFrequency,
                                CalibrationMethod = o.CalibrationMethod,
                                VerificationDate = o.VerificationDate,
                                VerificationDoneBy = o.VerificationDoneBy,
                                Result = o.Result,
                                CurrentStatus = o.CurrentStatus,
                                Comments = o.Comments,
                                NextCalibrationDate = o.NextCalibrationDate,
                                Id = o.Id
							}
						 });


            var calibrationListDtos = await query.ToListAsync();

            return _calibrationsExcelExporter.ExportToFile(calibrationListDtos);
         }


    }
}