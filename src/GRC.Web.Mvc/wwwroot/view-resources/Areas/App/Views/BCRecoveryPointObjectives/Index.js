(function () {
    $(function () {

        var _$bcRecoveryPointObjectivesTable = $('#BCRecoveryPointObjectivesTable');
        var _bcRecoveryPointObjectivesService = abp.services.app.bCRecoveryPointObjectives;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCRecoveryPointObjectives.Create'),
            edit: abp.auth.hasPermission('Pages.BCRecoveryPointObjectives.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCRecoveryPointObjectives.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCRecoveryPointObjectives/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCRecoveryPointObjectives/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCRecoveryPointObjectiveModal'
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

        var dataTable = _$bcRecoveryPointObjectivesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _bcRecoveryPointObjectivesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCRecoveryPointObjectivesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minRPONumberFilter: $('#MinRPONumberFilterId').val(),
                        maxRPONumberFilter: $('#MaxRPONumberFilterId').val(),
                        minRPOSignFilter: $('#MinRPOSignFilterId').val(),
                        maxRPOSignFilter: $('#MaxRPOSignFilterId').val(),
                        minRPORangeFilter: $('#MinRPORangeFilterId').val(),
                        maxRPORangeFilter: $('#MaxRPORangeFilterId').val()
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
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.bcRecoveryPointObjective.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCRecoveryPointObjective(data.record.bcRecoveryPointObjective);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcRecoveryPointObjective.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "bcRecoveryPointObjective.description",
                    name: "description"
                },
                {
                    targets: 2,
                    data: "bcRecoveryPointObjective.rpoNumber",
                    name: "rpoNumber"
                },

            ]
        });

        function getBCRecoveryPointObjectives() {
            dataTable.ajax.reload();
        }

        function deleteBCRecoveryPointObjective(bcRecoveryPointObjective) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcRecoveryPointObjectivesService.delete({
                            id: bcRecoveryPointObjective.id
                        }).done(function () {
                            getBCRecoveryPointObjectives(true);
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

        $('#CreateNewBCRecoveryPointObjectiveButton').click(function () {
            _createOrEditModal.open();
        });



        abp.event.on('app.createOrEditBCRecoveryPointObjectiveModalSaved', function () {
            getBCRecoveryPointObjectives();
        });

        $('#GetBCRecoveryPointObjectivesButton').click(function (e) {
            e.preventDefault();
            getBCRecoveryPointObjectives();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCRecoveryPointObjectives();
            }
        });



    });
})();
