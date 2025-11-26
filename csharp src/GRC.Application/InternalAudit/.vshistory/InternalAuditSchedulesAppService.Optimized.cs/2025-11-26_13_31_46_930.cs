        /// <summary>
        /// OPTIMIZED Create method - Batch insert for better performance
        /// </summary>
        [AbpAuthorize(AppPermissions.Pages_InternalAuditSchedules_Create)]
        protected virtual async Task<int> CreateOptimized(CreateOrEditInternalAuditScheduleDto input)
        {
            // Map to entity
            var internalAuditSchedule = ObjectMapper.Map<InternalAuditSchedule>(input);
            internalAuditSchedule.Status = 1;

            if (AbpSession.TenantId != null)
            {
                internalAuditSchedule.TenantId = (int?)AbpSession.TenantId;
            }

            // Parse TentativeDate and extract start date to Date field
            if (!string.IsNullOrEmpty(input.TentativeDate))
            {
                internalAuditSchedule.Date = ParseStartDateFromRange(input.TentativeDate);
            }

            // Insert and get ID
            int scheduleId = await _internalAuditScheduleRepository.InsertAndGetIdAsync(internalAuditSchedule);

            // Insert departments and criteria sequentially (not in parallel)
            // DbContext can only handle one operation at a time
            await InsertDepartmentsAsync(scheduleId, input.MemberedOrganizationUnits);
            await InsertAuditCriteriasAsync(scheduleId, input.MemberedAuditCriteria);

            return scheduleId;
        }