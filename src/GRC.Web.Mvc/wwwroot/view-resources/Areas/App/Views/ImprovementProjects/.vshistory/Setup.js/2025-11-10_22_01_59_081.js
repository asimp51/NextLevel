ï»¿(function () {
    $(function () {

        var _$objectiveLevelsTable = $('#ObjectiveLevelsTable');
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

        var dataTable = _$objectiveLevelsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _objectiveLevelsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ObjectiveLevelsTableFilter').val()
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
                                    _viewObjectiveLevelModal.open({ id: data.record.objectiveLevel.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.objectiveLevel.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteObjectiveLevel(data.record.objectiveLevel);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "objectiveLevel.levelName",
                    name: "levelName"
                }
            ]
        });

        function getObjectiveLevels() {
            dataTable.ajax.reload();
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

        $('#CreateNewObjectiveLevelButton').click(function () {
            _createOrEditModal.open();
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



        var _$corporateObjectivesTable = $('#CorporateObjectivesTable');
        var _corporateObjectivesService = abp.services.app.corporateObjectives;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.CorporateObjectives.Create'),
            edit: abp.auth.hasPermission('Pages.CorporateObjectives.Edit'),
            'delete': abp.auth.hasPermission('Pages.CorporateObjectives.Delete')
        };



        var _viewCorporateObjectiveModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorporateObjectives/ViewcorporateObjectiveModal',
            modalClass: 'ViewCorporateObjectiveModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }


        var _createOrEditModalAg = new app.ModalManager({
            viewUrl: abp.appPath + 'App/CorporateObjectives/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/CorporateObjectives/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditCorporateObjectivesModal'
        });


        var dataTable1 = _$corporateObjectivesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _corporateObjectivesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#CorporateObjectivesTableFilter').val(),
                        objectiveFilter: $('#ObjectiveFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    //    rowAction: {
                    //        cssClass: 'btn btn-brand dropdown-toggle',
                    //        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                    //        items: [
                    //            {
                    //                text: app.localize('View'),
                    //                action: function (data) {
                    //                    window.location = "/App/CorporateObjectives/ViewCorporateObjective/" + data.record.corporateObjective.id;
                    //                }
                    //            },
                    //            {
                    //                text: app.localize('Edit'),
                    //                visible: function () {
                    //                    return _permissions.edit;
                    //                },
                    //                action: function (data) {
                    //                    window.location = "/App/CorporateObjectives/CreateOrEdit/" + data.record.corporateObjective.id;
                    //                }
                    //            },
                    //            {
                    //                text: app.localize('Delete'),
                    //                visible: function () {
                    //                    return _permissions.delete;
                    //                },
                    //                action: function (data) {
                    //                    deleteCorporateObjective(data.record.corporateObjective);
                    //                }
                    //            }]
                    //    }
                    render: function (data, type, full, meta) {
                        return '\
                	<div class="dropdown action-button">\
                                           <ul class="dropdown-menu" x-placement="bottom-start" style ="position: absolute; will-change: transform; top: 0px; left: 0px; transform: translate3d(-5px, 28px, 0px);" >\
                                       <li display="'+ _permissions.edit + '"><a id="' + full.corporateObjective.id + '" class="createob">' + app.localize('Edit') + '</a></li>\
                                        </ul >\
                                    <button class="btn btn-outline-success dropdown-toggle btn-sm waves-effect waves-themed btn-brand" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">\
                                    <i class="fa fa-cog"></i> Actions <span class="caret"></span>\
                                       </button></div >\
                ';
                    },


                },
                {
                    targets: 0,
                    data: "corporateObjective.objective",
                    name: "objective"
                }
            ]
        });

        function getCorporateObjectives() {
            dataTable1.ajax.reload();
        }

        function deleteCorporateObjective(corporateObjective) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _corporateObjectivesService.delete({
                            id: corporateObjective.id
                        }).done(function () {
                            getCorporateObjectives(true);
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
            _corporateObjectivesService
                .getCorporateObjectivesToExcel({
                    filter: $('#CorporateObjectivesTableFilter').val(),
                    objectiveFilter: $('#ObjectiveFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditCorporateObjectiveModalSaved', function () {
            getCorporateObjectives();
        });

        $('#GetCorporateObjectivesButton').click(function (e) {
            e.preventDefault();
            getCorporateObjectives();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getCorporateObjectives();
            }
        });



        $(document).on("click", ".createob", function () {
            debugger;
            _createOrEditModalAg.open({ id: this.id });
        });




        //$('.js-thead-colors a').on('click', function () {
        //    var theadColor = $(this).attr("data-bg");
        //    console.log(theadColor);
        //    $('#MeetingAgendasTable thead').removeClassPrefix('bg-').addClass(theadColor);
        //});

        //('.js-tbody-colors a').on('click', function () {
        //    var theadColor = $(this).attr("data-bg");
        //    console.log(theadColor);
        //    $('#MeetingAgendasTable').removeClassPrefix('bg-').addClass(theadColor);
        //});








    });
})();