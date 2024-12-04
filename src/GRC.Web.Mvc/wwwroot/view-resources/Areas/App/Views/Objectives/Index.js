(function () {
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
            'order': [[2, 'asc']],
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
                if (aData.objective.status == 2) {
                    //console.log(data.dispatcher);
                    $('td', nRow).eq(0).addClass("strategy-project");
                } else {
                    $('td', nRow).eq(0).addClass("strategy-objective");
                }
                $('td', nRow).eq(1).css({ "padding-top": "15px" });
                $('td', nRow).eq(1).css({ "padding-bottom": "15px" });

                $('td', nRow).eq(2).css({ "padding-top": "15px" });
                $('td', nRow).eq(2).css({ "padding-bottom": "15px" });

                $('td', nRow).eq(3).css({ "padding-top": "15px" });
                $('td', nRow).eq(3).css({ "padding-bottom": "15px" });

                $('td', nRow).eq(4).css({ "padding-top": "15px" });
                $('td', nRow).eq(4).css({ "padding-bottom": "15px" });
                $('td', nRow).eq(5).css({ "padding-top": "15px" });
                $('td', nRow).eq(5).css({ "padding-bottom": "15px" });

                $('td', nRow).eq(6).css({ "padding-top": "15px" });
                $('td', nRow).eq(6).css({ "padding-bottom": "15px" });


                $('td', nRow).eq(0).css({ "padding-left": "70px" });

            },
            //dom:
            //    /*	--- Layout Structure
            //        --- Options
            //        l	-	length changing input control
            //        f	-	filtering input
            //        t	-	The table!
            //        i	-	Table information summary
            //        p	-	pagination control
            //        r	-	processing display element
            //        B	-	buttons
            //        R	-	ColReorder
            //        S	-	Select

            //        --- Markup
            //        < and >				- div element
            //        <"class" and >		- div with a class
            //        <"#id" and >		- div with an ID
            //        <"#id.class" and >	- div with an ID and a class

            //        --- Further reading
            //        https://datatables.net/reference/option/dom
            //        --------------------------------------
            //     */
            //    "<'row mb-3'<'col-sm-12 col-md-6 d-flex align-items-center justify-content-start'f><'col-sm-12 col-md-6 d-flex align-items-center justify-content-end'B>>" +
            //    "<'row'<'col-sm-12'tr>>" +
            //    "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
            //buttons: [
            //    //{
            //    //    text: app.localize('CreateNewDocument'),
            //    //    titleAttr: app.localize('CreateNewDocument'),
            //    //    className: 'btn btn-success btn-sm mr-1 create'
            //    //},
            //    {
            //        extend: 'colvis',
            //        text: 'Column Visibility',
            //        titleAttr: 'Col visibility',
            //        className: 'btn-outline-default'
            //    },
            //    {
            //        extend: 'pdfHtml5',
            //        text: 'PDF',
            //        titleAttr: 'Generate PDF',
            //        className: 'btn-outline-danger btn-sm mr-1'
            //    },
            //    {
            //        extend: 'excelHtml5',
            //        text: 'Excel',
            //        titleAttr: 'Generate Excel',
            //        className: 'btn-outline-success btn-sm mr-1'
            //    },
            //    //{
            //    //    extend: 'csvHtml5',
            //    //    text: 'CSV',
            //    //    titleAttr: 'Generate CSV',
            //    //    className: 'btn-outline-primary btn-sm mr-1'
            //    //},
            //    //{
            //    //    extend: 'copyHtml5',
            //    //    text: 'Copy',
            //    //    titleAttr: 'Copy to clipboard',
            //    //    className: 'btn-outline-primary btn-sm mr-1'
            //    //},
            //    {
            //        extend: 'print',
            //        text: 'Print',
            //        titleAttr: 'Print Table',
            //        className: 'btn-outline-primary btn-sm'
            //    }

            //],



            rowGroup: {
                // Uses the 'row group' plugin
                dataSrc: "objectiveLevelLevelName",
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
                    var total = 0;
                    var page = 0;
                    debugger

                    //page Total
                    //rows.rows({
                    //    order: 'current',
                    //    page: 'current'
                    //}).data().filter(function (value, index) {
                    //    page += value.objectiveLevelLevelName === group ? parseInt(value.objective.progress) : 0;
                    //});
                    //Group Total
                    rows.rows().data().filter(function (value, index) {
                        debugger;
                        page += value.objectiveLevelLevelName === group ? parseInt(value.objective.progress) : 0;
                    });
                    var allRows = rows.rows().data().filter(function (value) {
                        return value.objectiveLevelLevelName === group ? true : false;
                    });
                    total = page / allRows.length;
                    // Add category name to the <tr>. NOTE: Hardcoded colspan
                    return $('<tr/>')
                        //  .append('<td class="details-control"></td>')

                        .append('<td colspan="9" style="background-color:#f2f1f9;font-size: 0.8rem;font-weight:400 !important;"><div class="row mb-2"><img style="width:32px;height:32px" class="ml-2 mr-2" src="../Images/leadership.png"><div class="col-md-8">' + (group == "" ? "No Initiative" : "<span style='font-weight:500;color:#1DD1A1'>Initiative</span> - " + group) + ' </div><div class="col-md-1"> <span  class="badge1 border border-dark text-dark">  ' + rows.count() + '</span></div> <div class="col-md-2"> <small class="mb-1 d-block">Completion: ' + parseInt(total) + '%</small><div class="progress progress-md"><div class="progress-bar progress-bar-striped bg-success" role="progressbar" style="width:' + parseInt(total) + '%" aria-valuenow="' + parseInt(total) + '" aria-valuemin="0" aria-valuemax="100"></div></div></div></div></td>')

                        .attr('data-name', group)
                        .toggleClass('collapsed', collapsed);
                    //   .toggleClass('shown', !collapsed);

                }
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
                    targets: 8,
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
                                    _createOrEditObjective.open({ id: data.record.objective.id, type: 3 })

                                },
                                iconStyle: "fas fa-edit pr-2"

                            },
                            {
                                text: function (data) {
                                    if (data.objective.status == 2)
                                        return app.localize('GoToSpace')
                                    else return app.localize('KeyResult');
                                },
                                //visible: function (data) {
                                //    if (data.record.objective.status == 2)
                                //        return true
                                //    else return false;
                                //},
                                action: function (data) {
                                    if (data.record.objective.status == 2)
                                        _workManagementModal.open({ id: data.record.spaceId })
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

                            }]
                    }
                },


                {
                    'targets': 0,
                    "class": 'strategy-project',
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
                    targets: 9,
                    data: null,
                    "defaultContent": ''
                },
                {
                    targets: 1,
                    data: "objective.description",
                    name: "description",
                    //render: function (userName2, type, row, meta) {
                    //    if (row.objective.status==1)
                    //        return '<span class="ml-5"><i class="fas fa-bullseye-arrow text-success mr-2 mt-1" role="presentation"></i>'+row.objective.description+'</span>';
                    //    else
                    //        return '<span class="ml-5"><i class="fas fa-parking text-success mr-2 mt-1" role="presentation"></i>'+row.objective.description+'</span>';

                    //}

                },
                {
                    targets: 2,
                    data: "objectiveLevelLevelName",
                    name: "objectiveLevelFk.levelName",
                    visible: false,

                },
                {
                    targets: 3,
                    data: "parentName",
                    name: "parentName"


                },
                {
                    targets: 4,
                    data: "objective.toDate",
                    name: "toDate",
                    render: function (toDate) {
                        debugger
                        if (toDate) {
                            return moment(toDate).format('L');
                        }
                        else {
                            return " ";
                        }
                    }
                },
                {
                    targets: 5,
                    data: "",
                    render: function (userName2, type, row, meta) {
                        var profilePicture;
                        if (row.objective.userId) {
                            profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.objective.userId;
                        }
                        else {
                            profilePicture = "/Profile/GetDefaultProfilePicture";

                        }
                        var html = '<a href="#" class="btn-m-s"><img src = "' + profilePicture + '"}" class="profile-image-sm rounded-circle">  </a >';
                        //if (row.tblTeamId.length > 0) {
                        //    for (i = 0; i < row.tblTeamId.length; i++) {
                        //        if (row.tblTeamId[i] != row.objective.userId) {
                        //            var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + row.tblTeamId[i];
                        //            html += '<a href="#" class="btn-m-s"><img src = "' + profilePicture1 + '"}" class="profile-image-sm rounded-circle">  </a >';
                        //        }
                        //    }
                        // }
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
                    targets: 6,
                    data: "objective.progress",
                    name: "progress",
                    render: function (progress) {
                        if (progress) {
                            return "<small class='mb-1 d-block'></small><div class='progress '><div class='progress-bar bg-primary' role='progressbar' style='width:" + progress + "%;' aria-valuenow='" + progress + "' aria-valuemin='0' aria-valuemax='100'>" + progress + "%</div></div>";
                            //   return Status + " %";
                        }

                        return "<small class='mb-1 d-block'></small><div class='progress ' data-progressbar-value='0'><div class='progress-bar bg-primary'></div></div>";
                    }
                },
                {
                    targets: 7,
                    data: "userName3",
                    name: "userName3",
                    render: function (userName2, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.objective.creatorUserId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle mr-2")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName2);
                        return $container[0].outerHTML;
                    }
                },
                {
                    targets: 8,
                    data: "objective.creationTime",
                    render: function (creationTime) {
                        debugger;
                        //  return moment.utc(creationTime).local().format('L');

                        return moment(creationTime).format('L');
                    }
                },


            ]
        });


        $('#ProjectsTable tbody').on('click', 'tr.group-start', function () {
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable1.draw(false);
        });

        $('#ProjectsTable tbody').on('click', 'tr.dtrg-start', function () {
            debugger
            var name = $(this).data('name');
            collapsedGroups[name] = !collapsedGroups[name];
            dataTable1.draw(false);
        });

        $('#ProjectsTable tbody').on('click', 'td.strategy-project', function () {
            var tr = $(this).closest('tr');
            var row = dataTable1.row(tr);
            var Status = $("#Status1").val();

            if (row.child.isShown()) {
                row.child.hide();
                tr.removeClass('shown');
            }
            else {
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
            //dom:
            //    /*	--- Layout Structure 
            //        --- Options
            //        l	-	length changing input control
            //        f	-	filtering input
            //        t	-	The table!
            //        i	-	Table information summary
            //        p	-	pagination control
            //        r	-	processing display element
            //        B	-	buttons
            //        R	-	ColReorder
            //        S	-	Select

            //        --- Markup
            //        < and >				- div element
            //        <"class" and >		- div with a class
            //        <"#id" and >		- div with an ID
            //        <"#id.class" and >	- div with an ID and a class

            //        --- Further reading
            //        https://datatables.net/reference/option/dom
            //        --------------------------------------
            //     */
            //    "<'row mb-3'<'col-sm-12 col-md-6 d-flex align-items-center justify-content-start'f><'col-sm-12 col-md-6 d-flex align-items-center justify-content-end'B>>" +
            //    "<'row'<'col-sm-12'tr>>" +
            //    "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
            //buttons: [
            //    //{
            //    //    text: app.localize('CreateNewDocument'),
            //    //    titleAttr: app.localize('CreateNewDocument'),
            //    //    className: 'btn btn-success btn-sm mr-1 create'
            //    //},
            //    {
            //        extend: 'colvis',
            //        text: 'Column Visibility',
            //        titleAttr: 'Col visibility',
            //        className: 'btn-outline-default'
            //    },
            //    {
            //        extend: 'pdfHtml5',
            //        text: 'PDF',
            //        titleAttr: 'Generate PDF',
            //        className: 'btn-outline-danger btn-sm mr-1'
            //    },
            //    {
            //        extend: 'excelHtml5',
            //        text: 'Excel',
            //        titleAttr: 'Generate Excel',
            //        className: 'btn-outline-success btn-sm mr-1'
            //    },
            //    //{
            //    //    extend: 'csvHtml5',
            //    //    text: 'CSV',
            //    //    titleAttr: 'Generate CSV',
            //    //    className: 'btn-outline-primary btn-sm mr-1'
            //    //},
            //    //{
            //    //    extend: 'copyHtml5',
            //    //    text: 'Copy',
            //    //    titleAttr: 'Copy to clipboard',
            //    //    className: 'btn-outline-primary btn-sm mr-1'
            //    //},
            //    {
            //        extend: 'print',
            //        text: 'Print',
            //        titleAttr: 'Print Table',
            //        className: 'btn-outline-primary btn-sm'
            //    }

            //],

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
                    targets: 9,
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
                {
                    targets: 7,
                    data: "userName3",
                    name: "userName3",
                    render: function (userName2, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.objective.creatorUserId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle mr-2")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName2);
                        return $container[0].outerHTML;
                    }
                },
                {
                    targets: 8,
                    data: "objective.creationTime",
                    render: function (creationTime) {
                        return moment.utc(creationTime).local().format('L');

                        //return moment(creationTime).format('L LT');
                    }
                },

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
                $("#Ob" + $("#MasterRecordId").val()).find("td:first").trigger("click");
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
                if (dataTable.row('.shown').length) {
                    $('.details-control', dataTable.row('.shown').node()).click();
                }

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

            var div = $('<div/>')
                .addClass('loading')
                .attr("id", "div" + id)
                .text('Loading...');
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Objectives/GetKR',
                dataType: "html",
                data: { id: id, creatorId: rowData.objective.creatorUserId },
                async: false,
                success: function (data) {
                    debugger
                    div.html(data).removeClass('loading');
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

