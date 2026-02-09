(function () {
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
                    data: "salesCompany.lastVisitDate",
                    name: "lastVisitDate",
                    render: function (lastVisitDate) {
                        if (lastVisitDate) {
                            return moment(lastVisitDate).format('YYYY-MM-DD');
                        }
                        return "";
                    }
                },
                {
                    targets: 4,
                    data: "salesCompany.interestLevel",
                    name: "interestLevel",
                    render: function (interestLevel) {
                        if (interestLevel === null || interestLevel === undefined) {
                            return '';
                        }
                        var badgeClass = 'badge-secondary';
                        var badgeText = interestLevel;

                        if (interestLevel >= 8) {
                            badgeClass = 'badge-success';
                            badgeText = 'High';
                        } else if (interestLevel >= 5) {
                            badgeClass = 'badge-warning';
                            badgeText = 'Medium';
                        } else if (interestLevel >= 1) {
                            badgeClass = 'badge-info';
                            badgeText = 'Some';
                        } else {
                            badgeClass = 'badge-secondary';
                            badgeText = 'None';
                        }

                        return '<span class="badge ' + badgeClass + '">' + badgeText + '</span>';
                    }
                },
                {
                    targets: 5,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    render: function (data, type, row) {
                        var actions = '';
                        actions += '<button class="btn btn-sm btn-outline-primary view-btn mr-1" title="View"><i class="far fa-eye"></i></button>';
                        if (_permissions.edit) {
                            actions += '<button class="btn btn-sm btn-outline-secondary edit-btn" title="Edit"><i class="far fa-edit"></i></button>';
                        }
                        return actions;
                    }
                }
            ]
        });

        function getSalesCompanies() {
            dataTable.ajax.reload();
        }

        // View button click handler
        _$salesCompaniesTable.on('click', '.view-btn', function (e) {
            e.preventDefault();
            var data = dataTable.row($(this).closest('tr')).data();
            _createOrEditModal.open({ id: data.salesCompany.id });
        });

        // Edit button click handler
        _$salesCompaniesTable.on('click', '.edit-btn', function (e) {
            e.preventDefault();
            var data = dataTable.row($(this).closest('tr')).data();
            _createOrEditModal.open({ id: data.salesCompany.id });
        });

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
