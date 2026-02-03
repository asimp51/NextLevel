(function () {
    $(function () {
        var _internalAuditPlansService = abp.services.app.internalAuditPlans;

        var _$internalAuditPlanInformationForm = $('form[name=InternalAuditPlanInformationsForm]');
        var _internalAuditActivitiesService = abp.services.app.internalAuditActivities;

        _$internalAuditPlanInformationForm.validate();
        $.validator.setDefaults({
            ignore: ":hidden:not('textarea,select')" // validate all hidden select elements
        });

        if ($("#Planview").val() == "0") {
            $("#Planviewer").show()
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
            var id = this.id;

            if ($("input[name='" + id + "InternalAuditPlanActivity_DayDate']").val() == "") {
                ($("div[name='" + id + "invalid-feedback']")).show()
                return false;
            }
            else {
                ($("div[name='" + id + "invalid-feedback']")).hide()
                _createModal.open({ id: null, auditPlanid: $("#id").val(), aSId: $("#InternalAuditPlan_InternalAuditScheduleId").val() });
                $("#hfInternalAuditPlanActivity_DayDate").val("")
                $("#hfInternalAuditPlanActivity_DayDate").val($("input[name='" + id + "InternalAuditPlanActivity_DayDate']").val())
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
                // Surprise Audit - hide both sections and auto-save
                $("#planActivities").hide();
                $("#planActivitiesUpload").hide();

                // Auto-save when Surprise Audit is selected
                if (_$internalAuditPlanInformationForm.valid()) {
                    save(function () {
                        // Success callback - redirect to index or show success message
                        //  window.location = "/App/InternalAuditPlans";
                    });
                } else {
                    abp.notify.warn(app.localize('PleaseFillRequiredFields'));
                }
            }
        });

        // File upload handling - use event delegation
        $(document).on('change', '#auditPlanFile', function (e) {
            var file = e.target.files[0];
            if (file) {
                // Validate file size (10MB max)
                var maxSize = 10 * 1024 * 1024; // 10MB in bytes
                if (file.size > maxSize) {
                    abp.notify.error(app.localize('FileSizeExceeds10MB'));
                    $(this).val('');
                    $(this).next('.custom-file-label').html(app.localize('ChooseFile'));
                    return;
                }

                // Validate file type
                var allowedExtensions = ['.pdf', '.doc', '.docx', '.xls', '.xlsx'];
                var fileExtension = '.' + file.name.split('.').pop().toLowerCase();
                if (allowedExtensions.indexOf(fileExtension) === -1) {
                    abp.notify.error(app.localize('InvalidFileType'));
                    $(this).val('');
                    $(this).next('.custom-file-label').html(app.localize('ChooseFile'));
                    return;
                }

                // Update file label
                $(this).next('.custom-file-label').html(file.name);

                // Validate form
                if (!_$internalAuditPlanInformationForm.valid()) {
                    return;
                }

                abp.ui.setBusy();

                var isPlanUpload = $('input[name="isPlanUpload"]:checked').val();

                if (isPlanUpload == '2') {
                    // File upload mode - use FormData like CorrectiveActions
                    var formData = new FormData($('form[name=InternalAuditPlanInformationsForm]')[0]);

                    // Add auditor and team selections using Select2's .val() method
                    var auditorVal = $('#MemberedAuditor').val();
                    if (auditorVal) {
                        var auditorArr = Array.isArray(auditorVal) ? auditorVal : [auditorVal];
                        auditorArr.forEach(function(val) {
                            formData.append('MemberedAuditor', val);
                        });
                    }

                    var teamVal = $('#MemberedAuditTeam').val();
                    if (teamVal) {
                        var teamArr = Array.isArray(teamVal) ? teamVal : [teamVal];
                        teamArr.forEach(function(val) {
                            formData.append('MemberedAuditTeam', val);
                        });
                    }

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

                            // Show uploaded file immediately in the UI
                            var uploadedFile = $('#auditPlanFile')[0].files[0];
                            if (uploadedFile) {
                                var fileSizeKB = Math.round(uploadedFile.size / 1024);

                                // Update file display
                                $('#currentFileName').text(uploadedFile.name);
                                $('#currentFileSize').text('(' + fileSizeKB + ' KB)');

                                // Update hidden fields
                                $('#uploadedFileName').val(uploadedFile.name);
                                $('#uploadedFileSize').val(uploadedFile.size);

                                // Show the current file alert
                                $('#currentFileAlert').show();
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

        // Flag to track if we're doing initial user dropdown load (to prevent auto-save on Select2 init)
        var isInitialUserLoad = true;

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
                if (!isInitialDateLoad) {
                    regenerateAuditPlanActivities();
                }
            }
        });

        // After a short delay, allow regeneration and auto-save for future manual changes
        setTimeout(function () {
            isInitialDateLoad = false;
            isInitialUserLoad = false;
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
                        _createModal.open({ id: null, auditPlanid: $("#InternalAuditPlan_Id").val() });
                        $("#hfInternalAuditPlanActivity_DayDate").val("")
                        $("#hfInternalAuditPlanActivity_DayDate").val($("input[name='" + id + "[InternalAuditPlanActivity_DayDate]']").val())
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

            if (isPlanUpload == '2') {
                // File upload mode - use FormData like CorrectiveActions
                var formData = new FormData($('form[name=InternalAuditPlanInformationsForm]')[0]);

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

                // Add auditor and team selections using Select2's .val() method
                var auditorVal = $('#MemberedAuditor').val();
                if (auditorVal) {
                    var auditorArr = Array.isArray(auditorVal) ? auditorVal : [auditorVal];
                    auditorArr.forEach(function(val) {
                        formData.append('MemberedAuditor', val);
                    });
                }

                var teamVal = $('#MemberedAuditTeam').val();
                if (teamVal) {
                    var teamArr = Array.isArray(teamVal) ? teamVal : [teamVal];
                    teamArr.forEach(function(val) {
                        formData.append('MemberedAuditTeam', val);
                    });
                }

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
                // Normal mode - no file upload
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

                _internalAuditPlansService.createOrEdit(
                    internalAuditPlan
                ).done(function (data) {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    abp.event.trigger('app.createOrEditInternalAuditPlanModalSaved');
                    $("#id").val(data);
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

        // Date range change is now handled in the Flatpickr callback above
        // Legacy daterangepicker event handler removed

        $('#InternalAuditPlan_ManDays').focusout(function () {
            regenerateAuditPlanActivities();
        });

        function regenerateAuditPlanActivities() {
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
            if (id != 0) {
                abp.message.confirm(
                    '',
                    app.localize('AreYouSureToReplan'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            // Validate dates before proceeding
                            if (!startDateISO || !endDateISO) {
                                abp.message.warn(app.localize('PleaseSelectBothStartAndEndDates') || 'Please select both start and end dates');
                                return;
                            }

                            abp.ui.setBusy();
                            _internalAuditActivitiesService.deleteActivities({
                                id: id
                            }).done(function () {
                                $.ajax({
                                    url: abp.appPath + "App/InternalAuditPlans/GetDays",
                                    type: 'POST',
                                    datatype: 'html',
                                    data: { Startdate: startDateISO, Enddate: endDateISO, planId: $("#id").val() },
                                    success: function (data) {
                                        $("#planActivities").html("");
                                        $("#planActivities").html(data);
                                        // Initialize Flatpickr for DayActivity date pickers (single date, not range)
                                        app.initFlatpickrSingle('.date-picker', {
                                            allowFutureDate: true,
                                            dateFormat: 'd/m/Y'
                                        });
                                        save(function () {
                                            abp.ui.clearBusy();
                                            //  window.location = "/App/InternalAuditPlans";
                                        });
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
                            }).fail(function (error) {
                                abp.ui.clearBusy();
                                var errorMessage = 'An error occurred while deleting activities.';
                                if (error && error.message) {
                                    errorMessage = error.message;
                                } else if (error && error.responseJSON && error.responseJSON.error && error.responseJSON.error.message) {
                                    errorMessage = error.responseJSON.error.message;
                                }
                                abp.message.error(errorMessage, app.localize('Error'));
                            });
                        }
                    }
                );

            }
            //else if (!_$internalAuditPlanInformationForm.valid()) {
            //    return;
            //}
            else {
                abp.ui.setBusy();

                $.ajax({
                    url: abp.appPath + "App/InternalAuditPlans/GetDays",
                    type: 'POST',
                    datatype: 'html',
                    data: { Startdate: startDateISO, Enddate: endDateISO, planId: $("#id").val() },
                    success: function (data) {
                        abp.ui.clearBusy();

                        $("#planActivities").html("");
                        $("#planActivities").html(data);
                        // Initialize Flatpickr for DayActivity date pickers (single date, not range)
                        app.initFlatpickrSingle('.date-picker', {
                            allowFutureDate: true,
                            dateFormat: 'd/m/Y'
                        });
                        save(function () {
                            //  window.location = "/App/InternalAuditPlans";
                        });
                    }

                });

            }
            //var startdate = $('#InternalAuditPlan_StartDate').val()
            //var enddate = $('#InternalAuditPlan_EndDate').val()
            //var isEdit = $('#isEdit').val();
            //var days;
            //            if (startdate != "" && enddate != "" && isEdit !="true" ) {


            //                if (startdate != enddate) {
            //                    // end - start returns difference in milliseconds 
            //                    var diff = Date.parse(enddate) - Date.parse(startdate);

            //                    // get days
            //                    days = diff / (1000 * 3600 * 24);
            //                    days = days + 1;

            //                }
            //                else {
            //                    days = 1;
            //                }
            //                $("#TotalActivities").val(days);
            //                var data = "";
            //                for (let i = 1; i <= days; i++) {
            //                    data += `                               <div class="form-row" id="R${i}">
            //                                                                <div class="col-md-8 mb-3">
            //                                                                    <div class="form-group">
            //                                                                        <div class="input-group">
            //                                                                            <div class="input-group-prepend">
            //                                                                                <span  for="dayName" name="dayName" id="dayName" class="input-group-text color-primary-700 border-right-0 py-1 px-3">
            //                                                                                   Day ${i}
            //                                                                                </span>

            //                                                                            </div>
            //                                                                              <input type="text" class="form-control date-picker"  placeholder="Date" name="${i}InternalAuditPlanActivity_DayDate" id="InternalAuditPlanActivity_DayDate" value="">
            //            <div id="digits-error" style="display:none" name="${i}invalid-feedback" class="error invalid-feedback">This field is required.</div>

            //                                                                            <div class="input-group-append">
            //                                                                                <a class="btn btn-outline-default waves-effect waves-themed del" href="javascript:void(0);" id="${i}" rel="tooltip" title="" data-placement="bottom" data-original-title="Delete">
            //                                                                                    <strong><i class="fal fa-trash-alt"></i></strong>
            //                                                                                </a>
            //                                                                                <a class="btn btn-primary waves-effect waves-themed add" href="#" id="${i}">
            //                                                                                    <i class="fal fa-sticky-note"></i> Add Day ${i} Activity
            //                                                                                </a>


            //                                                                            </div>
            //                                                                         <div class="progress progress-lg ml-3 mt-2 width-sm rounded bg-warning-200">
            //                                                                        <div class="progress-bar" role="progressbar" style="width: 0%;" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
            //                                                                    </div>
            //                                                                        </div>
            //                                                                    </div>
            //                                                                </div>

            //                                                            </div>
            //`

            //                }
            //                $("#planActivities").html("")

            //                $("#planActivities").append(data)
            //                $('.date-picker').datetimepicker({
            //                    locale: abp.localization.currentLanguage.name,
            //                    format: 'L',
            //                });
            //                $('.del').click(function (e) {
            //                    var id = this.id;
            //                    debugger;
            //                    if (confirm('Are you sure you want to delete this element?')) {
            //                        $("#R" + id).hide();
            //                        //   $(this).slideUp(deleteElement);
            //                    }
            //                });
            //                $('.add').click(function (e) {
            //                    if (!_$internalAuditPlanInformationForm.valid()) {
            //                        return;
            //                    }
            //                    var id = this.id;
            //                    debugger;
            //                    $("#hfInternalAuditPlanActivity_DayDate").val($("input[name='" + id + "[InternalAuditPlanActivity_DayDate]']").val())

            //                    _createModal.open({ id: null, auditPlanid: $("#id").val() });


            //                });
            //            }
            //if (!_$internalAuditPlanInformationForm.valid()) {
            //    return;
            //}
            //save(function () {
            //    //  window.location = "/App/InternalAuditPlans";
            //});
        }
        $('#MemberedAuditor').change(function () {
            // Skip auto-save during initialization (Select2 setup can trigger change)
            if (isInitialUserLoad) {
                return;
            }

            var startdate = $('#InternalAuditPlan_StartDate').val()
            var enddate = $('#InternalAuditPlan_EndDate').val()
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
            if (!_$internalAuditPlanInformationForm.valid()) {
                return;
            }
            else {
                abp.ui.setBusy();

                $.ajax({
                    url: abp.appPath + "App/InternalAuditPlans/GetDays",
                    type: 'POST',
                    datatype: 'html',
                    data: { Startdate: startDateISO, Enddate: endDateISO, planId: $("#id").val() },
                    success: function (data) {
                        abp.ui.clearBusy();

                        $("#planActivities").html("");
                        $("#planActivities").html(data);
                        app.initFlatpickrSingle('.date-picker', {
                            allowFutureDate: true,
                            dateFormat: 'd/m/Y'
                        });
                        save(function () {
                            //  window.location = "/App/InternalAuditPlans";
                        });
                    }

                });

            }

        });
        $('#MemberedAuditTeam').change(function () {
            // Skip auto-save during initialization (Select2 setup can trigger change)
            if (isInitialUserLoad) {
                return;
            }

            var startdate = $('#InternalAuditPlan_StartDate').val()
            var enddate = $('#InternalAuditPlan_EndDate').val()
            if (!_$internalAuditPlanInformationForm.valid()) {
                return;
            }
            save(function () {
                //  window.location = "/App/InternalAuditPlans";
            });
        });

        $('#saveBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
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

        $('.del').click(function (e) {
            e.preventDefault();
            var id = this.id
            deleteInternalAuditActivity(id)
        });

        function deleteInternalAuditActivity(internalAuditActivity) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditActivitiesService.delete({
                            id: internalAuditActivity
                        }).done(function () {
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                            var startdate = $('#InternalAuditPlan_StartDate').val();
                            var enddate = $('#InternalAuditPlan_EndDate').val();

                            // Convert dates from dd/MM/yyyy to ISO DateTime format (yyyy-MM-ddTHH:mm:ss)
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

                            $.ajax({
                                url: abp.appPath + "App/InternalAuditPlans/GetDays",
                                type: 'POST',
                                datatype: 'html',
                                data: { Startdate: startDateISO, Enddate: endDateISO, planId: $("#id").val() },
                                success: function (data) {
                                    abp.ui.clearBusy();
                                    $("#planActivities").html(data);
                                    app.initFlatpickrSingle('.date-picker', {
                                        allowFutureDate: true,
                                        dateFormat: 'd/m/Y'
                                    });
                                    save(function () { });
                                },
                                error: function (xhr, status, error) {
                                    abp.ui.clearBusy();
                                    abp.notify.error(app.localize('ErrorOccurred'));
                                }
                            });
                        });
                    }
                }
            );
        }

    });
})();