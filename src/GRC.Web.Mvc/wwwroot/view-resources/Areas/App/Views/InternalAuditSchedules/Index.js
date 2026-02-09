(function () {
    $(function () {

        var _$internalAuditSchedulesTable = $('#InternalAuditSchedulesTable');
        var _$InternalAuditSchedulesReportTable = $('#InternalAuditSchedulesReportTable');

        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;
        var _internalAuditPlansService = abp.services.app.internalAuditPlans;
        var _internalAuditPlanChecklistsService = abp.services.app.internalAuditPlanChecklists;


        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditSchedules.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditSchedules.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditSchedules.Delete')
        };



        var _viewInternalAuditScheduleModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/ViewinternalAuditScheduleModal',
            modalClass: 'ViewInternalAuditScheduleModal'
        });

        var _createMultipleAuditsModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/CreateMultipleAuditsModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalAuditSchedules/_CreateMultipleAuditsModal.js',
            modalClass: 'CreateMultipleAuditsModal'
        });

        var _createChecklistModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/ChecklistDetails/GetAuditPlanChecklistModel",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/ChecklistDetails/_GetAuditPlanChecklistModel.js",
            modalClass: "SelectAuditPlanChecklist"
        });
        var _sendEmailModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/SendEmail',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviews/MinutesView.js',
            modalClass: 'SendEmailModal'
        });
        abp.event.on('app.SendEmail', function () {
            debugger
            _sendEmailModal.open();
        });

        // Modal for sending plan file via email (when isPlanUpload = 2)
        var _sendPlanFileEmailModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/SendPlanFileEmail',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalAuditSchedules/_SendPlanFileEmail.js',
            modalClass: 'SendPlanFileEmailModal'
        });



        abp.event.on('app.RegenerateReport', function (data) {
            debugger;
            _createReportModal.open({ auditPlanid: data.auditPlanid, Ischart: data.Ischart, Type: data.Type, IsReport: data.IsReport });
        });
        var _createReportModal1 = new app.RightModalManager({
            viewUrl: abp.appPath + "App/InternalAuditSchedules/GetReport",
            //  scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InernalAuditSchedule/_GetAuditPlanChecklistModel.js",
            modalClass: "GetAuditCharts"
        });
        var _createReportModal = new app.FullScreenModalManager({
            viewUrl: abp.appPath + "App/InternalAuditSchedules/GetReport",
            //  scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InernalAuditSchedule/_GetAuditPlanChecklistModel.js",
            modalClass: "GetAuditReport"
        });

        var _ViewPlanModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditPlans/GetPlan',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_CreateOrEditModal.js',
            modalClass: 'GetPlanModal'
        });

        // Send For Approval Modal
        var _sendForApprovalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditSchedules/SendForApprovalModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalAuditSchedules/_SendForApprovalModal.js',
            modalClass: 'SendForApprovalModal'
        });

        //var _startCommunicationModal = new app.ModalManager({
        //    viewUrl: abp.appPath + 'App/InternalAuditSchedules/StartCommunicationModal',
        //    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalAuditSchedules/_StartCommunicationModal.js',
        //    modalClass: 'StartCommunicationModal'
        //});

        var _$internalAuditSchedulesTable = $('#InternalAuditSchedulesTable');
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;

        var dataTable = _$internalAuditSchedulesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,



            listAction: {
                ajaxFunction: _internalAuditSchedulesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#InternalAuditSchedulesTableFilter').val(),
                        identityNumFilter: $('#IdentityNumFilterId').val(),
                        minAuditTypeIdFilter: $('#MinAuditTypeIdFilterId').val(),
                        maxAuditTypeIdFilter: $('#MaxAuditTypeIdFilterId').val(),
                        auditLocationFilter: $('#AuditLocationFilterId').val(),
                        auditPurposeFilter: $('#AuditPurposeFilterId').val(),
                        minCustomerIdFilter: $('#MinCustomerIdFilterId').val(),
                        maxCustomerIdFilter: $('#MaxCustomerIdFilterId').val(),
                        organizationNameFilter: $('#OrganizationNameFilterId').val(),
                        minSupplierIdFilter: $('#MinSupplierIdFilterId').val(),
                        maxSupplierIdFilter: $('#MaxSupplierIdFilterId').val(),
                        // Advanced Filters
                        statusFilter: $('#statusFilter').val() || null,
                        minDateFilter: $('#fromDateFilter').val() || null,
                        maxDateFilter: $('#toDateFilter').val() || null,
                        isArchiveFilter: $('#showArchivedAudits').is(':checked') ? true : null
                    };
                }
            },
            responsive: true,
            fixedHeader: true,
            //dom:
            //    /*	--- Layout Structure
            //        --- Options
            //        l	-	length changing input control
            //        f	-	filtering input
            //        t	-	The table!
            //        i	-	Table information summary
            //        p	-	pagination control
            //        r	-	processing display element
            //        B	-	buttons
            //        R	-	ColReorder
            //        S	-	Select

            //        --- Markup
            //        < and >				- div element
            //        <"class" and >		- div with a class
            //        <"#id" and >		- div with an ID
            //        <"#id.class" and >	- div with an ID and a class

            //        --- Further reading
            //        https://datatables.net/reference/option/dom
            //        --------------------------------------
            //     */
            //    "<'row mb-3'<'col-sm-12 col-md-6 d-flex align-items-center justify-content-start'f><'col-sm-12 col-md-6 d-flex align-items-center justify-content-end'B>>" +
            //    "<'row'<'col-sm-12'tr>>" +
            //    "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
            //buttons: [
            //    {
            //        extend: 'colvis',
            //        text: 'Column Visibility',
            //        titleAttr: 'Col visibility',
            //        className: 'btn-outline-default'
            //    },
            //    {
            //        extend: 'pdfHtml5',
            //        text: 'PDF',
            //        titleAttr: 'Generate PDF',
            //        className: 'btn-outline-danger btn-sm mr-1'
            //    },
            //    {
            //        extend: 'excelHtml5',
            //        text: 'Excel',
            //        titleAttr: 'Generate Excel',
            //        className: 'btn-outline-success btn-sm mr-1'
            //    },
            //    //{
            //    //    extend: 'csvHtml5',
            //    //    text: 'CSV',
            //    //    titleAttr: 'Generate CSV',
            //    //    className: 'btn-outline-primary btn-sm mr-1'
            //    //},
            //    //{
            //    //    extend: 'copyHtml5',
            //    //    text: 'Copy',
            //    //    titleAttr: 'Copy to clipboard',
            //    //    className: 'btn-outline-primary btn-sm mr-1'
            //    //},
            //    {
            //        extend: 'print',
            //        text: 'Print',
            //        titleAttr: 'Print Table',
            //        className: 'btn-outline-primary btn-sm'
            //    }

            //],
            columnDefs: [
                {
                    targets: 6,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize("EditSchedule") || "Edit Schedule",
                                visible: function (data) {
                                    // Show only if status is 1 (New) AND user has edit permission OR is admin
                                    return data.record.internalAuditSchedule.status == 1 && (_permissions.edit || abp.auth.hasPermission('Pages.Administration'));
                                },
                                action: function (full) {
                                    window.location = "/App/InternalAuditSchedules/CreateOrEdit?id=" + full.record.internalAuditSchedule.id;
                                },
                                iconStyle: "fal fa-edit pr-2"
                            },
                            {
                                text: app.localize("CreateMultiple"),
                                visible: function (data) {
                                    // Show if user has create permission
                                    return _permissions.create || abp.auth.hasPermission('Pages.Administration');
                                },
                                action: function (full) {
                                    _createMultipleAuditsModal.open({ sourceAuditId: full.record.internalAuditSchedule.id });
                                },
                                iconStyle: "fal fa-copy pr-2"
                            },
                            {
                                text: app.localize("GotoAuditPlan"),
                                visible: function (data) {
                                    if (data.record.internalAuditSchedule.status == 4 || data.record.internalAuditSchedule.auditTypeId == 5 || data.record.internalAuditSchedule.auditTypeId == 6)
                                        return false;
                                    else {
                                        return true;
                                    }
                                },
                                action: function (full) {
                                    debugger;
                                    var link = "/App/InternalAuditPlans/CreateOrEdit/?Id=" + (full.record.internalAuditPlan == null ? "" : full.record.internalAuditPlan.id) + "&InternalAuditScheduleId=" + full.record.internalAuditSchedule.id;
                                    if (full.record.internalAuditSchedule.isAuditor == false) {
                                        return false;
                                    }
                                    else {
                                        window.location = link;

                                    }
                                },
                                iconStyle: "flaticon-edit pr-2"
                            },
                            {
                                text: function (data) {
                                    if (data.internalAuditPlanChecklist != null && data.internalAuditPlanChecklist.type == 1) {
                                        return app.localize("Checklist") + " (" + app.localize("ByClause") + ")";

                                    }
                                    else if (data.internalAuditPlanChecklist != null && data.internalAuditPlanChecklist.type == 2) {
                                        return app.localize("Checklist") + " (" + app.localize("ByProcess") + ")";

                                    }
                                    else {
                                        return app.localize("Checklist")


                                    }
                                },
                                //visible: function (data) {
                                //    if (data.record.internalAuditSchedule.status == 4 || data.record.internalAuditSchedule.auditTypeId == 5 || data.record.internalAuditSchedule.auditTypeId == 6)
                                //        return false;
                                //    else {
                                //        return true;
                                //    }
                                //},
                                action: function (data) {
                                    debugger
                                    var id = data.record.internalAuditPlan == null ? '' : data.record.internalAuditPlan.id;
                                    var Sid = data.record.internalAuditSchedule.id;
                                    if (id == "") {
                                        abp.notify.info(app.localize('NoPlanFound'));

                                    }
                                    else if (data.record.internalAuditPlanChecklist != null) {
                                        if (data.record.internalAuditPlanChecklist.type == 1)
                                            window.location = "/App/InternalAuditPlans/InternalAuditPlanChecklist/?auditPlanId=" + id + "&checklistId=" + data.record.internalAuditPlanChecklist.checklistId + "&auditscheduleId=" + Sid;
                                        else
                                            window.location = "/App/InternalAuditPlans/InternalAuditPlanChecklistByProcess/?auditPlanId=" + id + "&checklistId=" + data.record.internalAuditPlanChecklist.checklistId + "&auditscheduleId=" + Sid;

                                    }

                                    else {
                                        _createChecklistModal.open({ auditPlanid: id, InternalAuditSchedule: Sid });

                                    }

                                },
                                iconStyle: "flaticon-list pr-2"

                            },
                            {
                                text: app.localize('DetachChecklist'),
                                visible: function (data) {
                                    // Hide if audit is Completed (6) or Reported (7)
                                    var status = data.record.internalAuditSchedule.status;
                                    if (status == 6 || status == 7) {
                                        return false;
                                    }
                                    // Show only if checklist is attached AND user is admin or auditor
                                    if (data.record.internalAuditPlanChecklist == null) {
                                        return false;
                                    }
                                    // Check if user is admin or is the auditor for this schedule
                                    var isAdmin = abp.auth.hasPermission('Pages.Administration');
                                    var isAuditor = data.record.internalAuditSchedule.isAuditor === true;
                                    return isAdmin || isAuditor;
                                },
                                action: function (data) {
                                    var checklistId = data.record.internalAuditPlanChecklist.id;
                                    var checklistType = data.record.internalAuditPlanChecklist.type == 1
                                        ? app.localize('ByClause')
                                        : app.localize('ByProcess');

                                    abp.message.confirm(
                                        app.localize('DetachChecklistConfirmationMessage') || 'Are you sure you want to detach this checklist? All audit data associated with this checklist will be removed.',
                                        app.localize('DetachChecklist') + ' (' + checklistType + ')',
                                        function (isConfirmed) {
                                            if (isConfirmed) {
                                                abp.ui.setBusy();
                                                _internalAuditPlanChecklistsService.delete({
                                                    id: checklistId
                                                }).done(function () {
                                                    abp.notify.success(app.localize('ChecklistDetachedSuccessfully') || 'Checklist has been detached successfully.');
                                                    dataTable.ajax.reload();
                                                }).always(function () {
                                                    abp.ui.clearBusy();
                                                });
                                            }
                                        }
                                    );
                                },
                                iconStyle: "fal fa-unlink pr-2 text-danger"
                            },
                            {
                                text: function (data) {
                                    // Show indicator if plan is uploaded vs manually created
                                    if (!data.record || !data.record.internalAuditPlan) {
                                        return app.localize('ViewPlan');
                                    }
                                    var plan = data.record.internalAuditPlan;
                                    if (plan && plan.isPlanUpload == 2) {
                                        return app.localize('ViewPlan') + ' (Uploaded)';
                                    }
                                    return app.localize('ViewPlan');
                                },
                                visible: function (data) {
                                    if (!data.record || !data.record.internalAuditSchedule) {
                                        return false;
                                    }
                                    // Hide if status is cancelled (4) or audit type is 5 or 6
                                    if (data.record.internalAuditSchedule.status == 4 || data.record.internalAuditSchedule.auditTypeId == 5 || data.record.internalAuditSchedule.auditTypeId == 6)
                                        return false;
                                    // Hide if no plan exists
                                    if (data.record.internalAuditPlan == null)
                                        return false;
                                    // Hide if isPlanUpload = 3 (No Plan)
                                    if (data.record.internalAuditPlan.isPlanUpload == 3)
                                        return false;
                                    return true;
                                },
                                action: function (data) {
                                    var plan = data.record.internalAuditPlan;
                                    if (plan == null || !plan.id) {
                                        abp.notify.warn(app.localize('NoPlanFound'));
                                        return;
                                    }

                                    var isPlanUpload = plan.isPlanUpload;

                                    if (isPlanUpload == 2) {
                                        // Uploaded file - open blob file in new tab
                                        window.open(abp.appPath + "App/InternalAuditPlans/DownloadAuditPlanFile?id=" + plan.id, '_blank');
                                    } else {
                                        // Created plan (isPlanUpload = 1 or default) - open AuditPlanReport
                                        window.open(abp.appPath + "App/InternalAuditPlans/AuditPlanReport/" + plan.id, '_blank');
                                    }
                                },
                                iconStyle: function (data) {
                                    if (!data.record) {
                                        return "fas fa-file-search pr-2"; // Default icon
                                    }
                                    // Different icon for uploaded vs manually created plan
                                    var plan = data.record.internalAuditPlan;
                                    if (plan && plan.isPlanUpload == 2) {
                                        return "fas fa-file-upload pr-2 text-info"; // Upload icon for uploaded plans
                                    }
                                    return "fas fa-file-search pr-2"; // Search icon for created plans
                                }

                            },
                            {
                                text: app.localize('EmailPlan'),
                                visible: function (data) {
                                    // Only show if isPlanUpload = 2 (uploaded file exists)
                                    if (data.record.internalAuditPlan == null)
                                        return false;
                                    return data.record.internalAuditPlan.isPlanUpload == 2;
                                },
                                action: function (data) {
                                    var plan = data.record.internalAuditPlan;
                                    if (plan == null || !plan.id) {
                                        abp.notify.warn(app.localize('NoPlanFound'));
                                        return;
                                    }
                                    // Open email modal for plan file
                                    _sendPlanFileEmailModal.open({ planId: plan.id });
                                },
                                iconStyle: "fas fa-envelope pr-2"
                            },
                            {
                                text: app.localize("GenerateReport"),
                                visible: function (data) {
                                    if (data.record.internalAuditSchedule.status == 4)
                                        return false;
                                    else {
                                        return true;
                                    }
                                },
                                action: function (data) {
                                    debugger;
                                    var id = data.record.internalAuditPlan == null ? '' : data.record.internalAuditPlan.id;
                                    var type = data.record.internalAuditPlanChecklist == null ? '' : data.record.internalAuditPlanChecklist.type;
                                    var status = data.record.internalAuditSchedule.status;

                                    if (status < 6) {
                                        abp.notify.info(app.localize('PleaseCompleteTheAudit'));

                                        return false;
                                    }
                                    else {
                                        _createReportModal.open({ auditPlanid: id, Ischart: 3, Type: type });
                                    }
                                },
                                iconStyle: "fas fa-file-alt pr-2"

                            },
                            {
                                text: app.localize("Analytics"),
                                visible: function (data) {
                                    if (data.record.internalAuditSchedule.status == 4)
                                        return false;
                                    else {
                                        return true;
                                    }
                                },
                                action: function (data) {
                                    var id = data.record.internalAuditPlan == null ? '' : data.record.internalAuditPlan.id;
                                    var type = data.record.internalAuditPlanChecklist == null ? '' : data.record.internalAuditPlanChecklist.type;
                                    var status = data.record.internalAuditSchedule.status;

                                    if (status < 6) {
                                        abp.notify.info(app.localize('PleaseCompleteTheAudit'));

                                        return false;
                                    }
                                    if (id != "") {
                                        _createReportModal1.open({ auditPlanid: id, Ischart: 1, Type: type });
                                    }
                                    else {
                                        abp.notify.info(app.localize('NoPlanFound'));

                                    }
                                },
                                iconStyle: "fal fa-analytics pr-2"

                            },
                            {
                                text: app.localize("AuditFinding"),
                                visible: function (data) {
                                    if (data.record.internalAuditSchedule.status == 4)
                                        return false;
                                    else {
                                        return true;
                                    }
                                },
                                action: function (data) {
                                    var id = data.record.internalAuditPlan == null ? '' : data.record.internalAuditPlan.id;
                                    var status = data.record.internalAuditSchedule.status;
                                    if (status < 6) {
                                        abp.notify.info(app.localize('PleaseCompleteTheAudit'));

                                        return false;
                                    }
                                    if (id != "") {
                                        _createReportModal1.open({ auditPlanid: id, Ischart: 2 });
                                    }
                                    else {
                                        abp.notify.info(app.localize('NoPlanFound'));

                                    }
                                },
                                iconStyle: "flaticon-eye pr-2"

                            },
                            {
                                text: function (data) {
                                    // Show Archive or Unarchive based on current status
                                    if (!data.record || !data.record.internalAuditSchedule) {
                                        return app.localize('Archive') || 'Archive';
                                    }
                                    if (data.record.internalAuditSchedule.isArchive) {
                                        return app.localize('Unarchive') || 'Unarchive';
                                    }
                                    return app.localize('Archive') || 'Archive';
                                },
                                visible: function (data) {
                                    // Only show for Completed (6) or Reported (7) audits
                                    if (!data.record || !data.record.internalAuditSchedule) {
                                        return false;
                                    }
                                    var status = data.record.internalAuditSchedule.status;
                                    return status == 6 || status == 7;
                                },
                                action: function (data) {
                                    if (!data.record || !data.record.internalAuditSchedule) return;
                                    var scheduleId = data.record.internalAuditSchedule.id;
                                    var isArchived = data.record.internalAuditSchedule.isArchive;

                                    if (isArchived) {
                                        // Unarchive
                                        abp.message.confirm(
                                            app.localize('UnarchiveAuditConfirmation') || 'Are you sure you want to unarchive this audit?',
                                            app.localize('Unarchive') || 'Unarchive',
                                            function (isConfirmed) {
                                                if (isConfirmed) {
                                                    abp.ui.setBusy();
                                                    _internalAuditSchedulesService.unarchiveAudit({ id: scheduleId })
                                                        .done(function () {
                                                            abp.notify.success(app.localize('AuditUnarchived') || 'Audit has been unarchived');
                                                            dataTable.ajax.reload();
                                                        })
                                                        .always(function () {
                                                            abp.ui.clearBusy();
                                                        });
                                                }
                                            }
                                        );
                                    } else {
                                        // Archive
                                        abp.message.confirm(
                                            app.localize('ArchiveAuditConfirmation') || 'Are you sure you want to archive this audit?',
                                            app.localize('Archive') || 'Archive',
                                            function (isConfirmed) {
                                                if (isConfirmed) {
                                                    abp.ui.setBusy();
                                                    _internalAuditSchedulesService.archiveAudit({ id: scheduleId })
                                                        .done(function () {
                                                            abp.notify.success(app.localize('AuditArchived') || 'Audit has been archived');
                                                            dataTable.ajax.reload();
                                                        })
                                                        .always(function () {
                                                            abp.ui.clearBusy();
                                                        });
                                                }
                                            }
                                        );
                                    }
                                },
                                iconStyle: function (data) {
                                    if (!data.record || !data.record.internalAuditSchedule) {
                                        return "fas fa-archive pr-2 text-warning"; // Default archive icon
                                    }
                                    if (data.record.internalAuditSchedule.isArchive) {
                                        return "fas fa-box-open pr-2 text-success"; // Unarchive icon
                                    }
                                    return "fas fa-archive pr-2 text-warning"; // Archive icon
                                }
                            },
                            //{
                            //    text: app.localize('EmailReport'),
                            //    visible: function (data) {
                            //        if (data.record.internalAuditSchedule.status == 4)
                            //            return false;
                            //        else {
                            //            return true;
                            //        }
                            //    },
                            //    action: function (data) {
                            //        $('#panel-compose').modal('toggle')

                            //        // deleteLTDesignation(data.record.ltDesignation);
                            //    },
                            //    iconStyle: "fas fa-envelope pr-2"

                            //},
                            {
                                text: app.localize('Cancel'),
                                visible: function (data) {
                                    if (data.record.internalAuditSchedule.status == 4 || data.record.internalAuditSchedule.status >= 2) {
                                        return false;
                                    }
                                    else {
                                        return true;
                                    }
                                },
                                action: function (data) {
                                    cancelInternalAuditSchedule(data.record.internalAuditSchedule.id);
                                },
                                iconStyle: "fas fa-ban pr-2"
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    if (data.record.internalAuditSchedule.status == 4 || data.record.internalAuditSchedule.status >= 2) {
                                        return false;
                                    }
                                    else {
                                        return true;
                                    }
                                },
                                action: function (data) {
                                    deleteInternalAuditSchedule(data.record.internalAuditSchedule);
                                },
                                iconStyle: "fas fa-trash-alt pr-2"
                            }]
                    }

                    //  width: 120,
                    //                   {
                    //                       targets: 6,
                    //                    data: null,
                    //                    orderable: false,
                    //                    autoWidth: false,
                    //                    defaultContent: '',
                    //                    render: function (data, type, full, meta) {
                    //                        var link = "/App/InternalAuditPlans/CreateOrEdit/?Id=" + (full.internalAuditPlan == null ? "" : full.internalAuditPlan.id) + "&InternalAuditScheduleId=" + full.internalAuditSchedule.id;
                    //                        var chklink;
                    //                        if (data.internalAuditPlanChecklist != null && data.internalAuditPlanChecklist.type == 1) {
                    //                            chklink = '<a class="dropdown-item checklistClause" href="#" data-id="' + data.internalAuditSchedule.id + '" id="' + data.internalAuditPlan.id + '" >' + app.localize("ByClause") + '<i class="btn btn-outline-danger btn-xs btn-icon waves-effect waves-themed fal fa-times ml-5"></i> </a>';

                    //                        }
                    //                        else if (data.internalAuditPlanChecklist != null && data.internalAuditPlanChecklist.type == 2) {
                    //                            chklink = '<a class="dropdown-item checklistProcess" href="#" data-id="' + data.internalAuditSchedule.id + '" id="' + data.internalAuditPlan.id + '" >' + app.localize("ByProcess") + ' <i class="btn btn-outline-danger btn-xs btn-icon waves-effect waves-themed fal fa-times ml-5"></i></a>';

                    //                        }
                    //                        else {
                    //                            chklink = '<a class="dropdown-item checklistClause" href="#" id="' + (data.internalAuditPlan == null ? "" : data.internalAuditPlan.id) + '" data-id="' + data.internalAuditSchedule.id + '" >' + app.localize("ByClause") + ' <i class="btn btn-outline-danger btn-xs btn-icon waves-effect waves-themed fal fa-times ml-5"></i> </a>' +
                    //                                    '<a class="dropdown-item checklistProcess" href="#" id="' + (data.internalAuditPlan == null ? "" : data.internalAuditPlan.id) + '" data-id="' + data.internalAuditSchedule.id + '" >' + app.localize("ByProcess") + ' <i class="btn btn-outline-danger btn-xs btn-icon waves-effect waves-themed fal fa-times ml-5"></i></a>'

                    //                        }
                    //                        return `<div class="input-group-append">

                    //  <button type="button" class="btn1 btn-sm dropdown-toggle dropdown-toggle-split waves-effect waves-themed" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">
                    //    <i class="fal fa-ellipsis-v"></i><span class="caret"></span>
                    //  </button>
                    //  <div class="dropdown-menu dropdown-menu-right" style="">
                    //   <a data-toggle='tooltip' data-placement='auto'  title='${app.localize("GotoAuditPlan")}' ${full.internalAuditSchedule.isAuditor == false ? 'href=#' : 'href=' + link}  id='${data.internalAuditSchedule.id}' class='dropdown-item edit' ${data.internalAuditSchedule.status == 4 || data.internalAuditSchedule.auditTypeId == 5 || data.internalAuditSchedule.auditTypeId == 6 ? "style=display:none" : "style=display:block"}><i class="flaticon-edit pr-2"></i>${app.localize("GotoAuditPlan")} </a>
                    //                                                        <a class="dropdown-item" data-toggle="dropdown" aria-expanded="false" ${data.internalAuditSchedule.status == 4 || data.internalAuditSchedule.auditTypeId == 3 || data.internalAuditSchedule.auditTypeId == 6 || data.internalAuditSchedule.auditTypeId == 5 ? "style=display:none" : "style=display:block"} href="#" id="${data.internalAuditPlan == null ? "" : data.internalAuditPlan.id}">
                    //                                                            <i class="flaticon-list"></i>
                    //                                                         ${app.localize("Checklist")}
                    //                                                        </a>
                    //                                                  <div class="dropdown-divider m-0"></div>
                    //                                                          ${chklink}
                    //<div class="dropdown-divider m-0"></div>
                    //                                                    <a data-toggle="tooltip" data-type="${data.internalAuditPlanChecklist == null ? '' : data.internalAuditPlanChecklist.type}" data-placement="auto" title="${app.localize("GenerateReport")}" data-original-title="${app.localize("GenerateReport")}" class="dropdown-item jsplanreport" ${data.internalAuditSchedule.status == 4 ? "style=display:none" : "style=display:block"} data-status="${data.internalAuditSchedule.status}" id="${data.internalAuditPlan == null ? '' : data.internalAuditPlan.id}" href="#"><i class="fas fa-file-alt pr-2"></i>${app.localize("GenerateReport")} </a>
                    //                                                    <a data-toggle="tooltip" data-placement="auto" title="" data-original-title="${app.localize("Delete")}" class="dropdown-item jsdelete" ${(data.internalAuditSchedule.status == 4 || data.internalAuditSchedule.status >= 2) ? "style=display:none" : "style=display:block"} id="${data.internalAuditSchedule.id}" href="#"><i class="flaticon-delete pr-2"></i> ${app.localize("Delete")}</a>

                    //                                                    <a data-toggle="tooltip" data-type="${data.internalAuditPlanChecklist == null ? '' : data.internalAuditPlanChecklist.type}" data-placement="auto" title="${app.localize("Analytics")}" data-original-title="${app.localize("Analytics")}" class="dropdown-item jschart" ${data.internalAuditSchedule.status == 4 ? "style=display:none" : "style=display:block"} data-status="${data.internalAuditSchedule.status}" id="${data.internalAuditPlan == null ? '' : data.internalAuditPlan.id}" href="#"><i class="fal fa-analytics pr-2"></i>${app.localize("Analytics")} </a>
                    //                                                    <a data-toggle="tooltip" data-placement="auto" title="${app.localize("AuditFinding")}" data-original-title="${app.localize("AuditFinding")}" class="dropdown-item jsfinding" ${data.internalAuditSchedule.status == 4 ? "style=display:none" : "style=display:block"} data-status="${data.internalAuditSchedule.status}" id="${data.internalAuditPlan == null ? '' : data.internalAuditPlan.id}" href="#"><i class="flaticon-eye pr-2"></i>${app.localize("AuditFinding")} </a>
                    //                                                    <a  data-placement="auto" title="${app.localize("EmailReport")}" data-original-title="${app.localize("EmailReport")}" class="dropdown-item jsemail" ${data.internalAuditSchedule.status == 4 ? "style=display:none" : "style=display:block"} data-status="${data.internalAuditSchedule.status}"  id="${data.internalAuditPlan == null ? '' : data.internalAuditPlan.id}" href="#" data-toggle="modal" data-target="#kt_inbox_compose"><i class="fas fa-envelope pr-2"></i> ${app.localize("EmailReport")}</a>


                    //                                                </div>

                    //                                                </div>

                    //                                                </div>
                    //                                                </div>
                    //  </div>
                    //</div>`





                    //                                      

                },


                {
                    'targets': 0,
                    "class": 'details-control',
                    "orderable": false,
                    "data": null,
                    "defaultContent": ''

                    // 'targets': 0,

                    //'render': function (data, type, row, meta) {
                    //    if (type === 'display') {
                    //        data = '<div class="checkbox"><input type="checkbox" class="dt-checkboxes"><label></label></div>';
                    //    }

                    //    return data;
                    //},
                    //'checkboxes': {
                    //    'selectRow': true,
                    //    'selectAllRender': '<div class="checkbox"><input type="checkbox" class="dt-checkboxes"><label></label></div>'
                    //}
                },
                {
                    targets: 1,
                    data: "internalAuditSchedule.auditTypeId",
                    name: "auditTypeId",
                    render: function (data, type, full, meta) {
                        return full.internalAuditSchedule.auditType + " (" + full.internalAuditSchedule.autoCode + ")";
                    }
                },
                {
                    targets: 2,
                    data: "internalAuditSchedule.date",
                    name: "date",
                    render: function (date, type, full) {
                        // If InternalAuditPlan exists, show plan start date instead of tentative date
                        if (full.internalAuditPlan && full.internalAuditPlan.startDate) {
                            return moment(full.internalAuditPlan.startDate).tz('UTC').format('MMMM Do YYYY');
                        }

                        // Fallback to original tentative date
                        if (date) {
                            return moment(date).tz('UTC').format('MMMM Do YYYY');
                        }
                        return "";
                    }

                },
                {
                    targets: 3,
                    "sortable": false,
                    data: "organizationUnit",
                    name: "organizationUnit"
                },

                {
                    targets: 4,
                    "sortable": false,

                    data: "auditCriteria",
                    name: "auditCriteria"
                },
                {
                    targets: 5,
                    data: "internalAuditSchedule.status",
                    name: "status",
                    render: function (data, type, full, meta) {
                        if (full.internalAuditSchedule.status == 1) {
                            return '<span class="badge2 badge-info">' + app.localize("New") + '</span>';
                        }
                        else if (full.internalAuditSchedule.status == 2) {
                            return '<span class="badge2 badge-primary">' + app.localize("InPlanning") + '</span>';
                        }
                        else if (full.internalAuditSchedule.status == 3) {
                            return '<span class="badge2 badge-secondary">' + app.localize("PlannedNotified") + '</span>';
                        }
                        else if (full.internalAuditSchedule.status == 4) {
                            return '<span class="badge2 badge-danger">' + app.localize("Cancelled") + '</span><div class="text-muted small mt-1">(' + full.internalAuditSchedule.cancelReason + ')</div>';
                        }
                        else if (full.internalAuditSchedule.status == 5) {
                            return '<span class="badge2 badge-warning">' + app.localize("InProgress") + '</span>';
                        }
                        else if (full.internalAuditSchedule.status == 6) {
                            return '<span class="badge2 badge-success">' + app.localize("Completed") + '</span>';
                        }
                        else {
                            return '<span class="badge2 badge-success">' + app.localize("Reported") + '</span>';
                        }
                    }
                },
                //{
                //    targets: 5,
                //    "sortable": false,
                //    data: "auditCriteria",
                //    name: "auditCriteria",
                //    render: function (data, type, full, meta) {
                //        if (full.internalAuditPlan == null) {
                //            var result;
                //            `${$.ajax({
                //                url: abp.appPath + 'App/InternalAuditSchedules/GetCompliance/?auditPlanId=' + 0, type: "get", async: false,
                //                success: function (response) {
                //                    result = response;
                //                }
                //            })}`
                //            return `${result}`;
                //        }
                //        else {
                //            var result;
                //            `${$.ajax({
                //                url: abp.appPath + 'App/InternalAuditSchedules/GetCompliance/?auditPlanId=' + full.internalAuditPlan.id, type: "get", async: false,
                //                success: function (response) {
                //                    result = response;
                //                }
                //            })}`
                //            return `${result}`;
                //        }

                //    }

                //},

            ]
        });

        $('#InternalAuditSchedulesTable tbody').on('click', 'tr.group-start', function () {
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable.draw(false);
        });

        // Initialize Flatpickr for date filters
        var fromDatePicker = flatpickr('#fromDateFilter', {
            dateFormat: 'Y-m-d',
            allowInput: true
        });

        var toDatePicker = flatpickr('#toDateFilter', {
            dateFormat: 'Y-m-d',
            allowInput: true
        });

        // Toggle Advanced Filters visibility
        $('#ShowAdvancedFiltersSpan').on('click', function () {
            $('#AdvancedFiltersArea').slideDown();
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
        });

        $('#HideAdvancedFiltersSpan').on('click', function () {
            $('#AdvancedFiltersArea').slideUp();
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
        });

        // Apply Filters button
        $('#btnApplyFilters').on('click', function () {
            dataTable.ajax.reload();
        });

        // Clear Filters button
        $('#btnClearFilters').on('click', function () {
            $('#statusFilter').val('');
            fromDatePicker.clear();
            toDatePicker.clear();
            $('#showArchivedAudits').prop('checked', false);
            dataTable.ajax.reload();
        });

        // Archive filter checkbox - reload table when changed
        $('#showArchivedAudits').on('change', function () {
            dataTable.ajax.reload();
        });

        $('#InternalAuditSchedulesTable tbody').on('click', 'td.details-control', function () {
            var tr = $(this).closest('tr');
            var row = dataTable.row(tr);

            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
            }
            else {
                if (dataTable.row('.shown').length) {
                    $('.details-control', dataTable.row('.shown').node()).click();
                }

                row.child(format(row.data())).show();
                tr.addClass('shown');

            }
        });



        function format(rowData) {
            debugger;
            var id = rowData.internalAuditPlan.id;

            var div = $('<div/>')
                .addClass('loading')
                .text('Loading...');
            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/InternalAuditSchedules/GetCompliance/',
                dataType: "html",
                data: { auditPlanId: id },
                async: false,
                success: function (data) {
                    abp.ui.clearBusy();

                    div.html(data).removeClass('loading');


                },
                error: function (data) {
                    abp.ui.clearBusy();

                },
            });
            return div;

        }


        $(document).on("click", '.checklistClause', function () {
            debugger;
            $("#clType").val(1);
            var id = this.id;
            var Sid = $(this).data("id");

            if (id == "") {
                abp.notify.info(app.localize('AuditplanOrChecklistNotExist'));

                //abp.ui.setBusy();
                //abp.ajax({
                //    dataType: "json",
                //    url: abp.appPath + "App/InternalAuditPlans/AuditChecklistChecking?AuditTypeId=" + id,

                //}).done(function (data) {
                //    abp.ui.clearBusy();
                //    debugger
                ////    if (data) {
                //        window.location = "/App/InternalAuditPlans/InternalAuditPlanChecklist/?auditPlanId=" + data.internalAuditPlanId + "&checklistId=" + data.checklistId;

                //  //  }

                //});
            }
            else {
                // _createModal.open({ auditPlanid: id });
                abp.ui.setBusy();
                //   }
                $.ajax({
                    type: "POST",
                    url: abp.appPath + "App/InternalAuditPlans/AuditChecklistChecking",
                    dataType: "json",
                    async: false,
                    //contentType: "application/json; charset=utf-8",
                    data: {
                        "auditTypeId": id
                    },
                    success: function (data) {
                        debugger;
                        abp.ui.clearBusy()
                        if (data.result != null) {
                            window.location = "/App/InternalAuditPlans/InternalAuditPlanChecklist/?auditPlanId=" + data.result.internalAuditPlanId + "&checklistId=" + data.result.checklistId + "&auditscheduleId=" + Sid;

                        }
                        else {
                            _createChecklistModal.open({ auditPlanid: id, InternalAuditSchedule: Sid });

                        }
                        // Dual Listbox

                    }
                    //});



                });

            }

        });


        $(document).on('click', '.checklistProcess', function () {
            debugger;
            $("#clType").val(2);

            var id = this.id;
            var Sid = $(this).data("id");

            if (id == "") {
                abp.notify.info(app.localize('AuditplanOrChecklistNotExist'));

                //abp.ui.setBusy();
                //abp.ajax({
                //    dataType: "json",
                //    url: abp.appPath + "App/InternalAuditPlans/AuditChecklistChecking?AuditTypeId=" + id,

                //}).done(function (data) {
                //    abp.ui.clearBusy();
                //    debugger
                ////    if (data) {
                //        window.location = "/App/InternalAuditPlans/InternalAuditPlanChecklist/?auditPlanId=" + data.internalAuditPlanId + "&checklistId=" + data.checklistId;

                //  //  }

                //});
            }
            else {
                // _createModal.open({ auditPlanid: id });

                //   }
                $.ajax({
                    type: "POST",
                    url: abp.appPath + "App/InternalAuditPlans/AuditChecklistChecking",
                    dataType: "json",
                    async: false,
                    //contentType: "application/json; charset=utf-8",
                    data: {
                        "auditTypeId": id
                    },
                    success: function (data) {
                        debugger;
                        abp.ui.clearBusy()
                        if (data.result != null) {
                            window.location = "/App/InternalAuditPlans/InternalAuditPlanChecklistByProcess/?auditPlanId=" + data.result.internalAuditPlanId + "&checklistId=" + data.result.checklistId + "&auditscheduleId=" + Sid;

                        }
                        else {
                            _createChecklistModal.open({ auditPlanid: id, InternalAuditSchedule: Sid });

                        }
                        // Dual Listbox

                    }
                    //});



                });

            }

        });
        _createChecklistModal.onClose(function () {
            $("#clType").val("");

        });

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            debugger;
            if (target == "#tab-audit-stats") {
                abp.ui.setBusy();

                $.ajax({
                    url: abp.appPath + "App/InternalAuditSchedules/GetStatsVC",
                    type: 'POST',
                    datatype: 'html',
                    //data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
                    success: function (data) {
                        abp.ui.clearBusy();

                        $("#tab-audit-stats").html("");
                        $("#tab-audit-stats").html(data);


                    }

                });

            }
        });


        $(document).on('click', '.jschart', function () {
            debugger;
            var id = this.id;
            var type = $(this).attr("data-type");
            //var status = ("#S" + id).val();
            var status = $(this).attr("data-status");

            if (status != "6") {
                abp.notify.info(app.localize('PleaseCompleteTheAudit'));

                return false;
            }
            if (id != "") {
                _createReportModal1.open({ auditPlanid: id, Ischart: 1, Type: type });
            }
            else {
                abp.notify.info(app.localize('NoPlanFound'));

            }

        });
        $(document).on('click', '.jsfinding', function () {
            debugger;
            var id = this.id;
            var status = $(this).attr("data-status");

            if (status != "6") {
                abp.notify.info(app.localize('PleaseCompleteTheAudit'));

                return false;
            }
            if (id != "") {
                _createReportModal1.open({ auditPlanid: id, Ischart: 2 });
            }
            else {
                abp.notify.info(app.localize('NoPlanFound'));

            }

        });
        $(document).on('click', '.jsplanreport', function () {
            debugger;
            var id = this.id;
            var type = $(this).attr("data-type");
            var status = $(this).attr("data-status");

            if (status != "6") {
                abp.notify.info(app.localize('PleaseCompleteTheAudit'));

                return false;
            }
            else {
                _createReportModal.open({ auditPlanid: id, Ischart: 3, Type: type });
            }
            //if (id != "") {
            //    _createReportModal.open({ auditPlanid: id, Ischart: 3, Type: type });
            //}
            //else {
            //    abp.notify.info(app.localize('NoPlanFound'));

            //}

        });
        $(document).on('click', '.jsdelete', function (e) {
            e.preventDefault();
            var id = this.id
            cancelInternalAuditSchedule(id)
        });

        function cancelInternalAuditSchedule(internalAuditScheduleId) {
            //    abp.message.confirm(
            //        '',
            //        app.localize('AreYouSureYouWanttoCancelThisAudit'),
            //        function (isConfirmed) {
            //            if (isConfirmed) {
            //                _internalAuditSchedulesService.delete({
            //                    id: internalAuditPlan
            //                }).done(function () {
            //                  //  getInternalAuditPlans(true);
            //                    abp.notify.success(app.localize('SuccessfullyDeleted'));
            //                  window.location = "/App/InternalAuditSchedules";

            //                });
            //            }
            //        }
            //    );
            //swal("Good job!", "You clicked the button!", "success");

            swal({
                title: app.localize('CancellationReason'),
                content: {
                    element: "input",
                    attributes: {
                        placeholder: "Reason...",
                        type: "text",
                        id: "reason",
                        required: "required"
                    }
                }, button: {
                    text: "Save",
                    closeModal: false,
                    closeOnClickOutside: false,
                },
            })
                .then(reason => {
                    if (!reason) {
                        return swal(app.localize('GiveTheReason'));
                    }
                    else {
                        _internalAuditSchedulesService.createOrEdit({
                            id: internalAuditScheduleId,
                            cancelReason: reason
                        }).done(function () {
                            swal.close(); // Close the SweetAlert popup
                            abp.notify.success(app.localize('SuccessfullyCancelled'));
                            getInternalAuditSchedules(true);

                            //  window.location = "/App/InternalAuditSchedules";
                        });
                    }
                })
            //Swal.fire(
            //    {
            //        title: app.localize('CancellationReason'),
            //        input: "text",
            //        inputAttributes:
            //        {
            //            required: true,
            //            id: "reason",
            //            autocapitalize: "off"
            //        },
            //        showCancelButton: true,
            //        confirmButtonText: "Save",
            //        showLoaderOnConfirm: true,
            //        preConfirm: function preConfirm(login) {
            //            if (document.getElementById('reason').value) {
            //                _internalAuditSchedulesService.createOrEdit({
            //                    id: internalAuditPlan,
            //                    cancelReason: $("#reason").val()
            //                }).done(function () {
            //                    //  getInternalAuditPlans(true);
            //                    abp.notify.success(app.localize('SuccessfullyDeleted'));
            //                    window.location = "/App/InternalAuditSchedules";

            //                });
            //            } else {
            //                Swal.showValidationMessage(app.localize('GiveTheReason'))
            //            }

            //        },
            //        allowOutsideClick: function allowOutsideClick() {
            //            return !Swal.isLoading();
            //        }
            //    })
            //.then(function (result) {
            //    if (result.value)
            //    {
            //        Swal.fire(
            //            {
            //                title: "".concat(result.value.login, "'s avatar"),
            //                imageUrl: result.value.avatar_url
            //            });
            //    }
            //     });
            //Dynamic
        }


        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }


        function getInternalAuditSchedules() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditSchedule(internalAuditSchedule) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditSchedulesService.delete({
                            id: internalAuditSchedule.id
                        }).done(function () {
                            getInternalAuditSchedules(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });



        $('#ExportToExcelButton').click(function () {
            _internalAuditSchedulesService
                .getInternalAuditSchedulesToExcel({
                    filter: $('#InternalAuditSchedulesTableFilter').val(),
                    minAuditTypeIdFilter: $('#MinAuditTypeIdFilterId').val(),
                    maxAuditTypeIdFilter: $('#MaxAuditTypeIdFilterId').val(),
                    auditLocationFilter: $('#AuditLocationFilterId').val(),
                    auditPurposeFilter: $('#AuditPurposeFilterId').val(),
                    minCustomerIdFilter: $('#MinCustomerIdFilterId').val(),
                    maxCustomerIdFilter: $('#MaxCustomerIdFilterId').val(),
                    minDateFilter: getDateFilter($('#MinDateFilterId')),
                    maxDateFilter: getDateFilter($('#MaxDateFilterId')),
                    organizationNameFilter: $('#OrganizationNameFilterId').val(),
                    minSupplierIdFilter: $('#MinSupplierIdFilterId').val(),
                    maxSupplierIdFilter: $('#MaxSupplierIdFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditScheduleModalSaved', function () {
            getInternalAuditSchedules();
        });

        $('#GetInternalAuditSchedulesButton').click(function (e) {
            e.preventDefault();
            getInternalAuditSchedules();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getInternalAuditSchedules();
            }
        });

        // Status Helper Functions
        function calculateQuestionStatus(question) {
            if (!question.Communications || question.Communications.length === 0) {
                return "NotStarted";
            }

            // Get most recent communication
            var recentComm = question.Communications.slice().sort((a, b) =>
                new Date(b.SentDate) - new Date(a.SentDate))[0];

            // Check for file attachments
            var hasRecentFile = recentComm.IsFileAttached;
            var hasFiles = question.Files && question.Files.length > 0;

            if (hasFiles) {
                // Check file approval status
                var approvedFiles = question.Files.filter(f => f.ApprovalStatus === "Approved");
                var rejectedFiles = question.Files.filter(f => f.ApprovalStatus === "Rejected");
                var pendingFiles = question.Files.filter(f => f.ApprovalStatus === "Pending");

                if (approvedFiles.length > 0) {
                    return "Compliant";
                }

                if (rejectedFiles.length > 0) {
                    return "NonCompliant";
                }

                if (pendingFiles.length > 0) {
                    return "AwaitingReview";
                }
            }

            // Check if there's a file in recent communication
            if (hasRecentFile && recentComm.FileApprovalStatus) {
                if (recentComm.FileApprovalStatus === "Approved") {
                    return "Compliant";
                } else if (recentComm.FileApprovalStatus === "Rejected") {
                    return "NonCompliant";
                } else {
                    return "AwaitingReview";
                }
            }

            // If communication exists but no files
            if (question.Communications.length > 0 && !hasRecentFile) {
                return "InDiscussion";
            }

            return question.CurrentStatus || "NotStarted";
        }

        function getStatusBadgeClass(status) {
            switch (status) {
                case 'NotStarted': return 'badge-secondary';
                case 'AwaitingResponse': return 'badge-warning';
                case 'InDiscussion': return 'badge-info';
                case 'AwaitingReview': return 'badge-warning';
                case 'Compliant': return 'badge-success';
                case 'NonCompliant': return 'badge-danger';
                case 'ResolvedCompliant': return 'badge-success';
                case 'ResolvedNonCompliant': return 'badge-danger';
                default: return 'badge-secondary';
            }
        }

        function getStatusDisplayText(status) {
            switch (status) {
                case 'NotStarted': return 'Not Started';
                case 'AwaitingResponse': return 'Awaiting Response';
                case 'InDiscussion': return 'In Discussion';
                case 'AwaitingReview': return 'Awaiting Review';
                case 'Compliant': return 'Compliant';
                case 'NonCompliant': return 'Non-Compliant';
                case 'ResolvedCompliant': return 'Resolved (Compliant)';
                case 'ResolvedNonCompliant': return 'Resolved (Non-Compliant)';
                default: return status;
            }
        }

        function updateQuestionStatus(question) {
            var newStatus = calculateQuestionStatus(question);
            question.CurrentStatus = newStatus;
            return newStatus;
        }

        // Action Handlers
        function startCommunication(questionGuid) {
            // Get the current checklist ID from the global variable set when loading ByAudit tab
            var checklistId = window.byAuditCurrentChecklistId;

            if (!checklistId) {
                abp.message.error('Unable to start communication. Checklist ID not found.');
                return;
            }

            // Open Start Communication Modal with proper parameters
            _startCommunicationModal.open({
                internalAuditPlanChecklistId: checklistId,
                selectedQuestionGuids: questionGuid
            });
        }

        function reviewFile(questionGuid, fileId) {
            abp.modal.open({
                viewUrl: abp.appPath + 'Audit/ReviewFileModal?questionGuid=' + questionGuid + '&fileId=' + fileId,
                modalClass: 'modal-md'
            }).done(function () {
                refreshQuestion(questionGuid);
            });
        }

        function resolveQuestion(questionGuid, resolutionType) {
            var title = resolutionType === 'Accept' ? 'Accept Resolution' : 'Reject Resolution';
            var message = resolutionType === 'Accept'
                ? 'Are you sure you want to accept this as compliant?'
                : 'Are you sure you want to reject this as non-compliant?';

            abp.message.confirm(message, title, function (result) {
                if (result) {
                    abp.ajax({
                        url: abp.appPath + 'api/services/app/Audit/ResolveQuestion',
                        type: 'POST',
                        data: JSON.stringify({
                            QuestionGuid: questionGuid,
                            ResolutionType: resolutionType,
                            ResolvedBy: currentUserName
                        })
                    }).done(function (result) {
                        abp.notify.success('Question resolved successfully');
                        refreshQuestion(questionGuid);
                    });
                }
            });
        }

        function approveFile(questionGuid, fileId) {
            abp.ajax({
                url: abp.appPath + 'api/services/app/Audit/ReviewFile',
                type: 'POST',
                data: JSON.stringify({
                    QuestionGuid: questionGuid,
                    FileId: fileId,
                    ApprovalStatus: 'Approved',
                    ReviewedBy: currentUserName
                })
            }).done(function (result) {
                abp.notify.success('File approved');
                refreshQuestion(questionGuid);
            });
        }

        function rejectFile(questionGuid, fileId, reason) {
            abp.message.prompt('Please provide reason for rejection:', 'Reject File', function (rejectionReason) {
                if (rejectionReason) {
                    abp.ajax({
                        url: abp.appPath + 'api/services/app/Audit/ReviewFile',
                        type: 'POST',
                        data: JSON.stringify({
                            QuestionGuid: questionGuid,
                            FileId: fileId,
                            ApprovalStatus: 'Rejected',
                            ReviewedBy: currentUserName,
                            RejectionReason: rejectionReason
                        })
                    }).done(function (result) {
                        abp.notify.success('File rejected');
                        refreshQuestion(questionGuid);
                    });
                }
            });
        }

        function refreshQuestion(questionGuid) {
            // Reload question data from server
            abp.ajax({
                url: abp.appPath + 'api/services/app/Audit/GetQuestion?guid=' + questionGuid,
                type: 'GET'
            }).done(function (result) {
                // Update question in allQuestions array
                var index = allQuestions.findIndex(q => q.QuestionGuid === questionGuid);
                if (index !== -1) {
                    allQuestions[index] = result.result;
                    updateQuestionStatus(allQuestions[index]);

                    // Refresh UI
                    if (selectedQuestion && selectedQuestion.QuestionGuid === questionGuid) {
                        loadQuestionThread(questionGuid);
                    }

                    // Refresh matrix and kanban
                    populateComplianceMatrix();
                    populateKanbanBoard();
                }
            });
        }

        // Update Conversation Panel with Status Actions
        function updateConversationActions(question) {
            var actionsHtml = '';
            var status = question.CurrentStatus || calculateQuestionStatus(question);

            switch (status) {
                case 'NotStarted':
                    actionsHtml = `
                <button class="btn btn-success" onclick="startCommunication('${question.QuestionGuid}')">
                    <i class="fas fa-comment"></i> Start Discussion
                </button>`;
                    break;

                case 'InDiscussion':
                    actionsHtml = `
                <button class="btn btn-primary" onclick="startCommunication('${question.QuestionGuid}')">
                    <i class="fas fa-reply"></i> Add Response
                </button>
                <button class="btn btn-success" onclick="resolveQuestion('${question.QuestionGuid}', 'Accept')">
                    <i class="fas fa-check"></i> Accept
                </button>
                <button class="btn btn-danger" onclick="resolveQuestion('${question.QuestionGuid}', 'Reject')">
                    <i class="fas fa-times"></i> Reject
                </button>`;
                    break;

                case 'AwaitingReview':
                    var pendingFile = question.Files?.find(f => f.ApprovalStatus === 'Pending') ||
                        question.Communications?.flatMap(c => c.Attachments || [])
                            .find(a => a?.ApprovalStatus === 'Pending');

                    if (pendingFile) {
                        actionsHtml = `
                    <button class="btn btn-success" onclick="approveFile('${question.QuestionGuid}', '${pendingFile.Id}')">
                        <i class="fas fa-check"></i> Approve File
                    </button>
                    <button class="btn btn-danger" onclick="rejectFile('${question.QuestionGuid}', '${pendingFile.Id}')">
                        <i class="fas fa-times"></i> Reject File
                    </button>`;
                    }
                    break;

                case 'Compliant':
                case 'NonCompliant':
                    actionsHtml = `
                <button class="btn btn-secondary" onclick="startCommunication('${question.QuestionGuid}')">
                    <i class="fas fa-comment"></i> Add Note
                </button>
                <span class="badge ${getStatusBadgeClass(status)} ml-2">
                    ${getStatusDisplayText(status)}
                </span>`;
                    break;

                default:
                    actionsHtml = `
                <button class="btn btn-primary" onclick="startCommunication('${question.QuestionGuid}')">
                    <i class="fas fa-reply"></i> Add Response
                </button>`;
            }

            $('#conversation-actions').html(actionsHtml);
        }

        // ============================================
        // ByAudit ViewComponent - New Tabs Integration
        // ============================================
        // Global variables for ByAudit tabs
        window.byAuditCurrentPlan = null;
        window.byAuditCurrentChecklistType = null;

        // Chart instances storage
        window.chartInstances = {
            complianceChart: null,
            departmentChart: null,
            trendsChart: null
        };

        // Initialize tabs when ByAudit ViewComponent loads
        // Call this from Default.cshtml: initByAuditTabs(@Model.AuditPlanId, @Model.ChecklistType)
        window.initByAuditTabs = function (auditPlanId, checklistType) {
            window.byAuditCurrentPlan = auditPlanId;
            window.byAuditCurrentChecklistType = checklistType;

            // Set up tab click events
            $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
                var target = $(e.target).attr("href");

                if (target === '#tab_direction-3') {
                    loadConversationTimeline();
                } else if (target === '#tab_direction-4') {
                    loadComplianceMatrix();
                } else if (target === '#tab_direction-5') {
                    loadKanbanData();
                } else if (target === '#tab_direction-6') {
                    loadAuditAnalytics();
                }
            });

            // Set up SignalR event handler for real-time communication updates
            abp.event.on('app.audit.communicationReceived', function (message) {
                // Check if this is a delete notification
                if (message.isDeleted) {
                    // Find and remove the deleted message from UI
                    var $message = $('.message').filter(function () {
                        return $(this).find('.delete-message-btn').data('chat-guid') === message.chatGuid;
                    });

                    if ($message.length > 0) {
                        $message.fadeOut(300, function () {
                            $(this).remove();
                        });
                    }
                } else {
                    // Handle new message - refresh the conversation panel if on conversation tab
                    if ($('#tab_direction-3').hasClass('active') &&
                        message.questionGuid &&
                        message.internalAuditPlanChecklistId === window.byAuditCurrentChecklistId) {
                        // Get current active question
                        var currentQuestionGuid = $('.question-item.active').data('question-guid');
                        if (currentQuestionGuid === message.questionGuid) {
                            loadConversationTimeline(message.questionGuid);
                        }
                    }
                }
            });
        };

        // ============================================
        // Tab 3: Conversation Timeline
        // ============================================
        function loadConversationTimeline(questionGuid) {
            if (!window.byAuditCurrentPlan || !window.byAuditCurrentChecklistType) {
                abp.message.warn('No audit plan selected');
                return;
            }

            abp.ui.setBusy($('#tab_direction-3'));

            $.ajax({
                url: abp.appPath + 'App/InternalAuditSchedules/GetConversationTimeline',
                type: 'POST',
                data: JSON.stringify({
                    AuditPlanId: window.byAuditCurrentPlan,
                    ChecklistType: window.byAuditCurrentChecklistType,
                    ActiveQuestionGuid: questionGuid || null
                }),
                contentType: 'application/json',
                success: function (result) {
                    debugger;
                    renderConversationTimeline(result.result);
                },
                error: function (error) {
                    abp.message.error('Failed to load conversation timeline');
                },
                complete: function () {
                    abp.ui.clearBusy($('#tab_direction-3'));
                }
            });
        }

        function renderConversationTimeline(data) {
            var $checklistPanel = $('#tab_direction-3 .checklist-panel');
            var $conversationPanel = $('#tab_direction-3 .conversation-panel');

            // Reset mentioned users when loading new conversation
            mentionedUsers = [];

            // Store the checklist ID globally for use in replies and SignalR
            if (data.internalAuditPlanChecklistId) {
                window.byAuditCurrentChecklistId = data.internalAuditPlanChecklistId;
            }

            // Store mentionable users for @mention functionality
            if (data.mentionableUsers && data.mentionableUsers.length > 0) {
                mentionableUsers = data.mentionableUsers;
            }

            // Check if there's any data
            if (!data.departments || data.departments.length === 0) {
                $checklistPanel.html('<div class="text-center" style="padding: 40px; color: #999;"><i class="fas fa-inbox fa-3x" style="opacity: 0.3;"></i><p style="margin-top: 10px;">No conversations started</p></div>');
                $conversationPanel.html('<div class="text-center" style="padding: 40px; color: #999;"><i class="fas fa-comments fa-3x" style="opacity: 0.3;"></i><p style="margin-top: 10px;">Select a question to view conversation</p></div>');
                return;
            }

            // Build checklist panel HTML
            var checklistHtml = '';
            $.each(data.departments, function (i, dept) {
                checklistHtml += '<div class="department-section">';
                checklistHtml += '  <div class="dept-header" data-dept-index="' + i + '">';
                checklistHtml += '    <i class="fas fa-chevron-down collapse-icon" style="cursor: pointer; margin-right: 8px;"></i>';
                checklistHtml += '    <span>' + htmlEncode(dept.departmentName) + '</span>';
                checklistHtml += '    <span class="status-badge ' + dept.statusBadge + '">' + dept.pendingCount + ' pending</span>';
                checklistHtml += '  </div>';
                checklistHtml += '  <div class="dept-processes" data-dept-index="' + i + '">';

                $.each(dept.processes, function (j, process) {
                    checklistHtml += '<div class="process-item' + (process.isActive ? ' active' : '') + '" data-dept-index="' + i + '" data-process-index="' + j + '">';
                    checklistHtml += '  <i class="fas fa-chevron-down collapse-icon" style="cursor: pointer; margin-right: 8px;"></i>';
                    checklistHtml += '  <i class="fas fa-folder"></i> ' + htmlEncode(process.processName);
                    checklistHtml += '</div>';
                    checklistHtml += '<div class="process-questions" data-dept-index="' + i + '" data-process-index="' + j + '">';

                    $.each(process.questions, function (k, question) {
                        checklistHtml += '<div class="question-item' + (question.isActive ? ' active' : '') + '" ';
                        checklistHtml += '     data-question-guid="' + question.questionGuid + '">';
                        checklistHtml += '  <div class="status-indicator ' + question.statusClass + '"></div>';
                        checklistHtml += '  ' + htmlEncode(question.questionText);
                        checklistHtml += '</div>';
                    });

                    checklistHtml += '</div>'; // Close process-questions
                });

                checklistHtml += '  </div>'; // Close dept-processes
                checklistHtml += '</div>';
            });

            $checklistPanel.html(checklistHtml);

            // Build conversation panel HTML
            if (data.activeQuestion) {
                var conversationHtml = '';
                conversationHtml += '<div class="conversation-header">';
                conversationHtml += '  <h3>' + htmlEncode(data.activeQuestion.questionText) + '</h3>';
                conversationHtml += '  <div style="display: flex; gap: 15px; margin-top: 10px;">';
                conversationHtml += '    <div class="status-badge ' + data.activeQuestion.statusBadge + '">' + data.activeQuestion.currentStatus + '</div>';
                if (data.activeQuestion.assignedTo) {
                    conversationHtml += '<div><i class="fas fa-user-tie"></i> Assigned to: ' + htmlEncode(data.activeQuestion.assignedTo) + '</div>';
                }
                if (data.activeQuestion.lastUpdated) {
                    conversationHtml += '<div><i class="fas fa-clock"></i> Last updated: ' + formatDate(data.activeQuestion.lastUpdated) + '</div>';
                }
                conversationHtml += '  </div>';
                conversationHtml += '</div>';

                conversationHtml += '<div class="thread chat-style">';
                $.each(data.activeQuestion.messages, function (i, msg) {
                    // Determine if this is the current user's message
                    var isCurrentUser = msg.isCurrentUser || msg.canDelete;
                    var roleClass = msg.senderRole === 'Auditor' ? 'auditor-card' : 'auditee-card';
                    var cardClass = 'chat-message-card ' + roleClass + (isCurrentUser ? ' is-current-user' : '');

                    // Get initials for avatar
                    var initials = msg.senderName ? msg.senderName.split(' ').map(function(n) { return n[0]; }).join('').substring(0, 2).toUpperCase() : '?';

                    conversationHtml += '<div class="' + cardClass + '">';

                    // Avatar with profile picture or initials
                    conversationHtml += '  <div class="chat-avatar">';
                    if (msg.profilePicture) {
                        conversationHtml += '    <img src="' + msg.profilePicture + '" alt="' + htmlEncode(msg.senderName) + '">';
                    } else {
                        conversationHtml += initials;
                    }
                    conversationHtml += '  </div>';

                    // Message content wrapper
                    conversationHtml += '  <div class="chat-message-content">';

                    // User info - name and role
                    conversationHtml += '    <div class="chat-user-info">';
                    conversationHtml += '      <div class="chat-user-name">' + htmlEncode(msg.senderName) + '</div>';
                    var roleLabel = isCurrentUser ? 'You' : msg.senderRole;
                    var roleColorClass = isCurrentUser ? 'role-you' : (msg.senderRole === 'Auditor' ? 'role-auditor' : 'role-auditee');
                    conversationHtml += '      <div class="chat-user-role ' + roleColorClass + '">' + roleLabel + '</div>';
                    conversationHtml += '    </div>';

                    // Message text
                    conversationHtml += '    <div class="chat-message-text">' + htmlEncode(msg.message) + '</div>';

                    // Show attachments if any
                    if (msg.attachments && msg.attachments.length > 0) {
                        conversationHtml += '    <div class="chat-attachments">';
                        $.each(msg.attachments, function (j, att) {
                            conversationHtml += '      <div class="chat-attachment-item" onclick="viewCommunicationFile(\'' + encodeURIComponent(att.filePath) + '\', \'' + htmlEncode(att.fileName) + '\')" title="Click to view/download">';
                            conversationHtml += '        <i class="fas ' + att.fileIcon + '"></i> ' + htmlEncode(att.fileName);
                            conversationHtml += '        <i class="fas fa-external-link-alt" style="font-size: 0.7rem; opacity: 0.6;"></i>';
                            conversationHtml += '      </div>';
                        });
                        conversationHtml += '    </div>';

                        // Show approve/reject buttons ONLY on auditee messages with attachments
                        if (msg.senderRole === 'Auditee' && (msg.canApproveEvidence || msg.canRejectEvidence)) {
                            conversationHtml += '    <div class="chat-message-actions">';

                            if (msg.canApproveEvidence) {
                                conversationHtml += '      <button type="button" class="btn btn-sm btn-success approve-evidence-btn" data-question-guid="' + data.activeQuestion.questionGuid + '" data-chat-guid="' + msg.chatGuid + '">';
                                conversationHtml += '        <i class="fas fa-check"></i> ' + app.localize('AcceptEvidence');
                                conversationHtml += '      </button>';
                            }

                            if (msg.canRejectEvidence) {
                                conversationHtml += '      <button type="button" class="btn btn-sm btn-danger reject-evidence-btn" data-question-guid="' + data.activeQuestion.questionGuid + '" data-chat-guid="' + msg.chatGuid + '">';
                                conversationHtml += '        <i class="fas fa-times"></i> Reject Evidence';
                                conversationHtml += '      </button>';
                            }

                            conversationHtml += '    </div>';
                        }
                    }

                    conversationHtml += '  </div>'; // Close chat-message-content

                    // Date/time on the right
                    conversationHtml += '  <div class="chat-message-time">';
                    conversationHtml += '    ' + msg.timeAgo;
                    // Show delete button only for sender's own messages
                    if (msg.canDelete) {
                        conversationHtml += '    <button type="button" class="chat-delete-btn delete-message-btn" ';
                        conversationHtml += '            data-question-guid="' + data.activeQuestion.questionGuid + '" ';
                        conversationHtml += '            data-chat-guid="' + msg.chatGuid + '" ';
                        conversationHtml += '            title="' + app.localize('DeleteMessage') + '">';
                        conversationHtml += '      <i class="fas fa-trash-alt"></i>';
                        conversationHtml += '    </button>';
                    }
                    conversationHtml += '  </div>';

                    conversationHtml += '</div>'; // Close chat-message-card
                });
                conversationHtml += '</div>'; // Close thread

                // Add fixed reply box at bottom (always visible for both auditor and auditee)
                conversationHtml += '<div class="conversation-reply-section">';
                conversationHtml += '  <div class="selected-files-preview" id="selectedFilesPreview" style="display:none;"></div>';
                conversationHtml += '  <div class="reply-input-wrapper" style="position: relative;">';
                conversationHtml += '    <div id="mentionedUsersBadges" style="display: none; margin-bottom: 8px; padding: 8px; background: #f8f9fa; border-radius: 4px; border: 1px solid #e9ecef;">';
                conversationHtml += '      <div style="display: flex; align-items: center; flex-wrap: wrap; gap: 6px;">';
                conversationHtml += '        <span style="font-size: 0.8rem; color: #6c757d; margin-right: 4px;"><i class="fas fa-at"></i> Mentioning:</span>';
                conversationHtml += '        <div id="mentionBadgesContainer" style="display: flex; flex-wrap: wrap; gap: 6px;"></div>';
                conversationHtml += '        <button type="button" class="btn btn-sm btn-link p-0 ml-2" onclick="clearAllMentions()" style="color: #dc3545; font-size: 0.75rem;">';
                conversationHtml += '          <i class="fas fa-times-circle"></i> Clear All';
                conversationHtml += '        </button>';
                conversationHtml += '      </div>';
                conversationHtml += '    </div>';
                conversationHtml += '    <textarea class="form-control reply-textarea" ';
                conversationHtml += '             id="replyMessageBox" ';
                conversationHtml += '             placeholder="Type your reply here... Use @ to mention multiple users" ';
                conversationHtml += '             rows="3" ';
                conversationHtml += '             data-question-guid="' + data.activeQuestion.questionGuid + '"></textarea>';
                conversationHtml += '    <div id="mentionDropdown" class="mention-dropdown" style="display: none; position: absolute; bottom: 100%; left: 0; right: 0; max-height: 200px; overflow-y: auto; background: white; border: 1px solid #ced4da; border-radius: 4px; box-shadow: 0 -4px 8px rgba(0,0,0,0.1); z-index: 1000;"></div>';
                conversationHtml += '    <div class="reply-actions-bar">';
                conversationHtml += '      <input type="file" id="replyFilesInput" multiple accept=".pdf,.doc,.docx,.xls,.xlsx,.jpg,.jpeg,.png" style="display:none;" />';
                conversationHtml += '      <button type="button" class="btn btn-sm btn-secondary" onclick="$(\'#replyFilesInput\').click()">';
                conversationHtml += '        <i class="fas fa-paperclip"></i> Attach Files';
                conversationHtml += '      </button>';
                conversationHtml += '      <button type="button" class="btn btn-sm btn-primary ml-2 send-reply-btn" data-question-guid="' + data.activeQuestion.questionGuid + '">';
                conversationHtml += '        <i class="fas fa-paper-plane"></i> Send Reply';
                conversationHtml += '      </button>';
                conversationHtml += '    </div>';
                conversationHtml += '  </div>';
                conversationHtml += '</div>';

                $conversationPanel.html(conversationHtml);
            }

            // Add event handlers for interactive elements
            // Make question items clickable with active state management
            $('#tab_direction-3 .question-item').off('click').on('click', function (e) {
                e.stopPropagation();
                // Remove active class from all questions
                $('#tab_direction-3 .question-item').removeClass('active');
                // Add active class to clicked question
                $(this).addClass('active');

                // Load conversation for this question
                var questionGuid = $(this).data('question-guid');
                if (questionGuid) {
                    loadConversationTimeline(questionGuid);
                }
            });

            // Make process items clickable with active state management
            $('#tab_direction-3 .process-item').off('click').on('click', function (e) {
                // Don't trigger if clicking on collapse icon
                if ($(e.target).hasClass('collapse-icon')) {
                    return;
                }
                e.stopPropagation();
                // Remove active class from all processes
                $('#tab_direction-3 .process-item').removeClass('active');
                // Add active class to clicked process
                $(this).addClass('active');
            });

            // Add collapse/expand handlers for department headers
            $('#tab_direction-3 .dept-header .collapse-icon').off('click').on('click', function (e) {
                e.stopPropagation();
                var deptIndex = $(this).closest('.dept-header').data('dept-index');
                var $processes = $('.dept-processes[data-dept-index="' + deptIndex + '"]');
                var $icon = $(this);

                // Toggle collapse/expand
                if ($processes.is(':visible')) {
                    $processes.slideUp(200);
                    $icon.removeClass('fa-chevron-down').addClass('fa-chevron-right');
                } else {
                    $processes.slideDown(200);
                    $icon.removeClass('fa-chevron-right').addClass('fa-chevron-down');
                }
            });

            // Add collapse/expand handlers for process items
            $('#tab_direction-3 .process-item .collapse-icon').off('click').on('click', function (e) {
                e.stopPropagation();
                var deptIndex = $(this).closest('.process-item').data('dept-index');
                var processIndex = $(this).closest('.process-item').data('process-index');
                var $questions = $('.process-questions[data-dept-index="' + deptIndex + '"][data-process-index="' + processIndex + '"]');
                var $icon = $(this);

                // Toggle collapse/expand
                if ($questions.is(':visible')) {
                    $questions.slideUp(200);
                    $icon.removeClass('fa-chevron-down').addClass('fa-chevron-right');
                } else {
                    $questions.slideDown(200);
                    $icon.removeClass('fa-chevron-right').addClass('fa-chevron-down');
                }
            });

            // ============================================
            // In-Page Chat Interface Event Handlers
            // ============================================

            // Handle file selection for reply
            $('#replyFilesInput').off('change').on('change', function () {
                var files = this.files;
                var $preview = $('#selectedFilesPreview');

                if (files && files.length > 0) {
                    var previewHtml = '<div class="selected-files-list"><strong>Selected Files:</strong><ul>';
                    for (var i = 0; i < files.length; i++) {
                        var fileIcon = getFileIcon(files[i].name);
                        previewHtml += '<li><i class="fas ' + fileIcon + '"></i> ' + htmlEncode(files[i].name) + ' (' + formatFileSize(files[i].size) + ')</li>';
                    }
                    previewHtml += '</ul></div>';
                    $preview.html(previewHtml).show();
                } else {
                    $preview.empty().hide();
                }
            });

            // ============================================
            // @ Mention Functionality
            // ============================================
            var mentionSearchText = '';
            var isMentioning = false;

            // Handle @ detection in textarea
            $('#replyMessageBox').off('input.mention').on('input.mention', function () {
                var text = $(this).val();
                var cursorPos = this.selectionStart;
                var textBeforeCursor = text.substring(0, cursorPos);

                // Check if there's an @ symbol with text after it
                var atIndex = textBeforeCursor.lastIndexOf('@');
                if (atIndex !== -1) {
                    // Check if @ is at start or preceded by space
                    if (atIndex === 0 || textBeforeCursor[atIndex - 1] === ' ' || textBeforeCursor[atIndex - 1] === '\n') {
                        var searchText = textBeforeCursor.substring(atIndex + 1);
                        // Only show dropdown if search text doesn't contain space (user is still typing the mention)
                        if (!searchText.includes(' ')) {
                            isMentioning = true;
                            mentionSearchText = searchText.toLowerCase();
                            showMentionDropdown(mentionSearchText);
                            return;
                        }
                    }
                }

                // Hide dropdown if not mentioning
                isMentioning = false;
                $('#mentionDropdown').hide();
            });

            // Handle keyboard navigation in mention dropdown
            $('#replyMessageBox').off('keydown.mention').on('keydown.mention', function (e) {
                if (!isMentioning || !$('#mentionDropdown').is(':visible')) return;

                var $dropdown = $('#mentionDropdown');
                var $items = $dropdown.find('.mention-item');
                var $selected = $dropdown.find('.mention-item.selected');

                if (e.key === 'ArrowDown') {
                    e.preventDefault();
                    if ($selected.length === 0) {
                        $items.first().addClass('selected');
                    } else {
                        $selected.removeClass('selected');
                        var $next = $selected.next('.mention-item');
                        if ($next.length) {
                            $next.addClass('selected');
                        } else {
                            $items.first().addClass('selected');
                        }
                    }
                } else if (e.key === 'ArrowUp') {
                    e.preventDefault();
                    if ($selected.length === 0) {
                        $items.last().addClass('selected');
                    } else {
                        $selected.removeClass('selected');
                        var $prev = $selected.prev('.mention-item');
                        if ($prev.length) {
                            $prev.addClass('selected');
                        } else {
                            $items.last().addClass('selected');
                        }
                    }
                } else if (e.key === 'Enter' && $selected.length > 0) {
                    e.preventDefault();
                    selectMentionUser($selected);
                } else if (e.key === 'Escape') {
                    e.preventDefault();
                    isMentioning = false;
                    $dropdown.hide();
                }
            });

            // Handle click on mention item
            $(document).off('click', '.mention-item').on('click', '.mention-item', function () {
                selectMentionUser($(this));
            });

            // Handle click outside to close dropdown
            $(document).off('click.mentionDropdown').on('click.mentionDropdown', function (e) {
                if (!$(e.target).closest('#mentionDropdown, #replyMessageBox').length) {
                    $('#mentionDropdown').hide();
                    isMentioning = false;
                }
            });

            // Handle Send Reply button click
            $('.send-reply-btn').off('click').on('click', function () {
                var questionGuid = $(this).data('question-guid');
                sendInlineReply(questionGuid);
            });

            // Handle Approve Evidence button click
            $(document).off('click', '.approve-evidence-btn').on('click', '.approve-evidence-btn', function () {
                var questionGuid = $(this).data('question-guid');
                var chatGuid = $(this).data('chat-guid');
                approveEvidence(questionGuid, chatGuid);
            });

            // Handle Reject Evidence button click
            $(document).off('click', '.reject-evidence-btn').on('click', '.reject-evidence-btn', function () {
                var questionGuid = $(this).data('question-guid');
                var chatGuid = $(this).data('chat-guid');
                rejectEvidence(questionGuid, chatGuid);
            });

            // Handle Delete Message button click (sender can delete their own message)
            $(document).off('click', '.delete-message-btn').on('click', '.delete-message-btn', function () {
                var questionGuid = $(this).data('question-guid');
                var chatGuid = $(this).data('chat-guid');
                var $btn = $(this);

                // Confirmation dialog before delete
                abp.message.confirm(
                    app.localize('AreYouSureDeleteMessage'),
                    app.localize('DeleteMessage'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            deleteCommunication(questionGuid, chatGuid, $btn);
                        }
                    }
                );
            });
        }

        // ============================================
        // @ Mention Helper Functions
        // ============================================

        // Show mention dropdown with filtered users
        function showMentionDropdown(searchText) {
            var $dropdown = $('#mentionDropdown');

            if (mentionableUsers.length === 0) {
                $dropdown.html('<div style="padding: 10px; color: #999; text-align: center;">No users available</div>').show();
                return;
            }

            // Filter users based on search text
            var filteredUsers = mentionableUsers.filter(function (user) {
                return user.fullName.toLowerCase().includes(searchText) ||
                    (user.department && user.department.toLowerCase().includes(searchText)) ||
                    user.role.toLowerCase().includes(searchText);
            });

            if (filteredUsers.length === 0) {
                $dropdown.html('<div style="padding: 10px; color: #999; text-align: center;">No matching users</div>').show();
                return;
            }

            // Build dropdown HTML
            var dropdownHtml = '';
            filteredUsers.forEach(function (user, index) {
                var roleClass = user.role === 'Auditor' ? 'badge-primary' : 'badge-success';
                var isFirst = index === 0 ? ' selected' : '';
                dropdownHtml += '<div class="mention-item' + isFirst + '" data-user-id="' + user.userId + '" data-user-name="' + htmlEncode(user.fullName) + '">';
                dropdownHtml += '  <div style="display: flex; align-items: center; padding: 8px 12px; cursor: pointer;">';
                dropdownHtml += '    <i class="fas ' + (user.role === 'Auditor' ? 'fa-user-tie' : 'fa-user') + '" style="margin-right: 10px; color: ' + (user.role === 'Auditor' ? '#007bff' : '#28a745') + ';"></i>';
                dropdownHtml += '    <div style="flex: 1;">';
                dropdownHtml += '      <div style="font-weight: 500;">' + htmlEncode(user.fullName) + '</div>';
                dropdownHtml += '      <div style="font-size: 0.8rem; color: #6c757d;">';
                dropdownHtml += '        <span class="badge ' + roleClass + '" style="font-size: 0.7rem;">' + user.role + '</span>';
                if (user.department) {
                    dropdownHtml += ' · ' + htmlEncode(user.department);
                }
                dropdownHtml += '      </div>';
                dropdownHtml += '    </div>';
                dropdownHtml += '  </div>';
                dropdownHtml += '</div>';
            });

            $dropdown.html(dropdownHtml).show();

            // Add hover effect
            $dropdown.find('.mention-item').off('mouseenter').on('mouseenter', function () {
                $dropdown.find('.mention-item').removeClass('selected');
                $(this).addClass('selected');
            });
        }

        // Select a user from mention dropdown
        function selectMentionUser($item) {
            var userId = $item.data('user-id');
            var userName = $item.data('user-name');

            // Check if user is already mentioned
            var alreadyMentioned = mentionedUsers.some(function(u) { return u.userId === userId; });
            if (alreadyMentioned) {
                abp.notify.warn(userName + ' is already mentioned');
                $('#mentionDropdown').hide();
                $('#replyMessageBox').focus();
                return;
            }

            // Add to mentioned users array
            mentionedUsers.push({ userId: userId, userName: userName });

            // Replace @searchText with @username in textarea
            var $textarea = $('#replyMessageBox');
            var text = $textarea.val();
            var cursorPos = $textarea[0].selectionStart;
            var textBeforeCursor = text.substring(0, cursorPos);
            var textAfterCursor = text.substring(cursorPos);

            // Find the @ position
            var atIndex = textBeforeCursor.lastIndexOf('@');
            if (atIndex !== -1) {
                var newTextBeforeCursor = textBeforeCursor.substring(0, atIndex) + '@' + userName + ' ';
                var newText = newTextBeforeCursor + textAfterCursor;
                $textarea.val(newText);

                // Set cursor position after the inserted name
                var newCursorPos = newTextBeforeCursor.length;
                $textarea[0].setSelectionRange(newCursorPos, newCursorPos);
            }

            // Update badges display
            updateMentionBadges();

            // Hide dropdown
            $('#mentionDropdown').hide();
            isMentioning = false;

            // Focus back on textarea
            $textarea.focus();
        }

        // Update the mention badges display
        function updateMentionBadges() {
            var $container = $('#mentionBadgesContainer');
            var $wrapper = $('#mentionedUsersBadges');

            if (mentionedUsers.length === 0) {
                $wrapper.hide();
                $container.empty();
                return;
            }

            var badgesHtml = '';
            mentionedUsers.forEach(function(user) {
                badgesHtml += '<span class="mention-badge" style="display: inline-flex; align-items: center; padding: 3px 8px; background: #007bff; color: white; border-radius: 12px; font-size: 0.75rem;">';
                badgesHtml += '  <span style="margin-right: 5px;">@' + htmlEncode(user.userName) + '</span>';
                badgesHtml += '  <button type="button" onclick="removeMention(' + user.userId + ')" style="background: none; border: none; color: white; padding: 0; cursor: pointer; font-size: 0.7rem;">';
                badgesHtml += '    <i class="fas fa-times"></i>';
                badgesHtml += '  </button>';
                badgesHtml += '</span>';
            });

            $container.html(badgesHtml);
            $wrapper.show();
        }

        // Remove a single mentioned user
        window.removeMention = function (userId) {
            // Find the user to remove
            var userToRemove = mentionedUsers.find(function(u) { return u.userId === userId; });
            if (!userToRemove) return;

            // Remove from array
            mentionedUsers = mentionedUsers.filter(function(u) { return u.userId !== userId; });

            // Remove @username from textarea
            var $textarea = $('#replyMessageBox');
            var text = $textarea.val();
            var pattern = new RegExp('@' + escapeRegExp(userToRemove.userName) + '\\s?', 'g');
            var cleanedText = text.replace(pattern, '');
            $textarea.val(cleanedText);

            // Update badges display
            updateMentionBadges();

            $textarea.focus();
        };

        // Clear all mentioned users
        window.clearAllMentions = function () {
            // Remove all @username patterns from textarea
            var $textarea = $('#replyMessageBox');
            var text = $textarea.val();

            mentionedUsers.forEach(function(user) {
                var pattern = new RegExp('@' + escapeRegExp(user.userName) + '\\s?', 'g');
                text = text.replace(pattern, '');
            });

            $textarea.val(text);

            // Clear the array
            mentionedUsers = [];

            // Update badges display
            updateMentionBadges();

            $textarea.focus();
        };

        // Helper function to escape special regex characters
        function escapeRegExp(string) {
            return string.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
        }

        // Legacy function for backward compatibility
        window.clearMention = function () {
            window.clearAllMentions();
        };

        // Resolve question with Approve/Reject decision
        window.resolveQuestion = function (questionGuid, resolution, chatGuid) {
            var resolutionText = resolution === 'Compliant' ? 'ACCEPT and mark as COMPLIANT' : 'REJECT and mark as NON-COMPLIANT';

            abp.message.confirm(
                'Are you sure you want to ' + resolutionText + ' this question?',
                'Confirm Resolution',
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.ui.setBusy($('#tab_direction-3'));

                        $.ajax({
                            url: abp.appPath + 'App/InternalAuditSchedules/ResolveQuestion',
                            type: 'POST',
                            data: JSON.stringify({
                                AuditPlanId: window.byAuditCurrentPlan,
                                ChecklistType: window.byAuditCurrentChecklistType,
                                QuestionGuid: questionGuid,
                                Resolution: resolution,
                                ChatGuid: chatGuid
                            }),
                            contentType: 'application/json',
                            success: function (result) {
                                abp.notify.success('Question resolved successfully as ' + resolution);

                                // Refresh conversation timeline to show updated status
                                loadConversationTimeline(questionGuid);

                                // Refresh other tabs
                                if (typeof loadKanbanData === 'function') {
                                    loadKanbanData();
                                }
                                if (typeof loadComplianceMatrix === 'function') {
                                    loadComplianceMatrix();
                                }
                            },
                            error: function (error) {
                                abp.message.error('Failed to resolve question: ' + (error.message || 'Unknown error'));
                            },
                            complete: function () {
                                abp.ui.clearBusy($('#tab_direction-3'));
                            }
                        });
                    }
                }
            );
        };

        // Show reply modal for conversation
        window.showReplyModal = function (questionGuid) {
            // TODO: Implement reply modal
            // This would open a modal with:
            // - Text area for reply message
            // - Optional file upload for additional evidence
            // - Submit button to post reply
            abp.message.info('Reply modal - To be implemented');

            // Placeholder implementation
            abp.message.prompt(
                'Enter your reply',
                'Reply to Question',
                function (input) {
                    if (input && input.trim()) {
                        // TODO: Call backend API to save reply
                        abp.ui.setBusy($('#tab_direction-3'));

                        $.ajax({
                            url: abp.appPath + 'App/InternalAuditSchedules/AddReply',
                            type: 'POST',
                            data: JSON.stringify({
                                AuditPlanId: window.byAuditCurrentPlan,
                                ChecklistType: window.byAuditCurrentChecklistType,
                                QuestionGuid: questionGuid,
                                Message: input.trim()
                            }),
                            contentType: 'application/json',
                            success: function (result) {
                                abp.notify.success('Reply added successfully');
                                loadConversationTimeline(questionGuid);
                            },
                            error: function (error) {
                                abp.message.error('Failed to add reply: ' + (error.message || 'Unknown error'));
                            },
                            complete: function () {
                                abp.ui.clearBusy($('#tab_direction-3'));
                            }
                        });
                    }
                }
            );
        };

        // Show upload evidence modal for auditees
        window.showUploadEvidenceModal = function (questionGuid) {
            // TODO: Implement upload evidence modal
            // This would open a modal with:
            // - File upload component
            // - Optional message/description field
            // - Submit button to upload evidence
            abp.message.info('Upload Evidence modal - To be implemented');

            // For now, redirect to the existing communication modal or show a message
            // The actual implementation would require:
            // 1. A new modal view (_UploadEvidenceModal.cshtml)
            // 2. A controller action to handle the modal
            // 3. Backend API to save the evidence
            // 4. Refresh the conversation timeline after upload
        };

        // Show add follow-up modal for creating follow-up questions/notes
        window.showAddFollowUpModal = function (questionGuid) {
            // Add follow-up question or note to the conversation
            abp.message.prompt(
                'Enter your follow-up question or note',
                'Add Follow-up',
                function (input) {
                    if (input && input.trim()) {
                        abp.ui.setBusy($('#tab_direction-3'));

                        $.ajax({
                            url: abp.appPath + 'App/InternalAuditSchedules/AddFollowUp',
                            type: 'POST',
                            data: JSON.stringify({
                                AuditPlanId: window.byAuditCurrentPlan,
                                ChecklistType: window.byAuditCurrentChecklistType,
                                QuestionGuid: questionGuid,
                                Message: input.trim()
                            }),
                            contentType: 'application/json',
                            success: function (result) {
                                abp.notify.success('Follow-up added successfully');
                                loadConversationTimeline(questionGuid);
                            },
                            error: function (error) {
                                abp.message.error('Failed to add follow-up: ' + (error.message || 'Unknown error'));
                            },
                            complete: function () {
                                abp.ui.clearBusy($('#tab_direction-3'));
                            }
                        });
                    }
                }
            );
        };

        // ============================================
        // In-Page Chat Interface Functions
        // ============================================

        // Send inline reply with optional file attachments
        function sendInlineReply(questionGuid) {
            var message = $('#replyMessageBox').val().trim();
            var files = $('#replyFilesInput')[0].files;

            // Validate input
            if (!message && (!files || files.length === 0)) {
                abp.message.warn('Please enter a message or attach files');
                return;
            }

            // Prepare form data for file upload
            var formData = new FormData();
            formData.append('InternalAuditPlanChecklistId', window.byAuditCurrentChecklistId);
            formData.append('QuestionGuid', questionGuid);
            formData.append('Message', message);

            // Add mentioned user IDs if present (for targeted messages to multiple users)
            if (mentionedUsers.length > 0) {
                mentionedUsers.forEach(function(user, index) {
                    formData.append('ReceiverIds[' + index + ']', user.userId);
                });
            }

            // Add files if any
            if (files && files.length > 0) {
                for (var i = 0; i < files.length; i++) {
                    formData.append('Files', files[i]);
                }
            }

            // Show loading indicator
            abp.ui.setBusy($('.conversation-reply-section'));

            // Send AJAX request
            $.ajax({
                url: abp.appPath + 'App/InternalAuditSchedules/AddCommunication',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                success: function (result) {
                    abp.notify.success('Reply sent successfully');

                    // Clear inputs
                    $('#replyMessageBox').val('');
                    $('#replyFilesInput').val('');
                    $('#selectedFilesPreview').empty().hide();

                    // Clear mentioned users array and badges
                    mentionedUsers = [];
                    updateMentionBadges();

                    // Refresh conversation to show new message
                    loadConversationTimeline(questionGuid);

                    // Scroll to bottom of conversation
                    setTimeout(function () {
                        var $conversationThread = $('.conversation-thread');
                        $conversationThread.scrollTop($conversationThread[0].scrollHeight);
                    }, 300);
                },
                error: function (error) {
                    var errorMsg = error.message || error.responseJSON?.error?.message || 'Unknown error';
                    abp.message.error('Failed to send reply: ' + errorMsg);
                },
                complete: function () {
                    abp.ui.clearBusy($('.conversation-reply-section'));
                }
            });
        }

        // Approve evidence from auditee
        function approveEvidence(questionGuid, chatGuid) {
            abp.message.confirm(
                'Are you sure you want to approve this evidence?',
                'Confirm Approval',
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.ui.setBusy($('#tab_direction-3'));

                        $.ajax({
                            url: abp.appPath + 'App/InternalAuditSchedules/ApproveEvidence',
                            type: 'POST',
                            data: JSON.stringify({
                                InternalAuditPlanChecklistId: window.byAuditCurrentChecklistId,
                                QuestionGuid: questionGuid,
                                ChatGuid: chatGuid
                            }),
                            contentType: 'application/json',
                            success: function (result) {
                                abp.notify.success('Evidence approved successfully');

                                // Refresh conversation to show updated status
                                loadConversationTimeline(questionGuid);

                                // Refresh other tabs
                                if (typeof loadKanbanData === 'function') {
                                    loadKanbanData();
                                }
                                if (typeof loadComplianceMatrix === 'function') {
                                    loadComplianceMatrix();
                                }
                            },
                            error: function (error) {
                                var errorMsg = error.message || error.responseJSON?.error?.message || 'Unknown error';
                                abp.message.error('Failed to approve evidence: ' + errorMsg);
                            },
                            complete: function () {
                                abp.ui.clearBusy($('#tab_direction-3'));
                            }
                        });
                    }
                }
            );
        }

        // Reject evidence from auditee
        function rejectEvidence(questionGuid, chatGuid) {
            abp.message.prompt(
                'Please provide a reason for rejecting this evidence',
                'Reject Evidence',
                function (reason) {
                    if (reason && reason.trim()) {
                        abp.ui.setBusy($('#tab_direction-3'));

                        $.ajax({
                            url: abp.appPath + 'App/InternalAuditSchedules/RejectEvidence',
                            type: 'POST',
                            data: JSON.stringify({
                                InternalAuditPlanChecklistId: window.byAuditCurrentChecklistId,
                                QuestionGuid: questionGuid,
                                ChatGuid: chatGuid,
                                Reason: reason.trim()
                            }),
                            contentType: 'application/json',
                            success: function (result) {
                                abp.notify.success('Evidence rejected successfully');

                                // Refresh conversation to show updated status
                                loadConversationTimeline(questionGuid);

                                // Refresh other tabs
                                if (typeof loadKanbanData === 'function') {
                                    loadKanbanData();
                                }
                                if (typeof loadComplianceMatrix === 'function') {
                                    loadComplianceMatrix();
                                }
                            },
                            error: function (error) {
                                var errorMsg = error.message || error.responseJSON?.error?.message || 'Unknown error';
                                abp.message.error('Failed to reject evidence: ' + errorMsg);
                            },
                            complete: function () {
                                abp.ui.clearBusy($('#tab_direction-3'));
                            }
                        });
                    }
                },
                true // isHtml parameter
            );
        }

        // Delete communication message (soft delete - only sender can delete their own message)
        function deleteCommunication(questionGuid, chatGuid, $btn) {
            abp.ui.setBusy($('#tab_direction-3'));

            $.ajax({
                url: abp.appPath + 'App/InternalAuditSchedules/DeleteCommunication',
                type: 'POST',
                data: JSON.stringify({
                    InternalAuditPlanChecklistId: window.byAuditCurrentChecklistId,
                    QuestionGuid: questionGuid,
                    ChatGuid: chatGuid
                }),
                contentType: 'application/json',
                success: function (result) {
                    abp.notify.success(app.localize('MessageDeleted'));

                    // Remove the message from UI immediately
                    $btn.closest('.message').fadeOut(300, function () {
                        $(this).remove();
                    });
                },
                error: function (error) {
                    var errorMsg = error.message || error.responseJSON?.error?.message || 'Unknown error';
                    abp.message.error(app.localize('FailedToDeleteMessage') + ': ' + errorMsg);
                },
                complete: function () {
                    abp.ui.clearBusy($('#tab_direction-3'));
                }
            });
        }

        // Helper function to get file icon based on extension
        function getFileIcon(filename) {
            var ext = filename.split('.').pop().toLowerCase();
            var iconMap = {
                'pdf': 'fa-file-pdf',
                'doc': 'fa-file-word',
                'docx': 'fa-file-word',
                'xls': 'fa-file-excel',
                'xlsx': 'fa-file-excel',
                'ppt': 'fa-file-powerpoint',
                'pptx': 'fa-file-powerpoint',
                'jpg': 'fa-file-image',
                'jpeg': 'fa-file-image',
                'png': 'fa-file-image',
                'gif': 'fa-file-image',
                'zip': 'fa-file-archive',
                'rar': 'fa-file-archive',
                'txt': 'fa-file-alt',
                'csv': 'fa-file-csv'
            };
            return iconMap[ext] || 'fa-file';
        }

        // Helper function to format file size
        function formatFileSize(bytes) {
            if (bytes === 0) return '0 Bytes';
            var k = 1024;
            var sizes = ['Bytes', 'KB', 'MB', 'GB'];
            var i = Math.floor(Math.log(bytes) / Math.log(k));
            return Math.round(bytes / Math.pow(k, i) * 100) / 100 + ' ' + sizes[i];
        }

        // ============================================
        // SignalR Real-time Audit Communication
        // ============================================

        // Track current active question for SignalR updates
        var currentActiveQuestionGuid = null;
        var currentChecklistId = null;
        var mentionableUsers = []; // Users available for @mention
        var mentionedUsers = []; // Array to store multiple mentioned users [{userId, userName}, ...]

        // Function to render a single message and append to thread (for SignalR real-time updates)
        function appendMessageToThread(message) {
            // Determine if this is the current user's message
            var isCurrentUser = message.isCurrentUser || message.canDelete;
            var roleClass = message.senderRole === 'Auditor' ? 'auditor-card' : 'auditee-card';
            var cardClass = 'chat-message-card signalr-new ' + roleClass + (isCurrentUser ? ' is-current-user' : '');

            // Get initials for avatar
            var initials = message.senderName ? message.senderName.split(' ').map(function(n) { return n[0]; }).join('').substring(0, 2).toUpperCase() : '?';

            var messageHtml = '<div class="' + cardClass + '">';

            // Avatar with profile picture or initials
            messageHtml += '  <div class="chat-avatar">';
            if (message.profilePicture) {
                messageHtml += '    <img src="' + message.profilePicture + '" alt="' + htmlEncode(message.senderName) + '">';
            } else {
                messageHtml += initials;
            }
            messageHtml += '  </div>';

            // Message content wrapper
            messageHtml += '  <div class="chat-message-content">';

            // User info - name and role
            messageHtml += '    <div class="chat-user-info">';
            messageHtml += '      <div class="chat-user-name">' + htmlEncode(message.senderName) + '</div>';
            var roleLabel = isCurrentUser ? 'You' : message.senderRole;
            var roleColorClass = isCurrentUser ? 'role-you' : (message.senderRole === 'Auditor' ? 'role-auditor' : 'role-auditee');
            messageHtml += '      <div class="chat-user-role ' + roleColorClass + '">' + roleLabel + '</div>';
            messageHtml += '    </div>';

            // Message text
            messageHtml += '    <div class="chat-message-text">' + htmlEncode(message.message) + '</div>';

            // Show attachments if any
            if (message.attachments && message.attachments.length > 0) {
                messageHtml += '    <div class="chat-attachments">';
                $.each(message.attachments, function (j, att) {
                    messageHtml += '      <div class="chat-attachment-item" onclick="viewCommunicationFile(\'' + encodeURIComponent(att.filePath) + '\', \'' + htmlEncode(att.fileName) + '\')" title="Click to view/download">';
                    messageHtml += '        <i class="fas ' + att.fileIcon + '"></i> ' + htmlEncode(att.fileName);
                    messageHtml += '        <i class="fas fa-external-link-alt" style="font-size: 0.7rem; opacity: 0.6;"></i>';
                    messageHtml += '      </div>';
                });
                messageHtml += '    </div>';

                // Show approve/reject buttons for Auditee messages with attachments
                if (message.senderRole === 'Auditee' && (message.canApproveEvidence || message.canRejectEvidence)) {
                    messageHtml += '    <div class="chat-message-actions">';

                    if (message.canApproveEvidence) {
                        messageHtml += '      <button type="button" class="btn btn-sm btn-success approve-evidence-btn" data-question-guid="' + message.questionGuid + '" data-chat-guid="' + message.chatGuid + '">';
                        messageHtml += '        <i class="fas fa-check"></i> ' + app.localize('AcceptEvidence');
                        messageHtml += '      </button>';
                    }

                    if (message.canRejectEvidence) {
                        messageHtml += '      <button type="button" class="btn btn-sm btn-danger reject-evidence-btn" data-question-guid="' + message.questionGuid + '" data-chat-guid="' + message.chatGuid + '">';
                        messageHtml += '        <i class="fas fa-times"></i> ' + (app.localize('RejectEvidence') || 'Reject Evidence');
                        messageHtml += '      </button>';
                    }

                    messageHtml += '    </div>';
                }
            }

            messageHtml += '  </div>'; // Close chat-message-content

            // Date/time on the right
            messageHtml += '  <div class="chat-message-time">';
            messageHtml += '    ' + message.timeAgo;
            // Show delete button only for sender's own messages
            if (message.canDelete) {
                messageHtml += '    <button type="button" class="chat-delete-btn delete-message-btn" ';
                messageHtml += '            data-question-guid="' + message.questionGuid + '" ';
                messageHtml += '            data-chat-guid="' + message.chatGuid + '" ';
                messageHtml += '            title="' + app.localize('DeleteMessage') + '">';
                messageHtml += '      <i class="fas fa-trash-alt"></i>';
                messageHtml += '    </button>';
            }
            messageHtml += '  </div>';

            messageHtml += '</div>'; // Close chat-message-card

            return messageHtml;
        }

        // SignalR Event Handler for real-time audit communication
        abp.event.on('app.audit.communicationReceived', function (message) {
            console.log('SignalR: Audit communication received', message);

            // Check if this message is for the currently active question
            if (currentActiveQuestionGuid && message.questionGuid === currentActiveQuestionGuid) {
                // Append the new message to the thread
                var $thread = $('#tab_direction-3 .conversation-panel .thread');
                if ($thread.length > 0) {
                    var messageHtml = appendMessageToThread(message);
                    $thread.append(messageHtml);

                    // Scroll to the new message
                    var $conversationPanel = $('#tab_direction-3 .conversation-panel');
                    $conversationPanel.animate({
                        scrollTop: $conversationPanel[0].scrollHeight
                    }, 300);

                    // Show notification
                    abp.notify.info(message.senderName + ' sent a message', 'New Message');
                }
            } else if (message.internalAuditPlanChecklistId === currentChecklistId) {
                // Message for a different question in the same checklist - show notification
                abp.notify.info(message.senderName + ' sent a message for another question', 'New Message');

                // Update the question list to show unread indicator (optional enhancement)
                var $questionItem = $('#tab_direction-3 .question-item[data-question-guid="' + message.questionGuid + '"]');
                if ($questionItem.length > 0 && !$questionItem.hasClass('active')) {
                    $questionItem.addClass('has-new-message');
                }
            }
        });

        // Track when conversation is loaded
        var originalLoadConversationTimeline = loadConversationTimeline;
        loadConversationTimeline = function (questionGuid, silentRefresh) {
            // Update current active question for SignalR
            currentActiveQuestionGuid = questionGuid;
            currentChecklistId = window.byAuditCurrentChecklistId;

            // Remove new message indicator when viewing
            var $questionItem = $('#tab_direction-3 .question-item[data-question-guid="' + questionGuid + '"]');
            if ($questionItem.length > 0) {
                $questionItem.removeClass('has-new-message');
            }

            // Call original function
            return originalLoadConversationTimeline.apply(this, arguments);
        };

        // Clear active question when leaving the tab
        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            if ($(e.target).attr('href') !== '#tab_direction-3') {
                currentActiveQuestionGuid = null;
            }
        });

        // ============================================
        // Tab 4: Compliance Matrix
        // ============================================
        function loadComplianceMatrix() {
            if (!window.byAuditCurrentPlan || !window.byAuditCurrentChecklistType) {
                abp.message.warn('No audit plan selected');
                return;
            }

            abp.ui.setBusy($('#tab_direction-4'));

            $.ajax({
                url: abp.appPath + 'App/InternalAuditSchedules/GetComplianceMatrix',
                type: 'POST',
                data: JSON.stringify({
                    AuditPlanId: window.byAuditCurrentPlan,
                    ChecklistType: window.byAuditCurrentChecklistType
                }),
                contentType: 'application/json',
                success: function (result) {
                    renderComplianceMatrix(result.result);
                },
                error: function (error) {
                    abp.message.error('Failed to load compliance matrix');
                },
                complete: function () {
                    abp.ui.clearBusy($('#tab_direction-4'));
                }
            });
        }

        function renderComplianceMatrix(data) {
            // Update summary tiles
            $('#tab_direction-4 .tile-questions .tile-number').text(data.summary.totalQuestions);

            // Show different text based on checklist type
            if (data.checklistType === 1) {
                // Clause-based: Show "X sub-clauses"
                $('#tab_direction-4 .tile-questions .tile-subtext').text(data.summary.processCount + ' sub-clause' + (data.summary.processCount !== 1 ? 's' : ''));
            } else {
                // Process-based: Show "X processes"
                $('#tab_direction-4 .tile-questions .tile-subtext').text(data.summary.processCount + ' process' + (data.summary.processCount !== 1 ? 'es' : ''));
            }

            $('#tab_direction-4 .tile-compliant .tile-number').text(data.summary.compliantCount);
            $('#tab_direction-4 .tile-compliant .tile-subtext').text(data.summary.compliantPercent + '% completion');
            $('#tab_direction-4 .tile-noncompliant .tile-number').text(data.summary.nonCompliantCount);
            $('#tab_direction-4 .tile-noncompliant .tile-subtext').text('Requires attention');
            $('#tab_direction-4 .tile-pending .tile-number').text(data.summary.pendingCount);
            $('#tab_direction-4 .tile-pending .tile-subtext').text('Awaiting response');

            // Check if there's any data
            if (!data.rows || data.rows.length === 0) {
                $('#tab_direction-4 .matrix-table tbody').html('<tr><td colspan="8" class="text-center" style="padding: 40px; color: #999;"><i class="fas fa-table fa-3x" style="opacity: 0.3;"></i><p style="margin-top: 10px;">No compliance data available</p></td></tr>');
                return;
            }

            // Build matrix table
            var tableHtml = '';
            $.each(data.rows, function (i, row) {
                tableHtml += '<tr onclick="loadConversationTimeline(\'' + row.questionGuid + '\'); $(\'a[href=&quot;#tab_direction-3&quot;]\').tab(\'show\');" style="cursor: pointer;">';
                tableHtml += '  <td>' + htmlEncode(row.department) + '</td>';
                tableHtml += '  <td>' + htmlEncode(row.process) + '</td>';
                tableHtml += '  <td>' + htmlEncode(row.questionText) + '</td>';
                tableHtml += '  <td class="status-cell"><div class="status-badge ' + row.statusBadge + '">' + row.status + '</div></td>';
                tableHtml += '  <td>' + (row.askedDate || '-') + '</td>';
                tableHtml += '  <td>' + (row.lastResponseDate || '-') + '</td>';
                tableHtml += '  <td>' + (row.evidenceProvided ? '<i class="fas fa-check" style="color: var(--success);"></i> Yes (' + row.evidenceCount + ' files)' : '<i class="fas fa-times" style="color: var(--gray);"></i> No') + '</td>';
                tableHtml += '  <td>' + (row.isResolved ? '<i class="fas fa-check" style="color: var(--success);"></i>' : '<i class="fas fa-times" style="color: var(--gray);"></i>') + '</td>';
                tableHtml += '</tr>';
            });

            $('#tab_direction-4 .matrix-table tbody').html(tableHtml);
        }

        // ============================================
        // Tab 5: Kanban Board
        // ============================================
        function loadKanbanData() {
            if (!window.byAuditCurrentPlan || !window.byAuditCurrentChecklistType) {
                abp.message.warn('No audit plan selected');
                return;
            }

            abp.ui.setBusy($('#tab_direction-5'));

            $.ajax({
                url: abp.appPath + 'App/InternalAuditSchedules/GetKanbanData',
                type: 'POST',
                data: JSON.stringify({
                    AuditPlanId: window.byAuditCurrentPlan,
                    ChecklistType: window.byAuditCurrentChecklistType
                }),
                contentType: 'application/json',
                success: function (result) {
                    renderKanbanBoard(result.result);
                },
                error: function (error) {
                    abp.message.error('Failed to load kanban data');
                },
                complete: function () {
                    abp.ui.clearBusy($('#tab_direction-5'));
                }
            });
        }

        function renderKanbanBoard(data) {
            var $kanbanBoard = $('#tab_direction-5 .kanban-board');
            $kanbanBoard.empty();

            // Check if there's any data
            if (!data.columns || data.columns.length === 0) {
                $kanbanBoard.html('<div class="text-center" style="padding: 80px 40px; color: #999;"><i class="fas fa-columns fa-3x" style="opacity: 0.3;"></i><p style="margin-top: 20px; font-size: 16px;">No data found</p></div>');
                return;
            }

            $.each(data.columns, function (i, column) {
                var columnHtml = '';
                columnHtml += '<div class="kanban-column">';
                columnHtml += '  <div class="column-header">';
                columnHtml += '    <span class="column-title">' + column.columnTitle + '</span>';
                columnHtml += '    <span class="column-count">' + column.cardCount + '</span>';
                columnHtml += '  </div>';
                columnHtml += '  <div class="kanban-cards">';

                // Determine border color based on column type
                var borderColor = 'var(--gray)'; // Default
                if (column.columnId === 'compliant') borderColor = 'var(--success)';
                else if (column.columnId === 'non-compliant') borderColor = 'var(--danger)';
                else if (column.columnId === 'in-discussion') borderColor = 'var(--warning)';

                $.each(column.cards, function (j, card) {
                    columnHtml += '<div class="kanban-card" onclick="loadConversationTimeline(\'' + card.questionGuid + '\'); $(\'a[href=&quot;#tab_direction-3&quot;]\').tab(\'show\');" style="cursor: pointer; border-left-color: ' + borderColor + ';">';
                    columnHtml += '  <div class="card-id">' + card.questionId + ' - ' + htmlEncode(card.department) + '</div>';
                    columnHtml += '  <div class="card-question">' + htmlEncode(card.questionText) + '</div>';
                    columnHtml += '  <div class="card-footer">';
                    columnHtml += '    <div style="font-size: 12px; color: #999;">' + htmlEncode(card.process) + '</div>';
                    columnHtml += '    <div class="card-avatars"></div>';
                    columnHtml += '  </div>';
                    columnHtml += '</div>';
                });

                columnHtml += '  </div>';
                columnHtml += '</div>';

                $kanbanBoard.append(columnHtml);
            });
        }

        // ============================================
        // Tab 6: Analytics & Charts
        // ============================================
        function loadAuditAnalytics() {
            if (!window.byAuditCurrentPlan || !window.byAuditCurrentChecklistType) {
                abp.message.warn('No audit plan selected');
                return;
            }

            abp.ui.setBusy($('#tab_direction-6'));

            $.ajax({
                url: abp.appPath + 'App/InternalAuditSchedules/GetAuditAnalytics',
                type: 'POST',
                data: JSON.stringify({
                    AuditPlanId: window.byAuditCurrentPlan,
                    ChecklistType: window.byAuditCurrentChecklistType
                }),
                contentType: 'application/json',
                success: function (result) {
                    renderAuditAnalytics(result.result);
                },
                error: function (error) {
                    abp.message.error('Failed to load analytics');
                },
                complete: function () {
                    abp.ui.clearBusy($('#tab_direction-6'));
                }
            });
        }

        function renderAuditAnalytics(data) {
            // Check if there's any data
            if (!data || (!data.complianceOverview && !data.metrics) ||
                (data.metrics && data.metrics.length === 0)) {
                $('#tab_direction-6').html('<div class="text-center" style="padding: 80px 40px; color: #999;"><i class="fas fa-chart-bar fa-3x" style="opacity: 0.3;"></i><p style="margin-top: 20px; font-size: 16px;">No analytics data available</p></div>');
                return;
            }

            // Update metric cards
            if (data.metrics && data.metrics.length >= 4) {
                var $metrics = $('#tab_direction-6 .metrics-grid .metric-card');
                $metrics.eq(0).find('.metric-value').text(data.metrics[0].metricValue);
                $metrics.eq(0).find('.metric-trend').html('<span class="' + data.metrics[0].trendClass + '"><i class="fas fa-arrow-up"></i> ' + data.metrics[0].trendText + '</span>');

                $metrics.eq(1).find('.metric-value').text(data.metrics[1].metricValue);
                $metrics.eq(1).find('.metric-trend').html('<span class="' + data.metrics[1].trendClass + '">' + data.metrics[1].trendText + '</span>');

                $metrics.eq(2).find('.metric-value').text(data.metrics[2].metricValue);
                $metrics.eq(2).find('.metric-trend').html('<span class="' + data.metrics[2].trendClass + '"><i class="fas fa-arrow-down"></i> ' + data.metrics[2].trendText + '</span>');

                $metrics.eq(3).find('.metric-value').text(data.metrics[3].metricValue);
                $metrics.eq(3).find('.metric-trend').html('<span class="' + data.metrics[3].trendClass + '"><i class="fas fa-arrow-up"></i> ' + data.metrics[3].trendText + '</span>');
            }

            // Render charts using ApexCharts
            if (typeof ApexCharts !== 'undefined') {
                renderComplianceChart(data.complianceOverview);
                renderDepartmentChart(data.departmentComparison);
                renderTrendsChart(data.conversationTrends);
            } else {
                console.warn('ApexCharts not loaded. Charts will not be rendered.');
            }
        }

        function renderComplianceChart(data) {
            var chartElement = document.querySelector('#complianceChart');
            if (!chartElement) return;

            // Destroy existing chart instance
            if (window.chartInstances.complianceChart) {
                window.chartInstances.complianceChart.destroy();
            }

            var options = {
                series: [data.compliant, data.nonCompliant, data.inDiscussion, data.notStarted],
                chart: {
                    type: 'donut',
                    height: 300,
                    animations: {
                        enabled: true,
                        speed: 800
                    }
                },
                labels: ['Compliant', 'Non-Compliant', 'In Discussion', 'Not Started'],
                colors: ['#27ae60', '#e74c3c', '#f39c12', '#95a5a6'],
                legend: {
                    position: 'bottom',
                    horizontalAlign: 'center',
                    fontSize: '12px'
                },
                plotOptions: {
                    pie: {
                        donut: {
                            size: '65%',
                            labels: {
                                show: true,
                                total: {
                                    show: true,
                                    label: 'Total',
                                    fontSize: '16px',
                                    fontWeight: 'bold'
                                }
                            }
                        }
                    }
                },
                responsive: [{
                    breakpoint: 480,
                    options: {
                        chart: {
                            width: 200,
                            height: 250
                        },
                        legend: {
                            position: 'bottom'
                        }
                    }
                }],
                tooltip: {
                    y: {
                        formatter: function (value) {
                            return value + ' questions';
                        }
                    }
                }
            };

            window.chartInstances.complianceChart = new ApexCharts(chartElement, options);
            window.chartInstances.complianceChart.render();
        }

        function renderDepartmentChart(data) {
            var chartElement = document.querySelector('#departmentChart');
            if (!chartElement) return;

            // Destroy existing chart instance
            if (window.chartInstances.departmentChart) {
                window.chartInstances.departmentChart.destroy();
            }

            var categories = data.map(function (d) { return d.department; });
            var compliantData = data.map(function (d) { return d.compliantCount; });
            var nonCompliantData = data.map(function (d) { return d.nonCompliantCount; });
            var pendingData = data.map(function (d) { return d.pendingCount; });

            var options = {
                series: [
                    { name: 'Compliant', data: compliantData },
                    { name: 'Non-Compliant', data: nonCompliantData },
                    { name: 'Pending', data: pendingData }
                ],
                chart: {
                    type: 'bar',
                    height: 300,
                    stacked: true,
                    toolbar: {
                        show: true,
                        tools: {
                            download: true,
                            selection: true,
                            zoom: true,
                            zoomin: true,
                            zoomout: true,
                            pan: true,
                            reset: true
                        }
                    },
                    animations: {
                        enabled: true,
                        speed: 800
                    }
                },
                colors: ['#27ae60', '#e74c3c', '#f39c12'],
                plotOptions: {
                    bar: {
                        horizontal: false,
                        columnWidth: '70%',
                        borderRadius: 4,
                        dataLabels: {
                            position: 'top'
                        }
                    }
                },
                dataLabels: {
                    enabled: false,
                    offsetY: -20,
                    style: {
                        fontSize: '12px',
                        colors: ["#304758"]
                    }
                },
                stroke: {
                    show: true,
                    width: 2,
                    colors: ['transparent']
                },
                xaxis: {
                    categories: categories,
                    labels: {
                        rotate: -45,
                        style: {
                            fontSize: '12px'
                        }
                    }
                },
                yaxis: {
                    title: {
                        text: 'Number of Questions',
                        style: {
                            fontSize: '14px'
                        }
                    },
                    labels: {
                        formatter: function (val) {
                            return Math.round(val);
                        }
                    }
                },
                fill: {
                    opacity: 0.9
                },
                legend: {
                    position: 'top',
                    horizontalAlign: 'center'
                },
                tooltip: {
                    y: {
                        formatter: function (val) {
                            return val + " questions";
                        }
                    }
                }
            };

            window.chartInstances.departmentChart = new ApexCharts(chartElement, options);
            window.chartInstances.departmentChart.render();
        }

        function renderTrendsChart(data) {
            var chartElement = document.querySelector('#timelineChart');
            if (!chartElement) return;

            // Destroy existing chart instance
            if (window.chartInstances.trendsChart) {
                window.chartInstances.trendsChart.destroy();
            }

            var options = {
                series: [{
                    name: 'Messages',
                    data: data.messageCounts
                }],
                chart: {
                    type: 'area',
                    height: 300,
                    toolbar: {
                        show: true,
                        tools: {
                            download: true,
                            selection: false,
                            zoom: true,
                            zoomin: true,
                            zoomout: true,
                            pan: true,
                            reset: true
                        }
                    },
                    zoom: {
                        enabled: true
                    },
                    animations: {
                        enabled: true,
                        speed: 800
                    }
                },
                colors: ['#341F97'],
                dataLabels: {
                    enabled: false
                },
                stroke: {
                    curve: 'smooth',
                    width: 3
                },
                fill: {
                    type: 'gradient',
                    gradient: {
                        shadeIntensity: 1,
                        opacityFrom: 0.7,
                        opacityTo: 0.2,
                        stops: [0, 90, 100]
                    }
                },
                xaxis: {
                    categories: data.dates,
                    type: 'datetime',
                    labels: {
                        format: 'dd MMM',
                        style: {
                            fontSize: '12px'
                        }
                    }
                },
                yaxis: {
                    title: {
                        text: 'Number of Messages',
                        style: {
                            fontSize: '14px'
                        }
                    },
                    min: 0
                },
                tooltip: {
                    x: {
                        format: 'dd MMM yyyy'
                    }
                },
                markers: {
                    size: 5,
                    hover: {
                        size: 7
                    }
                }
            };

            window.chartInstances.trendsChart = new ApexCharts(chartElement, options);
            window.chartInstances.trendsChart.render();
        }

        // Function to destroy all charts (call when leaving the tab)
        window.destroyAllCharts = function () {
            if (window.chartInstances.complianceChart) {
                window.chartInstances.complianceChart.destroy();
                window.chartInstances.complianceChart = null;
            }
            if (window.chartInstances.departmentChart) {
                window.chartInstances.departmentChart.destroy();
                window.chartInstances.departmentChart = null;
            }
            if (window.chartInstances.trendsChart) {
                window.chartInstances.trendsChart.destroy();
                window.chartInstances.trendsChart = null;
            }
        };

        // ============================================
        // Helper Functions
        // ============================================
        function htmlEncode(value) {
            if (!value) return '';
            return $('<div/>').text(value).html();
        }

        function formatDate(dateString) {
            if (!dateString) return '';
            var date = new Date(dateString);
            return date.toLocaleDateString() + ' ' + date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
        }

        // Contact view toggling (moved from duplicate section)
        $('input[type=radio][name=contactview]').change(function () {
            if (this.value == 'grid') {
                $('#js-contacts .card').removeClassPrefix('mb-').addClass('mb-g');
                $('#js-contacts .col-xl-12').removeClassPrefix('col-xl-').addClass('col-xl-4');
                $('#js-contacts .js-expand-btn').addClass('d-none');
                $('#js-contacts .card-body + .card-body').addClass('show');

            }
            else if (this.value == 'table') {
                $('#js-contacts .card').removeClassPrefix('mb-').addClass('mb-1');
                $('#js-contacts .col-xl-4').removeClassPrefix('col-xl-').addClass('col-xl-12');
                $('#js-contacts .js-expand-btn').removeClass('d-none');
                $('#js-contacts .card-body + .card-body').removeClass('show');
            }
        });

        // Initialize filter (moved from duplicate section)
        initApp.listFilter($('#js-contacts'), $('#js-filter-contacts'));

        // ============================================
        // AUDIT SCHEDULE CALENDAR FUNCTIONALITY
        // ============================================

        var calendarFromDatePicker = null;
        var calendarToDatePicker = null;
        var auditTypesLoaded = false;

        // Initialize calendar tab when shown
        $('#auditScheduleTabLink').on('shown.bs.tab', function () {
            if (!auditTypesLoaded) {
                initializeCalendarTab();
            }
        });

        function initializeCalendarTab() {
            // Initialize Flatpickr date pickers
            var currentYear = new Date().getFullYear();

            calendarFromDatePicker = flatpickr('#calendarFromDate', {
                dateFormat: 'Y-m-d',
                defaultDate: new Date(currentYear, 0, 1), // Jan 1st of current year
                allowInput: true
            });

            calendarToDatePicker = flatpickr('#calendarToDate', {
                dateFormat: 'Y-m-d',
                defaultDate: new Date(currentYear, 11, 31), // Dec 31st of current year
                allowInput: true
            });

            // Load audit types for filter dropdown
            loadAuditTypesForCalendar();

            // Bind load schedule button
            $('#loadScheduleBtn').off('click').on('click', function () {
                loadAuditScheduleCalendar();
            });

            // Bind print button
            $('#printScheduleBtn').off('click').on('click', function () {
                printAuditSchedule();
            });

            // Bind send for approval button
            $('#sendForApprovalBtn').off('click').on('click', function () {
                var auditTypeId = $('#calendarAuditTypeFilter').val();
                var fromDate = $('#calendarFromDate').val();
                var toDate = $('#calendarToDate').val();

                if (!fromDate || !toDate) {
                    abp.notify.warn(app.localize('PleaseSelectDateRange'));
                    return;
                }

                _sendForApprovalModal.open({
                    auditTypeId: auditTypeId || null,
                    fromDate: fromDate,
                    toDate: toDate
                });
            });

            // Disable send for approval button initially (enable when data loads)
            $('#sendForApprovalBtn').prop('disabled', true).addClass('disabled');

            auditTypesLoaded = true;
        }

        // Handle approval sent event
        abp.event.on('app.auditSchedule.approvalSent', function () {
            // Refresh approval history if on that tab
            if ($('#approvalHistoryTabLink').hasClass('active')) {
                loadApprovalHistory();
            }
        });

        function loadAuditTypesForCalendar() {
            $.ajax({
                url: abp.appPath + 'App/InternalAuditSchedules/GetAuditTypesForFilter',
                type: 'GET',
                success: function (response) {
                    if (response.success && response.result) {
                        var $select = $('#calendarAuditTypeFilter');
                        $select.find('option:not(:first)').remove();

                        response.result.data.forEach(function (auditType) {
                            $select.append($('<option>', {
                                value: auditType.id,
                                text: auditType.defaultAuditTypeName
                            }));
                        });
                    }
                },
                error: function (xhr, status, error) {
                    console.error('Failed to load audit types:', error);
                }
            });
        }

        function loadAuditScheduleCalendar() {
            var auditTypeId = $('#calendarAuditTypeFilter').val();
            var fromDate = $('#calendarFromDate').val();
            var toDate = $('#calendarToDate').val();

            if (!fromDate || !toDate) {
                abp.notify.warn(app.localize('PleaseSelectDateRange'));
                return;
            }
            debugger;
            abp.ui.setBusy('#auditCalendarContainer');

            $.ajax({
                url: abp.appPath + 'App/InternalAuditSchedules/GetScheduleCalendarData',
                type: 'GET',
                data: {
                    auditTypeId: auditTypeId || null,
                    fromDate: fromDate,
                    toDate: toDate
                },
                success: function (response) {
                    abp.ui.clearBusy('#auditCalendarContainer');

                    if (response.success && response.result) {
                        var schedules = response.result.data.schedules;
                        renderAuditCalendar(schedules);
                        updateCalendarTitle(fromDate, toDate);

                        // Enable/disable Send For Approval button based on data availability
                        if (schedules && schedules.length > 0) {
                            $('#sendForApprovalBtn').prop('disabled', false).removeClass('disabled');
                        } else {
                            $('#sendForApprovalBtn').prop('disabled', true).addClass('disabled');
                        }
                    } else {
                        abp.notify.error(response.message || 'Failed to load schedule data');
                        $('#sendForApprovalBtn').prop('disabled', true).addClass('disabled');
                    }
                },
                error: function (xhr, status, error) {
                    abp.ui.clearBusy('#auditCalendarContainer');
                    abp.notify.error('Failed to load schedule: ' + error);
                    $('#sendForApprovalBtn').prop('disabled', true).addClass('disabled');
                }
            });
        }

        function renderAuditCalendar(schedules) {
            var $container = $('#auditCalendarContainer');
            $container.empty();

            if (!schedules || schedules.length === 0) {
                $container.html(
                    '<div class="audit-empty-state">' +
                    '<i class="fas fa-calendar-times"></i>' +
                    '<h5>' + app.localize('NoAuditsFound') + '</h5>' +
                    '<p>' + app.localize('NoAuditsScheduledForSelectedCriteria') + '</p>' +
                    '</div>'
                );
                return;
            }

            // Group schedules by month
            var groupedByMonth = {};
            schedules.forEach(function (schedule) {
                var date = new Date(schedule.startDate);
                var monthYear = getMonthYearKey(date);

                if (!groupedByMonth[monthYear]) {
                    groupedByMonth[monthYear] = {
                        label: getMonthYearLabel(date),
                        sortKey: date.getFullYear() * 100 + date.getMonth(),
                        schedules: []
                    };
                }
                groupedByMonth[monthYear].schedules.push(schedule);
            });

            // Sort months chronologically
            var sortedMonths = Object.keys(groupedByMonth).sort(function (a, b) {
                return groupedByMonth[a].sortKey - groupedByMonth[b].sortKey;
            });

            // Render month cards
            sortedMonths.forEach(function (monthKey) {
                var monthData = groupedByMonth[monthKey];
                var $monthCard = createMonthCard(monthData.label, monthData.schedules);
                $container.append($monthCard);
            });
        }

        function createMonthCard(monthLabel, schedules) {
            var $card = $('<div class="audit-month-card"></div>');

            // Month header
            var $header = $('<div class="audit-month-header">' +
                '<span>' + monthLabel + '</span>' +
                '<span class="audit-count-badge">' + schedules.length + ' ' + (schedules.length === 1 ? 'audit' : 'audits') + '</span>' +
                '</div>');
            $card.append($header);

            // Audit list container
            var $list = $('<div class="audit-list-container"></div>');

            // Sort schedules by start date within the month
            schedules.sort(function (a, b) {
                return new Date(a.startDate) - new Date(b.startDate);
            });

            schedules.forEach(function (schedule) {
                var $auditItem = createAuditItem(schedule);
                $list.append($auditItem);
            });

            $card.append($list);
            return $card;
        }

        function createAuditItem(schedule) {
            var statusClass = getStatusClass(schedule.status);
            var statusBadgeClass = getStatusBadgeClass(schedule.status);

            var $item = $('<div class="audit-item-card ' + statusClass + '"></div>');

            // Audit ID
            $item.append('<div class="audit-item-id">' + (schedule.autoCode || 'N/A') + '</div>');

            // Status badge
            $item.append('<div class="audit-status-badge ' + statusBadgeClass + '">' + (schedule.statusName || 'Unknown') + '</div>');

            // Audit Dates
            var dateRange = formatDateRange(schedule.startDate, schedule.endDate);
            $item.append(createFieldRow(app.localize('AuditDates'), dateRange));

            // Audit Scope (Departments)
            var scope = schedule.auditScope || '-';
            if (scope.length > 100) {
                scope = scope.substring(0, 100) + '...';
            }
            $item.append(createFieldRow(app.localize('AuditScope'), scope));

            // Audit Criteria
            var criteria = schedule.auditCriteria || '-';
            if (criteria.length > 100) {
                criteria = criteria.substring(0, 100) + '...';
            }
            $item.append(createFieldRow(app.localize('AuditCriteria'), criteria));

            // Audit Team
            var $teamField = $('<div class="audit-field-row"></div>');
            $teamField.append('<span class="audit-field-label">' + app.localize('AuditTeam') + ':</span>');

            var $teamValue = $('<div class="audit-field-value"></div>');
            if (schedule.auditTeam && schedule.auditTeam.length > 0) {
                var $teamMembers = $('<div class="audit-team-members"></div>');
                schedule.auditTeam.forEach(function (member) {
                    $teamMembers.append(
                        '<div class="audit-team-member">' +
                        '<div class="member-avatar">' + (member.initials || '?') + '</div>' +
                        '<span>' + (member.name || 'Unknown') + '</span>' +
                        '</div>'
                    );
                });
                $teamValue.append($teamMembers);
            } else {
                $teamValue.append('<span class="not-assigned-tag">' + app.localize('NotYetAssigned') + '</span>');
            }
            $teamField.append($teamValue);
            $item.append($teamField);

            return $item;
        }

        function createFieldRow(label, value) {
            return '<div class="audit-field-row">' +
                '<span class="audit-field-label">' + label + ':</span>' +
                '<span class="audit-field-value">' + value + '</span>' +
                '</div>';
        }

        // Status: 1=New, 2=InPlanning, 3=PlannedNotified, 4=Cancelled, 5=InProgress, 6=Completed, 7+=Reported
        function getStatusClass(status) {
            switch (status) {
                case 6: return 'completed';       // Completed - Green
                case 7: return 'completed';       // Reported - Green
                case 5: return 'inprogress';      // InProgress - Orange
                case 3: return 'inprogress';      // PlannedNotified - Orange
                case 4: return 'cancelled';       // Cancelled - Red
                case 1:                           // New - Blue
                case 2:                           // InPlanning - Blue
                default: return 'planning';
            }
        }

        function getStatusBadgeClass(status) {
            switch (status) {
                case 6: return 'status-completed';       // Completed - Green
                case 7: return 'status-completed';       // Reported - Green
                case 5: return 'status-inprogress';      // InProgress - Orange
                case 3: return 'status-inprogress';      // PlannedNotified - Orange
                case 4: return 'status-cancelled';       // Cancelled - Red
                case 1:                                   // New - Blue
                case 2:                                   // InPlanning - Blue
                default: return 'status-planning';
            }
        }

        function getMonthYearKey(date) {
            return date.getFullYear() + '-' + String(date.getMonth() + 1).padStart(2, '0');
        }

        function getMonthYearLabel(date) {
            var monthNames = ['January', 'February', 'March', 'April', 'May', 'June',
                'July', 'August', 'September', 'October', 'November', 'December'];
            return monthNames[date.getMonth()] + ' ' + date.getFullYear();
        }

        function formatDateRange(startDate, endDate) {
            var start = new Date(startDate);
            var end = new Date(endDate);

            var options = { year: 'numeric', month: 'short', day: 'numeric' };
            var startStr = start.toLocaleDateString(undefined, options);
            var endStr = end.toLocaleDateString(undefined, options);

            return startStr + ' - ' + endStr;
        }

        function updateCalendarTitle(fromDate, toDate) {
            var from = new Date(fromDate);
            var to = new Date(toDate);
            var options = { year: 'numeric', month: 'long' };

            var fromStr = from.toLocaleDateString(undefined, options);
            var toStr = to.toLocaleDateString(undefined, options);

            $('#calendarTitle').html('<i class="fas fa-calendar-check mr-2"></i>' + app.localize('AuditScheduleFor') + ' ' + fromStr + ' ' + app.localize('To').toLowerCase() + ' ' + toStr);
        }

        function printAuditSchedule() {
            var printContents = document.getElementById('auditCalendarContainer').innerHTML;
            var originalContents = document.body.innerHTML;

            // Create print-friendly content
            var printWindow = window.open('', '_blank');
            printWindow.document.write('<html><head><title>' + app.localize('AuditSchedule') + '</title>');
            printWindow.document.write('<style>');
            printWindow.document.write('body { font-family: Arial, sans-serif; padding: 20px; }');
            printWindow.document.write('.audit-calendar-container { display: block; }');
            printWindow.document.write('.audit-month-card { border: 1px solid #ddd; margin-bottom: 20px; page-break-inside: avoid; }');
            printWindow.document.write('.audit-month-header { background: #341F97; color: white; padding: 15px; font-size: 16px; font-weight: bold; }');
            printWindow.document.write('.audit-count-badge { background: rgba(255,255,255,0.2); padding: 4px 10px; border-radius: 15px; font-size: 12px; float: right; }');
            printWindow.document.write('.audit-list-container { padding: 15px; }');
            printWindow.document.write('.audit-item-card { border-left: 4px solid #3B82F6; padding: 12px; margin-bottom: 12px; background: #f8f9ff; page-break-inside: avoid; position: relative; }');
            printWindow.document.write('.audit-item-card.completed { border-left-color: #10B981; }');
            printWindow.document.write('.audit-item-card.inprogress { border-left-color: #F59E0B; }');
            printWindow.document.write('.audit-item-id { font-weight: bold; font-size: 14px; margin-bottom: 10px; padding-bottom: 8px; border-bottom: 1px dashed #ddd; }');
            printWindow.document.write('.audit-field-row { margin-bottom: 6px; }');
            printWindow.document.write('.audit-field-label { font-weight: bold; display: inline-block; min-width: 90px; }');
            printWindow.document.write('.audit-status-badge { position: absolute; top: 12px; right: 12px; padding: 3px 8px; border-radius: 10px; font-size: 10px; }');
            printWindow.document.write('.status-completed { background: #d1fae5; color: #059669; }');
            printWindow.document.write('.status-inprogress { background: #fef3c7; color: #d97706; }');
            printWindow.document.write('.status-planning { background: #dbeafe; color: #2563eb; }');
            printWindow.document.write('.audit-team-members { margin-top: 5px; }');
            printWindow.document.write('.audit-team-member { display: inline-block; margin-right: 8px; padding: 2px 6px; border: 1px solid #ddd; border-radius: 10px; font-size: 11px; }');
            printWindow.document.write('.member-avatar { display: none; }');
            printWindow.document.write('.not-assigned-tag { color: #888; font-style: italic; }');
            printWindow.document.write('.audit-empty-state { display: none; }');
            printWindow.document.write('</style>');
            printWindow.document.write('</head><body>');
            printWindow.document.write('<h2 style="color: #341F97; margin-bottom: 20px;">' + $('#calendarTitle').text() + '</h2>');
            printWindow.document.write(printContents);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            printWindow.print();
        }

        // ============================================
        // APPROVAL HISTORY FUNCTIONALITY
        // ============================================

        var approvalHistoryLoaded = false;
        var approvalHistoryTable = null;

        // Initialize approval history tab when shown
        $('#approvalHistoryTabLink').on('shown.bs.tab', function () {
            if (!approvalHistoryLoaded) {
                initializeApprovalHistoryTab();
            }
        });

        function initializeApprovalHistoryTab() {
            // Initialize DataTable for Approval History
            approvalHistoryTable = $('#ApprovalHistoryTable').DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                bFilter: false,
                listAction: {
                    ajaxFunction: _internalAuditSchedulesService.getApprovalHistory,
                    inputFilter: function () {
                        return {
                            filter: $('#approvalHistoryFilter').val()
                        };
                    }
                },
                columns: [
                    {
                        data: 'fileName',
                        render: function (data, type, row) {
                            return '<i class="fal fa-file-pdf text-danger mr-2"></i>' + data;
                        }
                    },
                    { data: 'creatorUserName' },
                    {
                        data: 'creationTime',
                        render: function (data) {
                            if (!data) return '-';
                            return moment(data).format('MMM DD, YYYY HH:mm');
                        }
                    },
                    {
                        data: 'resolutionStatus',
                        render: function (data, type, row) {
                            var statusClass = '';
                            var statusText = row.resolutionStatusName || 'Unknown';
                            switch (data) {
                                case 1: statusClass = 'badge-warning'; break; // Pending
                                case 2: statusClass = 'badge-success'; break; // Approved
                                case 3: statusClass = 'badge-danger'; break;  // Rejected
                                case 4: statusClass = 'badge-secondary'; break; // Draft
                                case 5: statusClass = 'badge-dark'; break;    // Obsolete
                                default: statusClass = 'badge-info';
                            }
                            return '<span class="badge ' + statusClass + '">' + statusText + '</span>';
                        }
                    },
                    {
                        data: 'approvalDate',
                        render: function (data) {
                            if (!data) return '-';
                            return moment(data).format('MMM DD, YYYY HH:mm');
                        }
                    },
                    {
                        data: null,
                        orderable: false,
                        render: function (data, type, row) {
                            var viewBtn = '<a href="' + row.filePath + '" target="_blank" class="btn btn-sm btn-outline-primary mr-1" title="' + app.localize('View') + '">' +
                                '<i class="fal fa-eye"></i></a>';
                            var downloadBtn = '<a href="' + row.filePath + '" download="' + row.fileName + '" class="btn btn-sm btn-outline-success" title="' + app.localize('Download') + '">' +
                                '<i class="fal fa-download"></i></a>';
                            return viewBtn + downloadBtn;
                        }
                    }
                ],
                order: [[2, 'desc']] // Order by creation date desc
            });

            // Bind search button
            $('#searchApprovalHistoryBtn').off('click').on('click', function () {
                approvalHistoryTable.ajax.reload();
            });

            // Bind enter key in search input
            $('#approvalHistoryFilter').off('keypress').on('keypress', function (e) {
                if (e.which === 13) {
                    approvalHistoryTable.ajax.reload();
                }
            });

            approvalHistoryLoaded = true;
        }

        function loadApprovalHistory() {
            if (approvalHistoryTable) {
                approvalHistoryTable.ajax.reload();
            }
        }

        // END OF CODE
    });
})();

// ============================================
// Global function for viewing/downloading communication files
// This must be global because it's called from onclick handlers
// ============================================
function viewCommunicationFile(encodedFilePath, fileName) {
    var filePath = decodeURIComponent(encodedFilePath);

    // Show loading indicator
    abp.ui.setBusy();

    // Get the file URL from the server
    $.ajax({
        url: abp.appPath + 'App/InternalAuditSchedules/GetCommunicationFileUrl',
        type: 'GET',
        data: { filePath: filePath },
        success: function (result) {
            abp.ui.clearBusy();

            if (result && result.result.url) {
                // Determine file extension to decide how to open
                var ext = fileName.split('.').pop().toLowerCase();
                var viewableExtensions = ['pdf', 'png', 'jpg', 'jpeg', 'gif', 'bmp', 'webp', 'txt'];

                if (viewableExtensions.indexOf(ext) !== -1) {
                    // Open viewable files in new tab
                    window.open(result.result.url, '_blank');
                } else {
                    // Download other file types
                    var link = document.createElement('a');
                    link.href = result.result.url;
                    link.download = fileName;
                    document.body.appendChild(link);
                    link.click();
                    document.body.removeChild(link);
                }
            } else {
                abp.notify.error('Could not get file URL', 'Error');
            }
        },
        error: function (xhr, status, error) {
            abp.ui.clearBusy();
            abp.notify.error('Failed to get file: ' + error, 'Error');
        }
    });
}

// Dashboard Analytics Charts - 3 Card Layout
$(document).ready(function () {
    // Fetch dashboard stats via AJAX
    $.ajax({
        url: abp.appPath + 'App/InternalAuditSchedules/GetDashboardStats',
        type: 'GET',
        success: function (response) {
            if (response.success) {
                var data = response.result.data;

                // Update stat values
                $('#majorCount').text(data.major);
                $('#minorCount').text(data.minor);
                $('#activeCount').text(data.active);
                $('#completedCount').text(data.completed);
                $('#financialCount').text(data.financial);
                $('#operationalCount').text(data.operational);

                // Show stats
                $('#ncStats, #statusStats, #typesStats').show();

                // Initialize Non-Conformities Donut Chart
                var ncOptions = {
                    series: [data.major, data.minor],
                    chart: {
                        type: 'donut',
                        height: 120
                    },
                    labels: ['Major', 'Minor'],
                    colors: ['#dc3545', '#ffc107'],
                    legend: {
                        show: true,
                        position: 'bottom'
                    },
                    dataLabels: {
                        enabled: false
                    },
                    plotOptions: {
                        pie: {
                            donut: {
                                size: '65%'
                            }
                        }
                    },
                    tooltip: {
                        y: {
                            formatter: function (val) {
                                return val + ' NCs';
                            }
                        }
                    }
                };
                $('#ncChart').empty();
                var ncChart = new ApexCharts(document.querySelector("#ncChart"), ncOptions);
                ncChart.render();

                // Initialize Audit Status Pie Chart
                var statusOptions = {
                    series: [data.active, data.completed],
                    chart: {
                        type: 'pie',
                        height: 120
                    },
                    labels: ['Active', 'Completed'],
                    colors: ['#341F97', '#28a745'],
                    legend: {
                        show: true,
                        position: 'bottom'
                    },
                    dataLabels: {
                        enabled: false
                    },
                    tooltip: {
                        y: {
                            formatter: function (val) {
                                return val + ' Audits';
                            }
                        }
                    }
                };
                $('#statusChart').empty();
                var statusChart = new ApexCharts(document.querySelector("#statusChart"), statusOptions);
                statusChart.render();

                // Initialize Audit Types Bar Chart
                var typesOptions = {
                    series: [{
                        name: 'Count',
                        data: [data.financial, data.operational]
                    }],
                    chart: {
                        type: 'bar',
                        height: 120,
                        toolbar: {
                            show: false
                        }
                    },
                    plotOptions: {
                        bar: {
                            horizontal: false,
                            columnWidth: '50%',
                            borderRadius: 4
                        }
                    },
                    dataLabels: {
                        enabled: true,
                        style: {
                            fontSize: '12px',
                            colors: ['#fff']
                        }
                    },
                    xaxis: {
                        categories: ['Financial', 'Operational'],
                        labels: {
                            show: true
                        }
                    },
                    colors: ['#341F97'],
                    yaxis: {
                        show: true
                    },
                    grid: {
                        show: false
                    },
                    tooltip: {
                        y: {
                            formatter: function (val) {
                                return val + ' Audits';
                            }
                        }
                    }
                };
                $('#typesChart').empty();
                var typesChart = new ApexCharts(document.querySelector("#typesChart"), typesOptions);
                typesChart.render();

            } else {
                abp.notify.error('Failed to load dashboard statistics');
                console.error('Dashboard stats error:', response.message);
            }
        },
        error: function (xhr, status, error) {
            abp.notify.error('Failed to load dashboard statistics');
            console.error('AJAX error:', error);
            $('#ncChart, #statusChart, #typesChart').html('<p class="text-danger">Failed to load data</p>');
        }
    });
});