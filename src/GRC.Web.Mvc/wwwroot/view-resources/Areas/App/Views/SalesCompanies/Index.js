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

        function renderPipelineBadge(status) {
            var map = {
                1: { label: app.localize('Lead'), color: '#6c757d' },
                2: { label: app.localize('Qualified'), color: '#17a2b8' },
                3: { label: app.localize('Proposal'), color: '#ffc107' },
                4: { label: app.localize('Negotiation'), color: '#fd7e14' },
                5: { label: app.localize('Won'), color: '#28a745' },
                6: { label: app.localize('Lost'), color: '#dc3545' },
                7: { label: app.localize('Dormant'), color: '#343a40' }
            };
            if (!status || !map[status]) return '';
            var s = map[status];
            return '<span class="badge1" style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;background:' + s.color + ';border-radius:0.25rem;">' + s.label + '</span>';
        }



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
                    data: "salesCompany.pipelineStatus",
                    orderable: false,
                    render: function (status) {
                        return renderPipelineBadge(status);
                    }
                },
                {
                    targets: 4,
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
                            },
                            {}]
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

        // Export to Excel
        $('#ExportToExcelButton').click(function () {
            _salesCompaniesService.getSalesCompaniesToExcel()
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        // Import from Excel
        $('#ImportFromExcelButton').click(function () {
            $('#ImportFileInput').click();
        });

        $('#ImportFileInput').change(function () {
            var file = this.files[0];
            if (!file) return;

            var formData = new FormData();
            formData.append('file', file);

            abp.ui.setBusy();
            $.ajax({
                url: abp.appPath + 'App/SalesCompanies/ImportFromExcel',
                type: 'POST',
                data: formData,
                processData: false,
                contentType: false,
                headers: {
                    'RequestVerificationToken': $('input[name="__RequestVerificationToken"]').val()
                }
            }).done(function (result) {
                abp.ui.clearBusy();

                var msg = app.localize('ImportSuccessCount').replace('{0}', result.successCount);
                if (result.errorCount > 0) {
                    msg += '\n' + app.localize('ImportErrors') + ': ' + result.errorCount;
                    if (result.errors && result.errors.length > 0) {
                        msg += '\n' + result.errors.join('\n');
                    }
                }

                if (result.errorCount > 0) {
                    abp.message.warn(msg, app.localize('ImportFromExcel'));
                } else {
                    abp.notify.success(msg);
                }

                getSalesCompanies();
            }).fail(function () {
                abp.ui.clearBusy();
                abp.notify.error(app.localize('ImportErrors'));
            });

            // Reset file input
            $(this).val('');
        });

        // Download import template
        $('#DownloadTemplateButton').click(function () {
            _salesCompaniesService.getSalesCompaniesToExcel()
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

    });
})();
