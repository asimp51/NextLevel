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

        $('.checklist').click(function () {
            debugger;
            var id = $(this)[0].id;
            _createModal.open({ auditPlanid: id });


        });




        $('#parentHorizontalTab').easyResponsiveTabs({
            type: 'default', //Types: default, vertical, accordion
            width: 'auto', //auto or any width like 600px
            fit: true, // 100% fit in a container
            closed: 'accordion', // Start closed if in accordion view
            tabidentify: 'hor_1', // The tab groups identifier
            activate: function (event) { // Callback function if tab is switched
                var $tab = $(this);
                var $info = $('#nested-tabInfo');
                var $name = $('span', $info);

                $name.text($tab.text());

                $info.show();
            }
        });

        $('.ChildVerticalTab').easyResponsiveTabs({
            type: 'vertical',
            width: 'auto',
            fit: true,
            tabidentify: 'ver_1', // The tab groups identifier
            activetab_bg: '#fff', // background color for active tabs in this group
            inactive_bg: '#F5F5F5', // background color for inactive tabs in this group
            active_border_color: '#c1c1c1', // border color for active tabs heads in this group
            active_content_border_color: '#5AB1D0' // border color for active tabs contect in this group so that it matches the tab head border
        });

        var uppy = Uppy.Core()
            .use(Uppy.Dashboard, {
                inline: true,
                target: '#drag-drop-area'
            })
            .use(Uppy.Tus, { endpoint: 'https://master.tus.io/files/' })

        uppy.on('complete', (result) => {
            console.log('Upload complete! We’ve uploaded these files:', result.successful)
        })
        Kineto.create('.carousel', {

            // navigation arrows
            arrows: true,
            arrowsInto: null,
            arrowTemplate: null,

            // slide counter
            count: true,
            countInto: null,
            countTemplate: '<em class="current">{{current}}</em> / {{total}}',

            // pagination bullets
            pagination: true,
            paginationInto: null,
            paginationTemplate: '{{index}}',

        });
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