(function () {
    $(function () {

        var _$internalAuditSchedulesTable = $('#InternalAuditSchedulesTable');
        var _$InternalAuditSchedulesReportTable = $('#InternalAuditSchedulesReportTable');

        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;
        var _internalAuditPlansService = abp.services.app.internalAuditPlans;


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
                        //    minDateFilter: getDateFilter($('#MinDateFilterId')),
                        //    maxDateFilter: getDateFilter($('#MaxDateFilterId')),
                        organizationNameFilter: $('#OrganizationNameFilterId').val(),
                        minSupplierIdFilter: $('#MinSupplierIdFilterId').val(),
                        maxSupplierIdFilter: $('#MaxSupplierIdFilterId').val()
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
                                text: app.localize("Edit"),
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
                                text: app.localize('ViewPlan'),
                                visible: function (data) {
                                    if (data.record.internalAuditSchedule.status == 4 || data.record.internalAuditSchedule.auditTypeId == 5 || data.record.internalAuditSchedule.auditTypeId == 6)
                                        return false;
                                    else {
                                        return true;
                                    }

                                },
                                action: function (data) {
                                    debugger
                                    var Id = data.record.internalAuditPlan.id;
                                    // var IsCompleted = data.record.managementReview.isCompleted;
                                    if (Id != "")
                                        //   _ViewPlanModal.open({ id: Id});
                                        window.open("/App/InternalAuditPlans/AuditPlanReport/" + Id, '_blank');


                                },
                                iconStyle: "fas fa-file-search pr-2"

                            },
                            //{
                            //    text: app.localize('SendAuditPlan'),
                            //    visible: function (data) {
                            //        if (data.record.internalAuditSchedule.status == 4 || data.record.internalAuditSchedule.auditTypeId == 5 || data.record.internalAuditSchedule.auditTypeId == 6)
                            //            return false;
                            //        else {
                            //            return true;
                            //        }

                            //    },
                            //    action: function (data) {
                            //        debugger
                            //        var Id = data.record.internalAuditPlan.id;

                            //        abp.ui.setBusy();
                            //        _internalAuditPlansService.sendAndNotify({
                            //            id: Id
                            //        }).done(function (data) {
                            //            abp.notify.success(app.localize('NotificationHasBeenSent'));

                            //        }).always(function () {
                            //            abp.ui.clearBusy();
                            //        });
                            //    },
                            //    iconStyle: "fas fa-paper-plane pr-2"

                            //},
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
                    //                                '<a class="dropdown-item checklistProcess" href="#" id="' + (data.internalAuditPlan == null ? "" : data.internalAuditPlan.id) + '" data-id="' + data.internalAuditSchedule.id + '" >' + app.localize("ByProcess") + ' <i class="btn btn-outline-danger btn-xs btn-icon waves-effect waves-themed fal fa-times ml-5"></i></a>'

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
                    render: function (date) {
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
                            return '<h4> <span class="badge  border-info text-info">' + app.localize("New") + '</span></h4>'
                        }
                        else if (full.internalAuditSchedule.status == 2) {
                            return '<h4> <span class="badge  border-primary text-primary">' + app.localize("InPlanning") + '</span></h4>'
                        }
                        else if (full.internalAuditSchedule.status == 3) {
                            return '<h4> <span class="badge  border-secondary text-secondary">' + app.localize("PlannedNotified") + '</span></h4>'
                        }
                        else if (full.internalAuditSchedule.status == 4) {
                            return '<h4> <span class="badge  border-danger text-danger">' + app.localize("Cancelled") + '</span></h4>(' + full.internalAuditSchedule.cancelReason + ')'
                        }
                        else if (full.internalAuditSchedule.status == 5) {
                            return '<h4> <span class="badge  border-warning text-warning">' + app.localize("InProgress") + '</span></h4>'
                        } else if (full.internalAuditSchedule.status == 6) {
                            return '<h4> <span class="badge  border-success text-success">' + app.localize("Completed") + '</span></h4>'
                        }
                        else {
                            return '<h4> <span class="badge  border-success text-success">' + app.localize("Reported") + '</span></h4>'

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
            if (target == "#js_pill_border_icon-2") {
                abp.ui.setBusy();

                $.ajax({
                    url: abp.appPath + "App/InternalAuditSchedules/GetStatsVC",
                    type: 'POST',
                    datatype: 'html',
                    //data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
                    success: function (data) {
                        abp.ui.clearBusy();

                        $("#js_pill_border_icon-2").html("");
                        $("#js_pill_border_icon-2").html(data);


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
            abp.modal.open({
                viewUrl: abp.appPath + 'Audit/StartCommunicationModal?questionGuid=' + questionGuid,
                modalClass: 'modal-lg'
            }).done(function () {
                refreshQuestion(questionGuid);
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
                    allQuestions[index] = result;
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
    });
})();
$(document).ready(function () {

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

    //initialize filter
    initApp.listFilter($('#js-contacts'), $('#js-filter-contacts'));




});
