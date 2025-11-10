ï»¿(function () {
    $(function () {

        var _$vendorsTable = $('#VendorsTable');
        var _vendorsService = abp.services.app.vendors;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Vendors.Create'),
            edit: abp.auth.hasPermission('Pages.Vendors.Edit'),
            'delete': abp.auth.hasPermission('Pages.Vendors.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Vendors/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Vendors/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditVendorModal'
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

        var dataTable = _$vendorsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _vendorsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#VendorsTableFilter').val(),
                        supplierNameFilter: $('#SupplierNameFilterId').val(),
                        servicesFilter: $('#ServicesFilterId').val(),
                        minLocationFilter: $('#MinLocationFilterId').val(),
                        maxLocationFilter: $('#MaxLocationFilterId').val(),
                        minIsCriticalFilter: $('#MinIsCriticalFilterId').val(),
                        maxIsCriticalFilter: $('#MaxIsCriticalFilterId').val(),
                        primaryAddressFilter: $('#PrimaryAddressFilterId').val(),
                        secondaryAddressFilter: $('#SecondaryAddressFilterId').val(),
                        primaryContactPersonFilter: $('#PrimaryContactPersonFilterId').val(),
                        secondaryContactPersonFilter: $('#SecondaryContactPersonFilterId').val(),
                        primaryPhoneFilter: $('#PrimaryPhoneFilterId').val(),
                        secondaryPhoneFilter: $('#SecondaryPhoneFilterId').val(),
                        primaryEmailFilter: $('#PrimaryEmailFilterId').val(),
                        secondaryEmailFilter: $('#SecondaryEmailFilterId').val(),
                        taxIdFilter: $('#TaxIdFilterId').val()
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
                    //  width: 120,
                    targets: 8,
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
                                    _createOrEditModal.open({ id: data.record.vendor.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteVendor(data.record.vendor);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "vendor.supplierName",
                    name: "supplierName"
                },
                {
                    targets: 1,
                    data: "vendor.services",
                    name: "services"
                },
                {
                    targets: 2,
                    data: "vendor.location",
                    name: "location"
                },
                {
                    targets: 3,
                    data: "vendor.isCritical",
                    name: "isCritical"
                },
                {
                    targets: 4,
                    data: "vendor.primaryAddress",
                    name: "primaryAddress"
                },
                //{
                //	targets: 7,
                //	 data: "vendor.secondaryAddress",
                //	 name: "secondaryAddress"   
                //},
                {
                    targets: 5,
                    data: "vendor.primaryContactPerson",
                    name: "primaryContactPerson"
                },
                //{
                //	targets: 9,
                //	 data: "vendor.secondaryContactPerson",
                //	 name: "secondaryContactPerson"   
                //},
                {
                    targets: 6,
                    data: "vendor.primaryPhone",
                    name: "primaryPhone"
                },
                //{
                //	targets: 11,
                //	 data: "vendor.secondaryPhone",
                //	 name: "secondaryPhone"   
                //},
                {
                    targets: 7,
                    data: "vendor.primaryEmail",
                    name: "primaryEmail"
                },
                //{
                //	targets: 13,
                //	 data: "vendor.secondaryEmail",
                //	 name: "secondaryEmail"   
                //},
                //{
                //	targets: 14,
                //	 data: "vendor.taxId",
                //	 name: "taxId"   
                //}
            ]
        });

        function getVendors() {
            dataTable.ajax.reload();
        }

        function deleteVendor(vendor) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _vendorsService.delete({
                            id: vendor.id
                        }).done(function () {
                            getVendors(true);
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

        $('#CreateNewVendorButton').click(function () {
            _createOrEditModal.open();
        });



        abp.event.on('app.createOrEditVendorModalSaved', function () {
            getVendors();
        });

        $('#GetVendorsButton').click(function (e) {
            e.preventDefault();
            getVendors();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getVendors();
            }
        });



    });
})();
