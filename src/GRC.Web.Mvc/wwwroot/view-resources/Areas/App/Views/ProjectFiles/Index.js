ï»¿(function () {
    $(function () {

        var _$myApprovalTable = $('#MyApproval');
        var _$myApprovalHistoryTable = $('#MyApprovalHistory');
        var _$myMOCApprovalTable = $('#MyMOCApproval');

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
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_ViewProjectFileModal.js',
            modalClass: 'ViewProjectFileModal'
        });

        var _ProjectFileApprovalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/ProjectFileApprovalModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_ProjectFileApprovalModal.js',
            modalClass: 'ProjectFileApprovalModal'
        });

        var _viewManagementOfChangeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/ViewmanagementOfChangeModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditManagementOfChangeModal'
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
            processing: false,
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
                                    debugger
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
                    name: "creatorUserId",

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
                    name: "creationTime",

                    render: function (creationTime) {
                        return moment.utc(creationTime).local().format('L LT');

                        //   return moment(creationTime).format('L LT');
                    }
                }
            ]
        });

        var dataTable2 = _$myMOCApprovalTable.DataTable({
            paging: true,
            serverSide: true,
            processing: false,
            bFilter: false,
            listAction: {
                ajaxFunction: _projectFilesService.myMOCApproval,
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
                                text: app.localize('Review'),
                                visible: function (full) {
                                    var rev = full.record.reviewerIds;
                                    // const toNumbers = rev.map((i) => Number(i));
                                    //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                                    //    alert("hello")
                                    //}
                                    if (rev.findIndex(x => x.id === abp.session.userId) != -1 || full.record.creatorUserId == abp.session.userId) {
                                        return true
                                    }

                                    else {
                                        return false;
                                    }

                                },
                                action: function (data) {
                                    debugger;
                                    _viewManagementOfChangeModal.open({ id: data.record.managementOfChange.id });
                                }
                            },
                            {
                                text: app.localize('Approval'),
                                action: function (data) {
                                    debugger;
                                    _ProjectFileApprovalModal.open({ id: data.record.projectFileId });
                                }
                            }]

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
                    data: "managementOfChange.autoCode",
                    name: "id"
                },
                {
                    targets: 1,
                    data: "typeOfChangeTitle",
                    name: "typeOfChangeFk.title"
                },
                //{
                //    targets: 2,
                //    data: "managementOfChange.description",
                //    name: "description"
                //},
                {
                    targets: 2,
                    data: "fullName",
                    name: "creatorUserId",

                    render: function (userName3, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.creatorUserId;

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
                    data: "creationTime",
                    name: "creationTime",

                    render: function (creationTime) {
                        return moment.utc(creationTime).local().format('L LT');

                        //    return moment(creationTime).format('L LT');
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

        // ==================================================================================
        // COMMENTED OUT: Duplicate event handlers for #btnApprove and #btnReject
        // These handlers were causing double-click issues and using old AddFile method
        // The correct handlers are now in _ProjectFileApprovalModal.js which:
        //   - Uses .off().on() pattern to prevent accumulation
        //   - Routes to correct backend method based on FlowType (1,2,3)
        //   - Handles Custom Workflows properly
        // Date: November 7, 2025
        // ==================================================================================

        //$(document).on("click", '#btnApprove', function () {
        //    var _$projectFileWorkflowInformationForm = $('form[name=ProjectFileWorkflowInformationsForm]');
        //    if (!_$projectFileWorkflowInformationForm.valid()) {
        //        return;
        //    }
        //    let Form = new FormData($('form[name=ProjectFileWorkflowInformationsForm]')[0]);
        //    //  Form.append('Id', $("id").val());
        //    var file = $('#fileinput')[0].files;

        //    debugger
        //    Form.append("MyFile", file[0]);
        //    Form.append("status", 1);

        //    $.ajax({
        //        method: 'POST',
        //        url: abp.appPath + "App/ProjectFileWorkflows/AddFile",
        //        datatype: 'Json',
        //        data: Form,
        //        processData: false,
        //        contentType: false,
        //        success: function (response) {
        //            debugger;
        //            $(".modal-footer").hide();
        //            dataTable.ajax.reload();
        //            dataTable1.ajax.reload();
        //            dataTable2.ajax.reload();

        //            chat.user.loadApproverMessages();
        //            $("#formDiv").hide()

        //            abp.event.trigger('app.decisionResultVC');
        //            abp.event.trigger('app.resolutionResultVC');
        //            abp.event.trigger('app.workflowVC');

        //        }
        //    });

        //});
        //$(document).on("click", '#btnReject', function () {
        //    var _$projectFileWorkflowInformationForm = $('form[name=ProjectFileWorkflowInformationsForm]');
        //    if (!_$projectFileWorkflowInformationForm.valid()) {
        //        return;
        //    }
        //    let Form = new FormData($('form[name=ProjectFileWorkflowInformationsForm]')[0]);
        //    //  Form.append('Id', $("id").val());
        //    var file = $('#fileinput')[0].files;

        //    debugger
        //    Form.append("MyFile", file[0]);
        //    Form.append("status", 2);

        //    $.ajax({
        //        method: 'POST',
        //        url: abp.appPath + "App/ProjectFileWorkflows/AddFile",
        //        datatype: 'Json',
        //        data: Form,
        //        processData: false,
        //        contentType: false,
        //        success: function (response) {
        //            $(".modal-footer").hide();
        //            dataTable.ajax.reload();
        //            dataTable1.ajax.reload();
        //            dataTable2.ajax.reload();

        //            chat.user.loadApproverMessages();
        //            $("#formDiv").hide()
        //            abp.event.trigger('app.decisionResultVC');
        //            abp.event.trigger('app.resolutionResultVC');
        //            abp.event.trigger('app.workflowVC');

        //        }
        //    });
        //});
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
                            4:
                            {
                                'title': 'Draft',
                                'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },
                            5:
                            {
                                'title': 'Obsolete',
                                'class': 'label kt-badge kt-badge--danger kt-badge--inline'
                            },



                        };
                        //if (typeof Type[data] === 'undefined') {
                        //    return '<span class="label kt-badge kt-badge--warning kt-badge--inline">Pending</span>';
                        //}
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
                        return moment.utc(lastModificationTime).local().format('L LT');

                        //    return moment(lastModificationTime).format('L LT');
                    }
                },

                {
                    targets: 5,
                    data: "fullName",
                    name: "creatorUserId",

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
                    name: "creationTime",

                    render: function (creationTime) {
                        return moment.utc(creationTime).local().format('L LT');

                        //  return moment(creationTime).format('L LT');
                    }
                }
            ]
        });

    });
})();