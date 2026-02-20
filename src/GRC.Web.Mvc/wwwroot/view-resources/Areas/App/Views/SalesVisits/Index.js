(function () {
    $(function () {

        var _salesVisitsService = abp.services.app.salesVisits;
        var _salesCompaniesService = abp.services.app.salesCompanies;
        var _salesUsersService = abp.services.app.salesUsers;
        var _$salesVisitsTable = $("#SalesVisitsTable");
        var _$salesVisitsTableFilter = $('#SalesVisitsTableFilter');
        var _$salesUserFilter = $('#SalesUserFilter');
        var _$companyFilter = $('#CompanyFilter');
        var _$outcomeFilter = $('#OutcomeFilter');
        var _$visitTypeFilter = $('#VisitTypeFilter');
        var _$minVisitDateFilter = $('#MinVisitDateFilterId');
        var _$maxVisitDateFilter = $('#MaxVisitDateFilterId');

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesVisitManager.SalesVisits.Create'),
            edit: abp.auth.hasPermission('Pages.SalesVisitManager.SalesVisits.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesVisitManager.SalesVisits.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/SalesVisits/CreateOrEditModal",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/SalesVisits/_CreateOrEditModal.js",
            modalClass: "CreateOrEditSalesVisitModal"
        });

        //var _viewModal = new app.ModalManager({
        //    viewUrl: abp.appPath + "App/SalesVisits/ViewModal",
        //    modalClass: "ViewSalesVisitModal"
        //});

        // Initialize date pickers
        flatpickr(_$minVisitDateFilter[0], {
            dateFormat: 'Y-m-d',
            locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
        });

        flatpickr(_$maxVisitDateFilter[0], {
            dateFormat: 'Y-m-d',
            locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
        });

        // Load filter data
        function loadFilterData() {
            // Load sales users
            //_salesUsersService.getSalesUsersLookup()
            //    .done(function (result) {
            //        _$salesUserFilter.empty();
            //        _$salesUserFilter.append('<option value="">@L("AllUsers")</option>');

            //        result.items.forEach(function (user) {
            //            _$salesUserFilter.append('<option value="' + user.id + '">' + user.userName + '</option>');
            //        });
            //    });

            // Load companies
            //_salesCompaniesService.getSalesCompaniesLookup()
            //    .done(function (result) {
            //        _$companyFilter.empty();
            //        _$companyFilter.append('<option value="">@L("AllCompanies")</option>');

            //        result.items.forEach(function (company) {
            //            _$companyFilter.append('<option value="' + company.id + '">' + company.name + '</option>');
            //        });
            //    });
        }

        var getFilter = function () {
            return {
                filter: _$salesVisitsTableFilter.val(),
                salesUserId: _$salesUserFilter.val() ? parseInt(_$salesUserFilter.val()) : null,
                salesCompanyId: _$companyFilter.val() ? parseInt(_$companyFilter.val()) : null,
                outcome: _$outcomeFilter.val() ? parseInt(_$outcomeFilter.val()) : null,
                visitType: _$visitTypeFilter.val(),
                minVisitDate: _$minVisitDateFilter.val() ? new Date(_$minVisitDateFilter.val()) : null,
                maxVisitDate: _$maxVisitDateFilter.val() ? new Date(_$maxVisitDateFilter.val()) : null
            };
        };
        var dataTable = _$salesVisitsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: false,
            bFilter: false,
            responsive: true,
            listAction: {
                ajaxFunction: _salesVisitsService.getAll,
                inputFilter: function () {
                    return getFilter();
                }
            },
            columnDefs: [
                {
                    targets: 0,
                    data: "salesVisit.visitDate",
                    name: "visitDate",
                    render: function (visitDate) {
                        if (visitDate) {
                            return moment(visitDate).format('L');
                        }
                        return "";
                    }
                },
                //{
                //    targets: 4,
                //    data: "userName",
                //    name: "userName"
                //},
                {
                    targets: 4,
                    data: "salesCompanyName",
                    name: "salesCompanyName"
                },
                {
                    targets: 1,
                    data: "salesVisit.visitType",
                    name: "visitType",
                    render: function (visitType) {
                        if (visitType) {
                            var visitTypeMap = {
                                1: app.localize('NewVisit'),
                                2: app.localize('FollowUp'),
                                3: app.localize('Presentation'),
                                4: app.localize('Closing')
                            };
                            var label = visitTypeMap[visitType] || visitType;
                            return '<span class="badge badge-info" ' +
                                'style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;text-align:center;white-space:nowrap;vertical-align:baseline;border-radius:0.25rem;">'
                                + label + '</span>';
                        }
                        return '';
                    }
                },
                {
                    targets: 2,
                    data: "salesVisit.outcome",
                    name: "outcome",
                    render: function (outcome) {
                        var badgeClass = 'badge-secondary';
                        var outcomeText = outcome + '%';

                        if (outcome >= 80) {
                            badgeClass = 'badge-success';
                            outcomeText = 'Excellent (' + outcome + '%)';
                        } else if (outcome >= 60) {
                            badgeClass = 'badge-info';
                            outcomeText = 'Good (' + outcome + '%)';
                        } else if (outcome >= 40) {
                            badgeClass = 'badge-warning';
                            outcomeText = 'Average (' + outcome + '%)';
                        } else if (outcome > 0) {
                            badgeClass = 'badge-danger';
                            outcomeText = 'Poor (' + outcome + '%)';
                        } else {
                            badgeClass = 'badge-dark';
                            outcomeText = 'No Interest (0%)';
                        }
                        return '<span class="badge ' + badgeClass + '" ' +
                            'style="display:inline-block;padding:0.35em 0.65em;font-size:75%;font-weight:700;line-height:1;color:#fff;text-align:center;white-space:nowrap;vertical-align:baseline;border-radius:0.25rem;">'
                            + outcomeText + '</span>';

                        // return '<span class="badge ' + badgeClass + '">' + outcomeText + '</span>';
                    }
                },
                //{
                //    targets: 5,
                //    data: "services",
                //    name: "services",
                //    orderable: false,
                //    render: function (services) {
                //        if (services && services.length > 0) {
                //            var html = '';
                //            services.forEach(function (service) {
                //                html += '<span class="badge badge-secondary mr-1">' + service.name + '</span>';
                //            });
                //            return html;
                //        }
                //        return '<span class="text-muted">No services</span>';
                //    }
                //},
                {
                    targets: 3,
                    data: "salesVisit.notes",
                    name: "notes",
                    render: function (notes) {
                        if (notes && notes.length > 50) {
                            return notes.substring(0, 50) + '...';
                        }
                        return notes || '';
                    }
                },
                {
                    targets: 5,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                iconStyle: 'fas fa-eye mr-2',
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.salesVisit.id });
                                }
                            },

                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.salesVisit.id });
                                }
                            },

                            {
                                text: app.localize('Delete'),
                                iconStyle: 'fas fa-trash-alt pr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteSalesVisit(data.record);
                                }
                            }
                        ]
                    }
                }
            ]
        });

        function getSalesVisits() {
            dataTable.ajax.reload();
        }

        function deleteSalesVisit(salesVisit) {
            abp.message.confirm(
                app.localize("SalesVisitDeleteWarningMessage", salesVisit.salesCompanyName),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesVisitsService.delete({
                            id: salesVisit.salesVisit.id
                        }).done(function () {
                            getSalesVisits();
                            abp.notify.success(app.localize("SuccessfullyDeleted"));
                        });
                    }
                }
            );
        }


        function exportToExcel() {
            var filter = getFilter();
            _salesVisitsService.getSalesVisitsToExcel(filter)
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        }

        // Event handlers
        $('#CreateNewSalesVisitButton').click(function () {
            _createOrEditModal.open();
        });

        $('#GetSalesVisitsButton').click(function (e) {
            e.preventDefault();
            getSalesVisits();
        });

        $('#ExportToExcelButton').click(function () {
            exportToExcel();
        });

        // Filter change handlers
        _$salesUserFilter.change(function () {
            getSalesVisits();
        });

        _$companyFilter.change(function () {
            getSalesVisits();
        });

        _$outcomeFilter.change(function () {
            getSalesVisits();
        });

        _$visitTypeFilter.change(function () {
            getSalesVisits();
        });

        _$minVisitDateFilter.change(function () {
            getSalesVisits();
        });

        _$maxVisitDateFilter.change(function () {
            getSalesVisits();
        });

        // Advanced filters toggle
        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#AdvacedAuditFiltersArea').slideDown();
            $(this).hide();
            $('#HideAdvancedFiltersSpan').show();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#AdvacedAuditFiltersArea').slideUp();
            $(this).hide();
            $('#ShowAdvancedFiltersSpan').show();
        });

        // Modal events
        abp.event.on("app.createOrEditSalesVisitModalSaved", function () {
            getSalesVisits();
        });

        // Initialize
        loadFilterData();
        _$salesVisitsTableFilter.focus();
    });
})();