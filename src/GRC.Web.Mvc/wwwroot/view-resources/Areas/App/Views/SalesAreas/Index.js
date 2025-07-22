(function () {
    $(function () {

        var _salesAreasService = abp.services.app.salesAreas;
        var _$salesAreasTable = $("#SalesAreasTable");
        var _$salesAreasTableFilter = $('#SalesAreasTableFilter');

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesAreas.Create'),
            edit: abp.auth.hasPermission('Pages.SalesAreas.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesAreas.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/SalesAreas/CreateOrEditModal",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/SalesAreas/_CreateOrEditModal.js",
            modalClass: "CreateOrEditSalesAreaModal"
        });

        var dataTable = _$salesAreasTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesAreasService.getAll,
                inputFilter: function () {
                    return {
                        filter: _$salesAreasTableFilter.val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.salesArea.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteSalesArea(data.record.salesArea);
                                }
                            }]
                    }
                },
                {
                    targets: 2,
                    data: "salesArea.name",
                    name: "name"
                },
                {
                    targets: 3,
                    data: "salesArea.description",
                    name: "description"
                },
                {
                    targets: 4,
                    data: "salesArea.isActive",
                    name: "isActive",
                    render: function (isActive) {
                        if (isActive) {
                            return '<div class="text-center"><i class="fa fa-check-circle text-success" title="' + app.localize('Yes') + '"></i></div>';
                        }
                        return '<div class="text-center"><i class="fa fa-times-circle text-danger" title="' + app.localize('No') + '"></i></div>';
                    }
                },
                {
                    targets: 5,
                    data: "salesArea.creationTime",
                    name: "creationTime",
                    render: function (creationTime) {
                        if (creationTime) {
                            return moment(creationTime).format('L');
                        }
                        return "";
                    }
                }
            ]
        });

        function getSalesAreas() {
            dataTable.ajax.reload();
        }

        function deleteSalesArea(salesArea) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesAreasService.delete({
                            id: salesArea.id
                        }).done(function () {
                            getSalesAreas(true);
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

        $('#CreateNewSalesAreaButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _salesAreasService
                .getSalesAreasToExcel({
                    filter: _$salesAreasTableFilter.val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditSalesAreaModalSaved', function () {
            getSalesAreas();
        });

        $('#GetSalesAreasButton').click(function (e) {
            e.preventDefault();
            getSalesAreas();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getSalesAreas();
            }
        });
    });
})();