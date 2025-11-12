ï»¿(function () {
    $(function () {

        var _$incidentCostsTable = $('#IncidentCostsTable');
        var _incidentCostsService = abp.services.app.incidentCosts;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentCosts.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentCosts.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentCosts.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentCosts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentCosts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentCostModal'
        });

        var _viewIncidentCostModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentCosts/ViewincidentCostModal',
            modalClass: 'ViewIncidentCostModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$incidentCostsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _incidentCostsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#IncidentCostsTableFilter').val(),
                        minWorkerRateFilter: $('#MinWorkerRateFilterId').val(),
                        maxWorkerRateFilter: $('#MaxWorkerRateFilterId').val(),
                        minSupervisorRateFilter: $('#MinSupervisorRateFilterId').val(),
                        maxSupervisorRateFilter: $('#MaxSupervisorRateFilterId').val(),
                        minManagerRateFilter: $('#MinManagerRateFilterId').val(),
                        maxManagerRateFilter: $('#MaxManagerRateFilterId').val(),
                        minExecutiveManagementFilter: $('#MinExecutiveManagementFilterId').val(),
                        maxExecutiveManagementFilter: $('#MaxExecutiveManagementFilterId').val(),
                        isActiveFilter: $('#IsActiveFilterId').val(),
                        countrycurrency_nameFilter: $('#Countrycurrency_nameFilterId').val()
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
                                    _viewIncidentCostModal.open({ id: data.record.incidentCost.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.incidentCost.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteIncidentCost(data.record.incidentCost);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "incidentCost.workerRate",
                    name: "workerRate"
                },
                {
                    targets: 2,
                    data: "incidentCost.supervisorRate",
                    name: "supervisorRate"
                },
                {
                    targets: 3,
                    data: "incidentCost.managerRate",
                    name: "managerRate"
                },
                {
                    targets: 4,
                    data: "incidentCost.executiveManagement",
                    name: "executiveManagement"
                },
                {
                    targets: 5,
                    data: "incidentCost.isActive",
                    name: "isActive",
                    render: function (isActive) {
                        if (isActive) {
                            return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
                        }
                        return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
                    }

                },
                {
                    targets: 6,
                    data: "countrycurrency_name",
                    name: "countryFk.currency_name"
                }
            ]
        });

        function getIncidentCosts() {
            dataTable.ajax.reload();
        }

        function deleteIncidentCost(incidentCost) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentCostsService.delete({
                            id: incidentCost.id
                        }).done(function () {
                            getIncidentCosts(true);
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

        $('#CreateNewIncidentCostButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _incidentCostsService
                .getIncidentCostsToExcel({
                    filter: $('#IncidentCostsTableFilter').val(),
                    minWorkerRateFilter: $('#MinWorkerRateFilterId').val(),
                    maxWorkerRateFilter: $('#MaxWorkerRateFilterId').val(),
                    minSupervisorRateFilter: $('#MinSupervisorRateFilterId').val(),
                    maxSupervisorRateFilter: $('#MaxSupervisorRateFilterId').val(),
                    minManagerRateFilter: $('#MinManagerRateFilterId').val(),
                    maxManagerRateFilter: $('#MaxManagerRateFilterId').val(),
                    minExecutiveManagementFilter: $('#MinExecutiveManagementFilterId').val(),
                    maxExecutiveManagementFilter: $('#MaxExecutiveManagementFilterId').val(),
                    isActiveFilter: $('#IsActiveFilterId').val(),
                    countrycurrency_nameFilter: $('#Countrycurrency_nameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentCostModalSaved', function () {
            getIncidentCosts();
        });

        $('#GetIncidentCostsButton').click(function (e) {
            e.preventDefault();
            getIncidentCosts();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getIncidentCosts();
            }
        });
    });
})();