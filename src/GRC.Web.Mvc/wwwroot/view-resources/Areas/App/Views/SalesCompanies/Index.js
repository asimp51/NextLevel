(function () {
    $(function () {

        var _$salesCompaniesTable = $('#SalesCompaniesTable');
        var _salesCompaniesService = abp.services.app.salesCompanies;
        var _entityTypeFullName = 'GRC.SalesVisitManager.SalesCompany';

        flatpickr('.date-picker', {
            dateFormat: 'Y-m-d',
            locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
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
            var val = element.val();
            if (!val) {
                return null;
            }
            return val + "T00:00:00Z";
        }

        var getMaxDateFilter = function (element) {
            var val = element.val();
            if (!val) {
                return null;
            }
            return val + "T23:59:59Z";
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
                {
                    targets: 0,
                    data: "salesCompany.name",
                    name: "name"
                },
                {
                    targets: 1,
                    data: "salesAreaName",
                    name: "salesAreaFk.name"
                },
                {
                    targets: 2,
                    data: "salesCompanyTypeName",
                    name: "salesCompanyTypeFk.name"
                },
                {
                    targets: 3,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.salesCompany.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteSalesCompany(data.record.salesCompany);
                                }
                            }]
                    }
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
