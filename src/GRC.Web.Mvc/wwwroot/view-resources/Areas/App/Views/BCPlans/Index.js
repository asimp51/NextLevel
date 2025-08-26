(function () {
    $(function () {

        var _$bcPlansTable = $('#BCPlansTable');
        var _bcPlansService = abp.services.app.bCPlans;
        var _entityTypeFullName = 'GRC.BCM.BCPlan';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCPlans.Create'),
            edit: abp.auth.hasPermission('Pages.BCPlans.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCPlans.Delete')
        };

        var _createOrEditModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/BCPlans/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCPlans/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCPlanModal'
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

        var dataTable = _$bcPlansTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _bcPlansService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCPlansTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        scopeFilter: $('#ScopeFilterId').val(),
                        objectiveFilter: $('#ObjectiveFilterId').val(),
                        responsibilitiesFilter: $('#ResponsibilitiesFilterId').val(),
                        criteriaFilter: $('#CriteriaFilterId').val(),
                        disruptionJsonFilter: $('#DisruptionJsonFilterId').val(),
                        linkedProcessFilter: $('#LinkedProcessFilterId').val(),
                        recoveryStrategiesFilter: $('#RecoveryStrategiesFilterId').val(),
                        teamsFilter: $('#TeamsFilterId').val(),
                        tblTeamTeamNameFilter: $('#TblTeamTeamNameFilterId').val(),
                        bcRevoveryStrategyTitleFilter: $('#BCRevoveryStrategyTitleFilterId').val(),
                        biProcessTitleFilter: $('#BIProcessTitleFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    //  width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-edit mr-2',
                                visible: function (data) {
                                    return _permissions.edit && !data.record.bcPlan.isAttachment;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.bcPlan.id });
                                }
                            },
                            {
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                visible: function (data) {
                                    return data.record.bcPlan.isAttachment;
                                },
                                action: function (data) {
                                    // Open in view mode - you can modify this URL as needed
                                    window.open('/App/BCPlans/ViewFile?id=' + data.record.bcPlan.id, '_blank');
                                }
                            },
                            {
                                text: app.localize('Download'),
                                iconStyle: 'far fa-download mr-2',
                                visible: function (data) {
                                    return data.record.bcPlan.isAttachment;
                                },
                                action: function (data) {
                                    // Download file - you can modify this URL as needed
                                    window.location.href = '/App/BCPlans/DownloadFile?id=' + data.record.bcPlan.id;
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
                                        entityId: data.record.bcPlan.id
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
                                    deleteBCPlan(data.record.bcPlan);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcPlan.title",
                    name: "title"
                }
            ]
        });

        function getBCPlans() {
            dataTable.ajax.reload();
        }

        function deleteBCPlan(bcPlan) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcPlansService.delete({
                            id: bcPlan.id
                        }).done(function () {
                            getBCPlans(true);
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

        $('#CreateNewBCPlanButton').click(function () {
            _createOrEditModal.open({ isUploadMode: false });
        });

        $('#UploadBCPlanButton').click(function () {
            _createOrEditModal.open({ isUploadMode: true });
        });



        abp.event.on('app.createOrEditBCPlanModalSaved', function () {
            getBCPlans();
        });

        $('#GetBCPlansButton').click(function (e) {
            e.preventDefault();
            getBCPlans();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCPlans();
            }
        });



    });
})();
