(function () {
    $(function () {
        var _internalAuditPlansService = abp.services.app.internalAuditPlans;

        var _$internalAuditPlanInformationForm = $('form[name=InternalAuditPlanInformationsForm]');
        var _internalAuditActivitiesService = abp.services.app.internalAuditActivities;

        // Activities array - single source of truth for activities before save
        var activitiesArray = [];

        // Initialize activities from hidden field (loaded from server)
        function initializeActivitiesArray() {
            var activitiesJson = $('#activitiesJson').val();
            if (activitiesJson && activitiesJson !== '[]') {
                try {
                    activitiesArray = JSON.parse(activitiesJson);
                } catch (e) {
                    console.error('Error parsing activities JSON:', e);
                    activitiesArray = [];
                }
            }
        }

        // Call on page load
        initializeActivitiesArray();

        _$internalAuditPlanInformationForm.validate();
        $.validator.setDefaults({
            ignore: ":hidden:not('textarea,select')" // validate all hidden select elements
        });

        // Show ViewPlan button only when using activities mode (isPlanUpload == 1) AND plan is saved (has ID)
        function updateViewPlanVisibility() {
            var planId = $("#id").val();
            var isPlanUpload = $('input[name="isPlanUpload"]:checked').val();
            var hasPlanId = planId && planId != '0' && planId != '';

            if (isPlanUpload == '1' && hasPlanId) {
                $("#ViewPlan").show();
            } else {
                $("#ViewPlan").hide();
            }
        }

        // Initial visibility check
        updateViewPlanVisibility();

        // ============================================
        // Unsaved Changes Protection
        // ============================================
        var isDirty = false;
        var initialActivitiesJson = $('#activitiesJson').val() || '[]';
        var isSaving = false;

        // Mark form as dirty when any input changes
        function markAsDirty() {
            isDirty = true;
        }

        // Check if there are unsaved changes
        function hasUnsavedChanges() {
            if (isDirty) return true;

            // Check if activities have changed
            var currentActivitiesJson = JSON.stringify(activitiesArray);
            if (currentActivitiesJson !== initialActivitiesJson) return true;

            return false;
        }

        // Track form field changes
        _$internalAuditPlanInformationForm.on('change', 'input, select, textarea', function () {
            markAsDirty();
        });

        // Track Select2 changes
        $('#MemberedAuditor, #MemberedAuditTeam').on('change', function () {
            markAsDirty();
        });

        // Track date range picker changes
        $('.date-range-picker').on('change', function () {
            markAsDirty();
        });

        // Auto-save function for unsaved changes
        function autoSaveBeforeLeave(callback) {
            if (!_$internalAuditPlanInformationForm.valid()) {
                abp.notify.warn(app.localize('PleaseFillRequiredFields') || 'Please fill required fields before leaving.');
                if (callback) callback(false);
                return;
            }

            isSaving = true;
            abp.ui.setBusy();

            var isPlanUpload = $('input[name="isPlanUpload"]:checked').val();

            // Update activitiesJson hidden field from array before save
            $('#activitiesJson').val(JSON.stringify(activitiesArray));

            // Use normal save (non-file mode) for auto-save
            var auditorVal = $('#MemberedAuditor').val();
            var MemberedAuditor = [];
            if (auditorVal) {
                MemberedAuditor = Array.isArray(auditorVal) ? auditorVal : [auditorVal];
            }

            var teamVal = $('#MemberedAuditTeam').val();
            var MemberedAuditTeam = [];
            if (teamVal) {
                MemberedAuditTeam = Array.isArray(teamVal) ? teamVal : [teamVal];
            }

            var internalAuditPlan = _$internalAuditPlanInformationForm.serializeFormToObject();

            // Convert dates from dd/MM/yyyy to ISO DateTime format
            var parseDate = function (dateStr) {
                if (!dateStr) return null;
                if (dateStr.indexOf('-') > -1 && dateStr.match(/^\d{4}-/)) {
                    return dateStr.indexOf('T') > -1 ? dateStr : dateStr + 'T00:00:00';
                }
                var parts = dateStr.split('/');
                if (parts.length !== 3) return null;
                return parts[2] + '-' + parts[1] + '-' + parts[0] + 'T00:00:00';
            };

            if (internalAuditPlan && internalAuditPlan.startDate) {
                internalAuditPlan.startDate = parseDate(internalAuditPlan.startDate);
            }
            if (internalAuditPlan && internalAuditPlan.endDate) {
                internalAuditPlan.endDate = parseDate(internalAuditPlan.endDate);
            }

            internalAuditPlan.MemberedAuditor = MemberedAuditor;
            internalAuditPlan.MemberedAuditTeam = MemberedAuditTeam;
            internalAuditPlan.activitiesJson = JSON.stringify(activitiesArray);

            _internalAuditPlansService.createOrEdit(
                internalAuditPlan
            ).done(function (data) {
                $("#id").val(data);
                isDirty = false;
                initialActivitiesJson = JSON.stringify(activitiesArray);
                abp.notify.success(app.localize('AutoSavedSuccessfully') || 'Your changes have been saved automatically.');
                if (callback) callback(true);
            }).fail(function () {
                abp.notify.error(app.localize('ErrorSavingChanges') || 'Error saving changes.');
                if (callback) callback(false);
            }).always(function () {
                abp.ui.clearBusy();
                isSaving = false;
            });
        }

        // Handle browser back/refresh/close
        $(window).on('beforeunload', function (e) {
            if (hasUnsavedChanges() && !isSaving) {
                var message = app.localize('UnsavedChangesWarning') || 'You have unsaved changes. Are you sure you want to leave?';
                e.returnValue = message;
                return message;
            }
        });

        // Handle clicks on navigation links (Home button, back button, etc.)
        $(document).on('click', 'a[href]', function (e) {
            var href = $(this).attr('href');

            // Skip if it's a hash link, javascript link, or modal trigger
            if (!href || href === '#' || href.startsWith('javascript:') || $(this).data('toggle')) {
                return;
            }

            // Check for unsaved changes
            if (hasUnsavedChanges() && !isSaving) {
                e.preventDefault();
                var targetUrl = href;

                abp.message.confirm(
                    app.localize('UnsavedChangesMessage') || 'You have unsaved changes. Would you like to save before leaving?',
                    app.localize('UnsavedChanges') || 'Unsaved Changes',
                    function (isConfirmed) {
                        if (isConfirmed) {
                            // Auto-save and then navigate
                            autoSaveBeforeLeave(function (success) {
                                if (success) {
                                    window.location.href = targetUrl;
                                }
                            });
                        } else {
                            // User chose not to save, navigate anyway
                            isDirty = false;
                            initialActivitiesJson = JSON.stringify(activitiesArray);
                            window.location.href = targetUrl;
                        }
                    },
                    {
                        confirmButtonText: app.localize('SaveAndLeave') || 'Save & Leave',
                        cancelButtonText: app.localize('LeaveWithoutSaving') || 'Leave Without Saving'
                    }
                );
            }
        });

        // Handle browser back button
        $(window).on('popstate', function (e) {
            if (hasUnsavedChanges() && !isSaving) {
                abp.message.confirm(
                    app.localize('UnsavedChangesMessage') || 'You have unsaved changes. Would you like to save before leaving?',
                    app.localize('UnsavedChanges') || 'Unsaved Changes',
                    function (isConfirmed) {
                        if (isConfirmed) {
                            autoSaveBeforeLeave(function (success) {
                                if (success) {
                                    window.history.back();
                                }
                            });
                        } else {
                            isDirty = false;
                            initialActivitiesJson = JSON.stringify(activitiesArray);
                            window.history.back();
                        }
                    }
                );
                // Push state back to prevent immediate navigation
                window.history.pushState(null, null, window.location.href);
            }
        });

        // Push initial state for popstate handling
        window.history.pushState(null, null, window.location.href);

        // Reset dirty flag after successful save
        function resetDirtyState() {
            isDirty = false;
            initialActivitiesJson = JSON.stringify(activitiesArray);
        }

        _$internalAuditPlanInformationForm.validate({
            errorPlacement: function (error, element) {
                if (element.is("select.form-control")) {
                    // placement for select2
                    element.next("span.select2-container").append(error);
                } else {
                    // standard placement
                    error.insertAfter(element);
                }
            }
        });



        $(document).on("click", '.add', function (e) {
            if (!_$internalAuditPlanInformationForm.valid()) {
                return;
            }
            // Get day number from data attribute (not id attribute which doesn't exist)
            var dayNumber = $(this).data('day-number');
            var id = dayNumber; // e.g., 1, 2, 3

            if ($("input[name='" + id + "InternalAuditPlanActivity_DayDate']").val() == "") {
                ($("div[name='" + id + "invalid-feedback']")).show()
                return false;
            }
            else {
                ($("div[name='" + id + "invalid-feedback']")).hide()
                // Open activity modal - pass the day date for context
                // First try data-day-date attribute, then fallback to input field
                var dayDate = $(this).data('day-date') || $("input[name='" + id + "InternalAuditPlanActivity_DayDate']").val();
                $("#hfInternalAuditPlanActivity_DayDate").val(dayDate);

                // Get selected auditor and audit team from parent page (for new plans that haven't been saved yet)
                var selectedAuditor = $("#MemberedAuditor").val() || '';
                var selectedAuditTeam = $("#MemberedAuditTeam").val();
                var selectedAuditTeamStr = Array.isArray(selectedAuditTeam) ? selectedAuditTeam.join(',') : (selectedAuditTeam || '');

                _createModal.open({
                    id: null,
                    auditPlanid: $("#id").val(),
                    aSId: $("#InternalAuditPlan_InternalAuditScheduleId").val(),
                    dayDate: dayDate,
                    selectedAuditorId: selectedAuditor,
                    selectedAuditTeamIds: selectedAuditTeamStr
                });
            }
        });
        var _createModal = new app.RightModalManager({
            viewUrl: abp.appPath + "App/InternalAuditActivities/GetAuditPlanActivityModel",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InternalAuditPlans/_GetAuditPlanActivityModel.js",
            modalClass: "CreateOrEditAuditActivityModal"
        });

        function formatState(state) {
            if (!state.id) {
                return state.text;
            }
            var profileId = (state.element.title == "" ? null : state.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
            );
            return $state;

        }

        // Radio button change - just toggle visibility, NO auto-save
        $('input:radio[name="isPlanUpload"]').on('change', function (e) {
            var id = this.value;

            if (id == 1) {
                // Create Audit Plan - show activities section
                $("#planActivities").show();
                $("#planActivitiesUpload").hide();
            }
            else if (id == 2) {
                // Upload Audit Plan - show upload section
                $("#planActivities").hide();
                $("#planActivitiesUpload").show();
            }
            else if (id == 3) {
                // Surprise Audit - hide both sections
                $("#planActivities").hide();
                $("#planActivitiesUpload").hide();
            }

            // Update ViewPlan visibility based on current selection and plan ID
            updateViewPlanVisibility();
        });

        // Pending file for upload - store file but don't upload until Save button
        var pendingFileUpload = null;

        // File selection handling - store file for later upload, don't save immediately
        $(document).on('change', '#auditPlanFile', function (e) {
            var file = e.target.files[0];
            if (file) {
                // Validate file size (10MB max)
                var maxSize = 10 * 1024 * 1024; // 10MB in bytes
                if (file.size > maxSize) {
                    abp.notify.error(app.localize('FileSizeExceeds10MB'));
                    $(this).val('');
                    $(this).next('.custom-file-label').html(app.localize('ChooseFile'));
                    pendingFileUpload = null;
                    return;
                }

                // Validate file type
                var allowedExtensions = ['.pdf', '.doc', '.docx', '.xls', '.xlsx'];
                var fileExtension = '.' + file.name.split('.').pop().toLowerCase();
                if (allowedExtensions.indexOf(fileExtension) === -1) {
                    abp.notify.error(app.localize('InvalidFileType'));
                    $(this).val('');
                    $(this).next('.custom-file-label').html(app.localize('ChooseFile'));
                    pendingFileUpload = null;
                    return;
                }

                // Update file label to show selected file
                $(this).next('.custom-file-label').html(file.name);

                // Store file for later upload (when Save is clicked)
                pendingFileUpload = file;

                // Show a message indicating file is staged
                abp.notify.info(app.localize('FileSelectedClickSaveToUpload') || 'File selected. Click Save to upload.');
            }
        });

        // File download handling
        $('#downloadPlanFile').click(function () {
            var planId = $('#id').val();
            if (planId) {
                window.location = abp.appPath + 'App/InternalAuditPlans/DownloadAuditPlanFile?id=' + planId;
            }
        });

        // File delete handling
        $('#deletePlanFile').click(function () {
            var planId = $('#id').val();

            if (!planId || planId == '0') {
                abp.notify.error(app.localize('PleaseCreatePlanFirst'));
                return;
            }

            abp.message.confirm(
                app.localize('AreYouSureToDeleteFile'),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.ui.setBusy();

                        // Call backend to delete from Azure Blob and database
                        $.ajax({
                            url: abp.appPath + 'App/InternalAuditPlans/DeleteAuditPlanFile',
                            type: 'POST',
                            data: { id: planId },
                            success: function (result) {
                                if (result.success) {
                                    // Clear file information from UI
                                    $('#uploadedFileName').val('');
                                    $('#uploadedFilePath').val('');
                                    $('#uploadedFileExtension').val('');
                                    $('#uploadedFileSize').val('');
                                    $('#uploadedContentType').val('');

                                    // Hide current file alert
                                    $('#currentFileAlert').hide();

                                    // Reset file input
                                    $('#auditPlanFile').val('');
                                    $('#auditPlanFile').next('.custom-file-label').html(app.localize('ChooseFile'));
                                    pendingFileUpload = null;

                                    abp.notify.success(app.localize('FileDeletedSuccessfully'));
                                }
                                abp.ui.clearBusy();
                            },
                            error: function (xhr, status, error) {
                                abp.notify.error(app.localize('ErrorOccurred'));
                                abp.ui.clearBusy();
                            }
                        });
                    }
                }
            );
        });
        function formatState1(state) {
            if (!state.id) {
                return state.text;
            }
            var profileId = (state.element.title == "" ? null : state.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;
            var $state = $(
                '<span><img class="profile-image-sm rounded-circle" /> <span></span></span>'
            );

            // Use .text() instead of HTML string concatenation to avoid script injection issues
            $state.find("span").text(state.text);
            $state.find("img").attr("src", profilePicture);

            return $state;
        }

        // Initialize Flatpickr for DayActivity date pickers (single date, not range)
        app.initFlatpickrSingle('.date-picker', {
            allowFutureDate: true,
            dateFormat: 'd/m/Y'
        });

        $("#MemberedAuditor,#MemberedAuditTeam").select2({
            templateResult: formatState,
            templateSelection: formatState
        });

        // Flag to track if we're doing initial date load (to prevent regeneration message)
        var isInitialDateLoad = true;

        // Initialize date range picker using Flatpickr
        // Flatpickr will automatically use the value from the input field for edit mode
        app.initFlatpickr('.date-range-picker', {
            allowFutureDate: true,
            dateFormat: 'd/m/Y'
        }, function (selectedDates, dateStr, instance) {
            if (selectedDates.length >= 1) {
                // Update hidden fields for form serialization
                var formatDate = function (date) {
                    var day = String(date.getDate()).padStart(2, '0');
                    var month = String(date.getMonth() + 1).padStart(2, '0');
                    var year = date.getFullYear();
                    return day + '/' + month + '/' + year;
                };

                // Set start date
                $('#InternalAuditPlan_StartDate').val(formatDate(selectedDates[0]));

                // Set end date - if only 1 date selected, use same date for both start and end
                if (selectedDates.length === 2) {
                    $('#InternalAuditPlan_EndDate').val(formatDate(selectedDates[1]));
                } else {
                    // Single date selected - use same date for both start and end
                    $('#InternalAuditPlan_EndDate').val(formatDate(selectedDates[0]));
                }

                // Only trigger regeneration if this is a manual user change (not initial load)
                // NO auto-save - just regenerate the day sections
                if (!isInitialDateLoad) {
                    regenerateDaySections();
                }
            }
        });

        // After a short delay, allow regeneration for future manual changes
        setTimeout(function () {
            isInitialDateLoad = false;
        }, 500);
        $('#kt_repeater_1').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {
                var params = [this];
                var repeaterItems = $('label[for="dayName"]').length;
                $(this).find('label').text("Day " + repeaterItems);
                $(this).find("a[id='addplan'").html("<i class='la la-plus'></i> Add Day " + repeaterItems + " Audit Activity");

                // Initialize Flatpickr for dynamically added date picker (single date, not range)
                app.initFlatpickrSingle($(this).find("input[id='InternalAuditPlanActivity_DayDate']"), {
                    allowFutureDate: true,
                    dateFormat: 'd/m/Y'
                });
                $('.add').click(function () {
                    var name = $(this)[0].name;
                    var id = name.substring(0, (name.length - 9));

                    if ($("input[name='" + id + "[InternalAuditPlanActivity_DayDate]']").val() == "") {
                        ($("div[name='" + id + "[invalid-feedback]']")).show()
                        return false;
                    }
                    else {
                        abp.ui.setBusy();
                        ($("div[name='" + id + "[invalid-feedback]']")).hide()
                        var dayDate = $("input[name='" + id + "[InternalAuditPlanActivity_DayDate]']").val();
                        $("#hfInternalAuditPlanActivity_DayDate").val(dayDate);
                        _createModal.open({ id: null, auditPlanid: $("#InternalAuditPlan_Id").val(), dayDate: dayDate });
                        abp.ui.clearBusy();
                    }

                });
                $(this).slideDown();
            },

            hide: function (deleteElement) {
                if (confirm('Are you sure you want to delete this element?')) {
                    $(this).slideUp(deleteElement);
                }
            }
        });

        var _ViewPlanModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditPlans/GetPlan',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_CreateOrEditModal.js',
            modalClass: 'GetPlanModal'
        });
        var _NotificationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditPlans/SendNotification',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_CreateOrEditModal.js',
            modalClass: 'NotificationModal'
        });

        $('#ViewPlan').click(function () {
            window.open("/App/InternalAuditPlans/AuditPlanReport/" + $("#id").val(), '_blank');
        });

        $('#Notification').click(function () {
            $.ajax({
                url: abp.appPath + "App/InternalAuditPlans/SendNotification",
                type: 'POST',
                datatype: 'json',
                data: { id: $("#id").val() },
                success: function (data) {
                    abp.ui.clearBusy();
                    window.location = "/App/InternalAuditSchedules";
                },
                error: function (xhr, status, error) {
                    abp.ui.clearBusy();
                    abp.notify.error(app.localize('ErrorOccurred'));
                }
            });
        });

        function save(successCallback) {
            if (!_$internalAuditPlanInformationForm.valid()) {
                return;
            }

            abp.ui.setBusy();

            var isPlanUpload = $('input[name="isPlanUpload"]:checked').val();

            // Update activitiesJson hidden field from array before save
            $('#activitiesJson').val(JSON.stringify(activitiesArray));

            if (isPlanUpload == '2' && (pendingFileUpload || $('#auditPlanFile')[0].files[0])) {
                // File upload mode - use FormData
                var formData = new FormData($('form[name=InternalAuditPlanInformationsForm]')[0]);

                // If we have a pending file, ensure it's in FormData
                if (pendingFileUpload) {
                    formData.set('auditPlanFile', pendingFileUpload);
                }

                // Convert dates from dd/MM/yyyy to ISO DateTime format (yyyy-MM-ddTHH:mm:ss)
                var parseDate = function (dateStr) {
                    if (!dateStr) return null;

                    // If already in ISO format (contains '-' and has 4-digit year at start), return as-is with time
                    if (dateStr.indexOf('-') > -1 && dateStr.match(/^\d{4}-/)) {
                        // Already ISO format, ensure time component exists
                        return dateStr.indexOf('T') > -1 ? dateStr : dateStr + 'T00:00:00';
                    }

                    // Parse dd/MM/yyyy format
                    var parts = dateStr.split('/');
                    if (parts.length !== 3) return null;
                    return parts[2] + '-' + parts[1] + '-' + parts[0] + 'T00:00:00';
                };

                // Fix StartDate and EndDate in FormData
                var startDate = $('#InternalAuditPlan_StartDate').val();
                var endDate = $('#InternalAuditPlan_EndDate').val();

                if (startDate) {
                    formData.set('startDate', parseDate(startDate));
                }
                if (endDate) {
                    formData.set('endDate', parseDate(endDate));
                }

                // Include activitiesJson in FormData
                formData.set('activitiesJson', JSON.stringify(activitiesArray));

                // Submit with FormData
                $.ajax({
                    method: 'POST',
                    url: abp.appPath + "App/InternalAuditPlans/AddFile",
                    datatype: 'Json',
                    data: formData,
                    processData: false,
                    contentType: false,
                    success: function (data) {
                        abp.notify.info(app.localize('SavedSuccessfully'));
                        abp.event.trigger('app.createOrEditInternalAuditPlanModalSaved');
                        $("#id").val(data);

                        // Update ViewPlan visibility after save (now has valid ID)
                        updateViewPlanVisibility();

                        // Reset dirty state after successful save
                        resetDirtyState();

                        // Clear pending file
                        pendingFileUpload = null;

                        // Update current file alert if file was uploaded
                        var uploadedFile = $('#auditPlanFile')[0].files[0];
                        if (uploadedFile) {
                            var fileSizeKB = Math.round(uploadedFile.size / 1024);

                            // Update alert content
                            $('#currentFileName').text(uploadedFile.name);
                            $('#currentFileSize').text('(' + fileSizeKB + ' KB)');

                            // Update hidden fields
                            $('#uploadedFileName').val(uploadedFile.name);
                            $('#uploadedFileSize').val(uploadedFile.size);

                            // Show the current file alert
                            $('#currentFileAlert').show();
                        }

                        if (typeof (successCallback) === 'function') {
                            successCallback();
                        }
                        abp.ui.clearBusy();
                    },
                    error: function (xhr, status, error) {
                        abp.notify.error(app.localize('ErrorOccurred'));
                        abp.ui.clearBusy();
                    }
                });
            } else {
                // Normal mode - no file upload (or upload mode without file)
                // Use Select2's .val() method for reliable value retrieval
                var auditorVal = $('#MemberedAuditor').val();
                var MemberedAuditor = [];
                if (auditorVal) {
                    // Ensure it's an array (single select returns single value)
                    MemberedAuditor = Array.isArray(auditorVal) ? auditorVal : [auditorVal];
                }

                var teamVal = $('#MemberedAuditTeam').val();
                var MemberedAuditTeam = [];
                if (teamVal) {
                    // Ensure it's an array
                    MemberedAuditTeam = Array.isArray(teamVal) ? teamVal : [teamVal];
                }

                var internalAuditPlan = _$internalAuditPlanInformationForm.serializeFormToObject();

                // Convert dates from dd/MM/yyyy to ISO DateTime format (yyyy-MM-ddTHH:mm:ss)
                var parseDate = function (dateStr) {
                    if (!dateStr) return null;

                    // If already in ISO format (contains '-' and has 4-digit year at start), return as-is with time
                    if (dateStr.indexOf('-') > -1 && dateStr.match(/^\d{4}-/)) {
                        // Already ISO format, ensure time component exists
                        return dateStr.indexOf('T') > -1 ? dateStr : dateStr + 'T00:00:00';
                    }

                    // Parse dd/MM/yyyy format
                    var parts = dateStr.split('/');
                    if (parts.length !== 3) return null;
                    return parts[2] + '-' + parts[1] + '-' + parts[0] + 'T00:00:00';
                };

                // Fix StartDate and EndDate if they exist
                if (internalAuditPlan && internalAuditPlan.startDate) {
                    internalAuditPlan.startDate = parseDate(internalAuditPlan.startDate);
                }
                if (internalAuditPlan && internalAuditPlan.endDate) {
                    internalAuditPlan.endDate = parseDate(internalAuditPlan.endDate);
                }

                internalAuditPlan.MemberedAuditor = MemberedAuditor;
                internalAuditPlan.MemberedAuditTeam = MemberedAuditTeam;

                // Include activitiesJson
                internalAuditPlan.activitiesJson = JSON.stringify(activitiesArray);

                _internalAuditPlansService.createOrEdit(
                    internalAuditPlan
                ).done(function (data) {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    abp.event.trigger('app.createOrEditInternalAuditPlanModalSaved');
                    $("#id").val(data);

                    // Update ViewPlan visibility after save (now has valid ID)
                    updateViewPlanVisibility();

                    // Reset dirty state after successful save
                    resetDirtyState();

                    if (typeof (successCallback) === 'function') {
                        successCallback();
                    }
                }).always(function () {
                    abp.ui.clearBusy();
                });
            }
        };

        function clearForm() {
            _$internalAuditPlanInformationForm[0].reset();
        }

        // ManDays focusout - just regenerate day sections, NO auto-save
        $('#InternalAuditPlan_ManDays').focusout(function () {
            // ManDays change doesn't need to regenerate days - days are based on date range
            // Just let the user change the value, save will happen when Save button is clicked
        });

        // Regenerate day sections WITHOUT auto-save - just update UI
        function regenerateDaySections() {
            var startdate = $('#InternalAuditPlan_StartDate').val();
            var enddate = $('#InternalAuditPlan_EndDate').val();
            var id = $('#id').val();

            // Convert dates from dd/MM/yyyy to ISO DateTime format (yyyy-MM-ddTHH:mm:ss) for proper server parsing
            var parseDate = function (dateStr) {
                if (!dateStr) return null;

                // If already in ISO format (contains '-' and has 4-digit year at start), return as-is with time
                if (dateStr.indexOf('-') > -1 && dateStr.match(/^\d{4}-/)) {
                    return dateStr.indexOf('T') > -1 ? dateStr : dateStr + 'T00:00:00';
                }

                // Parse dd/MM/yyyy format
                var parts = dateStr.split('/');
                if (parts.length !== 3) return null;
                return parts[2] + '-' + parts[1] + '-' + parts[0] + 'T00:00:00';
            };

            var startDateISO = parseDate(startdate);
            var endDateISO = parseDate(enddate);

            if (!startDateISO || !endDateISO) {
                return; // Don't regenerate if dates are missing
            }

            // If editing existing plan, confirm before regenerating
            if (id && id != '' && id != '0') {
                abp.message.confirm(
                    '',
                    app.localize('AreYouSureToReplan'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            // Clear activities array when date range changes
                            activitiesArray = [];
                            $('#activitiesJson').val('[]');

                            abp.ui.setBusy();
                            $.ajax({
                                url: abp.appPath + "App/InternalAuditPlans/GetDays",
                                type: 'POST',
                                datatype: 'html',
                                data: { Startdate: startDateISO, Enddate: endDateISO, planId: id },
                                success: function (data) {
                                    abp.ui.clearBusy();
                                    $("#planActivities").html("");
                                    $("#planActivities").html(data);
                                    // Initialize Flatpickr for DayActivity date pickers (single date, not range)
                                    app.initFlatpickrSingle('.date-picker', {
                                        allowFutureDate: true,
                                        dateFormat: 'd/m/Y'
                                    });
                                    // Update activity count display
                                    updateActivityCountsDisplay();
                                    // NO auto-save here
                                },
                                error: function (xhr, status, error) {
                                    abp.ui.clearBusy();
                                    var errorMessage = 'An error occurred while loading plan activities.';
                                    if (xhr.responseJSON && xhr.responseJSON.error && xhr.responseJSON.error.message) {
                                        errorMessage = xhr.responseJSON.error.message;
                                    }
                                    abp.message.error(errorMessage, app.localize('Error'));
                                }
                            });
                        }
                    }
                );
            } else {
                // New plan - just regenerate
                abp.ui.setBusy();

                $.ajax({
                    url: abp.appPath + "App/InternalAuditPlans/GetDays",
                    type: 'POST',
                    datatype: 'html',
                    data: { Startdate: startDateISO, Enddate: endDateISO, planId: id || 0 },
                    success: function (data) {
                        abp.ui.clearBusy();

                        $("#planActivities").html("");
                        $("#planActivities").html(data);
                        // Initialize Flatpickr for DayActivity date pickers (single date, not range)
                        app.initFlatpickrSingle('.date-picker', {
                            allowFutureDate: true,
                            dateFormat: 'd/m/Y'
                        });
                        // Update activity count display
                        updateActivityCountsDisplay();
                        // NO auto-save here
                    },
                    error: function (xhr, status, error) {
                        abp.ui.clearBusy();
                        abp.notify.error(app.localize('ErrorOccurred'));
                    }
                });
            }
        }

        // Update activity counts display in day sections
        function updateActivityCountsDisplay() {
            // Group activities by date
            var activitiesByDate = {};
            activitiesArray.forEach(function (activity) {
                var dateKey = activity.DayDate;
                if (typeof dateKey === 'string' && dateKey.indexOf('T') > -1) {
                    dateKey = dateKey.split('T')[0];
                }
                if (!activitiesByDate[dateKey]) {
                    activitiesByDate[dateKey] = [];
                }
                activitiesByDate[dateKey].push(activity);
            });

            // Update each day section
            for (var dateKey in activitiesByDate) {
                var count = activitiesByDate[dateKey].length;
                // Find the day section for this date and update count badge if exists
                // This is a placeholder - actual implementation depends on day section HTML structure
            }
        }

        // MemberedAuditor change - NO auto-save
        $('#MemberedAuditor').change(function () {
            // Value will be included in save when Save button is clicked
            // NO auto-save
        });

        // MemberedAuditTeam change - NO auto-save
        $('#MemberedAuditTeam').change(function () {
            // Value will be included in save when Save button is clicked
            // NO auto-save
        });

        // Save button - main entry point for saving
        $('#saveBtn').click(function () {
            save(function () {
                // Success callback
                abp.notify.success(app.localize('SavedSuccessfully'));
            });
        });

        $(document).on('click', '.sign-button', function () {
            $("#saveBtn").show();
            $("#signBtn").hide();

            abp.event.trigger('app.GetSignature', { Id: this.id });

        });

        abp.event.on('app.GetSignature', function (data) {
            GetSignature(data);
        });

        $(document).on('click', '.save-button', function () {

            abp.ui.setBusy();
            _internalAuditPlansService.sendAndNotify({
                id: $("#id").val(),
                TemplateMRM: $('.templateMRM').html()
            }).done(function () {
                debugger;
                abp.notify.success(app.localize('AuditplanNotified'));

            }).always(function () {
                abp.ui.clearBusy();
            });
        });
        function GetSignature(data) {
            var id = data.Id;
            abp.ui.setBusy();

            $.ajax({
                url: abp.appPath + "App/InternalAuditPlans/GetSignature",
                type: 'POST',
                datatype: 'html',
                data: { userId: $("#MemberedAuditor").val() },
                success: function (data) {
                    abp.ui.clearBusy();

                    $("#sSig").html("");
                    $("#sSig").html(data);
                    $('#templateMRM').val($('.templateMRM').html())


                }

            });

        };



        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });

        // Delete activity from UI - NO database call, just remove from array
        $('.del').click(function (e) {
            e.preventDefault();
            var id = this.id;
            deleteActivityFromArray(id);
        });

        function deleteActivityFromArray(activityId) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        // Remove from activitiesArray
                        activitiesArray = activitiesArray.filter(function (activity) {
                            return activity.Guid !== activityId && activity.Id !== parseInt(activityId);
                        });

                        // Update hidden field
                        $('#activitiesJson').val(JSON.stringify(activitiesArray));

                        // Update UI - hide the activity row
                        $('#activity_' + activityId).remove();

                        // Update activity counts display
                        updateActivityCountsDisplay();

                        abp.notify.success(app.localize('ActivityRemoved') || 'Activity removed. Click Save to confirm changes.');
                    }
                }
            );
        }

        // ============================================
        // Activity Modal Integration Functions
        // ============================================

        // Called when activity modal saves - adds/updates activity in array
        abp.event.on('app.activitySavedToArray', function (data) {
            if (!data || !data.activity) return;

            var activity = data.activity;

            // Mark form as dirty when activities are added/modified
            markAsDirty();

            // Check if this is an update (activity has Guid that exists in array)
            var existingIndex = -1;
            if (activity.Guid) {
                for (var i = 0; i < activitiesArray.length; i++) {
                    if (activitiesArray[i].Guid === activity.Guid) {
                        existingIndex = i;
                        break;
                    }
                }
            }

            if (existingIndex >= 0) {
                // Update existing activity
                activitiesArray[existingIndex] = activity;
            } else {
                // Add new activity with new GUID
                if (!activity.Guid) {
                    activity.Guid = generateGuid();
                }
                activitiesArray.push(activity);
            }

            // Update hidden field
            $('#activitiesJson').val(JSON.stringify(activitiesArray));

            // Update activity counts display
            updateActivityCountsDisplay();

            // Refresh day sections to show updated activities
            refreshDayActivityDisplay();

            // Trigger event to refresh modal's DataTable (modal listens to this)
            abp.event.trigger('app.activitiesArrayUpdated');
        });

        // Generate a GUID for new activities
        function generateGuid() {
            return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
                var r = Math.random() * 16 | 0, v = c == 'x' ? r : (r & 0x3 | 0x8);
                return v.toString(16);
            });
        }

        // Refresh the day activity display after adding/editing activities
        function refreshDayActivityDisplay() {
            // Group activities by date
            var activitiesByDate = {};
            activitiesArray.forEach(function (activity) {
                var dateKey = activity.DayDate;
                // Normalize date format
                if (typeof dateKey === 'string' && dateKey.indexOf('T') > -1) {
                    dateKey = dateKey.split('T')[0];
                }
                if (!activitiesByDate[dateKey]) {
                    activitiesByDate[dateKey] = [];
                }
                activitiesByDate[dateKey].push(activity);
            });

            // Update each day section's activity list
            // This depends on the HTML structure of day sections
            updateActivityCountsDisplay();

            // Update day activity UI to change button text from "Add" to "Edit" for finished days
            if (typeof window.updateDayActivityUI === 'function') {
                window.updateDayActivityUI();
            }
        }

        // Get activities for a specific date (called by day component)
        window.getActivitiesForDate = function (dateStr) {
            return activitiesArray.filter(function (activity) {
                var activityDate = activity.DayDate;
                if (typeof activityDate === 'string' && activityDate.indexOf('T') > -1) {
                    activityDate = activityDate.split('T')[0];
                }
                return activityDate === dateStr;
            });
        };

        // Get full activities array (for modal or other components)
        window.getActivitiesArray = function () {
            return activitiesArray;
        };

        // Set activities array (if loaded from elsewhere)
        window.setActivitiesArray = function (activities) {
            activitiesArray = activities || [];
            $('#activitiesJson').val(JSON.stringify(activitiesArray));
            updateActivityCountsDisplay();
        };

    });
})();
