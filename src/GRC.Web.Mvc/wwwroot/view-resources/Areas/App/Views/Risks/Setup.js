(function () {
    $(function () {

        var _$riskTypesTable = $('#RiskTypesTable');
        var _riskTypesService = abp.services.app.riskTypes;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskTypes.Create'),
            edit: abp.auth.hasPermission('Pages.RiskTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskTypes.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskTypeModal'
        });

        var _viewRiskTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskTypes/ViewriskTypeModal',
            modalClass: 'ViewRiskTypeModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$riskTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _riskTypesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#RiskTypesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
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
                                    _viewRiskTypeModal.open({ id: data.record.riskType.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.riskType.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteRiskType(data.record.riskType);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "riskType.title",
                    name: "title"
                },
                //{
                //    targets: 2,
                //    data: "riskType.description",
                //    name: "description"
                //}
            ]
        });

        function getRiskTypes() {
            dataTable.ajax.reload();
        }

        function deleteRiskType(riskType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskTypesService.delete({
                            id: riskType.id
                        }).done(function () {
                            getRiskTypes(true);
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

        $('#CreateNewRiskTypeButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _riskTypesService
                .getRiskTypesToExcel({
                    filter: $('#RiskTypesTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskTypeModalSaved', function () {
            getRiskTypes();
        });

        $('#GetRiskTypesButton').click(function (e) {
            e.preventDefault();
            getRiskTypes();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRiskTypes();
            }
        });
        ///////////////////////////////////////////////////////// Document Type//////////////////////////////////////



        var _$riskImpactsTable = $('#RiskImpactsTable');
        var _riskImpactsService = abp.services.app.riskImpacts;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.RiskImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskImpacts.Delete')
        };

        var _createOrEditModal1 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskImpacts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskImpacts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskImpactModal'
        });

        var _viewRiskImpactModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskImpacts/ViewriskImpactModal',
            modalClass: 'ViewRiskImpactModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable1 = _$riskImpactsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _riskImpactsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#RiskImpactsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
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
                                    _viewRiskImpactModal.open({ id: data.record.riskImpact.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal1.open({ id: data.record.riskImpact.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteRiskImpact(data.record.riskImpact);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "riskImpact.title",
                    name: "title"
                },
                //{
                //    targets: 2,
                //    data: "riskImpact.description",
                //    name: "description"
                //}
            ]
        });

        function getRiskImpacts() {
            dataTable1.ajax.reload();
        }

        function deleteRiskImpact(riskImpact) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskImpactsService.delete({
                            id: riskImpact.id
                        }).done(function () {
                            getRiskImpacts(true);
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

        $('#CreateNewRiskImpactButton').click(function () {
            _createOrEditModal1.open();
        });

        $('#ExportToExcelButton').click(function () {
            _riskImpactsService
                .getRiskImpactsToExcel({
                    filter: $('#RiskImpactsTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskImpactModalSaved', function () {
            getRiskImpacts();
        });

        $('#GetRiskImpactsButton').click(function (e) {
            e.preventDefault();
            getRiskImpacts();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRiskImpacts();
            }
        });
    });
})();
