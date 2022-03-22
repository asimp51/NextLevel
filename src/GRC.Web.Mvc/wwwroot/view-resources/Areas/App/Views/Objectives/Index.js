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
        var _keyResultsService = abp.services.app.keyResults;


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



        var collapsedGroups = {};




        //var getDateFilter = function (element) {
        //    if (element.data("DateTimePicker").date() == null) {
        //        return null;
        //    }
        //    return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        //}


        var dataTable = _$objectivesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            'order': [[2, 'asc']],
            listAction: {
                ajaxFunction: _objectivesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ObjectivesTableFilter').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        isArchieveFilter: $('#IsArchieveFilterId').val(),
                        scoreFilter: $('#ScoreFilterId').val(),
                        minObjectivePeriodFilter: $('#MinObjectivePeriodFilterId').val(),
                        maxObjectivePeriodFilter: $('#MaxObjectivePeriodFilterId').val(),
                        //   minFromDateFilter: getDateFilter($('#MinFromDateFilterId')),
                        //   maxFromDateFilter: getDateFilter($('#MaxFromDateFilterId')),
                        //   minToDateFilter: getDateFilter($('#MinToDateFilterId')),
                        //    maxToDateFilter: getDateFilter($('#MaxToDateFilterId')),
                        isQuarterlyFilter: $('#IsQuarterlyFilterId').val(),
                        minProgressFilter: $('#MinProgressFilterId').val(),
                        maxProgressFilter: $('#MaxProgressFilterId').val(),
                        isTeamFilter: $('#IsTeamFilterId').val(),
                        objectiveLevelLevelNameFilter: $('#ObjectiveLevelLevelNameFilterId').val(),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
                        userNameFilter: $('#UserNameFilterId').val()
                    };
                }
            },
            "fnCreatedRow": function (nRow, aData, iDataIndex) {
                $(nRow).attr('id', "Ob" + aData.objective.id);
            },
            //rowGroup: {
            //    // Uses the 'row group' plugin
            //    dataSrc: "objectiveLevelLevelName",
            //    startRender: function (rows, group) {
            //        var collapsed = !!collapsedGroups[group];

            //        rows.nodes().each(function (r) {
            //            r.style.display = 'none';
            //            if (collapsed) {
            //                r.style.display = '';
            //            }
            //        });

            //        // Add category name to the <tr>. NOTE: Hardcoded colspan
            //        return $('<tr/>')
            //            .append('<td colspan="8">' + group + ' (' + rows.count() + ')</td>')
            //            .attr('data-name', group)
            //            .toggleClass('collapsed', collapsed);
            //    }
            //},
            columnDefs: [
                //{
                //    width: 120,
                //    targets: 3,
                //    data: null,
                //    orderable: false,
                //    autoWidth: false,
                //    defaultContent: '',
                //    rowAction: {
                //        cssClass: 'btn btn-brand dropdown-toggle',
                //        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                //        items: [
                //            {
                //                text: app.localize('Edit'),
                //                visible: function () {
                //                    return _permissions.edit;
                //                },
                //                action: function (data) {
                //                    window.location = "/App/Objectives/CreateOrEdit/" + data.record.objective.id;
                //                }
                //            },
                //            {
                //                text: app.localize('Delete'),
                //                visible: function () {
                //                    return _permissions.delete;
                //                },
                //                action: function (data) {
                //                    deleteObjective(data.record.objective);
                //                }
                //            }]
                //    }
                //},


                {
                    'targets': 0,
                    "class": 'details-control',
                    "orderable": false,
                    "data": null,
                    "defaultContent": ''

                    // 'targets': 0,

                    //'render': function (data, type, row, meta) {
                    //    if (type === 'display') {
                    //        data = '<div class="checkbox"><input type="checkbox" class="dt-checkboxes"><label></label></div>';
                    //    }

                    //    return data;
                    //},
                    //'checkboxes': {
                    //    'selectRow': true,
                    //    'selectAllRender': '<div class="checkbox"><input type="checkbox" class="dt-checkboxes"><label></label></div>'
                    //}
                },


                {
                    targets: 1,
                    data: "objective.description",
                    name: "description"
                },
                {
                    targets: 2,
                    data: "objectiveLevelLevelName",
                    name: "objectiveLevelFk.levelName"
                },
                {
                    targets: 3,
                    data: "organizationUnitDisplayName",
                    name: "OrganizationUnitDisplayName"


                },
                {
                    targets: 4,
                    data: "",
                    render: function (userName2, type, row, meta) {
                        debugger;
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.objective.userId;
                        var html = '<a href="#" class="btn-m-s"><img src = "' + profilePicture + '"}" class="profile-image-sm rounded-circle">  </a >';
                        if (row.tblTeamId.length > 0) {
                            for (i = 0; i < row.tblTeamId.length; i++) {
                                var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + row.tblTeamId[i];
                                html += '<a href="#" class="btn-m-s"><img src = "' + profilePicture1 + '"}" class="profile-image-sm rounded-circle">  </a >';
                            }
                        }
                        `<div class="fs-sm d-flex align-items-center flex-row-reverse">
                                ${html}
                         </div>`
                        //var $container = $("<span/>");
                        //var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.objective.userId;

                        // if (profilePicture) {
                        //     var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                        //     var $img = $("<img/>")
                        //         .addClass("profile-image-sm rounded-circle")
                        //         .attr("src", profilePicture);

                        //     $link.append($img);
                        //     $container.append($link);
                        // }

                        // $container.append(userName2);
                        return html;
                    }
                },

                {
                    targets: 5,
                    data: "objective.progress",
                    name: "progress",
                    render: function (progress) {
                        if (progress) {
                            return "<small class='mb-1 d-block'>Completion with: " + progress + "%</small><div class='progress progress-sm'><div class='progress-bar' role='progressbar' style='width:" + progress + "%;' aria-valuenow='" + progress + "' aria-valuemin='0' aria-valuemax='100'></div></div>";
                            //   return Status + " %";
                        }

                        return "<small class='mb-1 d-block'>Completion with: 0%</small><div class='progress progress-xs' data-progressbar-value='0'><div class='progress-bar'></div></div>";
                    }
                },


            ]
        });

        abp.event.on('app.UpdateObjective', function (data) {
            UpdateObjectives(data);
        });
        function UpdateObjectives(data) {
            debugger;
            abp.ui.setBusy();

            _objectivesService.update({
                id: $("#MasterRecordId").val(),
                progress: data.Progress

            }).done(function () {
                abp.notify.success(app.localize('SavedSuccessfully'));


            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        $('#ObjectivesTable tbody').on('click', 'tr.group-start', function () {
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable.draw(false);
        });

        $('#ObjectivesTable tbody').on('click', 'td.details-control', function () {
            var tr = $(this).closest('tr');
            var row = dataTable.row(tr);

            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
            }
            else {
                row.child(format(row.data())).show();
                tr.addClass('shown');
                //    $(".Prog").ionRangeSlider({
                //        min: 0,
                //        max: 100,
                //        // from: 550
                //        grid: true,
                //        prefix: "%",
                //        onChange: function (data) {
                //            // Called every time handle position is changed
                //            debugger;
                //            // alert(data.input[0].id)
                //            //console.log(data.from);
                //            //alert("change"+data.from)
                //            //alert("change" + data.to)
                //            //alert("change" + data.from_percent)
                //            _keyResultsService.update({
                //                id: data.input[0].id,
                //                progress: data.from,
                //                // contentType: "application/json; charset=utf-8",
                //                //data: JSON.stringify({
                //                //    "Progress": data.from,

                //                //}),

                //            }).done(function (data) {
                //                //  abp.notify.info(app.localize('SavedSuccessfully'));
                //                //$("#P" + data.id).attr("data-percent", data.progress.toString());
                //                var dataR = $("#MasterRecordId").val();
                //                $("#Ob" + dataR).find("td:eq(3) > div").attr("data-progressbar-value", data)

                //            })

                //        },

                //        //onFinish: function (data) {
                //        //    // Called then action is done and mouse is released

                //        //    console.log(data.to);
                //        //    alert("finish" +data.to)

                //        //},

                //        //onUpdate: function (data) {
                //        //    // Called then slider is changed using Update public method

                //        //    console.log(data.from_percent);
                //        //    alert("update" +data.from_percent)

                //        //}
                //    });
            }
        });

        function format(rowData) {
            var id = rowData.objective.id;
            $("#MasterRecordId").val(id);
            var div = $('<div/>')
                .addClass('loading')
                .text('Loading...');
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Objectives/GetKR',
                dataType: "html",
                data: { id: id },
                async: false,
                success: function (data) {
                    div.html(data).removeClass('loading');


                },
                error: function (data) {

                },
            });
            return div;

        }

        var _createOrEditKR = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/Objectives/GetKR',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/GetKR.js',
            modalClass: 'EditKeyResult'
        });
        $('.edit').click(function (e) {
            e.stopPropagation();
            var id = this.id;
            $("#MasterRecordId").val(id);
            _createOrEditKR.open({ id: id });

            //    $.ajax({
            //        type: "POST",
            //        url: abp.appPath + 'App/Objectives/GetKR',
            //        dataType: "html",
            //        data: { id: id },
            //        async: false,
            //        success: function (data) {
            //            $(".panel-footer" + id).html(data);


            //        },
            //        error: function (data) {

            //        },
            //    });
        });
        //$('.edit').click(function (e) {
        //    var id = this.id;
        //    $("#MasterRecordId").val(id);

        //    $.ajax({
        //        type: "POST",
        //        url: abp.appPath + 'App/Objectives/GetKR',
        //        dataType: "html",
        //        data: { id: id },
        //        async: false,
        //        success: function (data) {
        //            $(".panel-footer" + id).html(data);


        //        },
        //        error: function (data) {

        //        },
        //    });
        //});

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
            group: 1,
            onDragStart: function (l, e) {
                return false
                // l is the main container
                // e is the element that was moved
            }
        }).on('change', updateOutput);



        $('#nestable-menu').on('click', function (e) {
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

        $(document).on('click', '.jsdelete', function () {
            var userId = $(this).attr("id");

            deleteObjective(userId);
        });
        function deleteObjective(objective) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _objectivesService.delete({
                            id: objective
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
                    descriptionFilter: $('#DescriptionFilterId').val(),
                    isArchieveFilter: $('#IsArchieveFilterId').val(),
                    scoreFilter: $('#ScoreFilterId').val(),
                    minObjectivePeriodFilter: $('#MinObjectivePeriodFilterId').val(),
                    maxObjectivePeriodFilter: $('#MaxObjectivePeriodFilterId').val(),
                    minFromDateFilter: getDateFilter($('#MinFromDateFilterId')),
                    maxFromDateFilter: getDateFilter($('#MaxFromDateFilterId')),
                    minToDateFilter: getDateFilter($('#MinToDateFilterId')),
                    maxToDateFilter: getDateFilter($('#MaxToDateFilterId')),
                    isQuarterlyFilter: $('#IsQuarterlyFilterId').val(),
                    minProgressFilter: $('#MinProgressFilterId').val(),
                    maxProgressFilter: $('#MaxProgressFilterId').val(),
                    isTeamFilter: $('#IsTeamFilterId').val(),
                    objectiveLevelLevelNameFilter: $('#ObjectiveLevelLevelNameFilterId').val(),
                    organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
                    userNameFilter: $('#UserNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditObjectiveModalSaved', function () {
            getObjectives();
        });
        var userSelectColor = $('.js-update-hdr-color > [data-class]');
        $('.js-update-hdr-color > [data-class]').on('click', function () {
            var hdrColor = $(this).attr('data-class')
            $(this).parents('.panel').find('.panel-hdr').removeClass().addClass("panel-hdr " + hdrColor);
        })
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


$(document).ready(function () {

    $('input[type=radio][name=contactview]').change(function () {
        if (this.value == 'grid') {
            $('#js-contacts .card').removeClassPrefix('mb-').addClass('mb-g');
            $('#js-contacts .col-xl-12').removeClassPrefix('col-xl-').addClass('col-xl-4');
            $('#js-contacts .js-expand-btn').addClass('d-none');
            $('#js-contacts .card-body + .card-body').addClass('show');

        }
        else if (this.value == 'table') {
            $('#js-contacts .card').removeClassPrefix('mb-').addClass('mb-1');
            $('#js-contacts .col-xl-4').removeClassPrefix('col-xl-').addClass('col-xl-12');
            $('#js-contacts .js-expand-btn').removeClass('d-none');
            $('#js-contacts .card-body + .card-body').removeClass('show');
        }

    });

    //initialize filter
    initApp.listFilter($('#js-contacts'), $('#js-filter-contacts'));





});

