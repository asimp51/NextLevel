(function () {
    $(function () {

        var _$internalAuditSchedulesTable = $('#InternalAuditSchedulesTable');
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


        var _createChecklistModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/ChecklistDetails/GetAuditPlanChecklistModel",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/ChecklistDetails/_GetAuditPlanChecklistModel.js",
            modalClass: "SelectAuditPlanChecklist"
        });
        abp.event.on('app.RegenerateReport', function (data) {
            debugger;
            _createReportModal.close()
            _createReportModal.open({ auditPlanid: data.auditPlanid, Ischart: data.Ischart, Type: data.Type, IsReport: data.IsReport });
        });
        var _createReportModal1 = new app.RightModalManager({
            viewUrl: abp.appPath + "App/InternalAuditSchedules/GetReport",
            //  scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InernalAuditSchedule/_GetAuditPlanChecklistModel.js",
            modalClass: "GetAuditCharts"
        });
        var _createReportModal = new app.XLModalManager({
            viewUrl: abp.appPath + "App/InternalAuditSchedules/GetReport",
            //  scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InernalAuditSchedule/_GetAuditPlanChecklistModel.js",
            modalClass: "GetAuditReport"
        });




        $('.checklistClause').click(function () {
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
            deleteInternalAuditPlan(id)
        });

        function deleteInternalAuditPlan(internalAuditPlan) {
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
                    debugger;
                    if (!reason) {
                        return swal(app.localize('GiveTheReason'));
                    }
                    else {
                        _internalAuditSchedulesService.createOrEdit({
                            id: internalAuditPlan,
                            cancelReason: reason
                        }).done(function () {
                            //  getInternalAuditPlans(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                            window.location = "/App/InternalAuditSchedules";

                        });
                    }
                    //  fetch(`https://itunes.apple.com/search?term=${name}&entity=movie`);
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
