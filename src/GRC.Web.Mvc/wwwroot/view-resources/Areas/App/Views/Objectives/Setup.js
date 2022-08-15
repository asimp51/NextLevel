(function () {
    $(function () {

        var _$projectTypesTable = $('#ProjectTypesTable');
        var _projectTypesService = abp.services.app.projectTypes;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectTypes.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectTypes.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectTypeModal'
        });

        var _viewProjectTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectTypes/ViewprojectTypeModal',
            modalClass: 'ViewProjectTypeModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$projectTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _projectTypesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ProjectTypesTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        iconFilter: $('#IconFilterId').val()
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
                            {
                                text: app.localize('View'),
                                action: function (data) {
                                    _viewProjectTypeModal.open({ id: data.record.projectType.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.projectType.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteProjectType(data.record.projectType);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "projectType.name",
                    name: "name"
                },
                //{
                //    targets: 2,
                //    data: "projectType.icon",
                //    name: "icon"
                //}
            ]
        });

        function getProjectTypes() {
            dataTable.ajax.reload();
        }

        function deleteProjectType(projectType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectTypesService.delete({
                            id: projectType.id
                        }).done(function () {
                            getProjectTypes(true);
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

        $('#CreateNewProjectTypeButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _projectTypesService
                .getProjectTypesToExcel({
                    filter: $('#ProjectTypesTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    iconFilter: $('#IconFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectTypeModalSaved', function () {
            getProjectTypes();
        });

        $('#GetProjectTypesButton').click(function (e) {
            e.preventDefault();
            getProjectTypes();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getProjectTypes();
            }
        });




        ///////////////////////////// Project Sub Type/////////////////////////////////



        var _$projectSubTypesTable = $('#ProjectSubTypesTable');
        var _projectSubTypesService = abp.services.app.projectSubTypes;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ProjectSubTypes.Create'),
            edit: abp.auth.hasPermission('Pages.ProjectSubTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.ProjectSubTypes.Delete')
        };

        var _createOrEditModal1 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectSubTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectSubTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectSubTypeModal'
        });

        var _viewProjectSubTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectSubTypes/ViewprojectSubTypeModal',
            modalClass: 'ViewProjectSubTypeModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable1 = _$projectSubTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _projectSubTypesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ProjectSubTypesTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        projectTypeNameFilter: $('#ProjectTypeNameFilterId').val()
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
                            {
                                text: app.localize('View'),
                                action: function (data) {
                                    _viewProjectSubTypeModal.open({ id: data.record.projectSubType.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.projectSubType.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteProjectSubType(data.record.projectSubType);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "projectSubType.name",
                    name: "name"
                },
                {
                    targets: 2,
                    data: "projectTypeName",
                    name: "projectTypeFk.name"
                }
            ]
        });

        function getProjectSubTypes() {
            dataTable1.ajax.reload();
        }

        function deleteProjectSubType(projectSubType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectSubTypesService.delete({
                            id: projectSubType.id
                        }).done(function () {
                            getProjectSubTypes(true);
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

        $('#CreateNewProjectSubTypeButton').click(function () {
            _createOrEditModal1.open();
        });

        $('#ExportToExcelButton').click(function () {
            _projectSubTypesService
                .getProjectSubTypesToExcel({
                    filter: $('#ProjectSubTypesTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    projectTypeNameFilter: $('#ProjectTypeNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditProjectSubTypeModalSaved', function () {
            getProjectSubTypes();
        });

        $('#GetProjectSubTypesButton').click(function (e) {
            e.preventDefault();
            getProjectSubTypes();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getProjectSubTypes();
            }
        });



        ///////////////////////////// Goals ///////////////////////////////////////



        var _$goalsTable = $('#GoalsTable');
        var _goalsService = abp.services.app.goals;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Goals.Create'),
            edit: abp.auth.hasPermission('Pages.Goals.Edit'),
            'delete': abp.auth.hasPermission('Pages.Goals.Delete')
        };

        var _createOrEditModal2 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Goals/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Goals/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditGoalModal'
        });

        var _viewGoalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Goals/ViewgoalModal',
            modalClass: 'ViewGoalModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable2 = _$goalsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _goalsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#GoalsTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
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
                            {
                                text: app.localize('View'),
                                action: function (data) {
                                    _viewGoalModal.open({ id: data.record.goal.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.goal.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteGoal(data.record.goal);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "goal.name",
                    name: "name"
                },
                {
                    targets: 2,
                    data: "goal.description",
                    name: "description"
                }
            ]
        });

        function getGoals() {
            dataTable2.ajax.reload();
        }

        function deleteGoal(goal) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _goalsService.delete({
                            id: goal.id
                        }).done(function () {
                            getGoals(true);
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

        $('#CreateNewGoalButton').click(function () {
            _createOrEditModal2.open();
        });

        $('#ExportToExcelButton').click(function () {
            _goalsService
                .getGoalsToExcel({
                    filter: $('#GoalsTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditGoalModalSaved', function () {
            getGoals();
        });

        $('#GetGoalsButton').click(function (e) {
            e.preventDefault();
            getGoals();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getGoals();
            }
        });



    });
})();