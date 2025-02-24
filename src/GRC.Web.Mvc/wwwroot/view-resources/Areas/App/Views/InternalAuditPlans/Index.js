(function () {
    $(function () {

        var _$internalAuditPlansTable = $('#InternalAuditPlansTable');
        var _internalAuditPlansService = abp.services.app.internalAuditPlans;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditPlans.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditPlans.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditPlans.Delete')
        };




        var _createModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/ChecklistDetails/GetAuditPlanChecklistModel",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/ChecklistDetails/_GetAuditPlanChecklistModel.js",
            modalClass: "SelectAuditPlanChecklist"
        });
        var _sendEmailModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditPlans/SendEmail',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviews/MinutesView.js',
            modalClass: 'SendEmailModal'
        });
        abp.event.on('app.SendEmail', function () {
            debugger
            _sendEmailModal.open();
        });
        $('.checklist').click(function () {
            debugger;
            var id = $(this)[0].id;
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
                    //contentType: "application/json; charset=utf-8",
                    data: {
                        "auditTypeId": id
                    },
                    success: function (data) {
                        debugger;
                        abp.ui.clearBusy()
                        if (data.result != null) {
                            window.location = "/App/InternalAuditPlans/InternalAuditPlanChecklist/?auditPlanId=" + data.result.internalAuditPlanId + "&checklistId=" + data.result.checklistId;

                        }
                        else {
                            _createModal.open({ auditPlanid: id });

                        }
                        // Dual Listbox

                    }
                    //});



                });

            }

        });


        //var uppy = Uppy.Core()
        //    .use(Uppy.Dashboard, {
        //        inline: true,
        //        target: '#drag-drop-area'
        //    })
        //    .use(Uppy.Tus, { endpoint: 'https://master.tus.io/files/' })

        //uppy.on('complete', (result) => {
        //    console.log('Upload complete! We’ve uploaded these files:', result.successful)
        //})
        //Kineto.create('.carousel', {

        //    // navigation arrows
        //    arrows: true,
        //    arrowsInto: null,
        //    arrowTemplate: null,

        //    // slide counter
        //    count: true,
        //    countInto: null,
        //    countTemplate: '<em class="current">{{current}}</em> / {{total}}',

        //    // pagination bullets
        //    pagination: true,
        //    paginationInto: null,
        //    paginationTemplate: '{{index}}',

        //});
        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$internalAuditPlansTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalAuditPlansService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#InternalAuditPlansTableFilter').val(),
                        minInternalAuditScheduleIdFilter: $('#MinInternalAuditScheduleIdFilterId').val(),
                        maxInternalAuditScheduleIdFilter: $('#MaxInternalAuditScheduleIdFilterId').val(),
                        minStartDateFilter: getDateFilter($('#MinStartDateFilterId')),
                        maxStartDateFilter: getDateFilter($('#MaxStartDateFilterId')),
                        minEndDateFilter: getDateFilter($('#MinEndDateFilterId')),
                        maxEndDateFilter: getDateFilter($('#MaxEndDateFilterId'))
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 0,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                action: function (data) {
                                    window.location = "/App/InternalAuditPlans/ViewInternalAuditPlan/" + data.record.internalAuditPlan.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/InternalAuditPlans/CreateOrEdit/" + data.record.internalAuditPlan.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteInternalAuditPlan(data.record.internalAuditPlan);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "internalAuditPlan.internalAuditScheduleId",
                    name: "internalAuditScheduleId"
                },
                {
                    targets: 2,
                    data: "internalAuditPlan.startDate",
                    name: "startDate",
                    render: function (startDate) {
                        if (startDate) {
                            return moment(startDate).format('L');
                        }
                        return "";
                    }

                },
                {
                    targets: 3,
                    data: "internalAuditPlan.endDate",
                    name: "endDate",
                    render: function (endDate) {
                        if (endDate) {
                            return moment(endDate).format('L');
                        }
                        return "";
                    }

                }
            ]
        });

        function getInternalAuditPlans() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditPlan(internalAuditPlan) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditPlansService.delete({
                            id: internalAuditPlan.id
                        }).done(function () {
                            getInternalAuditPlans(true);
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
            _internalAuditPlansService
                .getInternalAuditPlansToExcel({
                    filter: $('#InternalAuditPlansTableFilter').val(),
                    minInternalAuditScheduleIdFilter: $('#MinInternalAuditScheduleIdFilterId').val(),
                    maxInternalAuditScheduleIdFilter: $('#MaxInternalAuditScheduleIdFilterId').val(),
                    minStartDateFilter: getDateFilter($('#MinStartDateFilterId')),
                    maxStartDateFilter: getDateFilter($('#MaxStartDateFilterId')),
                    minEndDateFilter: getDateFilter($('#MinEndDateFilterId')),
                    maxEndDateFilter: getDateFilter($('#MaxEndDateFilterId'))
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditPlanModalSaved', function () {
            getInternalAuditPlans();
        });

        $('#GetInternalAuditPlansButton').click(function (e) {
            e.preventDefault();
            getInternalAuditPlans();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getInternalAuditPlans();
            }
        });

    });
})();