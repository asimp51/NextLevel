ï»¿(function () {
    $(function () {

        var _$objectivesTable = $('#ObjectivesTable');
        var _$projectsTable = $('#ProjectsTable');

        var _objectivesService = abp.services.app.objectives;
        var _todolistsService = abp.services.app.todolists;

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


        var _createOrEditModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Objectives/ObjectiveWizard',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAgendaTaskModal'
        });

        var _viewObjectiveModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Objectives/ViewObjective',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ViewObjectiveModal.js',
            modalClass: 'ViewObjectiveModal'
        });
        var _EditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Todolists/EditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Todolists/_EditModal.js',
            modalClass: 'EditTaskModal'
        });

        $(document).on("click", ".edittask", function (e) {
            $("#keyresultId").val($(this).attr('data-id'))
            _EditModal.open({ id: this.id });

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
        var _viewTreeModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/Objectives/GetTree',
            modalClass: 'ViewTreeModal'
        });

        var collapsedGroups = {};

        var dataTable1 = _$projectsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: false,
            bFilter: false,
            listAction: {
                ajaxFunction: _objectivesService.getAllProjects,
                inputFilter: function () {
                    return {
                        filter: $('#ObjectivesTableFilter').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        isArchieveFilter: $('#IsArchieveFilterId').val(),
                        scoreFilter: $('#ScoreFilterId').val(),
                        minObjectivePeriodFilter: $('#MinObjectivePeriodFilterId').val(),
                        maxObjectivePeriodFilter: $('#MaxObjectivePeriodFilterId').val(),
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
            fnCreatedRow: function (nRow, aData, iDataIndex) {
                $(nRow).attr('id', "Ob" + aData.objective.id);
                $('td', nRow).eq(0).addClass("strategy-goal");

                // Add padding to specific columns
                for (let i = 1; i <= 6; i++) {
                    $('td', nRow).eq(i).css({ "padding-top": "15px", "padding-bottom": "15px" });
                }

                // Calculate dynamic indentation based on actual hierarchy levels present
                var hasInitiative = aData.objectiveLevelLevelName && aData.objectiveLevelLevelName.trim() !== '' && aData.objectiveLevelLevelName !== 'undefined';
                var hasProject = aData.objectiveLevelProjectName && aData.objectiveLevelProjectName.trim() !== '' && aData.objectiveLevelProjectName !== 'undefined';
                var hasParent = aData.parentName && aData.parentName.trim() !== '' && aData.parentName !== 'undefined';
                
                var indentLevel = 0;
                if (hasInitiative) indentLevel++;
                if (hasProject) indentLevel++;
                if (hasParent) indentLevel++;
                
                var paddingLeft = 20 + (indentLevel * 20); // Base 20px + 20px per hierarchy level
                $('td', nRow).eq(0).css({ "padding-left": paddingLeft + "px" });
            },
            rowGroup: {
                dataSrc: [
                    function (row) {
                        // Level 1: Group by Initiative only if it has value
                        if (row.objectiveLevelLevelName &&
                            row.objectiveLevelLevelName.trim() !== '' &&
                            row.objectiveLevelLevelName !== 'undefined') {
                            return row.objectiveLevelLevelName;
                        }
                        return ''; // Empty string for no grouping
                    },
                    function (row) {
                        // Level 2: Group by Project only if it has value  
                        if (row.objectiveLevelProjectName &&
                            row.objectiveLevelProjectName.trim() !== '' &&
                            row.objectiveLevelProjectName !== 'undefined') {
                            return row.objectiveLevelProjectName;
                        }
                        return ''; // Empty string for no grouping
                    },
                    function (row) {
                        // Level 3: Group by Parent only if it has value
                        if (row.parentName &&
                            row.parentName.trim() !== '' &&
                            row.parentName !== 'undefined') {
                            return row.parentName;
                        }
                        return ''; // Empty string for no grouping
                    }
                ],
                startRender: function (rows, group, level) {
                    // Skip rendering completely if group is empty string
                    if (group === '') {
                        return $(); // Return empty jQuery object to hide the group
                    }

                    // Create the group header row
                    let groupRow = $('<tr/>')
                        .addClass('dtrg-level-' + level) // Add class for indentation
                        .css('cursor', 'pointer') // Change cursor to pointer
                        .on('click', function () {
                            var tr = $(this);

                            // Find all rows within the current group
                            var nextRows = tr.nextUntil(function () {
                                // Stop at the next group header of the same or higher level
                                return $(this).hasClass('dtrg-level-' + level) || $(this).hasClass('dtrg-level-' + (level - 1));
                            });

                            // Toggle visibility of rows within the current group
                            if (nextRows.css('display') === 'none') {
                                nextRows.show();
                            } else {
                                nextRows.hide();
                            }
                        });

                    // Calculate average progress and row count for the group
                    var total = 0;
                    var count = 0;

                    // Determine which field is being grouped based on actual data structure
                    var groupField = '';
                    var sampleRow = rows.rows().data()[0];

                    if (sampleRow.objectiveLevelLevelName === group) {
                        groupField = 'objectiveLevelLevelName';
                    } else if (sampleRow.objectiveLevelProjectName === group) {
                        groupField = 'objectiveLevelProjectName';
                    } else if (sampleRow.parentName === group) {
                        groupField = 'parentName';
                    }

                    rows.rows().data().each(function (value) {
                        if ((groupField === 'objectiveLevelLevelName' && value.objectiveLevelLevelName === group) ||
                            (groupField === 'objectiveLevelProjectName' && value.objectiveLevelProjectName === group) ||
                            (groupField === 'parentName' && value.parentName === group)) {
                            total += parseInt(value.objective.progress || 0);
                            count++;
                        }
                    });

                    var averageProgress = count > 0 ? (total / count) : 0;

                    // Calculate row count for the current group
                    var rowCount = 0;
                    rows.rows().every(function () {
                        var rowData = this.data();
                        if ((groupField === 'objectiveLevelLevelName' && rowData.objectiveLevelLevelName === group) ||
                            (groupField === 'objectiveLevelProjectName' && rowData.objectiveLevelProjectName === group) ||
                            (groupField === 'parentName' && rowData.parentName === group)) {
                            rowCount++;
                        }
                    });

                    // Determine icon and label based on which field is being grouped
                    var iconSrc, labelText;
                    if (groupField === 'objectiveLevelLevelName') {
                        iconSrc = '../Images/initiative.png';
                        labelText = 'Initiative';
                    } else if (groupField === 'objectiveLevelProjectName') {
                        iconSrc = '../Images/project.png';
                        labelText = 'Project';
                    } else if (groupField === 'parentName') {
                        iconSrc = '../Images/target.png';
                        labelText = 'Target';
                    } else {
                        // Fallback based on level
                        if (level == 0) {
                            iconSrc = '../Images/initiative.png';
                            labelText = 'Initiative';
                        } else if (level == 1) {
                            iconSrc = '../Images/project.png';
                            labelText = 'Project';
                        } else {
                            iconSrc = '../Images/target.png';
                            labelText = 'Target';
                        }
                    }

                    // Format group display text
                    var displayText = labelText === 'Target' ? group : "<span style='font-weight:500;color:#1DD1A1'>" + labelText + "</span> - " + group;

                    // Calculate dynamic padding based on actual level depth
                    var paddingLeft = level * 20; // 20px per level

                    groupRow.append('<td colspan="9" style="background-color:#f2f1f9;font-size: 0.8rem;font-weight:400 !important;padding-left:' + paddingLeft + 'px;"><div class="d-flex align-items-center mb-2"><img style="width:24px;height:24px;margin-right:8px;" src="' + iconSrc + '"><div class="flex-grow-1">' + displayText + ' </div><div class="mr-3"> <span class="badge badge-secondary">' + rowCount + '</span></div><div style="width:150px;"><small class="mb-1 d-block">Completion: ' + parseInt(averageProgress) + '%</small><div class="progress progress-sm"><div class="progress-bar progress-bar-striped bg-success" role="progressbar" style="width:' + parseInt(averageProgress) + '%" aria-valuenow="' + parseInt(averageProgress) + '" aria-valuemin="0" aria-valuemax="100"></div></div></div></div></td>');

                    return groupRow;
                }
            },
            columnDefs: [
                {
                    targets: 5,
                    data: null,
                    orderable: false,
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditObjective.open({ id: data.record.objective.id, type: 3 });
                                },
                                iconStyle: "fas fa-edit pr-2"
                            },
                            {
                                text: function (data) {
                                    if (data.objective.status == 2)
                                        return app.localize('GoToSpace');
                                    else return app.localize('KeyResult');
                                },
                                action: function (data) {
                                    if (data.record.objective.status == 2)
                                        _workManagementModal.open({ id: data.record.spaceId });
                                    else
                                        $("#Ob" + data.record.objective.id).find("td:first").trigger("click");
                                },
                                iconStyle: "fas fa-boxes pr-2"
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteObjective(data.record.objective.id);
                                },
                                iconStyle: "fas fa-trash-alt pr-2"
                            }
                        ]
                    }
                },
                {
                    targets: 0,
                    class: 'strategy-project',
                    orderable: false,
                    data: null,
                    defaultContent: ''
                },
                {
                    targets: 8,
                    data: null,
                    defaultContent: ''
                },
                {
                    targets: 1,
                    data: "parentName",
                    name: "parentName",
                    visible: false
                },
                {
                    targets: 2,
                    data: "objectiveLevelLevelName",
                    name: "objectiveLevelFk.levelName",
                    visible: false
                },
                {
                    targets: 3,
                    data: "objectiveLevelProjectName",
                    name: "objectiveLevelFk.levelName",
                    visible: false
                },
                {
                    targets: 4,
                    data: "objective.description",
                    name: "description"
                },
                {
                    targets: 5,
                    data: "objective.toDate",
                    name: "toDate",
                    render: function (toDate) {
                        return toDate ? moment(toDate).format('L') : " ";
                    }
                },
                {
                    targets: 6,
                    data: "",
                    render: function (userName2, type, row, meta) {
                        var profilePicture = row.objective.userId ? "/Profile/GetProfilePictureByUser?userId=" + row.objective.userId : "/Profile/GetDefaultProfilePicture";
                        return `<a href="#" class="btn-m-s"><img src="${profilePicture}" class="profile-image-sm rounded-circle"></a>`;
                    }
                },
                {
                    targets: 7,
                    data: "objective.progress",
                    name: "progress",
                    render: function (progress) {
                        return progress ? `<small class='mb-1 d-block'></small><div class='progress'><div class='progress-bar bg-primary' role='progressbar' style='width:${progress}%;' aria-valuenow='${progress}' aria-valuemin='0' aria-valuemax='100'>${progress}%</div></div>` : "<small class='mb-1 d-block'></small><div class='progress' data-progressbar-value='0'><div class='progress-bar bg-primary'></div></div>";
                    }
                }
            ]
        });

        // Collapse all groups initially
        dataTable1.on('draw', function () {
            dataTable1.rows('.dtrg-group').every(function () {
                var tr = $(this.node());
                var level = this.data()[0] ? 0 : (this.data()[1] ? 1 : 2); // Determine the group level
                tr.nextUntil(function () {
                    // Stop at the next group header of the same or higher level
                    return $(this).hasClass('dtrg-level-' + level) || $(this).hasClass('dtrg-level-' + (level - 1));
                }).hide();
            });
        });
        //$('#ProjectsTable tbody').on('click', 'tr.group-start', function () {
        //    var name = $(this).data('name');
        //    collapsedGroups[name] = !collapsedGroups[name];
        //    dataTable1.draw(false);
        //});

        //$('#ProjectsTable tbody').on('click', 'tr.dtrg-start', function () {
        //    debugger
        //    var name = $(this).data('name');
        //    collapsedGroups[name] = !collapsedGroups[name];
        //    dataTable1.draw(false);
        //});

        $('#ProjectsTable tbody').on('click', 'td.strategy-goal', function () {
            var tr = $(this).closest('tr');
            var row = dataTable1.row(tr);
            var Status = $("#Status1").val();

            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
            }
            else {
                // Add visual feedback by changing cursor and opacity
                $(this).css('cursor', 'wait').css('opacity', '0.7');
                var $clickedCell = $(this);

                setTimeout(function () {
                    if (dataTable1.row('.shown').length) {
                        $('.details-control', dataTable1.row('.shown').node()).click();
                    }
                    debugger;
                    if (row.data().objective.status == 1) {
                        //     _viewObjectiveModal.open({ id: row.data().objective.id })
                        row.child(format1(row.data())).show();
                        tr.addClass('shown');
                    }
                    else {
                        _workManagementModal.open({ id: row.data().spaceId });
                    }

                    // Restore original appearance
                    $clickedCell.css('cursor', 'pointer').css('opacity', '1');
                }, 50);
            }
        });
        var _workManagementModal = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/Projects/WorkManagement',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_WorkManagementModal.js',
            modalClass: 'WorkManagementModal'
        });
        var dataTable = _$objectivesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: false,

            bFilter: false,
            //'order': [[2, 'asc']],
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

            columnDefs: [
                //{
                //    targets: 8,
                //    title: 'Actions',
                //    orderable: false,
                //    render: function (data, type, full, meta) {

                //        return `
                //            <div class='d-flex'>
                //            <a href='javascript:void(0);' class='btn btn-sm  btn-icon btn-inline-block mr-1 deletedata' title='Delete Record' data-id="${full.objective.id}">
                //                 <i class=\"fal fa-trash\"></i>
                //             </a>
                //            <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata' href='#' data-id="${full.objective.id}" title='Click To Edit'>
                //                 <i class=\"fal fa-edit\"></i>
                //            </a>

                //        </div>`;

                //    }
                //},
                {
                    // width: 120,
                    targets: 7,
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
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditObjective.open({ id: data.record.objective.id, type: 4 })

                                },
                                iconStyle: "fas fa-edit pr-2"

                            },
                            {
                                text: app.localize('KeyResult'),

                                //visible: function (data) {
                                //    if (data.record.objective.status == 2)
                                //        return true
                                //    else return false;
                                //},
                                action: function (data) {
                                    debugger;
                                    $("#Ob" + data.record.objective.id).find("td:first").trigger("click");


                                },
                                iconStyle: "fas fa-boxes pr-2"

                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteObjective(data.record.objective.id);
                                },
                                iconStyle: "fas fa-trash-alt pr-2"

                            }]
                    }
                },


                {
                    'targets': 0,
                    "class": 'strategy-objective',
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

                //{
                //    targets: 1,
                //    data: "objective.autoCode",
                //    name: "id"
                //},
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
                //{
                //    targets: 4,
                //    data: "organizationUnitDisplayName",
                //    name: "OrganizationUnitDisplayName"


                //},

                {
                    targets: 3,
                    data: "organizationUnitDisplayName",
                    name: "OrganizationUnitDisplayName",
                    "sortable": false,



                },

                {
                    targets: 4,
                    data: "",
                    "sortable": false,
                    render: function (userName2, type, row, meta) {
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.objective.userId;
                        var html = '<a href="#" class="btn-m-s"><img src = "' + profilePicture + '"}" class="profile-image-sm rounded-circle">  </a >';
                        if (row.tblTeamId.length > 0) {
                            for (i = 0; i < row.tblTeamId.length; i++) {
                                if (row.tblTeamId[i] != row.objective.userId) {
                                    var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + row.tblTeamId[i];
                                    html += '<a href="#" class="btn-m-s"><img src = "' + profilePicture1 + '"}" class="profile-image-sm rounded-circle">  </a >';
                                }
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
                    data: "objective.toDate",
                    name: "toDate",
                    render: function (toDate) {
                        if (toDate) {
                            return moment(toDate).format('L');
                        }
                    }
                },

                {
                    targets: 6,
                    data: "objective.progress",
                    name: "progress",
                    render: function (progress) {
                        if (progress) {
                            return "<small class='mb-1 d-block'>Completion: " + progress + "%</small><div class='progress progress-sm'><div class='progress-bar' role='progressbar' style='width:" + progress + "%;' aria-valuenow='" + progress + "' aria-valuemin='0' aria-valuemax='100'></div></div>";
                            //   return Status + " %";
                        }

                        return "<small class='mb-1 d-block'>Completion: 0%</small><div class='progress progress-xs' data-progressbar-value='0'><div class='progress-bar'></div></div>";
                    }
                },
                //{
                //    targets: 7,
                //    data: "userName3",
                //    name: "userName3",
                //    render: function (userName2, type, row, meta) {
                //        var $container = $("<span/>");
                //        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.objective.creatorUserId;

                //        if (profilePicture) {
                //            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                //            var $img = $("<img/>")
                //                .addClass("profile-image-sm rounded-circle mr-2")
                //                .attr("src", profilePicture);

                //            $link.append($img);
                //            $container.append($link);
                //        }

                //        $container.append(userName2);
                //        return $container[0].outerHTML;
                //    }
                //},
                //{
                //    targets: 8,
                //    data: "objective.creationTime",
                //    render: function (creationTime) {
                //        return moment.utc(creationTime).local().format('L');

                //        //return moment(creationTime).format('L LT');
                //    }
                //},

            ]
        });

        abp.event.on('app.UpdateObjective', function (data) {
            UpdateObjectives(data);
        });
        function UpdateObjectives(data) {
            abp.ui.setBusy();
            _objectivesService.update({
                id: $("#MasterRecordId").val(),
                progress: data.Progress

            }).done(function () {

                abp.notify.success(app.localize('SavedSuccessfully'));
                //    $("#Ob" + $("#MasterRecordId").val()).find("td:first").trigger("click");
                //   $("#Ob" + $("#MasterRecordId").val()).find("td:first").trigger("click");


            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        $('#ObjectivesTable tbody').on('click', 'tr.group-start', function () {
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable.draw(false);
        });

        $('#ObjectivesTable tbody').on('click', 'td.strategy-objective', function () {
            var tr = $(this).closest('tr');
            var row = dataTable.row(tr);

            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
            }
            else {
                // Add visual feedback by changing cursor and opacity
                $(this).css('cursor', 'wait').css('opacity', '0.7');
                var $clickedCell = $(this);

                setTimeout(function () {
                    if (dataTable.row('.shown').length) {
                        $('.details-control', dataTable.row('.shown').node()).click();
                    }

                    row.child(format(row.data())).show();
                    tr.addClass('shown');

                    // Restore original appearance
                    $clickedCell.css('cursor', 'pointer').css('opacity', '1');
                }, 50);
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

        $(document).on('click', '.editdata', function () {
            var Id = $(this).attr("data-id");

            _createOrEditObjective.open({ id: Id, type: 3 })
        });


        $(document).on('click', '#btnP', function () {

            _createOrEditObjective.open({ type: 3 })
        });
        $(document).on('click', '#btnO', function () {

            _createOrEditObjective.open({ type: 4 })
        });
        function format(rowData) {
            debugger;
            var id = rowData.objective.id;
            $("#MasterRecordId").val(id);
            $("#CId").val(id);

            $("#CreatorId").val(rowData.objective.creatorUserId);
            $("#Description").val(rowData.objective.description);

            abp.ui.setBusy();

            var div = $('<div/>');
            //    .addClass('loading')
            //    .attr("id", "div" + id)
            //    .text('Loading...');
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Objectives/GetKR',
                dataType: "html",
                data: { id: id, creatorId: rowData.objective.creatorUserId },
                async: false,
                success: function (data) {
                    debugger
                    div.html(data);//.removeClass('loading');
                    abp.ui.clearBusy();


                },
                error: function (data) {

                },
            });
            return div;

        }


        function format1(rowData) {
            var id = rowData.objective.id;
            $("#MasterRecordId").val(id);
            $("#CId").val(id);

            $("#CreatorId").val(rowData.objective.creatorUserId);
            $("#Description").val(rowData.objective.description);


            var div = $('<div/>')
                .addClass('loading')
                .attr("id", "div" + id)
                .text('Loading...');
            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Objectives/GetKR',
                dataType: "html",
                data: { id: id, creatorId: rowData.objective.creatorUserId },
                async: false,
                success: function (data) {
                    debugger
                    abp.ui.clearBusy();

                    div.html(data).removeClass('loading');


                },
                error: function (data) {

                },
            });
            return div;

        }

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            debugger;

            if (target == "#js_pill_border_icon-12") {

                $("#btnP").hide();
                $("#btnO").show();


            }
            if (target == "#js_pill_border_icon-11") {

                $("#btnP").show();
                $("#btnO").hide();


            }

            if (target == "#js_pill_border_icon-13") {
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Objectives/GetTree',
                    dataType: "html",
                    //  data: { IsList: true },
                    async: false,
                    success: function (data) {
                        //debugger
                        abp.ui.clearBusy();

                        $("#nestable").html("");
                        $("#nestable").html(data);
                        // activate Nestable for list 1
                        $('#nestable').nestable();
                        //$('.dd').on('change', function () {
                        //    return false;
                        //});


                        $('#nestable-menu').on('click', function (e) {
                            var target = $(e.target), action = target.data('action');
                            if (action === 'expand-all') {
                                $('.dd').nestable('expandAll');
                            }
                            if (action === 'collapse-all') {
                                $('.dd').nestable('collapseAll');
                            }
                        });


                    },
                    error: function (data) {

                    },
                });


            }

            if (target == "#js_pill_border_icon-14") {
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/Objectives/GetStatsVC',
                    dataType: "html",
                    //  data: { IsList: true },
                    async: false,
                    success: function (data) {
                        //debugger
                        abp.ui.clearBusy();

                        $("#js_pill_border_icon-14").html("");
                        $("#js_pill_border_icon-14").html(data);
                        // activate Nestable for list 1



                    },
                    error: function (data) {

                    },
                });


            }

        });

        var _createOrEditObjective = new app.XL1ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditObjectiveModal'
        });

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

        //var updateOutput = function (e) {
        //    var list = e.length ? e : $(e.target), output = list.data('output');
        //    if (window.JSON) {
        //        output.val(window.JSON.stringify(list.nestable('serialize')));
        //        //, null, 2));
        //    } else {
        //        output.val('JSON browser support required for this demo.');
        //    }
        //};



        //  $('#nestable3').nestable();


        function getProjects() {
            dataTable1.ajax.reload();
        }
        function getObjectives() {
            dataTable.ajax.reload();
        }

        $(document).on('click', '.deletedata', function () {
            var userId = $(this).attr("data-id");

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
                            getProjects(true);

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

        abp.event.on('app.createOrEditProjectModalSaved', function () {
            getProjects();
        });
        var userSelectColor = $('.js-update-hdr-color > [data-class]');
        $('.js-update-hdr-color > [data-class]').on('click', function () {
            var hdrColor = $(this).attr('data-class')
            $(this).parents('.panel').find('.panel-hdr').removeClass().addClass("panel-hdr " + hdrColor);
        })
        $('#GetProjectsButton').click(function (e) {
            e.preventDefault();
            getProjects();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getProjects();
            }
        });
        abp.event.on('app.UpdateTodoVC', function (data) {
            UpdateTodoVC(data);
        });

        function UpdateTodoVC(data) {
            debugger;
            abp.ui.setBusy();
            var taskId = data.TaskId;
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Objectives/UpdateTodoVC',
                dataType: "html",
                // contentType: "application/json; charset=utf-8",
                data: { TaskId: data.TaskId, ModuleId: data.ModuleId },
                success: function (data) {
                    debugger;
                    $(".smart-form" + taskId).html("");
                    $(".smart-form" + taskId).html(data);
                    abp.ui.clearBusy();

                },
                error: function (data) {
                    abp.ui.clearBusy();

                },
            });

        }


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

