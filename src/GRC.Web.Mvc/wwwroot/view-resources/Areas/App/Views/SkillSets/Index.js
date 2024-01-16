(function () {
    $(function () {

        var _$skillSetsTable = $('#SkillSetsTable');
        var _skillSetsService = abp.services.app.skillSets;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SkillSets.Create'),
            edit: abp.auth.hasPermission('Pages.SkillSets.Edit'),
            'delete': abp.auth.hasPermission('Pages.SkillSets.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSets/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSets/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditSkillSetModal'
        });


        var _viewSkillSetModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSets/ViewskillSetModal',
            modalClass: 'ViewSkillSetModal'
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

        var dataTable = _$skillSetsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _skillSetsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#SkillSetsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        minTargetFilter: $('#MinTargetFilterId').val(),
                        maxTargetFilter: $('#MaxTargetFilterId').val(),
                        minTrainToFilter: $('#MinTrainToFilterId').val(),
                        maxTrainToFilter: $('#MaxTrainToFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    //width: 120,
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
                                text: app.localize('View'),
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewSkillSetModal.open({ id: data.record.skillSet.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.skillSet.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteSkillSet(data.record.skillSet);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "skillSet.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "skillSet.target",
                    name: "target"
                },
                {
                    targets: 2,
                    data: "skillSet.trainTo",
                    name: "trainTo"
                }
            ]
        });

        function getSkillSets() {
            dataTable.ajax.reload();
        }

        function deleteSkillSet(skillSet) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _skillSetsService.delete({
                            id: skillSet.id
                        }).done(function () {
                            getSkillSets(true);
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

        $('#CreateNewSkillSetButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _skillSetsService
                .getSkillSetsToExcel({
                    filter: $('#SkillSetsTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    minTargetFilter: $('#MinTargetFilterId').val(),
                    maxTargetFilter: $('#MaxTargetFilterId').val(),
                    minTrainToFilter: $('#MinTrainToFilterId').val(),
                    maxTrainToFilter: $('#MaxTrainToFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditSkillSetModalSaved', function () {
            getSkillSets();
        });

        $('#GetSkillSetsButton').click(function (e) {
            e.preventDefault();
            getSkillSets();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getSkillSets();
            }
        });



    });
})();
