ï»¿(function () {
    $(function () {

        var _$objectiveLevelsTable = $('#ObjectiveLevelsTable');
        var _$initiativeTable = $('#InitiativesTable');
        var _$projectsTable = $('#ProjectsTable');

        var _objectiveLevelsService = abp.services.app.objectiveLevels;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ObjectiveLevels.Create'),
            edit: abp.auth.hasPermission('Pages.ObjectiveLevels.Edit'),
            'delete': abp.auth.hasPermission('Pages.ObjectiveLevels.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ObjectiveLevels/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ObjectiveLevels/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditObjectiveLevelModal'
        });

        var _viewObjectiveLevelModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ObjectiveLevels/ViewobjectiveLevelModal',
            modalClass: 'ViewObjectiveLevelModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$initiativeTable.DataTable({
            paging: true,
            serverSide: true,
            processing: false,
            bFilter: false,

            listAction: {
                ajaxFunction: _objectiveLevelsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ObjectiveLevelsTableFilter').val(),
                        type: 1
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
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        _viewObjectiveLevelModal.open({ id: data.record.objectiveLevel.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    debugger;
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.objectiveLevel.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteObjectiveLevel(data.record.objectiveLevel);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "objectiveLevel.levelName",
                    name: "levelName"
                }
            ]
        });


        var dataTable1 = _$objectiveLevelsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _objectiveLevelsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ObjectiveLevelsTableFilter').val(),
                        type: 2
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
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        _viewObjectiveLevelModal.open({ id: data.record.objectiveLevel.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    debugger;
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.objectiveLevel.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteObjectiveLevel(data.record.objectiveLevel);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "objectiveLevel.levelName",
                    name: "levelName"
                }
            ]
        });


        var dataTable2 = _$projectsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _objectiveLevelsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ObjectiveLevelsTableFilter').val(),
                        type: 3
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
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        _viewObjectiveLevelModal.open({ id: data.record.objectiveLevel.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    debugger;
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.objectiveLevel.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (data) {
                                    return !data.record.isStatic && _permissions.delete;
                                },
                                action: function (data) {
                                    deleteObjectiveLevel(data.record.objectiveLevel);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "objectiveLevel.levelName",
                    name: "levelName"
                }
            ]
        });

        function getObjectiveLevels() {
            dataTable.ajax.reload();
        }

        function getObjectiveLevels1() {
            dataTable1.ajax.reload();
        }

        function getObjectiveLevels2() {
            dataTable2.ajax.reload();
        }

        function deleteObjectiveLevel(objectiveLevel) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _objectiveLevelsService.delete({
                            id: objectiveLevel.id
                        }).done(function () {
                            getObjectiveLevels(true);
                            getObjectiveLevels1(true);
                            getObjectiveLevels2(true);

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

        $('#CreateNewInitiativeButton').click(function () {
            _createOrEditModal.open({ Type: 1 });
        });

        $('#CreateNewObjectiveLevelButton').click(function () {
            _createOrEditModal.open({ Type: 2 });
        });
        $('#CreateNewProjectButton').click(function () {
            _createOrEditModal.open({ Type: 3 });
        });

        $('#ExportToExcelButton').click(function () {
            _objectiveLevelsService
                .getObjectiveLevelsToExcel({
                    filter: $('#ObjectiveLevelsTableFilter').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditObjectiveLevelModalSaved', function () {
            getObjectiveLevels();
        });
        abp.event.on('app.createOrEditObjectiveLevelModalSaved1', function () {
            getObjectiveLevels1();
        });
        abp.event.on('app.createOrEditObjectiveLevelModalSaved2', function () {
            getObjectiveLevels2();
        });

        $('#GetObjectiveLevelsButton').click(function (e) {
            e.preventDefault();
            getObjectiveLevels();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getObjectiveLevels();
            }
        });

        //$('.js-thead-colors a').on('click', function () {
        //    var theadColor = $(this).attr("data-bg");
        //    console.log(theadColor);
        //    $('#LTMeetingTypesTable thead').removeClassPrefix('bg-').addClass(theadColor);
        //});

        //$('.js-tbody-colors a').on('click', function () {
        //    var theadColor = $(this).attr("data-bg");
        //    console.log(theadColor);
        //    $('#LTMeetingTypesTable').removeClassPrefix('bg-').addClass(theadColor);
        //});


        /////////////////////////////////////////////////////////////////////////////////////////////////





    });
})();