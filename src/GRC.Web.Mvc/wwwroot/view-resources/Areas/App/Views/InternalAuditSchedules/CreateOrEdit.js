(function () {
    $(function () {
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;
        var _$internalAuditScheduleInformationForm = $('form[name=InternalAuditScheduleInformationsForm]');

        var _departmentTransferComponent = null;
        var _criteriaTransferComponent = null;
        var currentCulture = abp.localization.currentCulture.name;
        // Validate form
        _$internalAuditScheduleInformationForm.validate();


        var dateRangeLocales = {
            en: {
                format: 'DD/MM/YYYY',
                separator: ' - ',
                applyLabel: 'Apply',
                cancelLabel: 'Cancel',
                fromLabel: 'From',
                toLabel: 'To',
                customRangeLabel: 'Custom',
                weekLabel: 'W',
                daysOfWeek: moment.weekdaysMin(),
                monthNames: moment.monthsShort(),
                firstDay: moment.localeData().firstDayOfWeek()
            },
            ar: {
                format: 'DD/MM/YYYY',
                separator: ' - ',
                applyLabel: 'تطبيق',
                cancelLabel: 'إلغاء',
                fromLabel: 'من',
                toLabel: 'إلى',
                customRangeLabel: 'مخصص',
                weekLabel: 'أسبوع',
                daysOfWeek: ['أحد', 'اثنين', 'ثلاثاء', 'أربعاء', 'خميس', 'جمعة', 'سبت'],
                monthNames: ['يناير', 'فبراير', 'مارس', 'أبريل', 'مايو', 'يونيو', 'يوليو', 'أغسطس', 'سبتمبر', 'أكتوبر', 'نوفمبر', 'ديسمبر'],
                firstDay: 6
            },
            // Add more cultures as needed


        };
        if (currentCulture === 'ar') {
            moment.locale('ar');
            $('.date-range-picker').daterangepicker({
                locale: dateRangeLocales[currentCulture] || dateRangeLocales['en'], autoUpdateInput: false,
                isRTL: true
            });
        } else {
            $('.date-range-picker').daterangepicker({
                locale: dateRangeLocales[currentCulture] || dateRangeLocales['en'],
                autoUpdateInput: false
            });
        }


        //// Initialize date range picker
        //var dateRangePicker = $('.date-range-picker').daterangepicker({
        //    locale: {
        //        format: 'DD/MM/YYYY',
        //        separator: ' - ',
        //        applyLabel: 'Apply',
        //        cancelLabel: 'Cancel',
        //        fromLabel: 'From',
        //        toLabel: 'To',
        //        customRangeLabel: 'Custom',
        //        weekLabel: 'W',
        //        daysOfWeek: moment.weekdaysMin(),
        //        monthNames: moment.monthsShort(),
        //        firstDay: moment.localeData().firstDayOfWeek()
        //    },
        //    autoUpdateInput: false
        //});

        // Set initial value if in edit mode
        var initialValue = $('#InternalAuditSchedule_TentativeDate').val();
        if (initialValue) {
            $('#InternalAuditSchedule_TentativeDate').val(initialValue);
        }

        // Handle date range selection
        $('.date-range-picker').on('apply.daterangepicker', function (ev, picker) {
            var dateRange = picker.startDate.format('DD/MM/YYYY') + ' - ' + picker.endDate.format('DD/MM/YYYY');
            $(this).val(dateRange);
        });

        $('.date-range-picker').on('cancel.daterangepicker', function (ev, picker) {
            $(this).val('');
        });

        // Initialize Department Dual Listbox (only if not Supply Chain Audit)
        if (auditType !== 4) {
            initializeDepartmentTransfer();
        }

        // Initialize Audit Criteria Dual Listbox
        initializeAuditCriteriaTransfer();

        // Handle Audit Type Change - Update hidden field and filter criteria
        $('#InternalAuditSchedule_AuditType').on('change', function () {
            var selectedAuditTypeId = parseInt($(this).val());

            // Update hidden field
            $('#InternalAuditSchedule_AuditTypeId').val(selectedAuditTypeId);

            // Re-initialize criteria transfer with filtered data
            if (_criteriaTransferComponent) {
                // Destroy existing component
                $('#criteria-transfer').empty();
            }

            // Re-initialize with current audit type filter
            auditType = selectedAuditTypeId;
            initializeAuditCriteriaTransfer();
        });

        /**
         * Initialize Department Transfer Component with Company Grouping
         */
        function initializeDepartmentTransfer() {
            if (typeof departmentData === 'undefined' || !departmentData || departmentData.length === 0) {
                console.warn('Department data is not available');
                return;
            }

            // STEP 1: Get only TOP-LEVEL COMPANIES (parentId == null)
            var topLevelCompanies = departmentData.filter(function (item) {
                return item.parentId == null && !item.selectable;
            });

            // STEP 2: Function to check if a department belongs to a valid top-level company
            function belongsToTopLevelCompany(department) {
                var currentParentId = department.parentId;

                // Trace up the hierarchy to find the root company
                while (currentParentId != null) {
                    // Check if this is a top-level company
                    var isTopLevel = topLevelCompanies.some(function (company) {
                        return company.id == currentParentId;
                    });

                    if (isTopLevel) {
                        return currentParentId; // Return the top-level company ID
                    }

                    // Move up one level
                    var parentItem = departmentData.find(function (item) {
                        return item.id == currentParentId;
                    });

                    currentParentId = parentItem ? parentItem.parentId : null;
                }

                return null; // No valid top-level parent found
            }

            // STEP 3: Filter departments - only those with valid top-level company hierarchy
            var validDepartments = departmentData.filter(function (item) {
                return item.selectable && item.parentId != null && belongsToTopLevelCompany(item);
            });

            // STEP 4: Group valid departments under their top-level companies
            var companyGroups = {};

            validDepartments.forEach(function (department) {
                var topCompanyId = belongsToTopLevelCompany(department);
                var topCompany = topLevelCompanies.find(function (company) {
                    return company.id == topCompanyId;
                });

                var companyName = topCompany ? topCompany.displayName : 'No Company';

                if (!companyGroups[companyName]) {
                    companyGroups[companyName] = [];
                }

                // Check if department is selected (for edit mode)
                var isSelected = false;
                if (isEditMode && selectedDepartments && selectedDepartments.length > 0) {
                    isSelected = selectedDepartments.includes(parseInt(department.departmentId));
                }

                companyGroups[companyName].push({
                    item: department.displayName,
                    value: department.departmentId,
                    selected: isSelected
                });
            });

            // Prepare data for transfer component
            var groupDataArray = [];
            var simpleDataArray = [];

            Object.keys(companyGroups).forEach(function (companyName) {
                groupDataArray.push({
                    groupName: companyName,
                    groupData: companyGroups[companyName]
                });

                // Also add items to simple data array
                companyGroups[companyName].forEach(function (dept) {
                    simpleDataArray.push({
                        item: dept.item,
                        value: dept.value,
                        selected: dept.selected
                    });
                });
            });

            // Initialize Transfer Component
            var transferSettings = {
                itemName: "item",
                valueName: "value",
                groupItemName: "groupName",
                groupArrayName: "groupData",
                tabNameText: app.localize('AvailableDepartments'),
                rightTabNameText: app.localize('SelectedDepartments'),
                searchPlaceholderText: app.localize('SearchDepartmentsPlaceholder'),
                dataArray: simpleDataArray,
                groupDataArray: groupDataArray,
                callable: function (selectedItems) {
                    // Update hidden field with selected department IDs
                    var selectedIds = selectedItems.map(function (item) { return item.value; });
                    $('#selected-departments').val(selectedIds.join(','));
                }
            };

            _departmentTransferComponent = $("#department-transfer").transfer(transferSettings);

            // Set initial selected departments for edit mode
            if (isEditMode && selectedDepartments && selectedDepartments.length > 0) {
                $('#selected-departments').val(selectedDepartments.join(','));
            }
        }

        /**
         * Initialize Audit Criteria Transfer Component with Audit Type Grouping
         */
        function initializeAuditCriteriaTransfer() {
            if (typeof criteriaData === 'undefined' || !criteriaData || criteriaData.length === 0) {
                console.warn('Criteria data is not available');
                return;
            }

            // Group criteria by Audit Type
            var auditTypeGroups = {};

            criteriaData.forEach(function (criteria) {
                var auditTypeName = criteria.auditTypeName || 'Unknown';

                if (!auditTypeGroups[auditTypeName]) {
                    auditTypeGroups[auditTypeName] = [];
                }

                // Check if criteria is selected (for edit mode)
                var isSelected = false;
                if (isEditMode && selectedCriteria && selectedCriteria.length > 0) {
                    isSelected = selectedCriteria.includes(parseInt(criteria.id));
                }

                auditTypeGroups[auditTypeName].push({
                    item: criteria.displayName,
                    value: criteria.id,
                    selected: isSelected
                });
            });

            // Prepare data for transfer component
            var groupDataArray = [];
            var simpleDataArray = [];

            Object.keys(auditTypeGroups).forEach(function (auditTypeName) {
                groupDataArray.push({
                    groupName: auditTypeName,
                    groupData: auditTypeGroups[auditTypeName]
                });

                // Also add items to simple data array
                auditTypeGroups[auditTypeName].forEach(function (criterion) {
                    simpleDataArray.push({
                        item: criterion.item,
                        value: criterion.value,
                        selected: criterion.selected
                    });
                });
            });

            // Initialize Transfer Component
            var transferSettings = {
                itemName: "item",
                valueName: "value",
                groupItemName: "groupName",
                groupArrayName: "groupData",
                tabNameText: app.localize('AvailableAuditCriteria'),
                rightTabNameText: app.localize('SelectedAuditCriteria'),
                searchPlaceholderText: app.localize('SearchAuditCriteriaPlaceholder'),
                dataArray: simpleDataArray,
                groupDataArray: groupDataArray,
                callable: function (selectedItems) {
                    // Update hidden field with selected criteria IDs
                    var selectedIds = selectedItems.map(function (item) { return item.value; });
                    $('#selected-criteria').val(selectedIds.join(','));
                }
            };

            _criteriaTransferComponent = $("#criteria-transfer").transfer(transferSettings);

            // Set initial selected criteria for edit mode
            if (isEditMode && selectedCriteria && selectedCriteria.length > 0) {
                $('#selected-criteria').val(selectedCriteria.join(','));
            }
        }

        /**
         * Save function
         */
        function save(successCallback) {
            if (!_$internalAuditScheduleInformationForm.valid()) {
                return;
            }

            // Get selected departments and criteria from hidden fields
            var selectedDepts = $('#selected-departments').val();
            var selectedCrit = $('#selected-criteria').val();

            var memberedOrganizationUnits = selectedDepts ? selectedDepts.split(',').map(function (id) { return parseInt(id); }) : [];
            var memberedAuditCriteria = selectedCrit ? selectedCrit.split(',').map(function (id) { return parseInt(id); }) : [];

            // Serialize form data
            var internalAuditSchedule = _$internalAuditScheduleInformationForm.serializeFormToObject();

            // Set date value
            var dateValue = $('#InternalAuditSchedule_Date').val();
            if (dateValue) {
                internalAuditSchedule.date = dateValue;
            }

            // Set selected departments and criteria
            internalAuditSchedule.memberedOrganizationUnits = memberedOrganizationUnits;
            internalAuditSchedule.memberedAuditCriteria = memberedAuditCriteria;

            // Show loading
            abp.ui.setBusy();

            // Call API
            _internalAuditSchedulesService.createOrEdit(internalAuditSchedule)
                .done(function () {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    abp.event.trigger('app.createOrEditInternalAuditScheduleModalSaved');

                    if (typeof (successCallback) === 'function') {
                        successCallback();
                    }
                })
                .always(function () {
                    abp.ui.clearBusy();
                });
        }

        /**
         * Save button click handler
         */
        $(document).on('click', '#saveBtn', function () {
            save(function () {
                window.location = "/App/InternalAuditSchedules";
            });
        });
    });
})();
