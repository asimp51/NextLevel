ï»¿(function () {
    $(function () {

        var _$salesCompaniesTable = $('#SalesCompaniesTable');
        var _salesCompaniesService = abp.services.app.salesCompanies;
        var _entityTypeFullName = 'GRC.SalesVisitManager.SalesCompany';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesCompanies.Create'),
            edit: abp.auth.hasPermission('Pages.SalesCompanies.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesCompanies.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesCompanies/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesCompanies/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSalesCompanyModal'
        });



        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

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

        var dataTable = _$salesCompaniesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: false,
            listAction: {
                ajaxFunction: _salesCompaniesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#SalesCompaniesTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        addressFilter: $('#AddressFilterId').val(),
                        contactPersonFilter: $('#ContactPersonFilterId').val(),
                        designationFilter: $('#DesignationFilterId').val(),
                        phoneFilter: $('#PhoneFilterId').val(),
                        emailFilter: $('#EmailFilterId').val(),
                        minInterestLevelFilter: $('#MinInterestLevelFilterId').val(),
                        maxInterestLevelFilter: $('#MaxInterestLevelFilterId').val(),
                        minLatitudeFilter: $('#MinLatitudeFilterId').val(),
                        maxLatitudeFilter: $('#MaxLatitudeFilterId').val(),
                        minLongitudeFilter: $('#MinLongitudeFilterId').val(),
                        maxLongitudeFilter: $('#MaxLongitudeFilterId').val(),
                        minLastVisitDateFilter: getDateFilter($('#MinLastVisitDateFilterId')),
                        maxLastVisitDateFilter: getMaxDateFilter($('#MaxLastVisitDateFilterId')),
                        notesFilter: $('#NotesFilterId').val(),
                        isActiveFilter: $('#IsActiveFilterId').val(),
                        salesAreaNameFilter: $('#SalesAreaNameFilterId').val(),
                        salesCompanyTypeNameFilter: $('#SalesCompanyTypeNameFilterId').val()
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
                    targets: 14,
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
                                    _createOrEditModal.open({ id: data.record.salesCompany.id });
                                }
                            },
                            {
                                text: app.localize('History'),
                                iconStyle: 'fas fa-history mr-2',
                                visible: function () {
                                    return entityHistoryIsEnabled();
                                },
                                action: function (data) {
                                    _entityTypeHistoryModal.open({
                                        entityTypeFullName: _entityTypeFullName,
                                        entityId: data.record.salesCompany.id
                                    });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteSalesCompany(data.record.salesCompany);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "salesCompany.name",
                    name: "name"
                },
                {
                    targets: 1,
                    data: "salesCompany.address",
                    name: "address"
                },
                {
                    targets: 2,
                    data: "salesCompany.contactPerson",
                    name: "contactPerson"
                },
                {
                    targets: 3,
                    data: "salesCompany.designation",
                    name: "designation"
                },
                {
                    targets: 4,
                    data: "salesCompany.phone",
                    name: "phone"
                },
                {
                    targets: 5,
                    data: "salesCompany.email",
                    name: "email"
                },
                {
                    targets: 6,
                    data: "salesCompany.interestLevel",
                    name: "interestLevel"
                },
                {
                    targets: 7,
                    data: "salesCompany.latitude",
                    name: "latitude"
                },
                {
                    targets: 8,
                    data: "salesCompany.longitude",
                    name: "longitude"
                },
                {
                    targets: 9,
                    data: "salesCompany.lastVisitDate",
                    name: "lastVisitDate",
                    render: function (lastVisitDate) {
                        if (lastVisitDate) {
                            return moment(lastVisitDate).format('L');
                        }
                        return "";
                    }

                },
                {
                    targets: 10,
                    data: "salesCompany.notes",
                    name: "notes"
                },
                {
                    targets: 11,
                    data: "salesCompany.isActive",
                    name: "isActive",
                    render: function (isActive) {
                        if (isActive) {
                            return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
                        }
                        return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
                    }

                },
                {
                    targets: 12,
                    data: "salesAreaName",
                    name: "salesAreaFk.name"
                },
                {
                    targets: 13,
                    data: "salesCompanyTypeName",
                    name: "salesCompanyTypeFk.name"
                }
            ]
        });

        function getSalesCompanies() {
            dataTable.ajax.reload();
        }

        function deleteSalesCompany(salesCompany) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesCompaniesService.delete({
                            id: salesCompany.id
                        }).done(function () {
                            getSalesCompanies(true);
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

        $('#CreateNewSalesCompanyButton').click(function () {
            _createOrEditModal.open();
        });



        abp.event.on('app.createOrEditSalesCompanyModalSaved', function () {
            getSalesCompanies();
        });

        $('#GetSalesCompaniesButton').click(function (e) {
            e.preventDefault();
            getSalesCompanies();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getSalesCompanies();
            }
        });



    });
})();
