(function () {
    $(function () {

        var _$bcSoftwaresTable = $('#BCSoftwaresTable');
        var _bcSoftwaresService = abp.services.app.bCSoftwares;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCSoftwares.Create'),
            edit: abp.auth.hasPermission('Pages.BCSoftwares.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCSoftwares.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCSoftwares/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCSoftwares/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCSoftwareModal'
        });






        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z");
        }

        var dataTable = _$bcSoftwaresTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _bcSoftwaresService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCSoftwaresTableFilter').val(),
                        applicationNameFilter: $('#ApplicationNameFilterId').val(),
                        minIsCriticalFilter: $('#MinIsCriticalFilterId').val(),
                        maxIsCriticalFilter: $('#MaxIsCriticalFilterId').val(),
                        vendorSupplierNameFilter: $('#VendorSupplierNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    width: 120,
                    targets: 3,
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
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.bcSoftware.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCSoftware(data.record.bcSoftware);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcSoftware.applicationName",
                    name: "applicationName"
                },
                {
                    targets: 1,
                    data: "bcSoftware.isCritical",
                    name: "isCritical"
                },
                {
                    targets: 2,
                    data: "vendorSupplierName",
                    name: "vendorFk.supplierName"
                }
            ]
        });

        function getBCSoftwares() {
            dataTable.ajax.reload();
        }

        function deleteBCSoftware(bcSoftware) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcSoftwaresService.delete({
                            id: bcSoftware.id
                        }).done(function () {
                            getBCSoftwares(true);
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

        $('#CreateNewBCSoftwareButton').click(function () {
            _createOrEditModal.open();
        });



        abp.event.on('app.createOrEditBCSoftwareModalSaved', function () {
            getBCSoftwares();
        });

        $('#GetBCSoftwaresButton').click(function (e) {
            e.preventDefault();
            getBCSoftwares();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCSoftwares();
            }
        });



    });
})();
