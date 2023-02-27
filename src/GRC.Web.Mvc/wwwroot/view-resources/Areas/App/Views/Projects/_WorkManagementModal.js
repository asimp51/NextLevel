var _projectsService = abp.services.app.projects;
var _taskStatusesService = abp.services.app.taskStatuses;
var _risksService = abp.services.app.risks;
        var _analyticsTwelvesService = abp.services.app.analyticsTwelves;
(function ($) {
    app.modals.WorkManagementModal = function () {


        var _modalManager;
        var _$projectInformationForm = null;
        var _$riskInformationForm = null;
        function formatState2(state) {
            if (!state.id) {
                return state.text;
            }
            var profileId;
            if (state.id == 4) {
                profileId = '<span class="mr-3"><i class="fas fa-tasks mr-1"></i> ' + state.text + '</span>'

            }
            else if (state.id == 2) {
                profileId = '<span class="mr-3"><i class="fas fa-parking mr-1"></i> ' + state.text + '</span>'

            }
            else if (state.id == 5) {
                profileId = '<span class="mr-3"><i class="fas fa-caret-square-right mr-1"></i> ' + state.text + '</span>'

            }
            else if (state.id == 3) {
                profileId = '<span class="mr-3"><i class="fas fa-folder mr-1"></i> ' + state.text + '</span>'

            }
            

            var $state = $(
                profileId
            );
            return $state;

        }
        function drawChart() {

            $.ajax({
                dataType: "json",
                type: "post",
                url: abp.appPath + "App/Projects/ViewProjectTree",
                data: { id: $("#Pid").val() },
                async: false,
                success: function (data) {
                    var chartdata = new google.visualization.DataTable();
                    chartdata.addColumn('string', 'Name');
                    chartdata.addColumn('string', 'Manager');
                    chartdata.addColumn('string', 'ToolTip');
                    $("#chart_div").html("");


                    for (var i = 0; i < data.result.length; i++) {
                        if (i == 0) {
                            var id = data.result[i].Id.toString();
                            var user = data.result[i].Icon;
                            var type = data.result[i].Type;
                            var fullName = data.result[i].Name;
                            var parentId = data.result[i].ParentId != null ? data.result[i].ParentId.toString() : '';
                            var html = `<div class="card-body">
                                        <div class="d-flex flex-row pb-3 pt-2  border-top-0 border-left-0 border-right-0">
                                            
                                            <h5 class="mb-0 flex-1 text-dark fw-500" style="white-space:nowrap">
                                                <small class="m-0 l-h-n" style="white-space:nowrap">
                                              <span class="${type == 2 ? "fas fa-parking text-success" : type == 3 ? "fas fa-folder text-warning" : type == 4 ? "fas fa-tasks text-info" : "fas fa-caret-square-right text-danger"}"></span>   ${fullName}

                                                </small>
                                           </h5>

                                        </div>

                                        <div>
<a id="${id}" href="javascript:void(0);" class="tblData"><i class= "fal fa-eye" ></i></a>
<a id="${id}" href="javascript:void(0);" class="delete"><i class= "fal fa-trash-alt" ></i></a>
                                           
                                        </div>
                                    </div>`;

                            chartdata.addRows([[{
                                v: id,
                                f: html
                            }, null, user]]);
                        }
                        else {
                            var id = data.result[i].Id.toString();
                            var user = data.result[i].Icon;
                            var type = data.result[i].Type;
                            var fullName = data.result[i].Name;
                            var parentId = data.result[i].ParentId != null ? data.result[i].ParentId.toString() : '';
                            var html = `<div class="card-body">
                                        <div class="d-flex flex-row pb-3 pt-2  border-top-0 border-left-0 border-right-0">
                                            
                                            <h5 class="mb-0 flex-1 text-dark fw-500" style="white-space:nowrap">
                                                <small class="m-0 l-h-n" style="white-space:nowrap">
                                              <span class="${type == 2 ? "fas fa-parking text-success" : type == 3 ? "fas fa-folder text-warning" : type == 4 ? "fas fa-tasks text-info" : "fas fa-caret-square-right text-danger"}"></span>   ${fullName}

                                                </small>
                                           </h5>

                                        </div>

                                        <div>
<a id="${id}" href="javascript:void(0);" class="tblData"><i class= "fal fa-eye" ></i></a>
<a id="${id}" href="javascript:void(0);" class="delete"><i class= "fal fa-trash-alt" ></i></a>
                                           
                                        </div>
                                    </div>`;

                            chartdata.addRows([[{
                                v: id,
                                f: html
                            }, parentId, user]]);
                        }

                }
                    // Create the chart.
                    //<a id="${parentId}" data-type="${type}" href="javascript:void(0);" class="addProject"><i class="fal fa-plus-square" ></i></a>

                    var chart = new google.visualization.OrgChart(document.getElementById('chart_div'));
                    // Draw the chart, setting the allowHtml option to true for the tooltips.
                    chart.draw(chartdata, { 'allowHtml': true, 'allowCollapse': true });
                    $("#orgChart").contentZoomSlider({
                        toolContainer: ".zoom-tool-bar"
                    });
                }
            });


        }


          var _createOrEditBoardModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskStatuses/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TaskStatuses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskStatusModal'
        });
   
        var _createModal = new app.RightModalManager({
            viewUrl: abp.appPath + "App/Projects/GetProjectActivityModel",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/Project/_ProjectActivityModel.js",
            modalClass: "CreateOrEditProjectActivityModal"
        });

        var _uploadFiles = new app.ModalManager({
            viewUrl: abp.appPath + "App/Projects/UploadFiles",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/Projects/FileExplorer.js",
            modalClass: "UploadFileModal"
        });
        var _uploadFile = new app.ModalManager({
            viewUrl: abp.appPath + "App/Projects/UploadFile",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/Projects/SingleFileExplorer.js",
            modalClass: "UploadSingleFileModal"
        });
        var _retentionFile = new app.ModalManager({
            viewUrl: abp.appPath + "App/ProjectFiles/RetentionFile",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/Projects/Retention.js",
            modalClass: "RetentionFileModal"
        });

        var _viewProjectFileModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/ViewprojectFileModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js',

            modalClass: 'ViewProjectFileModal'
        });
        var _transferFileModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/TransferFile',
            modalClass: 'TransferFileModal'
        });

        var _createOrEditModal1 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectFileModal'
        });
        var _createOrEditHModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/AddOrEdit',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_CreateOrEditModal1.js',
            modalClass: 'CreateOrEditRiskHazardModal'
        });

        var _createOrEditRModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/RiskHazards/CreateOrEditModal',
            //  scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskHazards/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskHazardModal'
        });
        var _ProjectFileApprovalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/ProjectFileApprovalModal',
            modalClass: 'ViewProjectFileModal'
        });
 var _dataVisualizationModal = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/Projects/CreateOrEditDataVisualizationModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_DataVisualization.js',
            modalClass: 'CreateOrEditAnalyticsModal'
        });
        
       $(document).on("click", ".addReport", function (event) {
            event.stopImmediatePropagation()
            _dataVisualizationModal.open({ id: this.id });

         //   _ProjectFileApprovalModal.open({ id: this.id, type: $(this).data("type")});

        });
        $(document).on("click", ".approval", function (event) {
            event.stopImmediatePropagation()
            _createOrEditModal1.open({ id: this.id });

         //   _ProjectFileApprovalModal.open({ id: this.id, type: $(this).data("type")});

        });
        $(document).on("click", ".move,.copy", function (event) {
            event.stopImmediatePropagation()
            _transferFileModal.open({ id: $("#Pid").val(),Type:$(this).data("type")});

        });
        $(document).on("click", ".lock", function (event) {
            event.stopImmediatePropagation()
            
            abp.message.confirm($(this).data("name")
                ,
                app.localize('AreYouSureWantLockFile'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        //_projectsService.delete({
                        //    id: project.id
                        //}).done(function () {
                        //    getProjects(true);
                        //    abp.notify.success(app.localize('SuccessfullyDeleted'));
                        //});
                    }
                }
            );
        });

        $(document).on("click", ".delete", function (event) {
            event.stopImmediatePropagation();
            var Id = this.id;
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        debugger;

                        _projectsService.delete({
                            id: Id
                        }).done(function () {
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                            $.ajax({
                                type: "POST",
                                url: abp.appPath + 'App/Projects/SpaceTableView',
                                dataType: "html",
                                data: { id: $("#Pid").val(), action: 2 },
                                async: true,
                                success: function (data) {

                                    $("#spaceList").html("");
                                    $("#spaceList").html(data);
                                    new PerfectScrollbar('#spaceList');

                                    $("#type").select2({
                                        templateResult: formatState2,
                                        templateSelection: formatState2,
                                        dropdownAutoWidth: true,
                                        width: 'auto'
                                    });


                                    $('#nestable').nestable({
                                        onDragStart: function (l, e) {
                                            debugger
                                            // l is the main container
                                            // e is the element that was moved
                                            return false;
                                        },
                                        callback: function (l, e) {
                                            // l is the main container
                                            // e is the element that was moved
                                        },
                                    });
                                },
                                error: function (data) {
                                    _modalManager.setBusy(false);

                                },
                            });

                        });
                    }
                }
            );

        });

        $(document).on("click", ".detail", function (event) {
            event.stopImmediatePropagation()
            _viewProjectFileModal.open({ id: this.id });

        });
        abp.event.on('app.ReloadProjectFileApproverModel', function (data) {
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/ProjectFiles/RestoreProjectFile",
                datatype: 'html',
                async: true,
                data: { id: data.Id.result },
                success: function (response) {
                    $("#ProjectFileInformationsTab").html("")
                    $("#ProjectFileInformationsTab").html(response)
                    debugger;
                    $("#ProjectFiles_Tags").select2({
                        tags: true,
                        tokenSeparators: [',', ' ']
                    });
                    $('.date-picker').datetimepicker({
                        locale: abp.localization.currentLanguage.name,
                        format: 'L'
                    });
                }
            });
        });
        $(document).on("click", ".restore", function (event) {
            event.stopImmediatePropagation()
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/ProjectFiles/RestoreProjectFile",
                datatype: 'html',
                async: true,
                data: { id: this.id },
                success: function (response) {
                    $("#ProjectFileInformationsTab").html("")
                    $("#ProjectFileInformationsTab").html(response)
                    $("#ProjectFiles_Tags").select2({
                        tags: true,
                        tokenSeparators: [',', ' ']
                    });
                    $('.date-picker').datetimepicker({
                        locale: abp.localization.currentLanguage.name,
                        format: 'L'
                    });
                }
            });

        });

        (function () {
            $(function () {

                var _$myApprovalTable = $('#MyApproval');
                var _$myApprovalHistoryTable = $('#MyApprovalHistory');

                var _projectFilesService = abp.services.app.projectFiles;
                var _projectFileWorkflowsService = abp.services.app.projectFileWorkflows;

                $('.date-picker').datetimepicker({
                    locale: abp.localization.currentLanguage.name,
                    format: 'L'
                });

                var _permissions = {
                    create: abp.auth.hasPermission('Pages.ProjectFiles.Create'),
                    edit: abp.auth.hasPermission('Pages.ProjectFiles.Edit'),
                    'delete': abp.auth.hasPermission('Pages.ProjectFiles.Delete')
                };

                var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/ProjectFiles/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditProjectFileModal'
                });

                var _viewProjectFileModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/ProjectFiles/ViewprojectFileModal',
                    modalClass: 'ViewProjectFileModal'
                });

                var _ProjectFileApprovalModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/ProjectFiles/ProjectFileApprovalModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js',
                    modalClass: 'ProjectFileApprovalModal'
                });


                var getDateFilter = function (element) {
                    if (element.data("DateTimePicker").date() == null) {
                        return null;
                    }
                    return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
                }

                var dataTable = _$myApprovalTable.DataTable({
                    paging: true,
                    serverSide: true,
                    processing: true,
                    bFilter: false,
                    listAction: {
                        ajaxFunction: _projectFilesService.myApproval,
                        inputFilter: function () {
                            return {
                                filter: $('#ProjectFilesTableFilter').val(),
                                minBytesFilter: $('#MinBytesFilterId').val(),
                                maxBytesFilter: $('#MaxBytesFilterId').val(),
                                filePathFilter: $('#FilePathFilterId').val(),
                                fileExtensionFilter: $('#FileExtensionFilterId').val(),
                                fileNameFilter: $('#FileNameFilterId').val(),
                                fileSizeFilter: $('#FileSizeFilterId').val(),
                                projectNameFilter: $('#ProjectNameFilterId').val()
                            };
                        }
                    },
                    columnDefs: [
                        {
                            width: 120,
                            targets: 4,
                            data: null,
                            orderable: false,
                            autoWidth: false,
                            defaultContent: '',
                            rowAction: {
                                cssClass: '',
                                text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                                items: [
                                    {
                                        text: app.localize('Open'),
                                        action: function (data) {
                                            _ProjectFileApprovalModal.open({ id: data.record.projectFile.id });
                                        }
                                    },
                                    {}]
                                //{
                                //                      text: app.localize('Edit'),
                                //                      visible: function () {
                                //                          return _permissions.edit;
                                //                      },
                                //                      action: function (data) {
                                //                      _createOrEditModal.open({ id: data.record.projectFile.id });                                
                                //                      }
                                //                  }, 
                                //    {
                                //                          text: app.localize(''),
                                //                          visible: function () {
                                //                              return _permissions.delete;
                                //                          },
                                //                          action: function (data) {
                                //                              deleteProjectFile(data.record.projectFile);
                                //                          }
                                //}
                            }
                        },



                        {
                            targets: 0,
                            data: "projectFile.fileName",
                            name: "fileName"
                        },

                        {
                            targets: 1,
                            data: "projectName",
                            name: "projectFk.name"
                        },
                        {
                            targets: 2,
                            data: "fullName",
                            render: function (userName3, type, row, meta) {
                                var $container = $("<span/>");
                                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.projectFile.creatorUserId;

                                if (profilePicture) {
                                    var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                                    var $img = $("<img/>")
                                        .addClass("profile-image-sm rounded-circle mr-2")
                                        .attr("src", profilePicture);

                                    $link.append($img);
                                    $container.append($link);
                                }

                                $container.append(userName3);
                                return $container[0].outerHTML;
                            }
                        },
                        {
                            targets: 3,
                            data: "projectFile.creationTime",
                            render: function (creationTime) {
                                return moment(creationTime).format('L LT');
                            }
                        }
                    ]
                });

                function getProjectFiles() {
                    dataTable.ajax.reload();
                }
                abp.event.on('app.decisionResultVC', function () {
                    debugger
                    $.ajax({
                        method: 'POST',
                        url: abp.appPath + "App/ProjectFiles/DecisionResultVC",
                        datatype: 'html',
                        async: true,
                        data: { id: $("#mdlprojectfileId").val() },
                        success: function (response) {
                            $("#DecisionResult").html("")
                            $("#DecisionResult").show()

                            $("#DecisionResult").html(response)
                        }
                    });
                });

                $(document).on("click", ".download", function (event) {
                    event.stopImmediatePropagation()


                    var xhr = new XMLHttpRequest();
                    xhr.open("GET", "ProjectFiles/DownloadFile/?id=" + this.id, true);
                    xhr.responseType = "blob";
                    xhr.onload = function (e) {
                        if (this.status == 200) {
                            var blob = this.response;

                            /* Get filename from Content-Disposition header */
                            var filename = "";
                            var disposition = xhr.getResponseHeader('Content-Disposition');
                            if (disposition && disposition.indexOf('attachment') !== -1) {
                                var filenameRegex = /filename[^;=\n]*=((['"]).*?\2|[^;\n]*)/;
                                var matches = filenameRegex.exec(disposition);
                                if (matches != null && matches[1]) filename = matches[1].replace(/['"]/g, '');
                            }

                            // This does the trick
                            var a = document.createElement('a');
                            a.href = window.URL.createObjectURL(blob);
                            a.download = filename;
                            a.dispatchEvent(new MouseEvent('click'));
                        }
                    }
                    xhr.send();

                });

                abp.event.on('app.resolutionResultVC', function () {
                    $.ajax({
                        method: 'POST',
                        url: abp.appPath + "App/ProjectFiles/ResolutionResultVC",
                        datatype: 'html',
                        async: true,
                        data: { id: $("#mdlprojectfileId").val() },
                        success: function (response) {
                            $("#ResolutionResult").html("")
                            $("#ResolutionResult").show()

                            $("#ResolutionResult").html(response)
                        }
                    });
                });
                abp.event.on('app.workflowVC', function () {
                    $.ajax({
                        method: 'POST',
                        url: abp.appPath + "App/ProjectFiles/WorkflowVC",
                        datatype: 'html',
                        async: true,
                        data: { id: $("#mdlprojectfileId").val() },
                        success: function (response) {
                            $("#Workflow").html("")
                            $("#Workflow").html(response)
                        }
                    });
                });

                $(document).on("click", '#btnApprove', function () {
                    let Form = new FormData($('form[name=ProjectFileWorkflowInformationsForm]')[0]);
                    //  Form.append('Id', $("id").val());
                    var file = $('#fileinput')[0].files;

                    debugger
                    Form.append("MyFile", file[0]);
                    Form.append("status", 1);

                    $.ajax({
                        method: 'POST',
                        url: abp.appPath + "App/ProjectFileWorkflows/AddFile",
                        datatype: 'Json',
                        data: Form,
                        processData: false,
                        contentType: false,
                        success: function (response) {
                            debugger;
                            $(".modal-footer").hide();
                            dataTable.ajax.reload();
                            dataTable1.ajax.reload();
                            chat.user.loadApproverMessages();
                            $("#formDiv").hide()

                            abp.event.trigger('app.decisionResultVC');
                            abp.event.trigger('app.resolutionResultVC');
                            abp.event.trigger('app.workflowVC');

                        }
                    });

                });
                $(document).on("click", '#btnReject', function () {
                    let Form = new FormData($('form[name=ProjectFileWorkflowInformationsForm]')[0]);
                    //  Form.append('Id', $("id").val());
                    var file = $('#fileinput')[0].files;

                    debugger
                    Form.append("MyFile", file[0]);
                    Form.append("status", 2);

                    $.ajax({
                        method: 'POST',
                        url: abp.appPath + "App/ProjectFileWorkflows/AddFile",
                        datatype: 'Json',
                        data: Form,
                        processData: false,
                        contentType: false,
                        success: function (response) {
                            $(".modal-footer").hide();
                            dataTable.ajax.reload();
                            dataTable1.ajax.reload();
                            chat.user.loadApproverMessages();
                            $("#formDiv").hide()
                            abp.event.trigger('app.decisionResultVC');
                            abp.event.trigger('app.resolutionResultVC');
                            abp.event.trigger('app.workflowVC');

                        }
                    });
                });
                $('#ExportToExcelButton').click(function () {
                    _projectFilesService
                        .getProjectFilesToExcel({
                            filter: $('#ProjectFilesTableFilter').val(),
                            minBytesFilter: $('#MinBytesFilterId').val(),
                            maxBytesFilter: $('#MaxBytesFilterId').val(),
                            filePathFilter: $('#FilePathFilterId').val(),
                            fileExtensionFilter: $('#FileExtensionFilterId').val(),
                            fileNameFilter: $('#FileNameFilterId').val(),
                            fileSizeFilter: $('#FileSizeFilterId').val(),
                            projectNameFilter: $('#ProjectNameFilterId').val()
                        })
                        .done(function (result) {
                            app.downloadTempFile(result);
                        });
                });

                abp.event.on('app.createOrEditProjectFileModalSaved', function () {
                    getProjectFiles();
                });

                var dataTable1 = _$myApprovalHistoryTable.DataTable({
                    paging: true,
                    serverSide: true,
                    processing: true,
                    bFilter: false,
                    listAction: {
                        ajaxFunction: _projectFilesService.myApprovalHistory,
                        inputFilter: function () {
                            return {
                                filter: $('#ProjectFilesTableFilter').val(),
                                minBytesFilter: $('#MinBytesFilterId').val(),
                                maxBytesFilter: $('#MaxBytesFilterId').val(),
                                filePathFilter: $('#FilePathFilterId').val(),
                                fileExtensionFilter: $('#FileExtensionFilterId').val(),
                                fileNameFilter: $('#FileNameFilterId').val(),
                                fileSizeFilter: $('#FileSizeFilterId').val(),
                                projectNameFilter: $('#ProjectNameFilterId').val()
                            };
                        }
                    },
                    columnDefs: [
                        {
                            width: 120,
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
                                        text: app.localize('View'),
                                        action: function (data) {
                                            _ProjectFileApprovalModal.open({ id: data.record.projectFile.id });
                                        }
                                    },
                                    {}]
                                //{
                                //                      text: app.localize('Edit'),
                                //                      visible: function () {
                                //                          return _permissions.edit;
                                //                      },
                                //                      action: function (data) {
                                //                      _createOrEditModal.open({ id: data.record.projectFile.id });                                
                                //                      }
                                //                  }, 
                                //    {
                                //                          text: app.localize(''),
                                //                          visible: function () {
                                //                              return _permissions.delete;
                                //                          },
                                //                          action: function (data) {
                                //                              deleteProjectFile(data.record.projectFile);
                                //                          }
                                //}
                            }
                        },


                        {
                            targets: 0,
                            data: "projectFile.fileName",
                            name: "fileName"
                        },

                        {
                            targets: 1,
                            data: "projectName",
                            name: "projectFk.name"
                        },
                        {
                            targets: 2,
                            data: "projectFile.resolutionStatus",
                            name: "resolutionStatus",
                            render: (data, type, row, meta) => {
                                var Type = {
                                    1:
                                    {
                                        'title': 'Pending',
                                        'class': 'label kt-badge kt-badge--warning kt-badge--inline'
                                    },
                                    2:
                                    {
                                        'title': 'Approved',
                                        'class': 'label kt-badge kt-badge--success kt-badge--inline'
                                    },
                                    3:
                                    {
                                        'title': 'Rejected',
                                        'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                                    },



                                };
                                if (typeof Type[data] === 'undefined') {
                                    return data;
                                }
                                return '<span class="' + Type[data].class + '">' + Type[data].title + '</span>';


                            }
                        },
                        {
                            targets: 3,
                            data: "approvalStatusName",
                            name: "projectFk.approvalStatusName",
                            render: function (approvalStatusName) {
                                if (approvalStatusName == "Approved")
                                    return '<span class="label kt-badge kt-badge--success kt-badge--inline">' + approvalStatusName + '</span>';
                                else
                                    return '<span class="label kt-badge kt-badge--danger kt-badge--inline">' + approvalStatusName + '</span>';

                            }

                        },
                        {
                            targets: 4,
                            data: "lastModificationTime",
                            render: function (lastModificationTime) {
                                return moment(lastModificationTime).format('L LT');
                            }
                        },

                        {
                            targets: 5,
                            data: "fullName",
                            render: function (userName3, type, row, meta) {
                                var $container = $("<span/>");
                                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.projectFile.creatorUserId;

                                if (profilePicture) {
                                    var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                                    var $img = $("<img/>")
                                        .addClass("profile-image-sm rounded-circle mr-2")
                                        .attr("src", profilePicture);

                                    $link.append($img);
                                    $container.append($link);
                                }

                                $container.append(userName3);
                                return $container[0].outerHTML;
                            }
                        },
                        {
                            targets: 6,
                            data: "projectFile.creationTime",
                            render: function (creationTime) {
                                return moment(creationTime).format('L LT');
                            }
                        }
                    ]
                });

            });
        })();
        $(document).on("click", "#file-upload", function (event) {
            event.stopImmediatePropagation()

            _uploadFiles.open({ id: $("#Pid").val() })
        });
        
        $(document).on("click", ".upload", function (event) {
            event.stopImmediatePropagation()

            _uploadFile.open({ id: this.id })
        });
        $(document).on("click", ".retention", function (event) {
            event.stopImmediatePropagation()

            _retentionFile.open({ id: this.id })
        });
        $(document).on("click", ".addhazard", function () {
            var id = this.id;
            var activity = $(this).data("title");

            _createOrEditHModal.open({ id: id, Activityname: activity });

        });

        $(document).on("click", ".addrisk", function () {
            var id = this.id;
            var activity = $(this).data("title");
            _createOrEditRModal.open({ id: id, Activityname: activity });

        });
        $(document).on("click", '.addProject' ,function () {
            _createOrEditModal.open({ parentId: this.id, type: $(this).data("type") });
        });
        this.init = function (modalManager) {
            _modalManager = modalManager;
            new PerfectScrollbar('#WorkForceManagementTree');


			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$projectInformationForm = _modalManager.getModal().find('form[name=ProjectInformationsForm]');
            _$projectInformationForm.validate();
           

            function formatState(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId = (state.element.title == "" ? null : state.element.title)
                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

                var $state = $(
                    '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
                );
                return $state;

            }

            $("#AssigneesId").select2({
                templateResult: formatState,
                templateSelection: formatState

            });

            $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
                var target = $(e.target).attr("href") // activated tab

                if (target == "#js_pill_border_icon-14") {
debugger;
                    if ($("#Ptype").val() != "3" || $("#Ptype").val() != "1") {
                        $.ajax({
                            type: "POST",
                            url: abp.appPath + 'App/Projects/GanttView',
                            dataType: "html",
                            data: { id: $("#Pid").val(), type: $("#Ptype").val()},
                            async: false,
                            success: function (data) {

                                $("#GanttView").html("");
                                $("#GanttView").html(data);


                            },
                            error: function (data) {
                                _modalManager.setBusy(false);

                            },
                        });
                    }
                    else {
                        $("#GanttView").html("");

                        abp.message.warn(app.localize("ThisViewisNotAvailableForFolder"))
                    }

                }
                else if (target == "#js_pill_border_icon-15") {

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/SpaceTableView',
                        dataType: "html",
                        data: { id: $("#Pid").val(), action: 1 },
                        async: false,
                        success: function (data) {
                            debugger

                            $("#spaceTable").html("");
                            $("#spaceTable").html(data);
                            
                            new PerfectScrollbar('#spaceTable');
                            $("#type").select2({
                                templateResult: formatState2,
                                templateSelection: formatState2,
                                dropdownAutoWidth: true,
                                width: 'auto'
                            });
                            $("#example-advanced").treetable({ expandable: true, initialState: "expanded" });

                            // Highlight selected row
                            $("#example-advanced tbody").on("mousedown", "tr", function () {
                                $(".selected").not(this).removeClass("selected");
                                $(this).toggleClass("selected");
                            });

                            // Drag & Drop Example Code
                            $("#example-advanced .file, #example-advanced .folder").draggable({
                                helper: "clone",
                                opacity: .75,
                                refreshPositions: true,
                                revert: "invalid",
                                revertDuration: 300,
                                scroll: true
                            });

                            $("#example-advanced .folder").each(function () {
                                $(this).parents("#example-advanced tr").droppable({
                                    accept: ".file, .folder",
                                    drop: function (e, ui) {
                                        var droppedEl = ui.draggable.parents("tr");
                                        $("#example-advanced").treetable("move", droppedEl.data("ttId"), $(this).data("ttId"));
                                    },
                                    hoverClass: "accept",
                                    over: function (e, ui) {
                                        var droppedEl = ui.draggable.parents("tr");
                                        if (this != droppedEl[0] && !$(this).is(".expanded")) {
                                            $("#example-advanced").treetable("expandNode", $(this).data("ttId"));
                                        }
                                    }
                                });
                            });

                            $.ajax({
                                url: abp.appPath + "App/Projects/Breadcrumbs",
                                type: 'POST',
                                datatype: 'html',
                                data: { Id: $("#Pid").val() },
                                success: function (data) {
                                    abp.ui.clearBusy();

                                    $("#page-breadcrumb").html("");
                                    $("#page-breadcrumb").html(data);


                                }

                            });

                        },
                        error: function (data) {

                        },
                    });


                }
                else if (target == "#js_pill_border_icon-16") {
                    _modalManager.setBusy(true);

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/FileExplorer',
                        dataType: "html",
                        data: { id: $("#Pid").val(), action: 1 },
                        async: false,
                        success: function (data) {
                            //debugger
                            _modalManager.setBusy(false);

                            $("#fileExplorer").html("");
                            $("#fileExplorer").html(data);
                            new PerfectScrollbar('#fileExplorer');

                            KTFileManagerList.init();



                        },
                        error: function (data) {

                        },
                    });


                }
                else if (target == "#js_pill_border_icon-17") {
                    abp.ui.setBusy();

                    $.ajax({
                        url: abp.appPath + "App/Projects/GetStatsVC",
                        type: 'POST',
                        datatype: 'html',
                        data: { Id: $("#Pid").val() },
                        success: function (data) {
                            abp.ui.clearBusy();

                            $("#AnalyticsData").html("");
                            $("#AnalyticsData").html(data);


                        }

                    });


                }
                else if (target == "#js_pill_border_icon-18") {
                    abp.ui.setBusy();
                    debugger;
                    if ($("#Ptype").val() == "2") {
                        $.ajax({
                            type: "POST",
                            url: abp.appPath + 'App/Projects/CreateOrEditRiskModal',
                            dataType: "html",
                            data: { id: $("#Pid").val() },
                            async: false,
                            success: function (data) {
                                abp.ui.clearBusy();

                                $("#riskAssessment").html("");
                                $("#riskAssessment").html(data);
                                $('.date-picker').datetimepicker({
                                    locale: abp.localization.currentLanguage.name,
                                    format: 'L'
                                });

                                $("#approvalId").select2({
                                    templateResult: formatState,
                                    templateSelection: formatState

                                });
                                $("#organizationUnitId,#riskMatrixToolId").select2();

                                 _$riskInformationForm = $('form[name=RiskInformationsForm]');
                                _$riskInformationForm.validate();
                                $('#kt_repeater_1').repeater({
                                    initEmpty: false,

                                    defaultValues: {
                                        'text-input': 'foo'
                                    },

                                    show: function () {
                                        debugger;
                                        $(this).find("div[id='ion'").hide();

                                        var repeaterItems = $('span[id="increment"]').length;
                                        $(this).find("span[id='increment'").text(repeaterItems);
                                        //var el = $(this).prev().find(".R").children().children("input").attr("id");
                                        //el = parseInt(el.slice(-1));

                                        //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                                        //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                                        //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                                        //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

                                        //}
                                        debugger;
                                        if ($(this).find("a").length != 0) {
                                            var id = $(this).find("a")[0].id;
                                            $(this).find("a[id='" + id + "'").attr('id', "");
                                            $(this).find("div[class='input-group-append'").attr('id', "");

                                            $(this).find("div")[6].innerHTML = "";

                                        }
                                        $(this).slideDown();
                                    },

                                    hide: function (deleteElement) {
                                        var params = [this];
                                        debugger
                                        var id = "";
                                        if ($(this).find("a").length != 0) {
                                            id = $(this).find("a")[0].id;
                                        }
                                        if (id != "") {
                                            abp.message.confirm(
                                                '',
                                                app.localize('AreYouSure'),
                                                function (isConfirmed) {
                                                    if (isConfirmed) {
                                                        _riskActivitiesService.delete({
                                                            id: id
                                                        }).done(function () {
                                                            $(this).slideUp(deleteElement);
                                                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                                                            for (let i = 0; i < repeaterItems; i++) {
                                                                if ((parseInt(this.innerText) - 1) == i) {
                                                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                                }
                                                                else if ((parseInt(this.innerText) - 1) < i) {
                                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                                }
                                                                else {
                                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                                                }
                                                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                            }

                                                        });
                                                    }
                                                }
                                            );
                                        }
                                        else {
                                            $(this).slideUp(deleteElement);
                                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                                            for (let i = 0; i < repeaterItems; i++) {
                                                if ((parseInt(this.innerText) - 1) == i) {
                                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                }
                                                else if ((parseInt(this.innerText) - 1) < i) {
                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                }
                                                else {
                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                                }
                                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            }

                                        }

                                    }
                                });

                            },
                            error: function (data) {
                                _modalManager.setBusy(false);

                            },
                        });
                    }
                    else {
                        abp.ui.clearBusy();

                        $("#riskAssessment").html("");

                        abp.message.warn(app.localize("ThisViewisonlyAvailableforProject"))
                    }


                }
                else if (target == "#js_pill_border_icon-19") {
                    abp.ui.setBusy();

                    $.ajax({
                        url: abp.appPath + "App/Projects/DataVisualization",
                        type: 'POST',
                        datatype: 'html',
                        data: { Id: $("#Pid").val() },
                        success: function (data) {
                            abp.ui.clearBusy();

                            $("#dataVisualization").html("");
                            $("#dataVisualization").html(data);

debugger;
var dataTable =$('#AnalyticsTwelvesTable').DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _analyticsTwelvesService.getAllForProject,
                inputFilter: function () {
                    return {
                        filter: $('#AnalyticsTwelvesTableFilter').val(),
                        id: $('#Pid').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        //minStartDateFilter:  getDateFilter($('#MinStartDateFilterId')),
                        //maxStartDateFilter:  getDateFilter($('#MaxStartDateFilterId')),
                        //minEndDateFilter:  getDateFilter($('#MinEndDateFilterId')),
                        //maxEndDateFilter:  getDateFilter($('#MaxEndDateFilterId')),
                        periodFilter: $('#PeriodFilterId').val(),
                        userNameFilter: $('#UserNameFilterId').val(),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
                        hseSiteSiteNameFilter: $('#HSESiteSiteNameFilterId').val(),
                        analyticReportReportNameFilter: $('#AnalyticReportReportNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    // width: 120,
                    targets: 4,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('ViewReport'),
                                action: function (data) {
                                    _viewAnalyticsTwelveModal.open({ Id: data.record.analyticsTwelve.id, IsModal: true });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/AnalyticsTwelves/CreateOrEdit/" + data.record.analyticsTwelve.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteAnalyticsTwelve(data.record.analyticsTwelve);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "analyticsTwelve.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "analyticsTwelve.description",
                    name: "description"
                },
                //{
                //	targets: 3,
                //	 data: "analyticsTwelve.startDate",
                //	 name: "startDate" ,
                //render: function (startDate) {
                //	if (startDate) {
                //		return moment(startDate).format('L');
                //	}
                //	return "";
                //}

                //},
                //{
                //	targets: 4,
                //	 data: "analyticsTwelve.endDate",
                //	 name: "endDate" ,
                //render: function (endDate) {
                //	if (endDate) {
                //		return moment(endDate).format('L');
                //	}
                //	return "";
                //}

                //},
                //{
                //	targets: 5,
                //	 data: "analyticsTwelve.period",
                //	 name: "period"   
                //},
                {
                    targets: 2,
                    data: "userName",
                    name: "userFk.name",
                    render: function (userName, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.analyticsTwelve.userId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName);
                        return $container[0].outerHTML;
                    }

                },
                {
                    targets: 3,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                },
                //{
                //	targets: 8,
                //	 data: "hseSiteSiteName" ,
                //	 name: "hseSiteFk.siteName" 
                //},
                //{
                //	targets: 9,
                //	 data: "analyticReportReportName" ,
                //	 name: "analyticReportFk.reportName" 
                //}
            ]
        });

                        }

                    });


                }

                else if (target == "#js_pill_border_icon-11") {

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/SpaceTableView',
                        dataType: "html",
                        data: { id: $("#Pid").val(), action: 2 },
                        async: true,
                        success: function (data) {

                            $("#spaceList").html("");
                            $("#spaceList").html(data);
                            new PerfectScrollbar('#spaceList');

                            $("#type").select2({
                                templateResult: formatState2,
                                templateSelection: formatState2,
                                dropdownAutoWidth: true,
                                width: 'auto'
                            });


                            $('#nestable').nestable({
                                onDragStart: function (l, e) {
                                    debugger
                                    // l is the main container
                                    // e is the element that was moved
                                    return false;
                                },
                                callback: function (l, e) {
                                    // l is the main container
                                    // e is the element that was moved
                                },
                            });
                        },
                        error: function (data) {
                            _modalManager.setBusy(false);

                        },
                    });


                }

                else if (target == "#js_pill_border_icon-12") {
                    var Kdata,

                        kanbanEl = document.querySelector('.nk-kanban');
                    _modalManager.setBusy(true);

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/GetBoard',
                        dataType: "json",
                        traditional: true,
                        async: false,
                        // contentType: "application/json; charset=utf-8",
                        data: { Id: $("#Pid").val() },
                        success: function (data) {
                            _modalManager.setBusy(false);
                            $("#Board").html("")


                            Kdata = JSON.parse(data.result);



                        },
                        error: function (data) {
                            abp.ui.clearBusy();

                        },
                    });
                    var kanbanWrapper = $('.nk-kanban');
                    var addNewForm = $('.add-new-board');
                    //     addNewInput.toggle();
                    var kanban = new jKanban({
                        element: '.nk-kanban',
                        gutter: '15px',
                        widthBoard: '250px',
                        dragItems: true,                                         // if false, all items are not draggable
                        dragBoards: true,
                        boards: Kdata,
                        addItemButton: true,
                        responsivePercentage: false,                                    // if it is true I use percentage in the width of the boards and it is not necessary gutter and widthBoard
                        itemAddOptions: {
                            enabled: true, // add a button to board for easy item creation
                            content: '+ Add another task', // text or html content of the board button
                            class: 'kanban-add-task btn btn-block', // default class of the button
                            footer: true // position the button on footer
                        },
                        buttonContent: '+',
                        buttonClick: function (el, boardId) {
                            var addNew = document.createElement('form');
                            addNew.setAttribute('class', 'new-item-form');
                            addNew.innerHTML =
                                '<div class="mb-2">' +
                                '<textarea class="form-control add-new-item" rows="2" placeholder="Add Task" required></textarea>' +
                                '</div>' +
                                '<div class="mb-2">' +
                                '<button type="submit" class="btn btn-primary btn-sm mr-2">Add</button>' +
                                '<button type="button" class="btn btn-outline-secondary btn-sm cancel-add-item">Cancel</button>' +
                                '</div>';
                            kanban.addForm(boardId, addNew);
                            addNew.querySelector('textarea').focus();
                            addNew.addEventListener('submit', function (e) {
                                e.preventDefault();
                                _projectsService.createOrEdit({
                                    name: e.target[0].value,
                                    parentId: $("#Pid").val(),
                                    type: 4,
                                    icon: "fas fa-tasks"
                                }).done(function () {
                                    abp.event.trigger('app.UpdateBoard');
                                }).always(function () {
                                });

                                //var currentBoard = $(".kanban-board[data-id='" + boardId + "']");
                                //kanban.addElement(boardId, {
                                //    title: "<span class='kanban-text'>" + e.target[0].value + '</span>',
                                //    id: boardId + '-' + currentBoard.find('.kanban-item').length + 1
                                //});

                                //  currentBoard.find('.kanban-item:last-child .kanban-text').before(renderDropdown());
                                addNew.remove();
                            });
                            $(document).on('click', '.cancel-add-item', function () {
                                $(this).closest(addNew).toggle();
                            });
                        },

                        dragEl: function (el, source) {
                            //  when an item is dragging
                            //document.addEventListener('mousemove', isDragging);

                            var str = el.getAttribute('data-userid').split(',');
                            const toNumbers = str.map((i) => Number(i));
                            if ((toNumbers.indexOf(abp.session.userId) == -1)) {
                                kanban.drake.cancel(true);
                            }

                            //var data = parseInt(el.getAttribute('data-userid'))
                            //if (data != abp.session.userId)
                            //    kanban.drake.cancel(true);
                            //return;
                        },

                        dragendEl: function (el) {

                            // when an item stops dragging
                            //  var data = parseInt(el.getAttribute('data-userid'))
                            //  if (data == abp.session.userId)
                            document.removeEventListener('mousemove', isDragging);

                        },

                        dropEl: function (el, target, source, sibling) {
                            // when an item is dropped

                            var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                                targetId = $(target).closest("div.kanban-board").attr("data-id");
                            var data = parseInt(el.getAttribute('data-userid'));
                            var str = el.getAttribute('data-userid').split(',');
                            const toNumbers = str.map((i) => Number(i));

                            var id = el.getAttribute('data-eid');
                            if (targetId == "5") {
                                kanban.drake.cancel(true);
                            }
                            else if ((toNumbers.indexOf(abp.session.userId) > -1)) {

                                //if (source === target) {
                                //    kanban.drake.cancel(true);
                                //}
                                //else {
                                _projectsService.update({
                                    id: id,
                                    status: targetId,
                                    parentId: $("#Pid").val(),
                                    type: 4,
                                    icon: "fas fa-tasks"
                                }).done(function () {
                                    abp.event.trigger('app.UpdateBoard');
                                }).always(function () {
                                });

                                //     }
                            }

                        },

                        dragBoard: function (el, source) {
                            // when a board is dragging
                            var str = el.getAttribute('data-userid').split(',');
                            if ($.inArray(abp.session.userId, str) !== -1) {
                                kanban.drake.cancel(true);
                            }
                        },

                        dragendBoard: function (el) {
                            // when a board stops dragging

                        },

                    });

                    var titles = document.getElementsByClassName("kanban-board-header");
                    if (titles.length == 0) {
                        return;
                    }
                    else {
                        for (i = 0; i < titles.length; i++) {

                            var color = titles[i].className.split('_');
                            var cls = titles[i].className.split(' ');
                            //  alert($("." + titles[i].className))
                            // console.log($("." + titles[i].className))
                            $("." + cls[0] + "." + cls[1]).css("border-top-color", "#" + color[2]);
                        }
                    }
                    if (kanbanWrapper.length) {
                        new PerfectScrollbar(kanbanWrapper[0]);

                    }

                    //// Render add new inline with boards
                    $('.kanban-container').append('<form class="add-new-board">' +
                        ' <label class="add-new-btn mb-2" for="add-new-board-input">' +
                        '  <i class="fal fa-plus align-middle"></i>' +
                        ' <span class="align-middle">Add new</span>' +
                        '  </label > ' +
                        '   <input type="text" class="form-control add-new-board-input mb-50" placeholder="Add Board Title" id="add-new-board-input" required style="display: none;" />' +
                        '  <div class="mb-1 add-new-board-input" style="display: none;">' +
                        '   <button class="btn btn-primary btn-sm me-75 add-new">Add</button>' +
                        '  <button type="button" class="btn btn-outline-secondary btn-sm cancel-add-new">Cancel</button>' +
                        '  </div>' +
                        '  </form>');

                    //// Change add item button to flat button
                    $.each($('.kanban-title-button'), function () {
                        $(this).removeClass().addClass('kanban-title-button btn btn-flat-secondary btn-sm ms-50');
                        Waves.init();
                        Waves.attach("[class*='btn-flat-']");
                    });

                    //// Makes kanban title editable
                    //$(document).on('mouseenter', '.title', function () {
                    //    $(this).attr('contenteditable', 'true');
                    //});


                    //// Deletes Board
                    $(document).on('click', '.deleteboard', function () {
                        debugger;
                        var id = this.id; //$(this).closest('.kanban-board').data('id');
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    _taskStatusesService.delete({
                                        id: id
                                    }).done(function () {
                                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                                    });
                                }
                            }
                        );
                        kanban.removeBoard(id);
                    });

                    //// Delete task
                    $(document).on('click', '.dropdown-item.delete-task', function () {
                        openSidebar = true;
                        var id = $(this).closest('.kanban-item').data('eid');
                        kanban.removeElement(id);
                    });

                    $(document).on('click', '.editboard', function (e) {
                        var name = $(this).data("name");
                        if (name != "Completed") {
                            e.preventDefault();
                            _createOrEditBoardModal.open({ id: this.id, projectId: $("#Pid").val() })
                        }
                        else {
                            abp.notify.warn(app.localize('Youcannotdelete'));

                        }
                    });
                    // Add new board
                    $(document).on('click', '.add-new-btn', function (e) {
                        e.preventDefault();
                        _createOrEditBoardModal.open({ projectId: $("#Pid").val() })

                    });
                    var x = document.getElementsByClassName("kanban-container");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " full-height");
                    }

                    var x = document.getElementsByClassName("kanban-board");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " board-full-height");
                    }

                    var x = document.getElementsByClassName("kanban-drag");
                    var i;
                    for (i = 0; i < x.length; i++) {
                        var _attribute = x[i].getAttribute("class");
                        x[i].setAttribute("class", _attribute + " drag-full-height");
                    }
                    const kanbanHeight = kanbanEl.getAttribute('data-kt-jkanban-height');

                    const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                    allBoards.forEach(board => {
                        board.style.maxHeight = kanbanHeight + 'px';
                    });

                    const isDragging = (e) => {
                        const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                        allBoards.forEach(board => {
                            // Get inner item element
                            const dragItem = board.querySelector('.gu-transit');

                            // Stop drag on inactive board
                            if (!dragItem) {
                                return;
                            }

                            // Get jKanban drag container
                            const containerRect = board.getBoundingClientRect();

                            // Get inner item size
                            const itemSize = dragItem.offsetHeight;

                            // Get dragging element position
                            const dragMirror = document.querySelector('.gu-mirror');
                            const mirrorRect = dragMirror.getBoundingClientRect();

                            // Calculate drag element vs jKanban container
                            const topDiff = mirrorRect.top - containerRect.top;
                            const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                            // Scroll container
                            if (topDiff <= itemSize) {
                                // Scroll up if item at top of container
                                board.scroll({
                                    top: board.scrollTop - 3,
                                });
                            } else if (bottomDiff <= itemSize) {
                                // Scroll down if item at bottom of container
                                board.scroll({
                                    top: board.scrollTop + 3,
                                });
                            } else {
                                // Stop scroll if item in middle of container
                                board.scroll({
                                    top: board.scrollTop,
                                });
                            }
                        });
                    }



                }
                else {

                    google.charts.load('current', { packages: ["orgchart"] });
                    google.charts.setOnLoadCallback(drawChart);

                    const element = document.getElementById('chart_div')
                    

                    $("#chart_div").contentZoomSlider({
                        toolContainer: ".zoom-tool-bar"
                    });
                    const zoomInButton = document.getElementById('zoom-in');
                    const zoomOutButton = document.getElementById('zoom-out');
                    const resetButton = document.getElementById('reset');
                    const panzoom = Panzoom(element);
                    const parent = element.parentElement
                    // No function bind needed
                    parent.addEventListener('wheel', panzoom.zoomWithWheel);
                    zoomInButton.addEventListener('click', panzoom.zoomIn)
                    zoomOutButton.addEventListener('click', panzoom.zoomOut)
                    resetButton.addEventListener('click', panzoom.reset)

                }

            });


        };
       
        function save() {
            debugger;

            if (!_$riskInformationForm.valid()) {
                return;
            }
            if ($('#Risk_OrganizationUnitId').prop('required') && $('#Risk_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }

            var risk = _$riskInformationForm.serializeFormToObject();
            Activity = [];
            for (i in risk.Repeated) {
                var json = {};
                json["Id"] = risk.Repeated[i].ActivityId || '0';
                json["ActiviyType"] = risk.Repeated[i].activiyType || '';
                json["Activity"] = risk.Repeated[i].activity || '0';

                Activity.push(json);
            }

            risk.Activity = Activity,
                abp.ui.setBusy();
            _risksService.createOrEdit(
                risk
            ).done(function (data) {
                debugger;
                $("#riskId").val(data);
                abp.notify.info(app.localize('SavedSuccessfully'));
                //   abp.event.trigger('app.createOrEditRiskModalSaved');
                abp.event.trigger('app.UpdateActivity', { id: data });
                //if (typeof (successCallback) === 'function') {
                //    successCallback();
                //}
            }).always(function () {
                abp.ui.clearBusy();
            });
        };
        abp.event.on('app.UpdateActivity', function (input) {

            abp.ui.setBusy();
            //   e.preventDefault()

            $.get(abp.appPath + "App/Risks/UpdateRiskActivityVC",
                { RiskId: input.id },
                function (data) {
                    $(".RiskActivity").html(" ");

                    $(".RiskActivity").html(data);
                    $('#kt_repeater_1').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                            debugger;
                            $(this).find("div[id='ion'").hide();

                            var repeaterItems = $('span[id="increment"]').length;
                            $(this).find("span[id='increment'").text(repeaterItems);
                            //var el = $(this).prev().find(".R").children().children("input").attr("id");
                            //el = parseInt(el.slice(-1));

                            //$(this).find("input[id='customRadio11'").attr('id', "customRadio1" + (el + 1));
                            //$(this).find("label[for='customRadio11'").attr('for', "customRadio1" + (el + 1));
                            //$(this).find("input[id='customRadio21'").attr('id', "customRadio2" + (el + 1));
                            //$(this).find("label[for='customRadio21'").attr('for', "customRadio2" + (el + 1));

                            //}
                            debugger;
                            if ($(this).find("a").length != 0) {
                                var id = $(this).find("a")[0].id;
                                $(this).find("a[id='" + id + "'").attr('id', "");
                                $(this).find("div[class='input-group-append'").attr('id', "");

                                $(this).find("div")[6].innerHTML = "";

                            }
                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            var params = [this];
                            debugger
                            var id = "";
                            if ($(this).find("a").length != 0) {
                                id = $(this).find("a")[0].id;
                            }
                            if (id != "") {
                                abp.message.confirm(
                                    '',
                                    app.localize('AreYouSure'),
                                    function (isConfirmed) {
                                        if (isConfirmed) {
                                            _riskActivitiesService.delete({
                                                id: id
                                            }).done(function () {
                                                $(this).slideUp(deleteElement);
                                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                                                for (let i = 0; i < repeaterItems; i++) {
                                                    if ((parseInt(this.innerText) - 1) == i) {
                                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else if ((parseInt(this.innerText) - 1) < i) {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                                    }
                                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                }

                                            });
                                        }
                                    }
                                );
                            }
                            else {
                                $(this).slideUp(deleteElement);
                                var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                                for (let i = 0; i < repeaterItems; i++) {
                                    if ((parseInt(this.innerText) - 1) == i) {
                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else if ((parseInt(this.innerText) - 1) < i) {
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                    }
                                    else {
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                    }
                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                }

                            }

                        }
                    });

                }).always(function () {
                    abp.ui.clearBusy();
                });

        });

        $(document).on("click", "#saveRiskBtn", function () {
            save();


        });
       
     
        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectModal'
        });
        abp.event.on('app.UpdateBoard', function (data) {
            var Kdata,

                kanbanEl = document.querySelector('.nk-kanban');
            _modalManager.setBusy(true);

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/Projects/GetBoard',
                dataType: "json",
                traditional: true,
                async: false,
                // contentType: "application/json; charset=utf-8",
                data: { Id: $("#Pid").val() },
                success: function (data) {
                    _modalManager.setBusy(false);
                    $("#Board").html("")


                    Kdata = JSON.parse(data.result);



                },
                error: function (data) {
                    abp.ui.clearBusy();

                },
            });
            var kanbanWrapper = $('.nk-kanban');
            var addNewForm = $('.add-new-board');
            //     addNewInput.toggle();
            var kanban = new jKanban({
                element: '.nk-kanban',
                gutter: '15px',
                widthBoard: '250px',
                dragItems: true,                                         // if false, all items are not draggable
                dragBoards: true,
                boards: Kdata,
                addItemButton: true,
                responsivePercentage: false,                                    // if it is true I use percentage in the width of the boards and it is not necessary gutter and widthBoard
                itemAddOptions: {
                    enabled: true, // add a button to board for easy item creation
                    content: '+ Add another task', // text or html content of the board button
                    class: 'kanban-add-task btn btn-block', // default class of the button
                    footer: true // position the button on footer
                },
                buttonContent: '+',
                buttonClick: function (el, boardId) {
                    var addNew = document.createElement('form');
                    addNew.setAttribute('class', 'new-item-form');
                    addNew.innerHTML =
                        '<div class="mb-2">' +
                        '<textarea class="form-control add-new-item" rows="2" placeholder="Add Task" required></textarea>' +
                        '</div>' +
                        '<div class="mb-2">' +
                        '<button type="submit" class="btn btn-primary btn-sm mr-2">Add</button>' +
                        '<button type="button" class="btn btn-outline-secondary btn-sm cancel-add-item">Cancel</button>' +
                        '</div>';
                    kanban.addForm(boardId, addNew);
                    addNew.querySelector('textarea').focus();
                    addNew.addEventListener('submit', function (e) {
                        e.preventDefault();
                        _projectsService.createOrEdit({
                            name: e.target[0].value,
                            parentId: $("#Pid").val(),
                            type: 4,
                            icon: "fas fa-tasks"
                        }).done(function () {
                            abp.event.trigger('app.UpdateBoard');
                        }).always(function () {
                        });

                        //var currentBoard = $(".kanban-board[data-id='" + boardId + "']");
                        //kanban.addElement(boardId, {
                        //    title: "<span class='kanban-text'>" + e.target[0].value + '</span>',
                        //    id: boardId + '-' + currentBoard.find('.kanban-item').length + 1
                        //});

                        //  currentBoard.find('.kanban-item:last-child .kanban-text').before(renderDropdown());
                        addNew.remove();
                    });
                    $(document).on('click', '.cancel-add-item', function () {
                        $(this).closest(addNew).toggle();
                    });
                },

                dragEl: function (el, source) {
                    //  when an item is dragging
                    //document.addEventListener('mousemove', isDragging);
                     
                    var str = el.getAttribute('data-userid').split(',');
                    const toNumbers = str.map((i) => Number(i));
                    if ((toNumbers.indexOf(abp.session.userId) == -1)) {
                        kanban.drake.cancel(true);
                    }
                   
                    //var data = parseInt(el.getAttribute('data-userid'))
                    //if (data != abp.session.userId)
                    //    kanban.drake.cancel(true);
                    //return;
                },

                dragendEl: function (el) {

                    // when an item stops dragging
                    //  var data = parseInt(el.getAttribute('data-userid'))
                    //  if (data == abp.session.userId)
                    document.removeEventListener('mousemove', isDragging);

                },

                dropEl: function (el, target, source, sibling) {
                    // when an item is dropped

                    var sourceId = $(source).closest("div.kanban-board").attr("data-id"),
                        targetId = $(target).closest("div.kanban-board").attr("data-id");
                    var data = parseInt(el.getAttribute('data-userid'));
                    var str = el.getAttribute('data-userid').split(',');
                    const toNumbers = str.map((i) => Number(i));

                    var id = el.getAttribute('data-eid');
                    if (targetId == "5") {
                        kanban.drake.cancel(true);
                    }
                    else if ((toNumbers.indexOf(abp.session.userId) > -1)) {

                        //if (source === target) {
                        //    kanban.drake.cancel(true);
                        //}
                        //else {
                        _projectsService.update({
                            id: id,
                            status: targetId,
                            parentId: $("#Pid").val(),
                            type: 4,
                            icon: "fas fa-tasks"
                        }).done(function () {
                            abp.event.trigger('app.UpdateBoard');
                        }).always(function () {
                        });

                        //     }
                    }

                },

                dragBoard: function (el, source) {
                    // when a board is dragging
                    var str = el.getAttribute('data-userid').split(',');
                    if ($.inArray(abp.session.userId, str) !== -1) {
                        kanban.drake.cancel(true);
                    }
                },

                dragendBoard: function (el) {
                    // when a board stops dragging

                },

            });
            var titles = document.getElementsByClassName("kanban-board-header");
            if (titles.length == 0) {
                return;
            }
            else {
                for (i = 0; i < titles.length; i++) {

                    var color = titles[i].className.split('_');
                    var cls = titles[i].className.split(' ');
                    //  alert($("." + titles[i].className))
                    // console.log($("." + titles[i].className))
                    $("." + cls[0] + "." + cls[1]).css("border-top-color", "#" + color[2]);
                }
            }
            if (kanbanWrapper.length) {
                new PerfectScrollbar(kanbanWrapper[0]);
            }

            //// Render add new inline with boards
            $('.kanban-container').append('<form class="add-new-board">' +
                ' <label class="add-new-btn mb-2" for="add-new-board-input">' +
                '  <i class="fal fa-plus align-middle"></i>' +
                ' <span class="align-middle">Add new</span>' +
                '  </label > ' +
                '   <input type="text" class="form-control add-new-board-input mb-50" placeholder="Add Board Title" id="add-new-board-input" required style="display: none;" />' +
                '  <div class="mb-1 add-new-board-input" style="display: none;">' +
                '   <button class="btn btn-primary btn-sm me-75 add-new">Add</button>' +
                '  <button type="button" class="btn btn-outline-secondary btn-sm cancel-add-new">Cancel</button>' +
                '  </div>' +
                '  </form>');

            //// Change add item button to flat button
            $.each($('.kanban-title-button'), function () {
                $(this).removeClass().addClass('kanban-title-button btn btn-flat-secondary btn-sm ms-50');
                Waves.init();
                Waves.attach("[class*='btn-flat-']");
            });

            //// Makes kanban title editable
            //$(document).on('mouseenter', '.title', function () {
            //    $(this).attr('contenteditable', 'true');
            //});


            //// Deletes Board
            $(document).on('click', '.deleteboard', function () {
                debugger;
                var id = this.id; //$(this).closest('.kanban-board').data('id');
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _taskStatusesService.delete({
                                id: id
                            }).done(function () {
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        }
                    }
                );
                kanban.removeBoard(id);
            });


            //// Delete task
            $(document).on('click', '.dropdown-item.delete-task', function () {
                openSidebar = true;
                var id = $(this).closest('.kanban-item').data('eid');
                kanban.removeElement(id);
            });


            // Add new board
            $(document).on('click', '.add-new-btn', function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();

                _createOrEditBoardModal.open({ projectId: $("#Pid").val() })

            });

            var x = document.getElementsByClassName("kanban-container");
            var i;
            for (i = 0; i < x.length; i++) {
                var _attribute = x[i].getAttribute("class");
                x[i].setAttribute("class", _attribute + " full-height");
            }

            var x = document.getElementsByClassName("kanban-board");
            var i;
            for (i = 0; i < x.length; i++) {
                var _attribute = x[i].getAttribute("class");
                x[i].setAttribute("class", _attribute + " board-full-height");
            }

            var x = document.getElementsByClassName("kanban-drag");
            var i;
            for (i = 0; i < x.length; i++) {
                var _attribute = x[i].getAttribute("class");
                x[i].setAttribute("class", _attribute + " drag-full-height");
            }
            const kanbanHeight = kanbanEl.getAttribute('data-kt-jkanban-height');

            const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
            allBoards.forEach(board => {
                board.style.maxHeight = kanbanHeight + 'px';
            });

            const isDragging = (e) => {
                const allBoards = kanbanEl.querySelectorAll('.kanban-drag');
                allBoards.forEach(board => {
                    // Get inner item element
                    const dragItem = board.querySelector('.gu-transit');

                    // Stop drag on inactive board
                    if (!dragItem) {
                        return;
                    }

                    // Get jKanban drag container
                    const containerRect = board.getBoundingClientRect();

                    // Get inner item size
                    const itemSize = dragItem.offsetHeight;

                    // Get dragging element position
                    const dragMirror = document.querySelector('.gu-mirror');
                    const mirrorRect = dragMirror.getBoundingClientRect();

                    // Calculate drag element vs jKanban container
                    const topDiff = mirrorRect.top - containerRect.top;
                    const bottomDiff = containerRect.bottom - mirrorRect.bottom;

                    // Scroll container
                    if (topDiff <= itemSize) {
                        // Scroll up if item at top of container
                        board.scroll({
                            top: board.scrollTop - 3,
                        });
                    } else if (bottomDiff <= itemSize) {
                        // Scroll down if item at bottom of container
                        board.scroll({
                            top: board.scrollTop + 3,
                        });
                    } else {
                        // Stop scroll if item in middle of container
                        board.scroll({
                            top: board.scrollTop,
                        });
                    }
                });
            }




        });
         var _createOrEditBoardModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TaskStatuses/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TaskStatuses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTaskStatusModal'
        });
        var _editModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/Projects/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectModal'
        });

        //////////////////////////////// Start side panel ////////////////////////////////////////////////

      //  abp.event.on('app.workManagementTree', function () {
            var workManagementTree = {

                $tree: $('#WorkForceManagementTree'),

                $emptyInfo: $('#WorkForceManagementTreeEmpty'),

                show: function () {
                    workManagementTree.$emptyInfo.hide();
                    workManagementTree.$tree.show();
                },

                hide: function () {
                    workManagementTree.$emptyInfo.show();
                    workManagementTree.$tree.hide();
                },
                showEmpty: function () {
                    workManagementTree.$emptyInfo.show();
                    workManagementTree.$tree.hide();
                },

                hideEmpty: function () {
                    workManagementTree.$emptyInfo.hide();
                    workManagementTree.$tree.show();
                },


                setUnitCount: function (unitCount) {
                    workManagementTree.unitCount = unitCount;
                    if (unitCount) {
                        workManagementTree.show();
                    } else {
                        workManagementTree.hide();
                    }
                },
                setEmptyUnitCount: function (unitCount) {
                    workManagementTree.unitCount = unitCount;
                    if (unitCount) {
                           $("#j1_2").remove()

                        workManagementTree.showEmpty();
                    } else {
                        workManagementTree.hideEmpty();
                    }
                },

                refreshUnitCount: function () {
                    workManagementTree.setUnitCount(workManagementTree.$tree.jstree('get_json').length);
                },
               refreshEmptyUnitCount: function () {
                    workManagementTree.setEmptyUnitCount(workManagementTree.$emptyInfo.jstree('get_json').length);
                },

                selectedOu: {
                    id: null,
                    displayName: null,
                    code: null,

                    set: function (ouInTree) {
                        if (!ouInTree) {
                            workManagementTree.selectedOu.id = null;
                            workManagementTree.selectedOu.displayName = null;
                            workManagementTree.selectedOu.code = null;
                        } else {
                            workManagementTree.selectedOu.id = ouInTree.id;
                            workManagementTree.selectedOu.displayName = ouInTree.original.displayName;
                            workManagementTree.selectedOu.code = ouInTree.original.code;
                            $("#Pid").val(ouInTree.id)
                            $("#Ptype").val(ouInTree.original.type)
                            $("#Picon").val(ouInTree.original.icon)

                        }
                        if (ouInTree != null)

                            $.ajax({
                                type: "POST",
                                url: abp.appPath + 'App/Projects/SpaceTableView',
                                dataType: "html",
                                data: { id: $("#Pid").val(), action: 2 },
                                async: false,
                                success: function (data) {

                                    var id = $(".workMng").find("a.nav-link.active").attr("href")
                                    if (id != "#js_pill_border_icon-11") {
                                        $(".workMng").find("a.nav-link.active").removeClass("active")
                                        $(id).removeClass("active show")
                                        var active = $(".workMng").find("a.nav-link").attr("id")
                                        $("#" + active).addClass("active")
                                        $("#js_pill_border_icon-11").addClass("active show")
                                    }

                                    $("#spaceList").html("");
                                    $("#spaceList").html(data);
                                    $("#type").select2({
                                        templateResult: formatState2,
                                        templateSelection: formatState2,
                                        dropdownAutoWidth: true,
                                        width: 'auto'
                                    });

                                    $('#nestable').nestable({
                                        beforeDragStop: function (l, e, p) {
                                            // l is the main container
                                            // e is the element that was moved
                                            // p is the place where element was moved.
                                        },
                                        //onDragStart: function (l, e, p) {
                                        //    debugger
                                        //    // l is the main container
                                        //    // e is the element that was moved
                                        //    e.find("[data-type]");

                                        //    return false;
                                        //},
                                        //callback: function (l, e) {
                                        //    // l is the main container
                                        //    // e is the element that was moved
                                        //},
                                    });

                                    $.ajax({
                                        url: abp.appPath + "App/Projects/Breadcrumbs",
                                        type: 'POST',
                                        datatype: 'html',
                                        data: { Id: $("#Pid").val() },
                                        success: function (data) {
                                            abp.ui.clearBusy();

                                            $("#page-breadcrumb").html("");
                                            $("#page-breadcrumb").html(data);


                                        }

                                    });
                                },
                                error: function (data) {
                                    _modalManager.setBusy(false);

                                },
                            });
                    }
                },

                contextMenu: function (node) {

                    var items = {
                        addItem: {
                            label: app.localize('Additem'),
                            icon: 'la la-pencil',
                            //  _disabled: !_permissions.manageworkManagementTree,
                            action: false,
                            "submenu": {
                                "Task": {
                                    "seperator_before": false,
                                    "seperator_after": false,
                                    "label": app.localize('Task'),
                                    icon: 'fas fa-tasks',
                                    _disabled: node.parent == "#" ? true : false,
                                    action: function () {
                                        workManagementTree.addUnit(node.id.includes("j") ? node.a_attr.id : node.id , 4);
                                    }
                                    //action: function (data) {
                                    //    debugger;
                                    //    var instance = $.jstree.reference(data.reference);


                                    //    _createOrEditModal.open({
                                    //        parentId: node.parent,
                                    //        type:4
                                    //    },
                                    //        function (updatedOu) {
                                    //            node.original.displayName = updatedOu.displayName;
                                    //            instance.rename_node(node, workManagementTree.generateTextOnTree(updatedOu));
                                    //        });
                                    //}
                                },
                                "Project": {
                                    "seperator_before": false,
                                    "seperator_after": false,
                                    "label": app.localize('Project'),
                                    _disabled: node.original.type == 2 ? true : node.original.type == 5 ? true : false,

                                    icon: 'fas fa-parking',
                                    action: function () {
                                        workManagementTree.addUnit(node.id.includes("j") ? node.a_attr.id : node.id, 2);
                                    }

                                },
                                "Project Phase / Sub Project": {
                                    "seperator_before": false,
                                    "seperator_after": false,
                                    "label": app.localize('SubProject'),
                                    _disabled: node.parent == "#" ? true : (node.original.type == 3 || node.original.type == 5) ? true : false,
                                    icon: 'fas fa-caret-square-right',
                                    action: function () {
                                        workManagementTree.addUnit(node.id.includes("j") ? node.a_attr.id : node.id, 5);
                                    }
                                    //action: function (data) {
                                    //    debugger
                                    //    var instance = $.jstree.reference(data.reference);


                                    //    _createOrEditModal.open({
                                    //        parentId: node.parent,
                                    //        type: 2

                                    //    },
                                    //        function (updatedOu) {
                                    //            node.original.displayName = updatedOu.displayName;
                                    //            instance.rename_node(node, workManagementTree.generateTextOnTree(updatedOu));
                                    //        });
                                    //}
                                    //action: function (obj) {
                                    //    $node = tree.create_node($node, { text: app.localize('Project'), type: 'file', icon: 'fas fa-clipboard-list' });
                                    //    tree.deselect_all();
                                    //    tree.select_node($node);
                                    //}
                                },

                                "Folder": {
                                    "seperator_before": false,
                                    "seperator_after": false,
                                    "label": app.localize('Folder'),
                                    icon: 'fas fa-folder',
                                    action: function () {
debugger;
                                        workManagementTree.addUnit(node.id.includes("j") ? node.a_attr.id : node.id, 3);
                                    }
                                    //action: function (data) {
                                    //    debugger
                                    //    var instance = $.jstree.reference(data.reference);


                                    //    _createOrEditModal.open({
                                    //        parentId: node.parent,
                                    //        type: 3

                                    //    },
                                    //        function (updatedOu) {
                                    //            node.original.displayName = updatedOu.displayName;
                                    //            instance.rename_node(node, workManagementTree.generateTextOnTree(updatedOu));
                                    //        });
                                    //}
                                    //action: function (obj) {
                                    //    $node = tree.create_node($node, { text: app.localize('Folder'), type: 'default' });
                                    //    tree.deselect_all();
                                    //    tree.select_node($node);
                                    //}
                                }
                            }
                        },
                        editUnit: {
                            label: app.localize('Edit'),
                            icon: 'la la-pencil',
                            _disabled: node.parent == "#" ? true : false,
                            action: function (data) {
                                var instance = $.jstree.reference(data.reference);


                                _editModal.open({
                                    id: node.id.includes("j") ? node.a_attr.id : node.id,

                                },
                                    function (updatedOu) {
                                        node.original.displayName = updatedOu.displayName;
                                        instance.rename_node(node, workManagementTree.generateTextOnTree(updatedOu));
                                    });
                            }
                        },

                        //addSubUnit: {
                        //    label: app.localize('AddSubUnit'),
                        //    icon: 'la la-plus',
                        //    _disabled: node.parent == "#" ? true : false,
                        //    action: function () {
                        //        workManagementTree.addUnit(node.id);
                        //    }
                        //},



                        'delete': {
                            label: app.localize("Delete"),
                            icon: 'la la-remove',
                            _disabled: node.parent == "#" ? true : false,
                            action: function (data) {
                                var instance = $.jstree.reference(data.reference);

                                abp.message.confirm(
                                    app.localize('OrganizationUnitDeleteWarningMessage', node.original.displayName),
                                    app.localize('AreYouSure'),
                                    function (isConfirmed) {
                                        if (isConfirmed) {
                                            _projectsService.delete({
                                                id: node.id.includes("j") ? node.a_attr.id : node.id
                                            }).done(function () {
                                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                instance.delete_node(node);
                                                workManagementTree.refreshUnitCount();
                                            }).fail(function (err) {
                                                setTimeout(function () { abp.message.error(err.message); }, 500);
                                            });
                                        }
                                    }
                                );
                            }
                        }
                    };


                    return items;
                },

                addUnit: function (parentId, type) {
debugger
                    var instance=null;
                     instance = $.jstree.reference(workManagementTree.$tree);
                     if(instance==null)
                    {
                     instance = $.jstree.reference(workManagementTree.$emptyInfo);
                     }
                    _createOrEditModal.open({
                        parentId: parentId,
                        type: type
                    }, function (newOu) {
                        if (newOu.type != 4) {
                            instance.create_node(
                                parentId ? instance.get_node(parentId) : '#',
                                {
                                    id: newOu.id,
                                    parent: newOu.parentId ? newOu.parentId : '#',
                                    code: newOu.code,
                                    type: newOu.type,
                                    icon: newOu.parentId == 0 ? " " : newOu.type == 2 ? "fas fa-parking text-success" : newOu.type == 3 ? "fas fa-folder text-warning" : "fas fa-caret-square-right text-danger", displayName: newOu.Name,
                                    text: workManagementTree.generateTextOnTree(newOu),
                                    state: {
                                        opened: true
                                    }
                                });
                              if($.jstree.reference(workManagementTree.$emptyInfo)!=null)
                                {
                                   workManagementTree.refreshEmptyUnitCount();
                                }
                            else{

                            workManagementTree.refreshUnitCount();
                               }
                            $.ajax({
                                type: "POST",
                                url: abp.appPath + 'App/Projects/SpaceTableView',
                                dataType: "html",
                                data: { id: $("#Pid").val(), action: 2 },
                                async: false,
                                success: function (data) {
                                    var id = $(".workMng").find("a.nav-link.active").attr("href")
                                    if (id != "#js_pill_border_icon-11") {
                                        $(".workMng").find("a.nav-link.active").removeClass("active")
                                        $(id).removeClass("active show")
                                        var active = $(".workMng").find("a.nav-link").attr("id")
                                        $("#" + active).addClass("active")
                                        $("#js_pill_border_icon-11").addClass("active show")
                                    }

                                    $("#spaceList").html("");
                                    $("#spaceList").html(data);
                                    $("#type").select2({
                                        templateResult: formatState2,
                                        templateSelection: formatState2,
                                        dropdownAutoWidth: true,
                                        width: 'auto'
                                    });
                                    $('#nestable').nestable()

                                    $.ajax({
                                        url: abp.appPath + "App/Projects/Breadcrumbs",
                                        type: 'POST',
                                        datatype: 'html',
                                        data: { Id: $("#Pid").val() },
                                        success: function (data) {
                                            abp.ui.clearBusy();

                                            $("#page-breadcrumb").html("");
                                            $("#page-breadcrumb").html(data);


                                        }

                                    });

                                },
                                error: function (data) {
                                    _modalManager.setBusy(false);

                                },
                            });

                        }
                    });
                },

                generateTextOnTree: function (ou) {
                    var itemClass = ou.parentId == null ? 'Projects and folders' : ou.name;

                    return '<span class="ou-text" data-ou-id="' + ou.id + '" data-ou-type="' + ou.type + '">' +
                        app.htmlUtils.htmlEncodeText(itemClass.slice(0, 20)) +
                        //  ' <i class="fa fa-caret-down text-muted"></i> ' +
                        ' <span style="font-size: .82em; opacity: .5;">' +
                        '</span></span>'

                },


                getTreeDataFromServer: function (callback) {
                    _projectsService.getProjects({ id: $("#Sid").val() }).done(function (result) {
debugger
                        if (result.items.length == 1) {
                            treeData = _.map(result.items, function (item) {
                                return {
                                    id: item.id,
                                    parent: item.rowNo != 1 ? item.parentId : '#', //item.parentId ? item.parentId : '#',
                                    code: item.code,
                                    type: item.type,
                                    icon: item.parentId == null ? " " : item.type == 2 ? "fas fa-parking text-success" : item.type == 3 ? "fas fa-folder text-warning" : "fas fa-caret-square-right text-danger",
                                    displayName: item.name,
                                    text: workManagementTree.generateTextOnTree(item),
                                    state: {
                                        opened: true,
                                        disabled: item.type == 1 ? true : false
                                    },
                                    li_attr: { icon: item.icon, title: item.name },
                                };
                            });


                        }
                        else {
                            treeData = _.map(result.items, function (item) {
                                return {
                                    id: item.id,
                                    parent: item.rowNo != 1 ? item.parentId : '#', //item.parentId ? item.parentId : '#',
                                    code: item.code,
                                    type: item.type,
                                    icon: item.parentId == null ? " " : item.type == 2 ? "fas fa-parking text-success" : item.type == 3 ? "fas fa-folder text-warning" : "fas fa-caret-square-right text-danger",
                                    displayName: item.name,
                                    text: workManagementTree.generateTextOnTree(item),
                                    state: {
                                        opened: true,
                                        disabled: item.type == 1 ? true :false
                                    },
                                    li_attr: { icon: item.icon, title: item.name },
                                };
                            });

                        }
                        callback(treeData);

                    });
                },

                init: function () {
                    workManagementTree.getTreeDataFromServer(function (treeData) {
debugger;
                        if (treeData.length == 1 && treeData[0].type==1) {
                            //   workManagementTree.setUnitCount(0);

                            workManagementTree.$emptyInfo
                                .on('changed.jstree', function (e, data) {
                                    if (data.selected.length != 1) {
                                        workManagementTree.selectedOu.set(null);
                                    } else {
                                        var selectedNode = data.instance.get_node(data.selected[0] );
                                        workManagementTree.selectedOu.set(selectedNode);
                                    }
                                })
                                .jstree({
                                    'core': {
                                        // data: treeData,
                                        multiple: false,
                                        check_callback: function (operation, node, node_parent, node_position, more) {
                                            return true;
                                        }
                                    },
                                    types: {
                                        "default": {
                                            "icon": "fas fa-folder text-warning"
                                        },
                                        "file": {
                                            "icon": "fas fa-parking text-success"
                                        }
                                    },
                                    contextmenu: {
                                        items: workManagementTree.contextMenu
                                    },
                                    plugins: [
                                        "contextmenu",
                                        "dnd",
                                        //  "sort",
                                        //  "state",
                                        "types",
                                        "wholerow",
                                        "node_customize"
                                    ]
                                });

                            $('.addPF').click(function () {
                                _createOrEditModal.open({ parentId: this.id, type: 0 });
                            });

                            workManagementTree.$emptyInfo.on('click', '.ou-text .fa-caret-down', function (e) {
                                e.preventDefault();

                                var ouId = $(this).closest('.ou-text').attr('data-ou-id');
                                setTimeout(function () {
                                    workManagementTree.$emptyInfo.jstree('show_contextmenu', ouId);
                                }, 100);
                            });
                        }
                        else {
                            workManagementTree.setUnitCount(treeData.length);
                            workManagementTree.$tree
                                .on('changed.jstree', function (e, data) {
                                    if (data.selected.length != 1) {
                                        workManagementTree.selectedOu.set(null);
                                    } else {
                                        var selectedNode = data.instance.get_node(data.selected[0]);
                                        workManagementTree.selectedOu.set(selectedNode);
                                    }
                                })
                                .on('move_node.jstree', function (e, data) {

                                    var parentNodeName = (!data.parent || data.parent == '#')
                                        ? app.localize('Root')
                                        : workManagementTree.$tree.jstree('get_node', data.parent).original.displayName;

                                    abp.message.confirm(
                                        app.localize('OrganizationUnitMoveConfirmMessage', data.node.original.displayName, parentNodeName),
                                        app.localize('AreYouSure'),
                                        function (isConfirmed) {
                                            if (isConfirmed) {
                                                _projectService.moveProject({
                                                    id: data.node.id,
                                                    newParentId: data.parent === '#' ? null : data.parent
                                                }).done(function () {
                                                    abp.notify.success(app.localize('SuccessfullyMoved'));
                                                    workManagementTree.reload();
                                                }).fail(function (err) {
                                                    workManagementTree.$tree.jstree('refresh'); //rollback
                                                    setTimeout(function () { abp.message.error(err.message); }, 500);
                                                });
                                            } else {
                                                workManagementTree.$tree.jstree('refresh'); //rollback
                                            }
                                        }
                                    );
                                })
                                .jstree({
                                    'core': {
                                        data: treeData,
                                        multiple: false,
                                        check_callback: function (operation, node, node_parent, node_position, more) {
                                            return true;
                                        }
                                    },
                                    types: {
                                        "default": {
                                            "icon": "fas fa-folder text-warning"
                                        },
                                        "file": {
                                            "icon": "fas fa-parking text-success"
                                        }
                                    },
                                    contextmenu: {
                                        items: workManagementTree.contextMenu
                                    },
                                    sort: function (node1, node2) {
                                        if (this.get_node(node2).original.displayName < this.get_node(node1).original.displayName) {
                                            return 1;
                                        }

                                        return -1;
                                    },
                                    plugins: [
                                        "contextmenu",
                                        "dnd",
                                        //  "sort",
                                        "state",
                                        "types",
                                        "wholerow",
                                        "node_customize"
                                    ]
                                });

                            $('.addPF').click(function () {
                                _createOrEditModal.open({ id: this.id, type: 0 });
                            });

                            workManagementTree.$tree.on('click', '.ou-text .fa-caret-down', function (e) {
                                e.preventDefault();
                                alert("hello")
                                var ouId = $(this).closest('.ou-text').attr('data-ou-id');
                                setTimeout(function () {
                                    workManagementTree.$tree.jstree('show_contextmenu', ouId);
                                }, 100);
                            });
                        }

                    });
                },

                reload: function () {
                    workManagementTree.getTreeDataFromServer(function (treeData) {
                        workManagementTree.setUnitCount(treeData.length);
                        workManagementTree.$tree.jstree(true).settings.core.data = treeData;
                        workManagementTree.$tree.jstree('refresh');
                    });
                }
            };

            workManagementTree.init();
      //  });
               /////////////////////////////////////////  End side panel  /////////////////////////////////////////////////////////

        $(document).on('click', '.tblData', function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();
          
            _editModal.open({
                id: this.id,

            },
                function (updatedOu) {
                  //  workManagementTree.refreshUnitCount();
                    workManagementTree.reload();
                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/SpaceTableView',
                        dataType: "html",
                        data: { id: $("#Pid").val(), action: 2 },
                        async: false,
                        success: function (data) {
                            var id = $(".workMng").find("a.nav-link.active").attr("href")
                            if (id != "#js_pill_border_icon-11") {
                                $(".workMng").find("a.nav-link.active").removeClass("active")
                                $(id).removeClass("active show")
                                var active = $(".workMng").find("a.nav-link").attr("id")
                                $("#" + active).addClass("active")
                                $("#js_pill_border_icon-11").addClass("active show")
                            }

                            $("#spaceList").html("");
                            $("#spaceList").html(data);
                            $("#type").select2({
                                templateResult: formatState2,
                                templateSelection: formatState2,
                                dropdownAutoWidth: true,
                                width: 'auto'
                            });
                            $('#nestable').nestable()
                            $.ajax({
                                url: abp.appPath + "App/Projects/Breadcrumbs",
                                type: 'POST',
                                datatype: 'html',
                                data: { Id: $("#Pid").val() },
                                success: function (data) {
                                    abp.ui.clearBusy();

                                    $("#page-breadcrumb").html("");
                                    $("#page-breadcrumb").html(data);


                                }

                            });

                        },
                        error: function (data) {
                            _modalManager.setBusy(false);

                        },
                    });
                });

        });
       

        $(document).on('keydown', '#Name', function (e) {
            debugger;
            e.stopImmediatePropagation();

            if (this.value != "" && e.keyCode === 13)
            {
                if (($("#Ptype").val() == "2" && $('select#type option:selected').val() == "2") || ($("#Ptype").val() == "5" && $("select#type option:selected").val() == "2")) {
                    abp.notify.warn(app.localize('Youcannotcreateproject'));

                }
                else {
                    _projectsService.createOrEdit({
                        type: $("select#type option:selected").val(),
                        name: $("#Name").val(),
                        parentId: $("#Pid").val(),
                        icon: $("select#type option:selected").val() == 2 ? "fas fa-parking text-success" : $("select#type option:selected").val() == 3 ? "fas fa-folder text-warning" : $("select#type option:selected").val() == 4 ? "fas fa-tasks  text-info" : "fas fa-caret-square-right text-danger",
                    }).done(function () {
                        abp.notify.info(app.localize('SavedSuccessfully'));
                        $.ajax({
                            type: "POST",
                            url: abp.appPath + 'App/Projects/SpaceTableView',
                            dataType: "html",
                            data: { id: $("#Pid").val(), action: 2 },
                            async: false,
                            success: function (data) {
                                var id = $(".workMng").find("a.nav-link.active").attr("href")
                                if (id != "#js_pill_border_icon-11") {
                                    $(".workMng").find("a.nav-link.active").removeClass("active")
                                    $(id).removeClass("active show")
                                    var active = $(".workMng").find("a.nav-link").attr("id")
                                    $("#" + active).addClass("active")
                                    $("#js_pill_border_icon-11").addClass("active show")
                                }

                                $("#spaceList").html("");
                                $("#spaceList").html(data);
                                $("#type").select2({
                                    templateResult: formatState2,
                                    templateSelection: formatState2,
                                    dropdownAutoWidth: true,
                                    width: 'auto'
                                });
                                $('#nestable').nestable()
                                $.ajax({
                                    url: abp.appPath + "App/Projects/Breadcrumbs",
                                    type: 'POST',
                                    datatype: 'html',
                                    data: { Id: $("#Pid").val() },
                                    success: function (data) {
                                        abp.ui.clearBusy();

                                        $("#page-breadcrumb").html("");
                                        $("#page-breadcrumb").html(data);


                                    }

                                });

                            },
                            error: function (data) {
                                _modalManager.setBusy(false);

                            },
                        });

                        //abp.event.trigger('app.createOrEditProjectModalSaved');
                    }).always(function () {
                    });
                }
            }
        })
        this.save = function () {
            if (!_$projectInformationForm.valid()) {
                return;
            }
            debugger;
            var project = _$projectInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _projectsService.createOrEdit(
				project
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditProjectModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);


var _createOrEditModal = new app.ModalManager({
    viewUrl: abp.appPath + 'App/Projects/CreateOrEditModal',
    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_CreateOrEditModal.js',
    modalClass: 'CreateOrEditProjectModal'
});
var _editModal = new app.RightModalManager({
    viewUrl: abp.appPath + 'App/Projects/CreateOrEditModal',
    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_CreateOrEditModal.js',
    modalClass: 'CreateOrEditProjectModal'
});
function actionBegin(args) {
    debugger
    if (args.requestType == "beforeOpenEditDialog") {

        args.cancel = true;
        if (args.rowData.taskData.Type!=5)
        _editModal.open({ Id: args.rowData.Id});

    }
    else if (args.requestType == "beforeOpenAddDialog") {
        args.cancel = true;
        _createOrEditModal.open({ parentId: $("#Pid").val(), type: 4 });

    }

}

function actionComplete(args) {
    debugger
    //To update on indent,outdent,taskbar editing and predecessor drawn action
    if (args.requestType == "indent" || args.requestType == "outdent" || args.requestType == "recordUpdate" || (args.requestType === 'save' && args.modifiedRecords) || args.requestType == "drawConnectorLine") {

        debugger;
        var ganttRec = [];
        // Dialog Editing
        if (args.requestType == "save")
            ganttRec.push(args.modifiedRecords);
        else if (args.requestType == "drawConnectorLine")
            ganttRec.push(args.currentRecord);
        else
            ganttRec.push(args.data); // Cell Editing
        if (args.updatedRecords && args.updatedRecords.length)
            ganttRec = ganttRec.concat(args.updatedRecords);
           updateModifiedGanttRecords(ganttRec);
    }
    //Newly Added Record is obtained here , which can be updated to database
    else if (args.requestType == "save" && args.addedRecord) {
        var data = args.addedRecord.item;
        _modalManager.setBusy(true);
        _projectsService.UpdateGantt(
            data
        ).done(function (result) {
            abp.notify.info(app.localize('SavedSuccessfully'));
            _modalManager.setResult(result);

            _modalManager.close();
        }).always(function () {
            _modalManager.setBusy(false);
        });
       

        // args.updatedRecords will have the array of dependent hierarchy of modified
        //parents record when add new record as child of another record.

        if (args.updatedRecords && args.updatedRecords.length)
            updateModifiedGanttRecords(args.updatedRecords);
    }
    else if (args.requestType == "dragAndDrop") {
        var ganttRec = [];
        ganttRec.push(args.draggedRow);
        if (args.updatedRecords && args.updatedRecords.length)
            ganttRec = ganttRec.concat(args.updatedRecords);
        updateModifiedGanttRecords(ganttRec);
    }

    //To update the database on delete action
    else if (args.requestType == "delete") {
        var data = args.data.item;
      
        abp.message.confirm(
            '',
            app.localize('AreYouSure'),
            function (isConfirmed) {
                if (isConfirmed) {
                    _projectsService.delete({
                        id: data.id
                    }).done(function () {
                        getProjects(true);
                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                    });
                }
            }
        );
       
        if (args.data.hasChildRecords) {
            deleteChildRecords(args.data);
        }
        if (args.updatedRecords && args.updatedRecords.length)
            updateModifiedGanttRecords(args.updatedRecords);
    }
}


function updateModifiedGanttRecords(records) {
    if (records[0] && records[0].length) {
        debugger
        var length = records[0].length;
        for (var i = 0; i < length; i++) {
            var data = records[0][i].taskData;
            _projectsService.updateGantt(
                data
            ).done(function () {

            }).always(function () {
            });
           
        }
    }
}
//Delete inner level child records
function deleteChildRecords(record) {
    var childRecords = record.childRecords,
        length = childRecords.length,
        count, currentRecord;
    for (count = 0; count < length; count++) {
        currentRecord = childRecords[count];
        var data = currentRecord.item;
        $.ajax({
            type: "POST",
            url: '/Gantt/Delete',
            data: data,
            dataType: "json",
        });
        if (currentRecord.hasChildRecords) {
            deleteChildRecords(currentRecord);
        }
    }
}



"use strict";

// Class definition
var KTFileManagerList = function () {
    // Define shared variables
    var datatable;
    var table

    // Define template element variables
    var uploadTemplate;
    var renameTemplate;
    var actionTemplate;
    var checkboxTemplate;


    // Private functions
    const initTemplates = () => {
        uploadTemplate = document.querySelector('[data-kt-filemanager-template="upload"]');
        renameTemplate = document.querySelector('[data-kt-filemanager-template="rename"]');
        actionTemplate = document.querySelector('[data-kt-filemanager-template="action"]');
        checkboxTemplate = document.querySelector('[data-kt-filemanager-template="checkbox"]');
    }

    const initDatatable = () => {
        // Set date data order
        const tableRows = table.querySelectorAll('tbody tr');

        //tableRows.forEach(row => {
        //    const dateRow = row.querySelectorAll('td');
        //    const dateCol = dateRow[3]; // select date from 5th column in table
        //    const realDate = moment(dateCol.innerHTML, "DD MMM YYYY, LT").format();
        //    dateCol.setAttribute('data-order', realDate);
        //});

        const foldersListOptions = {
            "info": false,
            'order': [],
            serverSide: false,
            "deferLoading": [57, 100],
            "scrollY": "700px",
            "scrollCollapse": true,
            'pageLength': 5,
             bFilter: false,
            'ordering': false,
            'columns': [
                { data: 'checkbox' },
                { data: 'name' },
                //{ data: 'size' },
                { data: 'member' },
                { data: 'date' },
                { data: 'action' },
            ],
            'language': {
                emptyTable: `<div class="d-flex flex-column flex-center">
                    <img src="${abp.appPath}wwwroot/Images/5.png" class="mw-400px" />
                    <div class="fs-1 fw-bolder text-dark">No items found.</div>
                    <div class="fs-6">Start creating new folders or uploading a new file!</div>
                </div>`
            }
        };

        const filesListOptions = {
            "info": false,
            'order': [],
            serverSide: false,
            "deferLoading": [57, 100],
            'pageLength': 5,
            "lengthChange": false,
            'ordering': false,
             bFilter: false,
            'columns': [
                { data: 'checkbox' },
                { data: 'name' },
                { data: 'size' },
                { data: 'member' },
                { data: 'date' },
                { data: 'action' },
            ],
            'language': {
                emptyTable: `<div class="d-flex flex-column flex-center">
                    <img src="${abp.appPath}wwwroot/Images/5.png" class="mw-400px" />
                    <div class="fs-1 fw-bolder text-dark mb-4">No items found.</div>
                    <div class="fs-6">Start creating new folders or uploading a new file!</div>
                </div>`
            },
            conditionalPaging: true
        };

        // Define datatable options to load
        var loadOptions;
        if (table.getAttribute('data-kt-filemanager-table') === 'folders') {
            loadOptions = foldersListOptions;
        } else {
            loadOptions = filesListOptions;
        }

        // Init datatable --- more info on datatables: https://datatables.net/manual/
        datatable = $(table).dataTable(loadOptions);
       
        // Re-init functions on every table re-draw -- more info: https://datatables.net/reference/event/draw
        $(table).on('draw', function () {
            initToggleToolbar();
            handleDeleteRows();
            toggleToolbars();
          //  resetNewFolder();
           // KTMenu.createInstances();
           // initCopyLink();
           // countTotalItems();
           // handleRename();
        });
    }

    // Search Datatable --- official docs reference: https://datatables.net/reference/api/search()
    const handleSearchDatatable = () => {
        const filterSearch = document.querySelector('[data-kt-filemanager-table-filter="search"]');
        filterSearch.addEventListener('keyup', function (e) {
            datatable.search(e.target.value).draw();
        });
    }

    // Delete customer
    const handleDeleteRows = () => {
        // Select all delete buttons
        const deleteButtons = table.querySelectorAll('[data-kt-filemanager-table-filter="delete_row"]');

        deleteButtons.forEach(d => {
            // Delete button on click
            d.addEventListener('click', function (e) {
                e.preventDefault();

                // Select parent row
                const parent = e.target.closest('tr');

                // Get customer name
                const fileName = parent.querySelectorAll('td')[1].innerText;

                // SweetAlert2 pop up --- official docs reference: https://sweetalert2.github.io/
                Swal.fire({
                    text: "Are you sure you want to delete " + fileName + "?",
                    icon: "warning",
                    showCancelButton: true,
                    buttonsStyling: false,
                    confirmButtonText: "Yes, delete!",
                    cancelButtonText: "No, cancel",
                    customClass: {
                        confirmButton: "btn fw-bold btn-danger",
                        cancelButton: "btn fw-bold btn-active-light-primary"
                    }
                }).then(function (result) {
                    if (result.value) {
                        Swal.fire({
                            text: "You have deleted " + fileName + "!.",
                            icon: "success",
                            buttonsStyling: false,
                            confirmButtonText: "Ok, got it!",
                            customClass: {
                                confirmButton: "btn fw-bold btn-primary",
                            }
                        }).then(function () {
                            // Remove current row
                            datatable.row($(parent)).remove().draw();
                        });
                    } else if (result.dismiss === 'cancel') {
                        Swal.fire({
                            text: customerName + " was not deleted.",
                            icon: "error",
                            buttonsStyling: false,
                            confirmButtonText: "Ok, got it!",
                            customClass: {
                                confirmButton: "btn fw-bold btn-primary",
                            }
                        });
                    }
                });
            })
        });
    }

    // Init toggle toolbar
    const initToggleToolbar = () => {
        // Toggle selected action toolbar
        // Select all checkboxes
        var checkboxes = table.querySelectorAll('[type="checkbox"]');
        if (table.getAttribute('data-kt-filemanager-table') === 'folders') {
            checkboxes = document.querySelectorAll('#kt_file_manager_list_wrapper [type="checkbox"]');
        }

        // Select elements
      //  const deleteSelected = document.querySelector('[data-kt-filemanager-table-select="delete_selected"]');

        // Toggle delete selected toolbar
        checkboxes.forEach(c => {
            // Checkbox on click event
            c.addEventListener('click', function () {
                console.log(c);
                setTimeout(function () {
                    toggleToolbars();
                }, 50);
            });
        });

        // Deleted selected rows
    //    deleteSelected.addEventListener('click', function () {
    //        // SweetAlert2 pop up --- official docs reference: https://sweetalert2.github.io/
    //        Swal.fire({
    //            text: "Are you sure you want to delete selected files or folders?",
    //            icon: "warning",
    //            showCancelButton: true,
    //            buttonsStyling: false,
    //            confirmButtonText: "Yes, delete!",
    //            cancelButtonText: "No, cancel",
    //            customClass: {
    //                confirmButton: "btn fw-bold btn-danger",
    //                cancelButton: "btn fw-bold btn-active-light-primary"
    //            }
    //        }).then(function (result) {
    //            if (result.value) {
    //                Swal.fire({
    //                    text: "You have deleted all selected  files or folders!.",
    //                    icon: "success",
    //                    buttonsStyling: false,
    //                    confirmButtonText: "Ok, got it!",
    //                    customClass: {
    //                        confirmButton: "btn fw-bold btn-primary",
    //                    }
    //                }).then(function () {
    //                    // Remove all selected customers
    //                    checkboxes.forEach(c => {
    //                        if (c.checked) {
    //                            datatable.row($(c.closest('tbody tr'))).remove().draw();
    //                        }
    //                    });

    //                    // Remove header checked box
    //                    const headerCheckbox = table.querySelectorAll('[type="checkbox"]')[0];
    //                    headerCheckbox.checked = false;
    //                });
    //            } else if (result.dismiss === 'cancel') {
    //                Swal.fire({
    //                    text: "Selected  files or folders was not deleted.",
    //                    icon: "error",
    //                    buttonsStyling: false,
    //                    confirmButtonText: "Ok, got it!",
    //                    customClass: {
    //                        confirmButton: "btn fw-bold btn-primary",
    //                    }
    //                });
    //            }
    //        });
    //    });
    }

    // Toggle toolbars
    const toggleToolbars = () => {
        // Define variables
        const toolbarBase = document.querySelector('[data-kt-filemanager-table-toolbar="base"]');
        const toolbarSelected = document.querySelector('[data-kt-filemanager-table-toolbar="selected"]');
        const selectedCount = document.querySelector('[data-kt-filemanager-table-select="selected_count"]');

        // Select refreshed checkbox DOM elements 
        const allCheckboxes = table.querySelectorAll('tbody [type="checkbox"]');

        // Detect checkboxes state & count
        let checkedState = false;
        let count = 0;

        // Count checked boxes
        allCheckboxes.forEach(c => {
            if (c.checked) {
                checkedState = true;
                count++;
            }
        });

        // Toggle toolbars
        //if (checkedState) {
        //    selectedCount.innerHTML = count;
        //    toolbarBase.classList.add('d-none');
        //    toolbarSelected.classList.remove('d-none');
        //} else {
        //    toolbarBase.classList.remove('d-none');
        //    toolbarSelected.classList.add('d-none');
        //}
    }

    // Handle new folder
    const handleNewFolder = () => {
        // Select button
        const newFolder = document.getElementById('kt_file_manager_new_folder');

        // Handle click action
        newFolder.addEventListener('click', e => {
            e.preventDefault();

            // Ignore if input already exist
            if (table.querySelector('#kt_file_manager_new_folder_row')) {
                return;
            }

            // Add new blank row to datatable
            const tableBody = table.querySelector('tbody');
            const rowElement = uploadTemplate.cloneNode(true); // Clone template markup
            tableBody.prepend(rowElement);

            // Define template interactive elements
            const rowForm = rowElement.querySelector('#kt_file_manager_add_folder_form');
            const rowButton = rowElement.querySelector('#kt_file_manager_add_folder');
            const cancelButton = rowElement.querySelector('#kt_file_manager_cancel_folder');
            const folderIcon = rowElement.querySelector('.svg-icon-2x');
            const rowInput = rowElement.querySelector('[name="new_folder_name"]');

            // Define validator
            // Init form validation rules. For more info check the FormValidation plugin's official documentation:https://formvalidation.io/
            var validator = FormValidation.formValidation(
                rowForm,
                {
                    fields: {
                        'new_folder_name': {
                            validators: {
                                notEmpty: {
                                    message: 'Folder name is required'
                                }
                            }
                        },
                    },
                    plugins: {
                        trigger: new FormValidation.plugins.Trigger(),
                        bootstrap: new FormValidation.plugins.Bootstrap5({
                            rowSelector: '.fv-row',
                            eleInvalidClass: '',
                            eleValidClass: ''
                        })
                    }
                }
            );

            // Handle add new folder button
            rowButton.addEventListener('click', e => {
                e.preventDefault();

                // Activate indicator
                rowButton.setAttribute("data-kt-indicator", "on");

                // Validate form before submit
                if (validator) {
                    validator.validate().then(function (status) {
                        console.log('validated!');

                        if (status == 'Valid') {
                            // Simulate process for demo only
                            setTimeout(function () {
                                // Create folder link
                                const folderLink = document.createElement('a');
                                const folderLinkClasses = ['text-gray-800', 'text-hover-primary'];
                                folderLink.setAttribute('href', '?page=apps/file-manager/blank');
                                folderLink.classList.add(...folderLinkClasses);
                                folderLink.innerText = rowInput.value;

                                const newRow = datatable.row.add({
                                    'checkbox': checkboxTemplate.innerHTML,
                                    'name': folderIcon.outerHTML + folderLink.outerHTML,
                                    "size": '-',
                                    "date": '-',
                                    'action': actionTemplate.innerHTML
                                }).node();
                                $(newRow).find('td').eq(4).attr('data-kt-filemanager-table', 'action_dropdown');
                                $(newRow).find('td').eq(4).addClass('text-end'); // Add custom class to last 'td' element --- more info: https://datatables.net/forums/discussion/22341/row-add-cell-class

                                // Re-sort datatable to allow new folder added at the top
                                var index = datatable.row(0).index(),
                                    rowCount = datatable.data().length - 1,
                                    insertedRow = datatable.row(rowCount).data(),
                                    tempRow;

                                for (var i = rowCount; i > index; i--) {
                                    tempRow = datatable.row(i - 1).data();
                                    datatable.row(i).data(tempRow);
                                    datatable.row(i - 1).data(insertedRow);
                                }

                                toastr.options = {
                                    "closeButton": true,
                                    "debug": false,
                                    "newestOnTop": false,
                                    "progressBar": false,
                                    "positionClass": "toastr-top-right",
                                    "preventDuplicates": false,
                                    "showDuration": "300",
                                    "hideDuration": "1000",
                                    "timeOut": "5000",
                                    "extendedTimeOut": "1000",
                                    "showEasing": "swing",
                                    "hideEasing": "linear",
                                    "showMethod": "fadeIn",
                                    "hideMethod": "fadeOut"
                                };

                                toastr.success(rowInput.value + ' was created!');

                                // Disable indicator
                                rowButton.removeAttribute("data-kt-indicator");

                                // Reset input
                                rowInput.value = '';

                                datatable.draw(false);

                            }, 2000);
                        } else {
                            // Disable indicator
                            rowButton.removeAttribute("data-kt-indicator");
                        }
                    });
                }
            });

            // Handle cancel new folder button
            cancelButton.addEventListener('click', e => {
                e.preventDefault();

                // Activate indicator
                cancelButton.setAttribute("data-kt-indicator", "on");

                setTimeout(function () {
                    // Disable indicator
                    cancelButton.removeAttribute("data-kt-indicator");

                    // Toggle toastr
                    toastr.options = {
                        "closeButton": true,
                        "debug": false,
                        "newestOnTop": false,
                        "progressBar": false,
                        "positionClass": "toastr-top-right",
                        "preventDuplicates": false,
                        "showDuration": "300",
                        "hideDuration": "1000",
                        "timeOut": "5000",
                        "extendedTimeOut": "1000",
                        "showEasing": "swing",
                        "hideEasing": "linear",
                        "showMethod": "fadeIn",
                        "hideMethod": "fadeOut"
                    };

                    toastr.error('Cancelled new folder creation');
                    resetNewFolder();
                }, 1000);
            });
        });
    }

    // Reset add new folder input
    const resetNewFolder = () => {
        const newFolderRow = table.querySelector('#kt_file_manager_new_folder_row');

        if (newFolderRow) {
            newFolderRow.parentNode.removeChild(newFolderRow);
        }
    }

    // Handle rename file or folder
    const handleRename = () => {
        const renameButton = table.querySelectorAll('[data-kt-filemanager-table="rename"]');

        renameButton.forEach(button => {
            button.addEventListener('click', renameCallback);
        });
    }

    // Rename callback
    const renameCallback = (e) => {
        e.preventDefault();

        // Define shared value
        let nameValue;

        // Stop renaming if there's an input existing
        if (table.querySelectorAll('#kt_file_manager_rename_input').length > 0) {
            Swal.fire({
                text: "Unsaved input detected. Please save or cancel the current item",
                icon: "warning",
                buttonsStyling: false,
                confirmButtonText: "Ok, got it!",
                customClass: {
                    confirmButton: "btn fw-bold btn-danger"
                }
            });

            return;
        }

        // Select parent row
        const parent = e.target.closest('tr');

        // Get name column
        const nameCol = parent.querySelectorAll('td')[1];
        const colIcon = nameCol.querySelector('.svg-icon');
        nameValue = nameCol.innerText;

        // Set rename input template
        const renameInput = renameTemplate.cloneNode(true);
        renameInput.querySelector('#kt_file_manager_rename_folder_icon').innerHTML = colIcon.outerHTML;

        // Swap current column content with input template
        nameCol.innerHTML = renameInput.innerHTML;

        // Set input value with current file/folder name
        parent.querySelector('#kt_file_manager_rename_input').value = nameValue;

        // Rename file / folder validator
        var renameValidator = FormValidation.formValidation(
            nameCol,
            {
                fields: {
                    'rename_folder_name': {
                        validators: {
                            notEmpty: {
                                message: 'Name is required'
                            }
                        }
                    },
                },
                plugins: {
                    trigger: new FormValidation.plugins.Trigger(),
                    bootstrap: new FormValidation.plugins.Bootstrap5({
                        rowSelector: '.fv-row',
                        eleInvalidClass: '',
                        eleValidClass: ''
                    })
                }
            }
        );

        // Rename input button action
        const renameInputButton = document.querySelector('#kt_file_manager_rename_folder');
        renameInputButton.addEventListener('click', e => {
            e.preventDefault();

            // Detect if valid
            if (renameValidator) {
                renameValidator.validate().then(function (status) {
                    console.log('validated!');

                    if (status == 'Valid') {
                        // Pop up confirmation
                        Swal.fire({
                            text: "Are you sure you want to rename " + nameValue + "?",
                            icon: "warning",
                            showCancelButton: true,
                            buttonsStyling: false,
                            confirmButtonText: "Yes, rename it!",
                            cancelButtonText: "No, cancel",
                            customClass: {
                                confirmButton: "btn fw-bold btn-danger",
                                cancelButton: "btn fw-bold btn-active-light-primary"
                            }
                        }).then(function (result) {
                            if (result.value) {
                                Swal.fire({
                                    text: "You have renamed " + nameValue + "!.",
                                    icon: "success",
                                    buttonsStyling: false,
                                    confirmButtonText: "Ok, got it!",
                                    customClass: {
                                        confirmButton: "btn fw-bold btn-primary",
                                    }
                                }).then(function () {
                                    // Get new file / folder name value
                                    const newValue = document.querySelector('#kt_file_manager_rename_input').value;

                                    // New column data template
                                    const newData = `<div class="d-flex align-items-center">
                                        ${colIcon.outerHTML}
                                        <a href="?page=apps/file-manager/files/" class="text-gray-800 text-hover-primary">${newValue}</a>
                                    </div>`;

                                    // Draw datatable with new content -- Add more events here for any server-side events
                                    datatable.cell($(nameCol)).data(newData).draw();
                                });
                            } else if (result.dismiss === 'cancel') {
                                Swal.fire({
                                    text: nameValue + " was not renamed.",
                                    icon: "error",
                                    buttonsStyling: false,
                                    confirmButtonText: "Ok, got it!",
                                    customClass: {
                                        confirmButton: "btn fw-bold btn-primary",
                                    }
                                });
                            }
                        });
                    }
                });
            }
        });

        // Cancel rename input
        const cancelInputButton = document.querySelector('#kt_file_manager_rename_folder_cancel');
        cancelInputButton.addEventListener('click', e => {
            e.preventDefault();

            // Simulate process for demo only
            cancelInputButton.setAttribute("data-kt-indicator", "on");

            setTimeout(function () {
                const revertTemplate = `<div class="d-flex align-items-center">
                    ${colIcon.outerHTML}
                    <a href="?page=apps/file-manager/files/" class="text-gray-800 text-hover-primary">${nameValue}</a>
                </div>`;

                // Remove spinner
                cancelInputButton.removeAttribute("data-kt-indicator");

                // Draw datatable with new content -- Add more events here for any server-side events
                datatable.cell($(nameCol)).data(revertTemplate).draw();

                // Toggle toastr
                toastr.options = {
                    "closeButton": true,
                    "debug": false,
                    "newestOnTop": false,
                    "progressBar": false,
                    "positionClass": "toastr-top-right",
                    "preventDuplicates": false,
                    "showDuration": "300",
                    "hideDuration": "1000",
                    "timeOut": "5000",
                    "extendedTimeOut": "1000",
                    "showEasing": "swing",
                    "hideEasing": "linear",
                    "showMethod": "fadeIn",
                    "hideMethod": "fadeOut"
                };

                toastr.error('Cancelled rename function');
            }, 1000);
        });
    }

    // Init dropzone
    const initDropzone = () => {
        // set the dropzone container id
        const id = "#kt_modal_upload_dropzone";
        const dropzone = document.querySelector(id);

        // set the preview element template
        var previewNode = dropzone.querySelector(".dropzone-item");
        previewNode.id = "";
        var previewTemplate = previewNode.parentNode.innerHTML;
        previewNode.parentNode.removeChild(previewNode);

        var myDropzone = new Dropzone(id, { // Make the whole body a dropzone
            url: "path/to/your/server", // Set the url for your upload script location
            parallelUploads: 10,
            previewTemplate: previewTemplate,
            maxFilesize: 1, // Max filesize in MB
            autoProcessQueue: false, // Stop auto upload
            autoQueue: false, // Make sure the files aren't queued until manually added
            previewsContainer: id + " .dropzone-items", // Define the container to display the previews
            clickable: id + " .dropzone-select" // Define the element that should be used as click trigger to select files.
        });

        myDropzone.on("addedfile", function (file) {
            // Hook each start button
            file.previewElement.querySelector(id + " .dropzone-start").onclick = function () {
                // myDropzone.enqueueFile(file); -- default dropzone function

                // Process simulation for demo only
                const progressBar = file.previewElement.querySelector('.progress-bar');
                progressBar.style.opacity = "1";
                var width = 1;
                var timer = setInterval(function () {
                    if (width >= 100) {
                        myDropzone.emit("success", file);
                        myDropzone.emit("complete", file);
                        clearInterval(timer);
                    } else {
                        width++;
                        progressBar.style.width = width + '%';
                    }
                }, 20);
            };

            const dropzoneItems = dropzone.querySelectorAll('.dropzone-item');
            dropzoneItems.forEach(dropzoneItem => {
                dropzoneItem.style.display = '';
            });
            dropzone.querySelector('.dropzone-upload').style.display = "inline-block";
            dropzone.querySelector('.dropzone-remove-all').style.display = "inline-block";
        });

        // Hide the total progress bar when nothing's uploading anymore
        myDropzone.on("complete", function (file) {
            const progressBars = dropzone.querySelectorAll('.dz-complete');
            setTimeout(function () {
                progressBars.forEach(progressBar => {
                    progressBar.querySelector('.progress-bar').style.opacity = "0";
                    progressBar.querySelector('.progress').style.opacity = "0";
                    progressBar.querySelector('.dropzone-start').style.opacity = "0";
                });
            }, 300);
        });

        // Setup the buttons for all transfers
        dropzone.querySelector(".dropzone-upload").addEventListener('click', function () {
            // myDropzone.processQueue(); --- default dropzone process

            // Process simulation for demo only
            myDropzone.files.forEach(file => {
                const progressBar = file.previewElement.querySelector('.progress-bar');
                progressBar.style.opacity = "1";
                var width = 1;
                var timer = setInterval(function () {
                    if (width >= 100) {
                        myDropzone.emit("success", file);
                        myDropzone.emit("complete", file);
                        clearInterval(timer);
                    } else {
                        width++;
                        progressBar.style.width = width + '%';
                    }
                }, 20);
            });
        });

        // Setup the button for remove all files
        dropzone.querySelector(".dropzone-remove-all").addEventListener('click', function () {
            Swal.fire({
                text: "Are you sure you would like to remove all files?",
                icon: "warning",
                showCancelButton: true,
                buttonsStyling: false,
                confirmButtonText: "Yes, remove it!",
                cancelButtonText: "No, return",
                customClass: {
                    confirmButton: "btn btn-primary",
                    cancelButton: "btn btn-active-light"
                }
            }).then(function (result) {
                if (result.value) {
                    dropzone.querySelector('.dropzone-upload').style.display = "none";
                    dropzone.querySelector('.dropzone-remove-all').style.display = "none";
                    myDropzone.removeAllFiles(true);
                } else if (result.dismiss === 'cancel') {
                    Swal.fire({
                        text: "Your files was not removed!.",
                        icon: "error",
                        buttonsStyling: false,
                        confirmButtonText: "Ok, got it!",
                        customClass: {
                            confirmButton: "btn btn-primary",
                        }
                    });
                }
            });
        });

        // On all files completed upload
        myDropzone.on("queuecomplete", function (progress) {
            const uploadIcons = dropzone.querySelectorAll('.dropzone-upload');
            uploadIcons.forEach(uploadIcon => {
                uploadIcon.style.display = "none";
            });
        });

        // On all files removed
        myDropzone.on("removedfile", function (file) {
            if (myDropzone.files.length < 1) {
                dropzone.querySelector('.dropzone-upload').style.display = "none";
                dropzone.querySelector('.dropzone-remove-all').style.display = "none";
            }
        });
    }

    // Init copy link
    const initCopyLink = () => {
        // Select all copy link elements
        const elements = table.querySelectorAll('[data-kt-filemanger-table="copy_link"]');

        elements.forEach(el => {
            // Define elements
            const button = el.querySelector('button');
            const generator = el.querySelector('[data-kt-filemanger-table="copy_link_generator"]');
            const result = el.querySelector('[data-kt-filemanger-table="copy_link_result"]');
            const input = el.querySelector('input');

            // Click action
            button.addEventListener('click', e => {
                e.preventDefault();

                // Reset toggle
                generator.classList.remove('d-none');
                result.classList.add('d-none');

                var linkTimeout;
                clearTimeout(linkTimeout);
                linkTimeout = setTimeout(() => {
                    generator.classList.add('d-none');
                    result.classList.remove('d-none');
                    input.select();
                }, 2000);
            });
        });
    }

    // Handle move to folder
    const handleMoveToFolder = () => {
        const element = document.querySelector('#kt_modal_move_to_folder');
        const form = element.querySelector('#kt_modal_move_to_folder_form');
        const saveButton = form.querySelector('#kt_modal_move_to_folder_submit');
        const moveModal = new bootstrap.Modal(element);

        // Init form validation rules. For more info check the FormValidation plugin's official documentation:https://formvalidation.io/
        var validator = FormValidation.formValidation(
            form,
            {
                fields: {
                    'move_to_folder': {
                        validators: {
                            notEmpty: {
                                message: 'Please select a folder.'
                            }
                        }
                    },
                },

                plugins: {
                    trigger: new FormValidation.plugins.Trigger(),
                    bootstrap: new FormValidation.plugins.Bootstrap5({
                        rowSelector: '.fv-row',
                        eleInvalidClass: '',
                        eleValidClass: ''
                    })
                }
            }
        );

        saveButton.addEventListener('click', e => {
            e.preventDefault();

            saveButton.setAttribute("data-kt-indicator", "on");

            if (validator) {
                validator.validate().then(function (status) {
                    console.log('validated!');

                    if (status == 'Valid') {
                        // Simulate process for demo only
                        setTimeout(function () {

                            Swal.fire({
                                text: "Are you sure you would like to move to this folder",
                                icon: "warning",
                                showCancelButton: true,
                                buttonsStyling: false,
                                confirmButtonText: "Yes, move it!",
                                cancelButtonText: "No, return",
                                customClass: {
                                    confirmButton: "btn btn-primary",
                                    cancelButton: "btn btn-active-light"
                                }
                            }).then(function (result) {
                                if (result.isConfirmed) {
                                    form.reset(); // Reset form	
                                    moveModal.hide(); // Hide modal			

                                    toastr.options = {
                                        "closeButton": true,
                                        "debug": false,
                                        "newestOnTop": false,
                                        "progressBar": false,
                                        "positionClass": "toastr-top-right",
                                        "preventDuplicates": false,
                                        "showDuration": "300",
                                        "hideDuration": "1000",
                                        "timeOut": "5000",
                                        "extendedTimeOut": "1000",
                                        "showEasing": "swing",
                                        "hideEasing": "linear",
                                        "showMethod": "fadeIn",
                                        "hideMethod": "fadeOut"
                                    };

                                    toastr.success('1 item has been moved.');

                                    saveButton.removeAttribute("data-kt-indicator");
                                } else {
                                    Swal.fire({
                                        text: "Your action has been cancelled!.",
                                        icon: "error",
                                        buttonsStyling: false,
                                        confirmButtonText: "Ok, got it!",
                                        customClass: {
                                            confirmButton: "btn btn-primary",
                                        }
                                    });

                                    saveButton.removeAttribute("data-kt-indicator");
                                }
                            });
                        }, 500);
                    } else {
                        saveButton.removeAttribute("data-kt-indicator");
                    }
                });
            }
        });
    }

    // Count total number of items
    const countTotalItems = () => {
        const counter = document.getElementById('kt_file_manager_items_counter');

        // Count total number of elements in datatable --- more info: https://datatables.net/reference/api/count()
        counter.innerText = datatable.rows().count() + ' items';
    }

    // Public methods
    return {
        init: function () {
            debugger
            table = document.querySelector('#kt_file_manager_list');

            if (!table) {
                return;
            }

            initTemplates();
            initDatatable();
            initToggleToolbar();
        //    handleSearchDatatable();
        //    handleDeleteRows();
       //     handleNewFolder();
        //    initDropzone();
        //    initCopyLink();
        //    handleRename();
        //    handleMoveToFolder();
        //    countTotalItems();
          //  KTMenu.createInstances();
        }
    }
}();

// On document ready
//KTUtil.onDOMContentLoaded(function () {
//    KTFileManagerList.init();
//});

//var KTFileManagerList = function () {
//    var e, t, o, n, r, a;
//    const l = () => {
//        t.querySelectorAll('[data-kt-filemanager-table-filter="delete_row"]').forEach((t => {
//            t.addEventListener("click", (function (t) {
//                t.preventDefault();
//                const o = t.target.closest("tr"),
//                    n = o.querySelectorAll("td")[1].innerText;
//                Swal.fire({
//                    text: "Are you sure you want to delete " + n + "?",
//                    icon: "warning",
//                    showCancelButton: !0,
//                    buttonsStyling: !1,
//                    confirmButtonText: "Yes, delete!",
//                    cancelButtonText: "No, cancel",
//                    customClass: {
//                        confirmButton: "btn fw-bold btn-danger",
//                        cancelButton: "btn fw-bold btn-active-light-primary"
//                    }
//                }).then((function (t) {
//                    t.value ? Swal.fire({
//                        text: "You have deleted " + n + "!.",
//                        icon: "success",
//                        buttonsStyling: !1,
//                        confirmButtonText: "Ok, got it!",
//                        customClass: {
//                            confirmButton: "btn fw-bold btn-primary"
//                        }
//                    }).then((function () {
//                        e.row($(o)).remove().draw()
//                    })) : "cancel" === t.dismiss && Swal.fire({
//                        text: customerName + " was not deleted.",
//                        icon: "error",
//                        buttonsStyling: !1,
//                        confirmButtonText: "Ok, got it!",
//                        customClass: {
//                            confirmButton: "btn fw-bold btn-primary"
//                        }
//                    })
//                }))
//            }))
//        }))
//    },
//        i = () => {
//            var o = t.querySelectorAll('[type="checkbox"]');
//            "folders" === t.getAttribute("data-kt-filemanager-table") && (o = document.querySelectorAll('#kt_file_manager_list_wrapper [type="checkbox"]'));
//            const n = document.querySelector('[data-kt-filemanager-table-select="delete_selected"]');
//            o.forEach((e => {
//                e.addEventListener("click", (function () {
//                    console.log(e), setTimeout((function () {
//                        s()
//                    }), 50)
//                }))
//            })), n.addEventListener("click", (function () {
//                Swal.fire({
//                    text: "Are you sure you want to delete selected files or folders?",
//                    icon: "warning",
//                    showCancelButton: !0,
//                    buttonsStyling: !1,
//                    confirmButtonText: "Yes, delete!",
//                    cancelButtonText: "No, cancel",
//                    customClass: {
//                        confirmButton: "btn fw-bold btn-danger",
//                        cancelButton: "btn fw-bold btn-active-light-primary"
//                    }
//                }).then((function (n) {
//                    n.value ? Swal.fire({
//                        text: "You have deleted all selected  files or folders!.",
//                        icon: "success",
//                        buttonsStyling: !1,
//                        confirmButtonText: "Ok, got it!",
//                        customClass: {
//                            confirmButton: "btn fw-bold btn-primary"
//                        }
//                    }).then((function () {
//                        o.forEach((t => {
//                            t.checked && e.row($(t.closest("tbody tr"))).remove().draw()
//                        }));
//                        t.querySelectorAll('[type="checkbox"]')[0].checked = !1
//                    })) : "cancel" === n.dismiss && Swal.fire({
//                        text: "Selected  files or folders was not deleted.",
//                        icon: "error",
//                        buttonsStyling: !1,
//                        confirmButtonText: "Ok, got it!",
//                        customClass: {
//                            confirmButton: "btn fw-bold btn-primary"
//                        }
//                    })
//                }))
//            }))
//        },
//        s = () => {
//            const e = document.querySelector('[data-kt-filemanager-table-toolbar="base"]'),
//                o = document.querySelector('[data-kt-filemanager-table-toolbar="selected"]'),
//                n = document.querySelector('[data-kt-filemanager-table-select="selected_count"]'),
//                r = t.querySelectorAll('tbody [type="checkbox"]');
//            let a = !1,
//                l = 0;
//            r.forEach((e => {
//                e.checked && (a = !0, l++)
//            })), a ? (n.innerHTML = l, e.classList.add("d-none"), o.classList.remove("d-none")) : (e.classList.remove("d-none"), o.classList.add("d-none"))
//        },
//        c = () => {
//            const e = t.querySelector("#kt_file_manager_new_folder_row");
//            e && e.parentNode.removeChild(e)
//        },
//        d = () => {
//            t.querySelectorAll('[data-kt-filemanager-table="rename"]').forEach((e => {
//                e.addEventListener("click", u)
//            }))
//        },
//        u = o => {
//            let r;
//            if (o.preventDefault(), t.querySelectorAll("#kt_file_manager_rename_input").length > 0) return void Swal.fire({
//                text: "Unsaved input detected. Please save or cancel the current item",
//                icon: "warning",
//                buttonsStyling: !1,
//                confirmButtonText: "Ok, got it!",
//                customClass: {
//                    confirmButton: "btn fw-bold btn-danger"
//                }
//            });
//            const a = o.target.closest("tr"),
//                l = a.querySelectorAll("td")[1],
//                i = l.querySelector(".svg-icon");
//            r = l.innerText;
//            const s = n.cloneNode(!0);
//            s.querySelector("#kt_file_manager_rename_folder_icon").innerHTML = i.outerHTML, l.innerHTML = s.innerHTML, a.querySelector("#kt_file_manager_rename_input").value = r;
//            var c = FormValidation.formValidation(l, {
//                fields: {
//                    rename_folder_name: {
//                        validators: {
//                            notEmpty: {
//                                message: "Name is required"
//                            }
//                        }
//                    }
//                },
//                plugins: {
//                    trigger: new FormValidation.plugins.Trigger,
//                    bootstrap: new FormValidation.plugins.Bootstrap5({
//                        rowSelector: ".fv-row",
//                        eleInvalidClass: "",
//                        eleValidClass: ""
//                    })
//                }
//            });
//            document.querySelector("#kt_file_manager_rename_folder").addEventListener("click", (t => {
//                t.preventDefault(), c && c.validate().then((function (t) {
//                    console.log("validated!"), "Valid" == t && Swal.fire({
//                        text: "Are you sure you want to rename " + r + "?",
//                        icon: "warning",
//                        showCancelButton: !0,
//                        buttonsStyling: !1,
//                        confirmButtonText: "Yes, rename it!",
//                        cancelButtonText: "No, cancel",
//                        customClass: {
//                            confirmButton: "btn fw-bold btn-danger",
//                            cancelButton: "btn fw-bold btn-active-light-primary"
//                        }
//                    }).then((function (t) {
//                        t.value ? Swal.fire({
//                            text: "You have renamed " + r + "!.",
//                            icon: "success",
//                            buttonsStyling: !1,
//                            confirmButtonText: "Ok, got it!",
//                            customClass: {
//                                confirmButton: "btn fw-bold btn-primary"
//                            }
//                        }).then((function () {
//                            const t = document.querySelector("#kt_file_manager_rename_input").value,
//                                o = `<div class="d-flex align-items-center">\n                                        ${i.outerHTML}\n                                        <a href="?page=apps/file-manager/files/" class="text-gray-800 text-hover-primary">${t}</a>\n                                    </div>`;
//                            e.cell($(l)).data(o).draw()
//                        })) : "cancel" === t.dismiss && Swal.fire({
//                            text: r + " was not renamed.",
//                            icon: "error",
//                            buttonsStyling: !1,
//                            confirmButtonText: "Ok, got it!",
//                            customClass: {
//                                confirmButton: "btn fw-bold btn-primary"
//                            }
//                        })
//                    }))
//                }))
//            }));
//            const d = document.querySelector("#kt_file_manager_rename_folder_cancel");
//            d.addEventListener("click", (t => {
//                t.preventDefault(), d.setAttribute("data-kt-indicator", "on"), setTimeout((function () {
//                    const t = `<div class="d-flex align-items-center">\n                    ${i.outerHTML}\n                    <a href="?page=apps/file-manager/files/" class="text-gray-800 text-hover-primary">${r}</a>\n                </div>`;
//                    d.removeAttribute("data-kt-indicator"), e.cell($(l)).data(t).draw(), toastr.options = {
//                        closeButton: !0,
//                        debug: !1,
//                        newestOnTop: !1,
//                        progressBar: !1,
//                        positionClass: "toast-top-right",
//                        preventDuplicates: !1,
//                        showDuration: "300",
//                        hideDuration: "1000",
//                        timeOut: "5000",
//                        extendedTimeOut: "1000",
//                        showEasing: "swing",
//                        hideEasing: "linear",
//                        showMethod: "fadeIn",
//                        hideMethod: "fadeOut"
//                    }, toastr.error("Cancelled rename function")
//                }), 1e3)
//            }))
//        },
//        m = () => {
//            t.querySelectorAll('[data-kt-filemanger-table="copy_link"]').forEach((e => {
//                const t = e.querySelector("button"),
//                    o = e.querySelector('[data-kt-filemanger-table="copy_link_generator"]'),
//                    n = e.querySelector('[data-kt-filemanger-table="copy_link_result"]'),
//                    r = e.querySelector("input");
//                t.addEventListener("click", (e => {
//                    var t;
//                    e.preventDefault(), o.classList.remove("d-none"), n.classList.add("d-none"), clearTimeout(t), t = setTimeout((() => {
//                        o.classList.add("d-none"), n.classList.remove("d-none"), r.select()
//                    }), 2e3)
//                }))
//            }))
//        },
//        f = () => {
//            document.getElementById("kt_file_manager_items_counter").innerText = e.rows().count() + " items"
//        };
//    return {
//        init: function () {
//            (t = document.querySelector("#kt_file_manager_list")) && (o = document.querySelector('[data-kt-filemanager-template="upload"]'), n = document.querySelector('[data-kt-filemanager-template="rename"]'), r = document.querySelector('[data-kt-filemanager-template="action"]'), a = document.querySelector('[data-kt-filemanager-template="checkbox"]'), (() => {
//                t.querySelectorAll("tbody tr").forEach((e => {
//                    const t = e.querySelectorAll("td")[3],
//                        o = moment(t.innerHTML, "DD MMM YYYY, LT").format();
//                    t.setAttribute("data-order", o)
//                }));
//                const o = {
//                    info: !1,
//                    order: [],
//                    scrollY: "700px",
//                    scrollCollapse: !0,
//                    paging: !1,
//                    ordering: !1,
//                    columns: [{
//                        data: "checkbox"
//                    }, {
//                        data: "name"
//                    }, {
//                        data: "size"
//                    }, {
//                        data: "date"
//                    }, {
//                        data: "action"
//                    }],
//                    language: {
//                        emptyTable: '<div class="d-flex flex-column flex-center">\n                    <img src="assets/media/illustrations/sketchy-1/5.png" class="mw-400px" />\n                    <div class="fs-1 fw-bolder text-dark">No items found.</div>\n                    <div class="fs-6">Start creating new folders or uploading a new file!</div>\n                </div>'
//                    }
//                },
//                    n = {
//                        info: !1,
//                        order: [],
//                        pageLength: 10,
//                        lengthChange: !1,
//                        ordering: !1,
//                        columns: [{
//                            data: "checkbox"
//                        }, {
//                            data: "name"
//                        }, {
//                            data: "size"
//                        }, {
//                            data: "date"
//                        }, {
//                            data: "action"
//                        }],
//                        language: {
//                            emptyTable: '<div class="d-flex flex-column flex-center">\n                    <img src="assets/media/illustrations/sketchy-1/5.png" class="mw-400px" />\n                    <div class="fs-1 fw-bolder text-dark mb-4">No items found.</div>\n                    <div class="fs-6">Start creating new folders or uploading a new file!</div>\n                </div>'
//                        },
//                        conditionalPaging: !0
//                    };
//                var r;
//                r = "folders" === t.getAttribute("data-kt-filemanager-table") ? o : n, (e = $(t).DataTable(r)).on("draw", (function () {
//                    i(), l(), s(), c(), KTMenu.createInstances(), m(), f(), d()
//                }))
//            })(), i(), document.querySelector('[data-kt-filemanager-table-filter="search"]').addEventListener("keyup", (function (t) {
//                e.search(t.target.value).draw()
//            })), l(), document.getElementById("kt_file_manager_new_folder").addEventListener("click", (n => {
//                if (n.preventDefault(), t.querySelector("#kt_file_manager_new_folder_row")) return;
//                const l = t.querySelector("tbody"),
//                    i = o.cloneNode(!0);
//                l.prepend(i);
//                const s = i.querySelector("#kt_file_manager_add_folder_form"),
//                    d = i.querySelector("#kt_file_manager_add_folder"),
//                    u = i.querySelector("#kt_file_manager_cancel_folder"),
//                    m = i.querySelector(".svg-icon-2x"),
//                    f = i.querySelector('[name="new_folder_name"]');
//                var g = FormValidation.formValidation(s, {
//                    fields: {
//                        new_folder_name: {
//                            validators: {
//                                notEmpty: {
//                                    message: "Folder name is required"
//                                }
//                            }
//                        }
//                    },
//                    plugins: {
//                        trigger: new FormValidation.plugins.Trigger,
//                        bootstrap: new FormValidation.plugins.Bootstrap5({
//                            rowSelector: ".fv-row",
//                            eleInvalidClass: "",
//                            eleValidClass: ""
//                        })
//                    }
//                });
//                d.addEventListener("click", (t => {
//                    t.preventDefault(), d.setAttribute("data-kt-indicator", "on"), g && g.validate().then((function (t) {
//                        console.log("validated!"), "Valid" == t ? setTimeout((function () {
//                            const t = document.createElement("a");
//                            t.setAttribute("href", "?page=apps/file-manager/blank"), t.classList.add("text-gray-800", "text-hover-primary"), t.innerText = f.value;
//                            const o = e.row.add({
//                                checkbox: a.innerHTML,
//                                name: m.outerHTML + t.outerHTML,
//                                size: "-",
//                                date: "-",
//                                action: r.innerHTML
//                            }).node();
//                            $(o).find("td").eq(4).attr("data-kt-filemanager-table", "action_dropdown"), $(o).find("td").eq(4).addClass("text-end");
//                            for (var n, l = e.row(0).index(), i = e.data().length - 1, s = e.row(i).data(), c = i; c > l; c--) n = e.row(c - 1).data(), e.row(c).data(n), e.row(c - 1).data(s);
//                            toastr.options = {
//                                closeButton: !0,
//                                debug: !1,
//                                newestOnTop: !1,
//                                progressBar: !1,
//                                positionClass: "toast-top-right",
//                                preventDuplicates: !1,
//                                showDuration: "300",
//                                hideDuration: "1000",
//                                timeOut: "5000",
//                                extendedTimeOut: "1000",
//                                showEasing: "swing",
//                                hideEasing: "linear",
//                                showMethod: "fadeIn",
//                                hideMethod: "fadeOut"
//                            }, toastr.success(f.value + " was created!"), d.removeAttribute("data-kt-indicator"), f.value = "", e.draw(!1)
//                        }), 2e3) : d.removeAttribute("data-kt-indicator")
//                    }))
//                })), u.addEventListener("click", (e => {
//                    e.preventDefault(), u.setAttribute("data-kt-indicator", "on"), setTimeout((function () {
//                        u.removeAttribute("data-kt-indicator"), toastr.options = {
//                            closeButton: !0,
//                            debug: !1,
//                            newestOnTop: !1,
//                            progressBar: !1,
//                            positionClass: "toast-top-right",
//                            preventDuplicates: !1,
//                            showDuration: "300",
//                            hideDuration: "1000",
//                            timeOut: "5000",
//                            extendedTimeOut: "1000",
//                            showEasing: "swing",
//                            hideEasing: "linear",
//                            showMethod: "fadeIn",
//                            hideMethod: "fadeOut"
//                        }, toastr.error("Cancelled new folder creation"), c()
//                    }), 1e3)
//                }))
//            })),
//                (() => {
//                    const e = "#kt_modal_upload_dropzone",
//                        t = document.querySelector(e);
//                    var o = t.querySelector(".dropzone-item");
//                    o.id = "";
//                    var n = o.parentNode.innerHTML;
//                    o.parentNode.removeChild(o);
//                    var r = new Dropzone(e, {
//                        url: "path/to/your/server",
//                        parallelUploads: 10,
//                        previewTemplate: n,
//                        maxFilesize: 1,
//                        autoProcessQueue: !1,
//                        autoQueue: !1,
//                        previewsContainer: e + " .dropzone-items",
//                        clickable: e + " .dropzone-select"
//                    });
//                    r.on("addedfile", (function (o) {
//                        o.previewElement.querySelector(e + " .dropzone-start").onclick = function () {
//                            const e = o.previewElement.querySelector(".progress-bar");
//                            e.style.opacity = "1";
//                            var t = 1,
//                                n = setInterval((function () {
//                                    t >= 100 ? (r.emit("success", o), r.emit("complete", o), clearInterval(n)) : (t++, e.style.width = t + "%")
//                                }), 20)
//                        }, t.querySelectorAll(".dropzone-item").forEach((e => {
//                            e.style.display = ""
//                        })), t.querySelector(".dropzone-upload").style.display = "inline-block", t.querySelector(".dropzone-remove-all").style.display = "inline-block"
//                    })), r.on("complete", (function (e) {
//                        const o = t.querySelectorAll(".dz-complete");
//                        setTimeout((function () {
//                            o.forEach((e => {
//                                e.querySelector(".progress-bar").style.opacity = "0", e.querySelector(".progress").style.opacity = "0", e.querySelector(".dropzone-start").style.opacity = "0"
//                            }))
//                        }), 300)
//                    })), t.querySelector(".dropzone-upload").addEventListener("click", (function () {
//                        r.files.forEach((e => {
//                            const t = e.previewElement.querySelector(".progress-bar");
//                            t.style.opacity = "1";
//                            var o = 1,
//                                n = setInterval((function () {
//                                    o >= 100 ? (r.emit("success", e), r.emit("complete", e), clearInterval(n)) : (o++, t.style.width = o + "%")
//                                }), 20)
//                        }))
//                    })), t.querySelector(".dropzone-remove-all").addEventListener("click", (function () {
//                        Swal.fire({
//                            text: "Are you sure you would like to remove all files?",
//                            icon: "warning",
//                            showCancelButton: !0,
//                            buttonsStyling: !1,
//                            confirmButtonText: "Yes, remove it!",
//                            cancelButtonText: "No, return",
//                            customClass: {
//                                confirmButton: "btn btn-primary",
//                                cancelButton: "btn btn-active-light"
//                            }
//                        }).then((function (e) {
//                            e.value ? (t.querySelector(".dropzone-upload").style.display = "none", t.querySelector(".dropzone-remove-all").style.display = "none", r.removeAllFiles(!0)) : "cancel" === e.dismiss && Swal.fire({
//                                text: "Your files was not removed!.",
//                                icon: "error",
//                                buttonsStyling: !1,
//                                confirmButtonText: "Ok, got it!",
//                                customClass: {
//                                    confirmButton: "btn btn-primary"
//                                }
//                            })
//                        }))
//                    })), r.on("queuecomplete", (function (e) {
//                        t.querySelectorAll(".dropzone-upload").forEach((e => {
//                            e.style.display = "none"
//                        }))
//                    })), r.on("removedfile", (function (e) {
//                        r.files.length < 1 && (t.querySelector(".dropzone-upload").style.display = "none", t.querySelector(".dropzone-remove-all").style.display = "none")
//                    }))
//                })(), m(), d(), (() => {
//                    const e = document.querySelector("#kt_modal_move_to_folder"),
//                        t = e.querySelector("#kt_modal_move_to_folder_form"),
//                        o = t.querySelector("#kt_modal_move_to_folder_submit"),
//                        n = new bootstrap.Modal(e);
//                    var r = FormValidation.formValidation(t, {
//                        fields: {
//                            move_to_folder: {
//                                validators: {
//                                    notEmpty: {
//                                        message: "Please select a folder."
//                                    }
//                                }
//                            }
//                        },
//                        plugins: {
//                            trigger: new FormValidation.plugins.Trigger,
//                            bootstrap: new FormValidation.plugins.Bootstrap5({
//                                rowSelector: ".fv-row",
//                                eleInvalidClass: "",
//                                eleValidClass: ""
//                            })
//                        }
//                    });
//                    o.addEventListener("click", (e => {
//                        e.preventDefault(), o.setAttribute("data-kt-indicator", "on"), r && r.validate().then((function (e) {
//                            console.log("validated!"), "Valid" == e ? setTimeout((function () {
//                                Swal.fire({
//                                    text: "Are you sure you would like to move to this folder",
//                                    icon: "warning",
//                                    showCancelButton: !0,
//                                    buttonsStyling: !1,
//                                    confirmButtonText: "Yes, move it!",
//                                    cancelButtonText: "No, return",
//                                    customClass: {
//                                        confirmButton: "btn btn-primary",
//                                        cancelButton: "btn btn-active-light"
//                                    }
//                                }).then((function (e) {
//                                    e.isConfirmed ? (t.reset(), n.hide(), toastr.options = {
//                                        closeButton: !0,
//                                        debug: !1,
//                                        newestOnTop: !1,
//                                        progressBar: !1,
//                                        positionClass: "toast-top-right",
//                                        preventDuplicates: !1,
//                                        showDuration: "300",
//                                        hideDuration: "1000",
//                                        timeOut: "5000",
//                                        extendedTimeOut: "1000",
//                                        showEasing: "swing",
//                                        hideEasing: "linear",
//                                        showMethod: "fadeIn",
//                                        hideMethod: "fadeOut"
//                                    }, toastr.success("1 item has been moved."), o.removeAttribute("data-kt-indicator")) : (Swal.fire({
//                                        text: "Your action has been cancelled!.",
//                                        icon: "error",
//                                        buttonsStyling: !1,
//                                        confirmButtonText: "Ok, got it!",
//                                        customClass: {
//                                            confirmButton: "btn btn-primary"
//                                        }
//                                    }), o.removeAttribute("data-kt-indicator"))
//                                }))
//                            }), 500) : o.removeAttribute("data-kt-indicator")
//                        }))
//                    }))
//                })(), f(), KTMenu.createInstances())
//        }
//    }
//}();
