(function ($) {
    app.modals.CreateOrEditAuditActivityModal = function () {

        var _modalManager;
        var _$internalAuditActivitiesTable = $('#InternalAuditActivitiesTable');

        var _internalAuditActivitiesService = abp.services.app.internalAuditActivities;

        var _$internalAuditActivityInformationForm = null
        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditActivities.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditActivities.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditActivities.Delete')
        };

        // Current activity being edited (from array)
        var currentActivityGuid = null;

        this.init = function (modalManager) {

            $(document).on("click", ".optiontime", function (e) {
                var id = this.id
                if (id == "1") {
                    $('textarea[name=description]').val("Lunch Break")
                }
                if (id == "2") {
                    $('textarea[name=description]').val("Opening Meeting")
                }
                if (id == "3") {
                    $('textarea[name=description]').val("Coffee Break")
                }
                if (id == "4") {
                    $('textarea[name=description]').val("Closing Meeting")
                }
                if (id == "5") {
                    $('textarea[name=description]').val("Auditor Meeting")
                }
                if (id == "6") {
                    $('textarea[name=description]').val("Auditor Private Time")
                }
                if (id == "7") {
                    $('textarea[name=description]').val("Facility Visit")
                }

            });
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

            _$internalAuditActivityInformationForm = modal.find('form[name=InternalAuditActivityInformationsForm]');
            _$internalAuditActivityInformationForm.validate();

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
            modal.find("#department").select2();

            modal.find("#MemberedActivityAuditTeam").select2({
                templateResult: formatState,
                templateSelection: formatState1

            });

            // Initialize Flatpickr time picker for Start and End Time (time only, no date)
            // Use setTimeout to ensure DOM is fully ready after ViewComponent renders
            setTimeout(function() {
                var startTimeEl = modal.find('#InternalAuditActivity_StartTime');
                var endTimeEl = modal.find('#InternalAuditActivity_EndTime');

                if (startTimeEl.length > 0 && !startTimeEl.hasClass('flatpickr-input')) {
                    flatpickr(startTimeEl[0], {
                        enableTime: true,
                        noCalendar: true,
                        dateFormat: 'H:i',
                        time_24hr: true,
                        allowInput: true,
                        wrap: false
                    });
                }

                if (endTimeEl.length > 0 && !endTimeEl.hasClass('flatpickr-input')) {
                    flatpickr(endTimeEl[0], {
                        enableTime: true,
                        noCalendar: true,
                        dateFormat: 'H:i',
                        time_24hr: true,
                        allowInput: true,
                        wrap: false
                    });
                }
            }, 100);

            modal.find("#MemberedAuditor,#MemberedAuditTeam").select2({
                templateResult: formatState,
                templateSelection: formatState1

            });

            modal.find(".modal-title").append(" - " + $("#hfInternalAuditPlanActivity_DayDate").val())

            // Check if we're editing an existing activity from the array
            var args = _modalManager.getArgs();
            if (args && args.activityGuid) {
                currentActivityGuid = args.activityGuid;
                // Load activity data from array
                loadActivityFromArray(args.activityGuid);
            } else {
                currentActivityGuid = null;
            }

            function loadActivityFromArray(guid) {
                if (typeof window.getActivitiesArray === 'function') {
                    var activities = window.getActivitiesArray();
                    var activity = activities.find(function(a) { return a.Guid === guid; });
                    if (activity) {
                        // Populate form fields from activity
                        $('#InternalAuditActivity_Description').val(activity.Description || '');
                        $('#InternalAuditActivity_StartTime').val(activity.StartTime || '');
                        $('#InternalAuditActivity_EndTime').val(activity.EndTime || '');
                        $('#isFinished').val(activity.IsFinished ? 'true' : 'false');

                        // Set department select
                        if (activity.DepartmentIds && activity.DepartmentIds.length > 0) {
                            $('#department').val(activity.DepartmentIds).trigger('change');
                        }

                        // Set auditor select
                        if (activity.AuditorIds && activity.AuditorIds.length > 0) {
                            $('#MemberedActivityAuditor').val(activity.AuditorIds).trigger('change');
                        }

                        // Set audit team select
                        if (activity.AuditTeamIds && activity.AuditTeamIds.length > 0) {
                            $('#MemberedActivityAuditTeam').val(activity.AuditTeamIds).trigger('change');
                        }
                    }
                }
            }

            function editInternalAuditActivity(Id, planId) {
                _modalManager.setBusy(true);

                $.ajax({
                    url: abp.appPath + "App/InternalAuditActivities/GetAuditPlanActivityVC",
                    type: 'POST',
                    datatype: 'html',
                    data: { id: Id, auditPlanid: planId, aSId: $("#InternalAuditPlan_InternalAuditScheduleId").val() },
                    success: function (data) {
                        _modalManager.setBusy(false);

                        $("#addeditActivity").html("");
                        $("#addeditActivity").html(data);
                        _$internalAuditActivityInformationForm = modal.find('form[name=InternalAuditActivityInformationsForm]');
                        _$internalAuditActivityInformationForm.validate();
                        $("#MemberedActivityAuditTeam").select2({
                            templateResult: formatState,
                            templateSelection: formatState

                        });
                        $("#department").select2();

                        // Initialize Flatpickr time picker
                        setTimeout(function() {
                            var startTimeEl = $('#InternalAuditActivity_StartTime');
                            var endTimeEl = $('#InternalAuditActivity_EndTime');

                            // Destroy existing instances if any
                            if (startTimeEl[0] && startTimeEl[0]._flatpickr) {
                                startTimeEl[0]._flatpickr.destroy();
                            }
                            if (endTimeEl[0] && endTimeEl[0]._flatpickr) {
                                endTimeEl[0]._flatpickr.destroy();
                            }

                            if (startTimeEl.length > 0) {
                                flatpickr(startTimeEl[0], {
                                    enableTime: true,
                                    noCalendar: true,
                                    dateFormat: 'H:i',
                                    time_24hr: true,
                                    allowInput: true
                                });
                            }

                            if (endTimeEl.length > 0) {
                                flatpickr(endTimeEl[0], {
                                    enableTime: true,
                                    noCalendar: true,
                                    dateFormat: 'H:i',
                                    time_24hr: true,
                                    allowInput: true
                                });
                            }
                        }, 100);

                        _modalManager.getModal().animate({
                            'scrollTop': $(".anidiv").offset().top
                        }, 500);
                    }



                });
            }

            // Helper function to get selected names from a select element
            function getSelectedNames(selectElement) {
                var names = [];
                $(selectElement + ' option:selected').each(function() {
                    names.push($(this).text());
                });
                return names;
            }

            // Save activity to JavaScript array (NOT to database)
            function saveToArray(isFinished, successCallback) {
                // Collect form data
                var MemberedOrganizationUnit = [];
                var MemberedActivityAuditTeam = [];
                var MemberedActivityAuditor = [];

                $("#MemberedActivityAuditor :selected").each(function () {
                    MemberedActivityAuditor.push(parseInt(this.value));
                });
                $("#department :selected").each(function () {
                    MemberedOrganizationUnit.push(parseInt(this.value));
                });
                $("#MemberedActivityAuditTeam :selected").each(function () {
                    MemberedActivityAuditTeam.push(parseInt(this.value));
                });

                // Get names for display
                var auditorNames = getSelectedNames('#MemberedActivityAuditor');
                var auditTeamNames = getSelectedNames('#MemberedActivityAuditTeam');
                var departmentNames = getSelectedNames('#department');

                // Get DayDate from hidden field
                var dayDateStr = $("#hfInternalAuditPlanActivity_DayDate").val();
                var dayDateISO = dayDateStr;
                if (dayDateStr) {
                    // Handle multiple date formats
                    if (dayDateStr.indexOf('/') > -1) {
                        // Format: dd/mm/yyyy
                        var parts = dayDateStr.split('/');
                        if (parts.length === 3) {
                            dayDateISO = parts[2] + '-' + parts[1] + '-' + parts[0] + 'T00:00:00';
                        }
                    } else if (dayDateStr.indexOf('-') > -1 && dayDateStr.indexOf('T') === -1) {
                        // Format: yyyy-MM-dd (no time)
                        dayDateISO = dayDateStr + 'T00:00:00';
                    }
                    // If already has T (ISO format), keep as is
                }

                // Build activity object matching ActivityJsonDto structure
                var activity = {
                    Guid: currentActivityGuid || null, // Will be assigned by parent if null
                    Id: $('#activityId').val() ? parseInt($('#activityId').val()) : null, // Database ID if exists
                    DayDate: dayDateISO,
                    StartTime: $("#InternalAuditActivity_StartTime").val() || '',
                    EndTime: $("#InternalAuditActivity_EndTime").val() || '',
                    Description: $("#InternalAuditActivity_Description").val() || '',
                    IsFinished: isFinished,
                    AuditorIds: MemberedActivityAuditor,
                    AuditTeamIds: MemberedActivityAuditTeam,
                    DepartmentIds: MemberedOrganizationUnit,
                    AuditorNames: auditorNames,
                    AuditTeamNames: auditTeamNames,
                    DepartmentNames: departmentNames
                };

                // Trigger event to add/update activity in parent's array
                abp.event.trigger('app.activitySavedToArray', { activity: activity });

                abp.notify.success(app.localize('ActivityAdded') || 'Activity added. Click Save to persist changes.');

                if (typeof successCallback === 'function') {
                    successCallback();
                }
            }

            // Legacy save function for backward compatibility (still calls database for existing activities)
            function save(successCallback) {
                var MemberedOrganizationUnit = [];
                var MemberedActivityAuditTeam = [];
                var MemberedActivityAuditor = [];

                $("#MemberedActivityAuditor :selected").each(function () {
                    MemberedActivityAuditor.push(this.value);
                });
                $("#department :selected").each(function () {
                    MemberedOrganizationUnit.push(this.value);
                });
                $("#MemberedActivityAuditTeam :selected").each(function () {
                    MemberedActivityAuditTeam.push(this.value);
                });

                var internalAuditActivity = _$internalAuditActivityInformationForm.serializeFormToObject();
                internalAuditActivity.InternalAuditPlanId = $("#internalAuditPlanIdFilter").val();
                internalAuditActivity.InternalAuditScheduleId = $('#InternalAuditPlan_InternalAuditScheduleId').val()
                var internalauditplan = $("#internalAuditPlanIdFilter").val();
                internalAuditActivity.Description = $("#InternalAuditActivity_Description").val();

                internalAuditActivity.StartT = $("#InternalAuditActivity_StartTime").val();
                internalAuditActivity.isFinished = $("#isFinished").val();

                internalAuditActivity.EndT = $("#InternalAuditActivity_EndTime").val();
                internalAuditActivity.MemberedActivityAuditor = MemberedActivityAuditor;
                internalAuditActivity.MemberedActivityAuditTeam = MemberedActivityAuditTeam;
                internalAuditActivity.MemberedOrganizationUnit = MemberedOrganizationUnit;

                // Convert DayDate to ISO format for server parsing
                var dayDateStr = $("#hfInternalAuditPlanActivity_DayDate").val();
                if (dayDateStr) {
                    if (dayDateStr.indexOf('/') > -1) {
                        // Format: dd/mm/yyyy
                        var parts = dayDateStr.split('/');
                        if (parts.length === 3) {
                            internalAuditActivity.DayDate = parts[2] + '-' + parts[1] + '-' + parts[0] + 'T00:00:00';
                        } else {
                            internalAuditActivity.DayDate = dayDateStr;
                        }
                    } else if (dayDateStr.indexOf('-') > -1 && dayDateStr.indexOf('T') === -1) {
                        // Format: yyyy-MM-dd (no time)
                        internalAuditActivity.DayDate = dayDateStr + 'T00:00:00';
                    } else {
                        // Already ISO format or other
                        internalAuditActivity.DayDate = dayDateStr;
                    }
                }

                // Validate required fields before submission
                if (!internalAuditActivity.InternalAuditPlanId || internalAuditActivity.InternalAuditPlanId == '0') {
                    abp.notify.error(app.localize('PleaseSelectAuditPlan') || 'Please select an audit plan');
                    return;
                }

                _modalManager.setBusy(true);
                _internalAuditActivitiesService.createOrEdit(
                    internalAuditActivity
                ).done(function (data) {
                    abp.notify.success(app.localize('SavedSuccessfully'));
                    if (typeof (successCallback) === 'function') {
                        successCallback();
                    }
                }).always(function () {
                    _modalManager.setBusy(false);
                });
            }


            abp.event.on('app.UpdateActivity', function (pid) {

                abp.ui.setBusy();

                $.ajax({
                    url: abp.appPath + "App/InternalAuditActivities/GetAuditPlanActivityVC",
                    type: 'POST',
                    datatype: 'html',
                    data: { auditPlanid: pid.id, aSId: $("#InternalAuditPlan_InternalAuditScheduleId").val()},
                    success: function (data) {
                        abp.ui.clearBusy();

                        $("#addeditActivity").html("");
                        $("#addeditActivity").html(data);
                        _$internalAuditActivityInformationForm = modal.find('form[name=InternalAuditActivityInformationsForm]');
                        _$internalAuditActivityInformationForm.validate();
                        $("#MemberedActivityAuditTeam").select2({
                            templateResult: formatState,
                            templateSelection: formatState1

                        });
                        $("#department").select2();

                        // Initialize Flatpickr time picker
                        setTimeout(function() {
                            var startTimeEl = modal.find('#InternalAuditActivity_StartTime');
                            var endTimeEl = modal.find('#InternalAuditActivity_EndTime');

                            // Destroy existing instances if any
                            if (startTimeEl[0] && startTimeEl[0]._flatpickr) {
                                startTimeEl[0]._flatpickr.destroy();
                            }
                            if (endTimeEl[0] && endTimeEl[0]._flatpickr) {
                                endTimeEl[0]._flatpickr.destroy();
                            }

                            if (startTimeEl.length > 0) {
                                flatpickr(startTimeEl[0], {
                                    enableTime: true,
                                    noCalendar: true,
                                    dateFormat: 'H:i',
                                    time_24hr: true,
                                    allowInput: true
                                });
                            }

                            if (endTimeEl.length > 0) {
                                flatpickr(endTimeEl[0], {
                                    enableTime: true,
                                    noCalendar: true,
                                    dateFormat: 'H:i',
                                    time_24hr: true,
                                    allowInput: true
                                });
                            }
                        }, 100);

                        getInternalAuditActivities();

                    }
                });


            });

            // Save button - saves to array (not database)
            $(document).on("click", "#saveBtnA", function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                if (!e) var e = window.event
                e.cancelBubble = true;
                if (e.stopPropagation) e.stopPropagation()

                // Save to array with IsFinished = false
                saveToArray(false, function () {
                    // Clear form for new entry
                    currentActivityGuid = null;
                    $('#InternalAuditActivity_Description').val('');
                    $('#department').val(null).trigger('change');
                    $('#MemberedActivityAuditor').val(null).trigger('change');
                    $('#MemberedActivityAuditTeam').val(null).trigger('change');
                    $('#InternalAuditActivity_StartTime').val('');
                    $('#InternalAuditActivity_EndTime').val('');

                    // Refresh activities display
                    refreshActivitiesTable();
                });
            });

            abp.event.on('app.Updateplan', function (data) {
                abp.ui.setBusy();

                $.ajax({
                    url: abp.appPath + "App/InternalAuditPlans/GetDays",
                    type: 'POST',
                    datatype: 'html',
                    data: { Startdate: data.Startdate, Enddate: data.Enddate, planId: data.planId },
                    success: function (result) {
                        abp.ui.clearBusy();

                        $("#planActivities").html("");
                        $("#planActivities").html(result);

                        // Initialize Flatpickr for dynamically loaded date pickers (single date, not range)
                        app.initFlatpickrSingle('.date-picker', {
                            allowFutureDate: true,
                            dateFormat: 'd/m/Y'
                        });
                        // ViewPlan button is only for upload mode (isPlanUpload == 2), not activities mode
                    }
                });


            });


            // Save and Finish button - saves to array with IsFinished = true and closes modal
            $(document).on("click", '#saveAndFinish', function (e) {
                e.stopImmediatePropagation();

                e.preventDefault();
                if (!e) var e = window.event
                e.cancelBubble = true;
                if (e.stopPropagation) e.stopPropagation()

                // Save to array with IsFinished = true
                saveToArray(true, function () {
                    _modalManager.close();

                    // Trigger plan update event
                    var startdate = $('#InternalAuditPlan_StartDate').val()
                    var enddate = $('#InternalAuditPlan_EndDate').val()
                    var planId = $('#id').val()
                    abp.event.trigger('app.Updateplan', { Startdate: startdate, Enddate: enddate, planId: planId });
                });
            });


            $('#saveAndNewBtnA').click(function () {
                saveToArray(false, function () {
                    // Clear form for new entry
                    currentActivityGuid = null;
                    clearForm();
                });
            });

            function clearForm() {
                _$internalAuditActivityInformationForm[0].reset();
                $('#department').val(null).trigger('change');
                $('#MemberedActivityAuditor').val(null).trigger('change');
                $('#MemberedActivityAuditTeam').val(null).trigger('change');
            }

            // Refresh activities table from array (with day date grouping like legacy DataTable)
            function refreshActivitiesTable() {
                console.log('refreshActivitiesTable called');

                if (typeof window.getActivitiesArray !== 'function') {
                    console.log('getActivitiesArray not available');
                    return;
                }

                var activities = window.getActivitiesArray();
                console.log('Total activities:', activities.length);

                // Update the activities table
                var table = $('#InternalAuditActivitiesTable');
                var tbody = table.find('tbody');

                // Create tbody if it doesn't exist
                if (tbody.length === 0) {
                    table.append('<tbody></tbody>');
                    tbody = table.find('tbody');
                }

                tbody.empty();

                if (activities.length === 0) {
                    tbody.append('<tr><td colspan="7" class="text-center">' + (app.localize('NoActivities') || 'No activities') + '</td></tr>');
                    return;
                }

                // Sort activities by DayDate first, then by StartTime
                var sortedActivities = activities.slice().sort(function(a, b) {
                    // Parse DayDate for comparison
                    var dateA = a.DayDate || '';
                    var dateB = b.DayDate || '';

                    // Handle ISO format (2026-02-04T00:00:00)
                    if (typeof dateA === 'string' && dateA.indexOf('T') > -1) {
                        dateA = dateA.split('T')[0];
                    }
                    if (typeof dateB === 'string' && dateB.indexOf('T') > -1) {
                        dateB = dateB.split('T')[0];
                    }

                    // Compare dates first
                    var dateCompare = dateA.localeCompare(dateB);
                    if (dateCompare !== 0) return dateCompare;

                    // Then compare by StartTime
                    var timeA = a.StartTime || '';
                    var timeB = b.StartTime || '';
                    return timeA.localeCompare(timeB);
                });

                // Group by DayDate and render with group headers
                var lastGroupDate = null;

                sortedActivities.forEach(function(activity) {
                    // Get the date for grouping
                    var activityDate = activity.DayDate || '';
                    if (typeof activityDate === 'string' && activityDate.indexOf('T') > -1) {
                        activityDate = activityDate.split('T')[0];
                    }

                    // Add group header row if date changed
                    if (activityDate !== lastGroupDate) {
                        lastGroupDate = activityDate;
                        // Format date like legacy: "February 4th 2026"
                        var formattedDate = activityDate;
                        if (activityDate) {
                            formattedDate = moment(activityDate).format('MMMM Do YYYY');
                        }
                        var groupRow = '<tr class="group"><td colspan="6" style="font-weight:bold; background-color:#f0f0f0;">' + formattedDate + '</td></tr>';
                        tbody.append(groupRow);
                    }

                    // Get auditors display - try Names first, then lookup from dropdown, then Auditors (legacy)
                    var auditorsDisplay = '';
                    if (activity.AuditTeamNames && activity.AuditTeamNames.length > 0) {
                        auditorsDisplay = activity.AuditTeamNames.join(', ');
                    } else if (activity.AuditorNames && activity.AuditorNames.length > 0) {
                        auditorsDisplay = activity.AuditorNames.join(', ');
                    } else if (activity.AuditTeamIds && activity.AuditTeamIds.length > 0) {
                        // Lookup names from dropdown options
                        var names = [];
                        activity.AuditTeamIds.forEach(function(id) {
                            var option = $('#MemberedActivityAuditTeam option[value="' + id + '"]');
                            if (option.length > 0) {
                                names.push(option.text());
                            }
                        });
                        auditorsDisplay = names.join(', ');
                    } else if (activity.Auditors) {
                        // Legacy format from database
                        auditorsDisplay = activity.Auditors;
                    }

                    // Get auditee/department display - try Names first, then lookup from dropdown, then OrganizationUnit (legacy)
                    var auditeeDisplay = '';
                    if (activity.DepartmentNames && activity.DepartmentNames.length > 0) {
                        auditeeDisplay = activity.DepartmentNames.join(', ');
                    } else if (activity.DepartmentIds && activity.DepartmentIds.length > 0) {
                        // Lookup names from dropdown options
                        var names = [];
                        activity.DepartmentIds.forEach(function(id) {
                            var option = $('#department option[value="' + id + '"]');
                            if (option.length > 0) {
                                names.push(option.text());
                            }
                        });
                        auditeeDisplay = names.join(', ');
                    } else if (activity.OrganizationUnit) {
                        // Legacy format from database
                        auditeeDisplay = activity.OrganizationUnit;
                    }

                    // Add activity row
                    var row = '<tr id="activity_row_' + (activity.Guid || activity.Id) + '">' +
                        '<td>' + (activity.StartTime || '') + '</td>' +
                        '<td>' + (activity.EndTime || '') + '</td>' +
                        '<td style="display:none;">' + (activity.DayDate || '') + '</td>' +
                        '<td>' + (activity.Description || '') + '</td>' +
                        '<td>' + auditorsDisplay + '</td>' +
                        '<td>' + auditeeDisplay + '</td>' +
                        '<td>' +
                            '<div class="d-flex demo">' +
                                '<a href="javascript:void(0);" class="btn btn-sm btn-icon btn-inline-block mr-1 deleteArrayActivity" data-guid="' + (activity.Guid || '') + '" data-id="' + (activity.Id || '') + '">' +
                                    '<i class="fal fa-trash"></i>' +
                                '</a>' +
                                '<a href="javascript:void(0);" class="btn btn-sm btn-icon btn-inline-block mr-1 editArrayActivity" data-guid="' + (activity.Guid || '') + '">' +
                                    '<i class="fal fa-edit"></i>' +
                                '</a>' +
                            '</div>' +
                        '</td>' +
                    '</tr>';
                    tbody.append(row);
                });
            }

            // Delete activity from array
            $(document).on("click", ".deleteArrayActivity", function(e) {
                e.preventDefault();
                e.stopImmediatePropagation();

                var guid = $(this).attr('data-guid');
                var id = $(this).attr('data-id');

                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function(isConfirmed) {
                        if (isConfirmed) {
                            if (typeof window.getActivitiesArray === 'function' && typeof window.setActivitiesArray === 'function') {
                                var activities = window.getActivitiesArray();
                                activities = activities.filter(function(a) {
                                    return a.Guid !== guid && (a.Id ? a.Id.toString() !== id : true);
                                });
                                window.setActivitiesArray(activities);
                                refreshActivitiesTable();
                                abp.notify.success(app.localize('ActivityRemoved') || 'Activity removed.');
                            }
                        }
                    }
                );
            });

            // Edit activity from array
            $(document).on("click", ".editArrayActivity", function(e) {
                e.preventDefault();
                e.stopImmediatePropagation();

                var guid = $(this).attr('data-guid');
                if (typeof window.getActivitiesArray === 'function') {
                    var activities = window.getActivitiesArray();
                    var activity = activities.find(function(a) { return a.Guid === guid; });
                    if (activity) {
                        currentActivityGuid = guid;

                        // Populate form with activity data
                        $('#InternalAuditActivity_Description').val(activity.Description || '');
                        $('#InternalAuditActivity_StartTime').val(activity.StartTime || '');
                        $('#InternalAuditActivity_EndTime').val(activity.EndTime || '');
                        $('#isFinished').val(activity.IsFinished ? 'true' : 'false');

                        // Set selects
                        if (activity.DepartmentIds && activity.DepartmentIds.length > 0) {
                            $('#department').val(activity.DepartmentIds).trigger('change');
                        }
                        if (activity.AuditorIds && activity.AuditorIds.length > 0) {
                            $('#MemberedActivityAuditor').val(activity.AuditorIds).trigger('change');
                        }
                        if (activity.AuditTeamIds && activity.AuditTeamIds.length > 0) {
                            $('#MemberedActivityAuditTeam').val(activity.AuditTeamIds).trigger('change');
                        }

                        // Scroll to form
                        _modalManager.getModal().animate({
                            'scrollTop': $(".anidiv").offset().top
                        }, 500);
                    }
                }
            });

            // ============================================
            // BACKWARD COMPATIBILITY: Determine which mode to use
            // ============================================
            // JSON Mode: New system - activities stored in ActivitiesJson column
            // Legacy Mode: Old system - activities stored in InternalAuditActivity table

            var useJsonMode = false;

            // Use JSON mode if parent page has getActivitiesArray function
            // This means we're on the new CreateOrEdit page that supports JSON storage
            // Even for empty/new plans, we use JSON mode so new activities go to the array
            if (typeof window.getActivitiesArray === 'function') {
                useJsonMode = true;
            }

            var dataTable = null;

            // Listen for parent's array update event to refresh the modal's DataTable
            abp.event.on('app.activitiesArrayUpdated', function () {
                console.log('Received activitiesArrayUpdated event - refreshing table');
                refreshActivitiesTable();
            });

            if (useJsonMode) {
                // ============================================
                // JSON MODE: Use activities from JavaScript array
                // ============================================
                console.log('Activity Modal: Using JSON mode');
                refreshActivitiesTable();
            } else {
                // ============================================
                // LEGACY MODE: Use activities from database table
                // ============================================
                console.log('Activity Modal: Using Legacy database mode');
                dataTable = _$internalAuditActivitiesTable.DataTable({
                    paging: true,
                    serverSide: true,
                    processing: true,
                    bFilter: false,

                    listAction: {
                        ajaxFunction: _internalAuditActivitiesService.getAll,
                        inputFilter: function () {
                            return {
                                internalAuditPlanIdFilter: $('#internalAuditPlanIdFilter').val()
                            };
                        }
                    },
                    pageLength: 25,
                    order: [[2, 'asc'], [0, "asc"]],
                    drawCallback: function (settings) {
                        var api = this.api();
                        var rows = api.rows({ page: 'current' }).nodes();
                        var last = null;

                        api.column(2, { page: 'current' }).data().each(function (group, i) {
                            if (last !== group) {

                                $(rows).eq(i).before(
                                    '<tr class="group"><td colspan="6" style="font-weight:bold">' + moment(group).format('MMMM Do YYYY') + '</td></tr>'
                                );

                                last = group;
                            }
                        });
                    },

                    columnDefs: [


                        {
                            targets: 0,
                            data: "internalAuditActivity.startTime",
                            name: "startTime",
                            render: function (startTime) {
                                if (startTime) {
                                    return startTime.substring(0, 5);

                                }
                                return "";
                            }

                        },
                        {
                            targets: 1,
                            data: "internalAuditActivity.endTime",
                            name: "endTime",
                            render: function (endTime) {
                                if (endTime) {
                                    return endTime.substring(0, 5);
                                }
                                return "";
                            }

                        },
                        {
                            targets: 2,
                            data: "internalAuditActivity.dayDate",
                            name: "dayDate",
                            visible:false,
                            render: function (dayDate) {
                                if (dayDate) {
                                    return moment(dayDate).format('MMMM Do YYYY');
                                }
                                return "";
                            }
                        },
                        {
                            targets: 3,
                            data: "internalAuditActivity.description",
                            name: "description"
                        },
                        {
                            targets: 4,
                            data: "auditors",
                            name: "auditors"
                        },
                        {
                            targets: 5,
                            data: "organizationUnit",
                            name: "auditee"
                        },
                        {
                            width: 40,
                            targets: -1,
                            data: null,
                            orderable: false,
                            autoWidth: false,
                            defaultContent: '',
                            render: function (data, type, full, meta) {
                                return `
                                <div class='d-flex demo'>
                                <a href='javascript:void(0);' class='btn btn-sm  btn-icon btn-inline-block mr-1 deletedata' data-id='${full.internalAuditActivity.id}'">
                                     <i class=\"fal fa-trash\"></i>
                                 </a>
                                <a class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata'  data-id='${full.internalAuditActivity.id}' data-planid='${full.internalAuditActivity.internalAuditPlanId}'">
                                     <i class=\"fal fa-edit\"></i>
                                </a>

                            </div>`;

                            },
                        },

                    ],



                });
            }

            // Order by the grouping (only for legacy mode)
            var groupColumn = 2; // DayDate column
            $('#InternalAuditActivitiesTable tbody').on('click', 'tr.group', function () {
                if (dataTable) {
                    var currentOrder = dataTable.order()[0];
                    if (currentOrder[0] === groupColumn && currentOrder[1] === 'asc') {
                        dataTable.order([groupColumn, 'desc']).draw();
                    }
                    else {
                        dataTable.order([groupColumn, 'asc']).draw();
                    }
                }
            });
            function getInternalAuditActivities() {
                if (dataTable) {
                    dataTable.ajax.reload();
                }
            }

            $("#InternalAuditActivitiesTable").on("click", ".deletedata", function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var button = $(this);
                var id = button.attr("data-id");
                deleteInternalAuditActivity(id);
            });
            $(document).on("click", ".editdata", function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();

                var button = $(this);
                var id = button.attr("data-id");
                var planid = button.attr("data-planid");
                var department = button.attr("data-department");
                editInternalAuditActivity(id,planid,department);
            });
            function deleteInternalAuditActivity(Activity) {
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _internalAuditActivitiesService.delete({
                                id: Activity
                            }).done(function () {
                                getInternalAuditActivities(true);
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        }
                    }
                );
            }


            $("#InternalAuditActivitiesTable").on("click", ".js-edit", function () {
                var button = $(this);
                var id = button.attr("data-template-id");
                _modalManager.close();
                _editModal.open({ id: id });
            });

            _$internalAuditActivitiesTable.resize();

            // Initial refresh of activities table from array
            refreshActivitiesTable();

        };


    };

})(jQuery);

var _editModal = new app.ModalManager({
    viewUrl: abp.appPath + "App/InternalAuditActivities/GetAuditPlanActivityModel",
    scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InternalAuditPlans/_GetAuditPlanActivityModel.js",
    modalClass: "CreateOrEditAuditActivityModal"
});


