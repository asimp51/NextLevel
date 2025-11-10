ï»¿(function () {
    $(function () {

        var _$ltMeetingTypesTable = $('#LTMeetingTypesTable');
        var _ltMeetingTypesService = abp.services.app.lTMeetingTypes;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.LTMeetingTypes.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.LTMeetingTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.LTMeetingTypes.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTMeetingTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/LTMeetingTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditLTMeetingTypeModal'
        });

        var _viewLTMeetingTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTMeetingTypes/ViewltMeetingTypeModal',
            modalClass: 'ViewLTMeetingTypeModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable1 = _$ltMeetingTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _ltMeetingTypesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#LTMeetingTypesTableFilter').val(),
                        meetingTypeNameFilter: $('#MeetingTypeNameFilterId').val()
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
                                text: app.localize('View'),
                                action: function (data) {
                                    _viewLTMeetingTypeModal.open({ id: data.record.ltMeetingType.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.ltMeetingType.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteLTMeetingType(data.record.ltMeetingType);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "ltMeetingType.meetingTypeName",
                    name: "meetingTypeName"
                }
            ]
        });

        function getLTMeetingTypes() {
            dataTable1.ajax.reload();
        }

        function deleteLTMeetingType(ltMeetingType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _ltMeetingTypesService.delete({
                            id: ltMeetingType.id
                        }).done(function () {
                            getLTMeetingTypes(true);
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

        $('#CreateNewLTMeetingTypeButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _ltMeetingTypesService
                .getLTMeetingTypesToExcel({
                    filter: $('#LTMeetingTypesTableFilter').val(),
                    meetingTypeNameFilter: $('#MeetingTypeNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLTMeetingTypeModalSaved', function () {
            getLTMeetingTypes();
        });

        $('#GetLTMeetingTypesButton').click(function (e) {
            e.preventDefault();
            getLTMeetingTypes();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getLTMeetingTypes();
            }
        });

        $('.js-thead-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#LTMeetingTypesTable thead').removeClassPrefix('bg-').addClass(theadColor);
        });

        $('.js-tbody-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#LTMeetingTypesTable').removeClassPrefix('bg-').addClass(theadColor);
        });


        /////////////////////////////////////////////////////////////////////////////////////////////////



        var _$meetingAgendasTable = $('#MeetingAgendasTable');
        var _meetingAgendasService = abp.services.app.meetingAgendas;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.MeetingAgendas.Create'),
            edit: abp.auth.hasPermission('Pages.MeetingAgendas.Edit'),
            'delete': abp.auth.hasPermission('Pages.MeetingAgendas.Delete')
        };



        var _viewMeetingAgendaModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/MeetingAgendas/ViewmeetingAgendaModal',
            modalClass: 'ViewMeetingAgendaModal'
        });


        var _createOrEditModalAg = new app.ModalManager({
            viewUrl: abp.appPath + 'App/MeetingAgendas/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/MeetingAgendas/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditLTMeetingAgendaModal'
        });



        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }


        var collapsedGroups = {};


        var dataTable = _$meetingAgendasTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _meetingAgendasService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#MeetingAgendasTableFilter').val(),
                        meetingAgendaFilter: $('#MeetingAgendaFilterId').val(),
                        ltMeetingTypeMeetingTypeNameFilter: $('#LTMeetingTypeMeetingTypeNameFilterId').val()
                    };
                }
            },
            responsive: true,
            pageLength: 25,
            order: [[1, 'asc']],
            //drawCallback: function (settings) {
            //    var api = this.api();
            //    var rows = api.rows({ page: 'current' }).nodes();
            //    var last = null;

            //    api.column(1, { page: 'current' }).data().each(function (group, i) {
            //        if (last !== group) {

            //            $(rows).eq(i).before(
            //                '<tr class="group"><td colspan="5" style="font-weight:700;background-color:#1DD1A1;color:#fff">' + group + '</td></tr>'
            //            );

            //            last = group;
            //        }
            //    });
            //},
            rowGroup: {
                // Uses the 'row group' plugin
                dataSrc: "ltMeetingTypeMeetingTypeName",
                startRender: function (rows, group) {
                    debugger;
                    var collapsed = !!collapsedGroups[group];

                    rows.nodes().each(function (r) {
                        //r.style.display = 'none';
                        //if (collapsed) {
                        //    r.style.display = '';
                        //}
                        r.style.display = collapsed ? 'none' : '';

                    });

                    // Add category name to the <tr>. NOTE: Hardcoded colspan
                    return $('<tr/>')
                        .append('<td colspan="5" style="font-weight:700;background-color:#1DD1A1;color:#fff;text-align:center">' + (group == "" ? "No Meeting Type" : group) + ' (' + rows.count() + ')</td>')
                        .attr('data-name', group)
                        .toggleClass('collapsed', collapsed);
                }
            },
            columnDefs: [
                {
                    //  width: 120,
                    targets: 2,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    render: function (data, type, full, meta) {
                        return '\
                	<div class="input-group-append">\
                                           <ul class="dropdown-menu">\
                                       <li display="'+ _permissions.edit + '"><a id="' + full.meetingAgenda.id + '" class="createag"><i class="fas fa-edit pr-2"></i>' + app.localize('Edit') + '</a></li>\
                                         <li display="'+ _permissions.delete + '"><a  class="delAgenda" id=' + full.meetingAgenda.id + '><i class="fas fa-trash-alt pr-2"></i>' + app.localize('Delete') + '</a></li>\
                                        </ul >\
                                    <button class="btn1 btn-xs dropdown-toggle dropdown-toggle-split waves-effect waves-themed" data-toggle="dropdown" aria-haspopup="false" aria-expanded="false">\
                                    <i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>\
                                       </button></div >\
                ';
                    },
                },

                {
                    targets: 0,
                    data: "meetingAgenda.meetingAgenda",
                    name: "meetingAgenda",
                    orderable: false
                },
                {
                    targets: 1,
                    visible: false,
                    data: "ltMeetingTypeMeetingTypeName",
                    name: "ltMeetingTypeFk.meetingTypeName"
                },
                //{
                //    // width: 120, 
                //    targets: 2,
                //    data: "meetingAgenda.id",
                //    name: "id",
                //    orderable: false,
                //    render: function (data, type, full, meta) {
                //        return '\
                //	<div class="dropdown action-button">\
                //                           <ul class="dropdown-menu" x-placement="bottom-start" style ="position: absolute; will-change: transform; top: 0px; left: 0px; transform: translate3d(-5px, 28px, 0px);" >\
                //                       <li display="'+ _permissions.edit + '"><a id="' + full.meetingAgenda.id + '" class="createag">' + app.localize('Edit') + '</a></li>\
                //                         <li display="'+ _permissions.delete + '"><a  class="delAgenda" id=' + full.meetingAgenda.id + '>' + app.localize('Delete') + '</a></li>\
                //                        </ul >\
                //                    <button class="btn btn-outline-success dropdown-toggle btn-sm waves-effect waves-themed btn-brand" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">\
                //                    <i class="fa fa-cog"></i> Actions <span class="caret"></span>\
                //                       </button></div >\
                //';
                //    },

                //},

                {
                    //  width: 120,
                    targets: 2,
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
                            //        window.location = "/App/MeetingAgendas/ViewMeetingAgenda/" + data.record.meetingAgenda.id;
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModalAg.open({ id: data.record.meetingAgenda.id });

                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteMeetingAgenda(data.record.meetingAgenda.id);
                                }
                            }]
                    }
                },

            ]
        });
        $('#MeetingAgendasTable tbody').on('click', 'tr.dtrg-start', function () {
            debugger
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable.draw(false);
        });

        //  var dataTable = _$meetingAgendasTable.DataTable({
        //      paging: true,
        //      serverSide: true,
        //      processing: true,
        //      listAction: {
        //          ajaxFunction: _meetingAgendasService.getAll,
        //          inputFilter: function () {
        //              return {
        //                  filter: $('#MeetingAgendasTableFilter').val(),
        //                  meetingAgendaFilter: $('#MeetingAgendaFilterId').val(),
        //                  ltMeetingTypeMeetingTypeNameFilter: $('#LTMeetingTypeMeetingTypeNameFilterId').val()
        //              };
        //          }
        //      },
        //      responsive: true,
        //      pageLength: 25,
        //      order: [[1, 'asc']],
        //      drawCallback: function (settings) {
        //          var api = this.api();
        //          var rows = api.rows({ page: 'current' }).nodes();
        //          var last = null;

        //          api.column(1, { page: 'current' }).data().each(function (group, i) {
        //              if (last !== group) {
        //                  debugger
        //                  $(rows).eq(i).before(
        //                      '<tr class="group"><td colspan="5" style="BACKGROUND-COLOR:#c6c6c6;font-weight:700;color:#000;text-decoration: underline">' + group + '</td><td>hello</td></tr>'
        //                  );

        //                  last = group;
        //              }
        //          });
        //      },
        //      columnDefs: [
        //          {
        //              targets: 0,
        //              data: "meetingAgenda.meetingAgenda",
        //              name: "meetingAgenda"
        //          },
        //          {
        //              targets: 1,
        //              visible: false,
        //              data: "ltMeetingTypeMeetingTypeName",
        //              name: "ltMeetingTypeFk.meetingTypeName"
        //          },
        //          {
        //              // width: 120, 
        //              targets: 2,
        //              data: "meetingAgenda.id",
        //              name: "id",
        //              orderable: false,
        //              render: function (data, type, full, meta) {
        //                  return '\
        //	<div class="dropdown action-button">\
        //                           <ul class="dropdown-menu" x-placement="bottom-start" style ="position: absolute; will-change: transform; top: 0px; left: 0px; transform: translate3d(-5px, 28px, 0px);" >\
        //                       <li display="'+ _permissions.edit + '"><a href="/App/MeetingAgendas/CreateOrEdit/' + full.meetingAgenda.id + '">' + app.localize('Edit') + '</a></li>\
        //                         <li display="'+ _permissions.delete + '"><a class="delAgenda" href="#" id=' + full.meetingAgenda.id + '>' + app.localize('Delete') + '</a></li>\
        //                        </ul >\
        //                    <button class="btn btn-primary btn-sm dropdown-toggle btn-brand" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">\
        //                    <i class="fa fa-cog"></i> Actions <span class="caret"></span>\
        //                       </button></div >\
        //';
        //              },

        //          },

        //          //{
        //          //    width: 120,
        //          //    targets: 2,
        //          //    data: null,
        //          //    orderable: false,
        //          //    autoWidth: false,
        //          //    defaultContent: '',
        //          //    visible: true,
        //          //    rowAction: {
        //          //        cssClass: 'btn btn-brand dropdown-toggle',
        //          //        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
        //          //        items: [
        //          //            {
        //          //                text: app.localize('View'),
        //          //                action: function (data) {
        //          //                    window.location = "/App/MeetingAgendas/ViewMeetingAgenda/" + data.record.meetingAgenda.id;
        //          //                }
        //          //            },
        //          //            {
        //          //                text: app.localize('Edit'),
        //          //                visible: function () {
        //          //                    return _permissions.edit;
        //          //                },
        //          //                action: function (data) {
        //          //                    window.location = "/App/MeetingAgendas/CreateOrEdit/" + data.record.meetingAgenda.id;
        //          //                }
        //          //            },
        //          //            {
        //          //                text: app.localize('Delete'),
        //          //                visible: function () {
        //          //                    return _permissions.delete;
        //          //                },
        //          //                action: function (data) {
        //          //                    deleteMeetingAgenda(data.record.meetingAgenda);
        //          //                }
        //          //            }]
        //          //    }
        //          //},

        //      ]
        //  });

        //$('#MeetingAgendasTable tbody').on('click', 'tr.group', function () {
        //    var currentOrder = table.order()[0];
        //    if (currentOrder[0] === groupColumn && currentOrder[1] === 'asc') {
        //        table.order([groupColumn, 'desc']).draw();
        //    }
        //    else {
        //        table.order([groupColumn, 'asc']).draw();
        //    }
        //});
        function getMeetingAgendas() {
            dataTable.ajax.reload();
        }

        $(document).on("click", ".delAgenda", function () {
            debugger;
            var id = this.id;
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        debugger
                        _meetingAgendasService.delete({
                            id: id
                        }).done(function () {
                            getMeetingAgendas(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        });


        function deleteMeetingAgenda(meetingAgenda) {
            debugger;

            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _meetingAgendasService.delete({
                            id: meetingAgenda
                        }).done(function () {
                            getMeetingAgendas(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }


        $('#ShowAdvancedFiltersSpan1').click(function () {
            $('#ShowAdvancedFiltersSpan1').hide();
            $('#HideAdvancedFiltersSpan1').show();
            $('#AdvacedAuditFiltersArea1').slideDown();
        });

        $('#HideAdvancedFiltersSpan1').click(function () {
            $('#HideAdvancedFiltersSpan1').hide();
            $('#ShowAdvancedFiltersSpan1').show();
            $('#AdvacedAuditFiltersArea1').slideUp();
        });



        $('#ExportToExcelButton').click(function () {
            _meetingAgendasService
                .getMeetingAgendasToExcel({
                    filter: $('#MeetingAgendasTableFilter').val(),
                    meetingAgendaFilter: $('#MeetingAgendaFilterId').val(),
                    ltMeetingTypeMeetingTypeNameFilter: $('#LTMeetingTypeMeetingTypeNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });
        $(document).on("click", ".createag", function () {
            debugger;
            _createOrEditModalAg.open({ id: this.id });
        });
        abp.event.on('app.createOrEditMeetingAgendaModalSaved', function () {
            getMeetingAgendas();
        });

        $('#GetMeetingAgendasButton').click(function (e) {
            e.preventDefault();
            getMeetingAgendas();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getMeetingAgendas();
            }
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