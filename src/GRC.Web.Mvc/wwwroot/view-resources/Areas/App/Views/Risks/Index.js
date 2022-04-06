(function () {
    $(function () {

        var _$risksTable = $('#RisksTable');
        var _risksService = abp.services.app.risks;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Risks.Create'),
            edit: abp.auth.hasPermission('Pages.Risks.Edit'),
            'delete': abp.auth.hasPermission('Pages.Risks.Delete')
        };



        var _viewRiskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Risks/ViewriskModal',
            modalClass: 'ViewRiskModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$risksTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _risksService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#RisksTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minRiskTypeFilter: $('#MinRiskTypeFilterId').val(),
                        maxRiskTypeFilter: $('#MaxRiskTypeFilterId').val(),
                        minRiskScopeFilter: $('#MinRiskScopeFilterId').val(),
                        maxRiskScopeFilter: $('#MaxRiskScopeFilterId').val(),
                        //minDueDateFilter:  getDateFilter($('#MinDueDateFilterId')),
                        //maxDueDateFilter:  getDateFilter($('#MaxDueDateFilterId')),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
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
                            //{
                            //                          text: app.localize('View'),
                            //                          action: function (data) {
                            //                              window.location="/App/Risks/ViewRisk/" + data.record.risk.id;
                            //                          }
                            //                  },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/Risks/CreateOrEdit/" + data.record.risk.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteRisk(data.record.risk);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "risk.title",
                    name: "title"
                },
                //{
                //	targets: 2,
                //	 data: "risk.description",
                //	 name: "description"   
                //},
                //{
                //	targets: 3,
                //	 data: "risk.riskType",
                //	 name: "riskType"   
                //},
                //{
                //	targets: 4,
                //	 data: "risk.riskScope",
                //	 name: "riskScope"   
                //},
                //{
                //	targets: 5,
                //	 data: "risk.dueDate",
                //	 name: "dueDate" ,
                //render: function (dueDate) {
                //	if (dueDate) {
                //		return moment(dueDate).format('L');
                //	}
                //	return "";
                //}

                //},
                {
                    targets: 2,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                },
                {
                    targets: 3,
                    data: "risk.creationTime",
                    render: function (creationTime) {
                        return moment(creationTime).format('L');
                    }
                }
            ]
        });

        function getRisks() {
            dataTable.ajax.reload();
        }

        function deleteRisk(risk) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _risksService.delete({
                            id: risk.id
                        }).done(function () {
                            getRisks(true);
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



        $('#ExportToExcelButton').click(function () {
            _risksService
                .getRisksToExcel({
                    filter: $('#RisksTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    minRiskTypeFilter: $('#MinRiskTypeFilterId').val(),
                    maxRiskTypeFilter: $('#MaxRiskTypeFilterId').val(),
                    minRiskScopeFilter: $('#MinRiskScopeFilterId').val(),
                    maxRiskScopeFilter: $('#MaxRiskScopeFilterId').val(),
                    minDueDateFilter: getDateFilter($('#MinDueDateFilterId')),
                    maxDueDateFilter: getDateFilter($('#MaxDueDateFilterId')),
                    organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskModalSaved', function () {
            getRisks();
        });

        $('#GetRisksButton').click(function (e) {
            e.preventDefault();
            getRisks();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRisks();
            }
        });
    });
})();