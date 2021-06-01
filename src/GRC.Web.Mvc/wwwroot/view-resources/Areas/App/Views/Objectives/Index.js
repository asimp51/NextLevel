(function () {
    $(function () {

        var _$objectivesTable = $('#ObjectivesTable');
        var _objectivesService = abp.services.app.objectives;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Objectives.Create'),
            edit: abp.auth.hasPermission('Pages.Objectives.Edit'),
            'delete': abp.auth.hasPermission('Pages.Objectives.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/ObjectiveWizard',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAgendaTaskModal'
        });

        var _viewObjectiveModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/ViewobjectiveModal',
            modalClass: 'ViewObjectiveModal'
        });

        $('.addobjective').click(function (e) {
            e.preventDefault();
            _createOrEditModal.open();
        });


        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$objectivesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _objectivesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ObjectivesTableFilter').val(),
                        minObjectiveLevelIdFilter: $('#MinObjectiveLevelIdFilterId').val(),
                        maxObjectiveLevelIdFilter: $('#MaxObjectiveLevelIdFilterId').val(),
                        minDepartmentIdFilter: $('#MinDepartmentIdFilterId').val(),
                        maxDepartmentIdFilter: $('#MaxDepartmentIdFilterId').val(),
                        minProcessIdFilter: $('#MinProcessIdFilterId').val(),
                        maxProcessIdFilter: $('#MaxProcessIdFilterId').val(),
                        minResponsibilityFilter: $('#MinResponsibilityFilterId').val(),
                        maxResponsibilityFilter: $('#MaxResponsibilityFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minMonitoringIdFilter: $('#MinMonitoringIdFilterId').val(),
                        maxMonitoringIdFilter: $('#MaxMonitoringIdFilterId').val()
                    };
                }
            },
            responsive: true,
            pageLength: 25,
            order: [[0, 'asc']],
            drawCallback: function (settings) {
                var api = this.api();
                var rows = api.rows({ page: 'current' }).nodes();
                var last = null;

                api.column(0, { page: 'current' }).data().each(function (group, i) {
                    debugger;
                    if (last !== group) {

                        $(rows).eq(i).before(
                            '<tr class="group"><td colspan="7" style="BACKGROUND-COLOR:#9B784E;font-weight:700;color:#FFF;">' + group + '</td></tr>'
                        );

                        last = group;
                    }
                });
            },
            columnDefs: [
                //{
                //    // hide columns by index number
                //    targets: [0],
                //    visible: false,
                //},

                {
                    // width: 120,
                    targets: 7,
                    data: "objective.id",
                    name: "id",
                    title: 'Actions',
                    orderable: false,
                    render: function (data, type, full, meta) {
                        debugger;
                        return '\
							<div class="dropdown action-button">\
                                 <ul class="dropdown-menu" x-placement="bottom-start" style ="position: absolute; will-change: transform; top: 0px; left: 0px; transform: translate3d(-5px, 28px, 0px);" >\
                             <li display="'+ _permissions.edit + '"><a href="/App/Objectives/CreateOrEdit/' + full.objective.id + '">' + app.localize('Edit') + '</a></li>\
                               <li display="'+ _permissions.delete + '"><a onclick="deleteObjective(' + full.objective + ')">' + app.localize('Delete') + '</a></li>\
                              </ul >\
                          <button class="btn btn-primary btn-sm dropdown-toggle btn-brand" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">\
                          <i class="fa fa-cog"></i> Actions <span class="caret"></span>\
                             </button></div >\
						';
                    },
                    //              rowAction: {
                    //                  cssClass: 'btn btn-brand dropdown-toggle',
                    //                  text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                    //                  items: [
                    //{
                    //                          text: app.localize('View'),
                    //                          action: function (data) {
                    //                              window.location="/App/Objectives/ViewObjective/" + data.record.objective.id;
                    //                          }
                    //                  },
                    //{
                    //                      text: app.localize('Edit'),
                    //                      visible: function () {
                    //                          return _permissions.edit;
                    //                      },
                    //                      action: function (data) {
                    //                      window.location="/App/Objectives/CreateOrEdit/" + data.record.objective.id;                                
                    //                      }
                    //                  }, 
                    //{
                    //                      text: app.localize('Delete'),
                    //                      visible: function () {
                    //                          return _permissions.delete;
                    //                      },
                    //                      action: function (data) {
                    //                          deleteObjective(data.record.objective);
                    //                      }
                    //                  }]
                    //              }
                },
                {
                    targets: 0,
                    data: "objectiveLevelLevelName",
                    visible: false,
                    name: "ObjectiveLevelFk.LevelName"
                },
                {
                    targets: 1,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitDisplayName"
                },
                {
                    targets: 2,
                    data: "ltProcessProcessName",
                    name: "processName"
                },
                {
                    targets: 3,
                    data: "userName",
                    name: "userName"
                },
                {
                    targets: 4,
                    data: "objective.description",
                    name: "description"
                },
                {
                    targets: 5,
                    data: "ltMonitoringFrequencyFrequencyName",
                    name: "MonitoringFrequencyFk.FrequencyName"
                },
                {
                    targets: 6,
                    data: "objective.status",
                    name: "Status",
                    render: function (Status) {
                        if (Status) {
                            return "<div class='progress progress-xs' data-progressbar-value='" + Status + "' %><div class='progress-bar'></div></div>";
                            //   return Status + " %";
                        }

                        return "<div class='progress progress-xs' data-progressbar-value='0'><div class='progress-bar'></div></div>";
                    }
                }
            ]
        });


        var myData = [{
            "head": "A",
            "id": "aa",
            "contents": "A Contents",
            "children": [
                {
                    "head": "A-1",
                    "id": "a1",
                    "contents": "A-1 Contents",
                    "children": [
                        { "head": "A-1-1", "id": "a11", "contents": "A-1-1 Contents" }
                    ]
                },
                {
                    "head": "A-2",
                    "id": "a2",
                    "contents": "A-2 Contents",
                    "children": [
                        { "head": "A-2-1", "id": "a21", "contents": "A-2-1 Contents" },
                        { "head": "A-2-2", "id": "a22", "contents": "A-2-2 Contents" }
                    ]
                }
            ]
        }]

        $("#tree").jHTree({
            callType: 'obj',
            structureObj: myData,
            nodeDropComplete: function (event, data) {
                //----- Do Something @ Server side or client side -----------
                //alert("Node ID: " + data.nodeId + " Parent Node ID: " + data.parentNodeId);
                //-----------------------------------------------------------
            }
        });

        var updateOutput = function (e) {
            var list = e.length ? e : $(e.target), output = list.data('output');
            if (window.JSON) {
                output.val(window.JSON.stringify(list.nestable('serialize')));
                //, null, 2));
            } else {
                output.val('JSON browser support required for this demo.');
            }
        };

        // activate Nestable for list 1
        $('#nestable').nestable({
            group: 1
        }).on('change', updateOutput);

        // activate Nestable for list 2
        //$('#nestable2').nestable({
        //    group: 1
        //}).on('change', updateOutput);

        // output initial serialised data
        updateOutput($('#nestable').data('output', $('#nestable-output')));
        updateOutput($('#nestable2').data('output', $('#nestable2-output')));

        $('#nestable-menu').click(function (e) {
            var target = $(e.target), action = target.data('action');
            if (action === 'expand-all') {
                $('.dd').nestable('expandAll');
            }
            if (action === 'collapse-all') {
                $('.dd').nestable('collapseAll');
            }
        });

        //  $('#nestable3').nestable();


        function getObjectives() {
            dataTable.ajax.reload();
        }

        function deleteObjective(objective) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _objectivesService.delete({
                            id: objective.id
                        }).done(function () {
                            getObjectives(true);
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
            _objectivesService
                .getObjectivesToExcel({
                    filter: $('#ObjectivesTableFilter').val(),
                    minObjectiveLevelIdFilter: $('#MinObjectiveLevelIdFilterId').val(),
                    maxObjectiveLevelIdFilter: $('#MaxObjectiveLevelIdFilterId').val(),
                    minDepartmentIdFilter: $('#MinDepartmentIdFilterId').val(),
                    maxDepartmentIdFilter: $('#MaxDepartmentIdFilterId').val(),
                    minProcessIdFilter: $('#MinProcessIdFilterId').val(),
                    maxProcessIdFilter: $('#MaxProcessIdFilterId').val(),
                    minResponsibilityFilter: $('#MinResponsibilityFilterId').val(),
                    maxResponsibilityFilter: $('#MaxResponsibilityFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    minMonitoringIdFilter: $('#MinMonitoringIdFilterId').val(),
                    maxMonitoringIdFilter: $('#MaxMonitoringIdFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditObjectiveModalSaved', function () {
            getObjectives();
        });

        $('#GetObjectivesButton').click(function (e) {
            e.preventDefault();
            getObjectives();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getObjectives();
            }
        });
    });
})(); 