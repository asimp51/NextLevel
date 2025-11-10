ï»¿(function () {
    $(function () {

        var _$bcExercisesTable = $('#BCExercisesTable');
        var _bcExercisesService = abp.services.app.bCExercises;
        var _entityTypeFullName = 'GRC.BCM.BCExercise';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCExercises.Create'),
            edit: abp.auth.hasPermission('Pages.BCExercises.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCExercises.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCExercises/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCExercises/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCExerciseModal'
        });

        var _executeExerciseModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/BCExercises/ExecuteExerciseModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCExercises/_ExecuteExerciseModal.js',
            modalClass: 'ExecuteExerciseModal'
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

        var dataTable = _$bcExercisesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _bcExercisesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCExercisesTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minScheduledDateFilter: getDateFilter($('#MinScheduledDateFilterId')),
                        maxScheduledDateFilter: getMaxDateFilter($('#MaxScheduledDateFilterId')),
                        minDurationFilter: $('#MinDurationFilterId').val(),
                        maxDurationFilter: $('#MaxDurationFilterId').val(),
                        objectivesFilter: $('#ObjectivesFilterId').val(),
                        scopeFilter: $('#ScopeFilterId').val(),
                        scenarioFilter: $('#ScenarioFilterId').val(),
                        criteriaFilter: $('#CriteriaFilterId').val(),
                        participantsFilter: $('#ParticipantsFilterId').val(),
                        resourcesFilter: $('#ResourcesFilterId').val(),
                        notesFilter: $('#NotesFilterId').val(),
                        exerciseTypeTitleFilter: $('#ExerciseTypeTitleFilterId').val(),
                        difficultyTypeTitleFilter: $('#DifficultyTypeTitleFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    //  width: 120,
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
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.bcExercise.id });
                                }
                            },
                            {
                                text: 'Execute Exercise',
                                iconStyle: 'fas fa-play mr-2',
                                visible: function (data) {
                                    return data.record.bcExercise.id != null;
                                },
                                action: function (data) {
                                    _executeExerciseModal.open({ id: data.record.bcExercise.id });
                                }
                            },
                            //{
                            //    text: app.localize('History'),
                            //    iconStyle: 'fas fa-history mr-2',
                            //    visible: function () {
                            //        return entityHistoryIsEnabled();
                            //    },
                            //    action: function (data) {
                            //        _entityTypeHistoryModal.open({
                            //            entityTypeFullName: _entityTypeFullName,
                            //            entityId: data.record.bcExercise.id
                            //        });
                            //    }
                            //},
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCExercise(data.record.bcExercise);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "bcExercise.name",
                    name: "name"
                },
                {
                    targets: 2,
                    data: "bcExercise.description",
                    name: "description"
                },
                {
                    targets: 3,
                    data: "bcExercise.scheduledDate",
                    name: "scheduledDate",
                    render: function (scheduledDate) {
                        if (scheduledDate) {
                            return moment(scheduledDate).format('L');
                        }
                        return "";
                    }

                },
                {
                    targets: 4,
                    data: "bcExercise.duration",
                    name: "duration"
                },
                //{
                //	targets: 6,
                //	 data: "bcExercise.objectives",
                //	 name: "objectives"   
                //},
                //{
                //	targets: 7,
                //	 data: "bcExercise.scope",
                //	 name: "scope"   
                //},
                //{
                //	targets: 8,
                //	 data: "bcExercise.scenario",
                //	 name: "scenario"   
                //},
                //{
                //	targets: 9,
                //	 data: "bcExercise.criteria",
                //	 name: "criteria"   
                //},
                //{
                //	targets: 10,
                //	 data: "bcExercise.participants",
                //	 name: "participants"   
                //},
                //{
                //	targets: 11,
                //	 data: "bcExercise.resources",
                //	 name: "resources"   
                //},
                //{
                //	targets: 12,
                //	 data: "bcExercise.notes",
                //	 name: "notes"   
                //},
                {
                    targets: 0,
                    data: "exerciseTypeTitle",
                    name: "exerciseTypeFk.title"
                },
                //{
                //	targets: 5,
                //	 data: "difficultyTypeTitle" ,
                //	 name: "difficultyTypeFk.title" 
                //}
            ]
        });

        function getBCExercises() {
            dataTable.ajax.reload();
        }

        function deleteBCExercise(bcExercise) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcExercisesService.delete({
                            id: bcExercise.id
                        }).done(function () {
                            getBCExercises(true);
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

        $('#CreateNewBCExerciseButton').click(function () {
            _createOrEditModal.open();
        });



        abp.event.on('app.createOrEditBCExerciseModalSaved', function () {
            getBCExercises();
        });

        abp.event.on('app.executeExerciseCompleted', function () {
            getBCExercises();
        });

        $('#GetBCExercisesButton').click(function (e) {
            e.preventDefault();
            getBCExercises();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCExercises();
            }
        });



    });
})();
