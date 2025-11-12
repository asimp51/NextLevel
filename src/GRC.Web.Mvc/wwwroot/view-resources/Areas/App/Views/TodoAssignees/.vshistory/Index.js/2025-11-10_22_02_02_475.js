ï»¿(function () {
    $(function () {

        var _$todoAssigneesTable = $('#TodoAssigneesTable');
        var _todoAssigneesService = abp.services.app.todoAssignees;
        var _entityTypeFullName = 'GRC.MRM.TodoAssignee';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TodoAssignees.Create'),
            edit: abp.auth.hasPermission('Pages.TodoAssignees.Edit'),
            'delete': abp.auth.hasPermission('Pages.TodoAssignees.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TodoAssignees/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TodoAssignees/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTodoAssigneeModal'
        });

        var _viewTodoAssigneeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TodoAssignees/ViewtodoAssigneeModal',
            modalClass: 'ViewTodoAssigneeModal'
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

        var dataTable = _$todoAssigneesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _todoAssigneesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#TodoAssigneesTableFilter').val(),
                        todolistTitleFilter: $('#TodolistTitleFilterId').val(),
                        userNameFilter: $('#UserNameFilterId').val()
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
                                    _viewTodoAssigneeModal.open({ id: data.record.todoAssignee.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.todoAssignee.id });
                                }
                            },
                            {
                                text: app.localize('History'),
                                visible: function () {
                                    return entityHistoryIsEnabled();
                                },
                                action: function (data) {
                                    _entityTypeHistoryModal.open({
                                        entityTypeFullName: _entityTypeFullName,
                                        entityId: data.record.todoAssignee.id
                                    });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteTodoAssignee(data.record.todoAssignee);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "todolistTitle",
                    name: "todolistFk.title"
                },
                {
                    targets: 2,
                    data: "userName",
                    name: "userFk.name"
                }
            ]
        });

        function getTodoAssignees() {
            dataTable.ajax.reload();
        }

        function deleteTodoAssignee(todoAssignee) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _todoAssigneesService.delete({
                            id: todoAssignee.id
                        }).done(function () {
                            getTodoAssignees(true);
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

        $('#CreateNewTodoAssigneeButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _todoAssigneesService
                .getTodoAssigneesToExcel({
                    filter: $('#TodoAssigneesTableFilter').val(),
                    todolistTitleFilter: $('#TodolistTitleFilterId').val(),
                    userNameFilter: $('#UserNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTodoAssigneeModalSaved', function () {
            getTodoAssignees();
        });

        $('#GetTodoAssigneesButton').click(function (e) {
            e.preventDefault();
            getTodoAssignees();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getTodoAssignees();
            }
        });
    });
})();