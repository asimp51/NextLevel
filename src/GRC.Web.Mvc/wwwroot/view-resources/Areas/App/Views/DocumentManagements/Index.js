(function () {
    $(function () {

        var _$documentManagementsTable = $('#DocumentManagementsTable');
        var _$documentManagementsTable1 = $('#DocumentManagementsTable1');
        var _todolistsService = abp.services.app.todolists;
        var _projectFilesService = abp.services.app.projectFiles;

        var _documentManagementsService = abp.services.app.documentManagements;
        var _entityTypeFullName = 'GRC.DocumentControl.DocumentManagement';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.DocumentManagements.Create'),
            edit: abp.auth.hasPermission('Pages.DocumentManagements.Edit'),
            'delete': abp.auth.hasPermission('Pages.DocumentManagements.Delete')
        };



        var _viewDocumentManagementModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/ViewdocumentManagementModal',
            modalClass: 'ViewDocumentManagementModal'
        });

        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

        //var getDateFilter = function (element) {
        //    if (element.data("DateTimePicker").date() == null) {
        //        return null;
        //    }
        //    return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        //}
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
            modalClass: 'CreateOrEditProjectFileModal'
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

        var _ProjectFileApprovalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/ProjectFileApprovalModal',
            modalClass: 'ViewProjectFileModal'
        });


        $(document).on("click", ".approval", function (event) {
            event.stopImmediatePropagation()
            _createOrEditModal1.open({ id: this.id });

            //   _ProjectFileApprovalModal.open({ id: this.id, type: $(this).data("type")});

        });
        $(document).on("click", ".move,.copy", function (event) {
            event.stopImmediatePropagation()
            _transferFileModal.open({ id: $("#Pid").val(), Type: $(this).data("type") });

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


        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectModal'
        });
        $(document).on("click", ".detail", function (event) {
            event.stopImmediatePropagation()
            _viewProjectFileModal.open({ id: this.id });

        });
        abp.event.on('app.ReloadProjectFileApproverModel', function (data) {
            debugger;
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/ProjectFiles/RestoreProjectFile",
                datatype: 'html',
                async: true,
                data: { id: data.Id },
                success: function (response) {
                    $("#ProjectFileInformationsTab").html("")
                    $("#ProjectFileInformationsTab").html(response)
                    //$("#ProjectFiles_Tags").select2({
                    //    tags: true,
                    //    tokenSeparators: [',', ' ']
                    //});
                    $('.date-picker').datetimepicker({
                        locale: abp.localization.currentLanguage.name,
                        format: 'L'
                    });
                }
            });
        });

        $(document).on("click", ".download", function (event) {
            event.stopImmediatePropagation()


            var xhr = new XMLHttpRequest();
            xhr.open("GET", abp.appPath + "App/ProjectFiles/DownloadFile/?id=" + this.id, true);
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

        $(document).on("click", '.addProject', function () {
            _createOrEditModal.open({ parentId: this.id, type: $(this).data("type") });
        });

        var _createOrEditModalMOC = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ManagementOfChanges/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementOfChanges/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditManagementOfChangeModal'
        });



        var dataTable = _$documentManagementsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            //ajax: function (data, callback, settings) {
            //    debugger

            //    var filter = $('#TblBranchContactsSearchForm').serializeFormToObject(true);
            //    filter.maxResultCount = data.length;
            //    filter.skipCount = data.start;
            //    abp.ui.setBusy(_$documentManagementsTable);
            //    _documentManagementsService.getAll(filter).done(function (result) {
            //        callback({
            //            recordsTotal: result.totalCount,
            //            recordsFiltered: result.totalCount,
            //            data: result.items
            //        });
            //    }).always(function () {
            //        abp.ui.clearBusy(_$documentManagementsTable);
            //    });

            //},
            responsive: true,
            fixedHeader: true,
            dom:
                /*	--- Layout Structure 
                    --- Options
                    l	-	length changing input control
                    f	-	filtering input
                    t	-	The table!
                    i	-	Table information summary
                    p	-	pagination control
                    r	-	processing display element
                    B	-	buttons
                    R	-	ColReorder
                    S	-	Select

                    --- Markup
                    < and >				- div element
                    <"class" and >		- div with a class
                    <"#id" and >		- div with an ID
                    <"#id.class" and >	- div with an ID and a class

                    --- Further reading
                    https://datatables.net/reference/option/dom
                    --------------------------------------
                 */
                "<'row mb-3'<'col-sm-12 col-md-6 d-flex align-items-center justify-content-start'f><'col-sm-12 col-md-6 d-flex align-items-center justify-content-end'B>>" +
                "<'row'<'col-sm-12'tr>>" +
                "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
            buttons: [
                //{
                //    text: app.localize('CreateNewDocument'),
                //    titleAttr: app.localize('CreateNewDocument'),
                //    className: 'btn btn-success btn-sm mr-1 create'
                //},
                {
                    extend: 'colvis',
                    text: 'Column Visibility',
                    titleAttr: 'Col visibility',
                    className: 'btn-outline-default'
                },
                {
                    extend: 'pdfHtml5',
                    text: 'PDF',
                    titleAttr: 'Generate PDF',
                    className: 'btn-outline-danger btn-sm mr-1'
                },
                {
                    extend: 'excelHtml5',
                    text: 'Excel',
                    titleAttr: 'Generate Excel',
                    className: 'btn-outline-success btn-sm mr-1'
                },
                //{
                //    extend: 'csvHtml5',
                //    text: 'CSV',
                //    titleAttr: 'Generate CSV',
                //    className: 'btn-outline-primary btn-sm mr-1'
                //},
                //{
                //    extend: 'copyHtml5',
                //    text: 'Copy',
                //    titleAttr: 'Copy to clipboard',
                //    className: 'btn-outline-primary btn-sm mr-1'
                //},
                {
                    extend: 'print',
                    text: 'Print',
                    titleAttr: 'Print Table',
                    className: 'btn-outline-primary btn-sm'
                }

            ],
            listAction: {
                ajaxFunction: _documentManagementsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#DocumentManagementsTableFilter').val(),
                        documentNameFilter: $('#DocumentNameFilterId').val(),
                        documentFreeStyleFilter: $('#DocumentFreeStyleFilterId').val(),
                        filePathFilter: $('#FilePathFilterId').val(),
                        recordLocationFilter: $('#RecordLocationFilterId').val(),
                        //   minRetentionFilter:  getDateFilter($('#MinRetentionFilterId')),
                        //   maxRetentionFilter:  getDateFilter($('#MaxRetentionFilterId')),
                        minMediaTypeIdFilter: $('#MinMediaTypeIdFilterId').val(),
                        maxMediaTypeIdFilter: $('#MaxMediaTypeIdFilterId').val(),
                        disposalMethodDisposalMethodNameFilter: $('#DisposalMethodDisposalMethodNameFilterId').val(),
                        documentTypeDocumentTypeNameFilter: $('#documentTypeId1').val(),
                        documentCategoryDocumentCategoryNameFilter: $('#documentCategoryId1').val(),
                        organizationUnitDisplayNameFilter: $('#departmentId1').val(),
                        userNameFilter: $('#UserNameFilterId').val(),
                        userName2Filter: $('#UserName2FilterId').val()
                    };
                }
            },
            columnDefs: [
                //{
                //    targets: 8,
                //    title: 'Actions',
                //    orderable: false,
                //    render: function (data, type, full, meta) {
                //        var rev = full.documentReviewersName.split(',');
                //        const toNumbers = rev.map((i) => Number(i));
                //        //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                //        //    alert("hello")
                //        //}
                //        if (full.documentManagement.isApproved == null && (($.inArray(abp.session.userId, toNumbers) != -1) || full.documentManagement.approver == abp.session.userId || full.documentManagement.author == abp.session.userId) && full.documentManagement.creatorUserId != abp.session.userId) {
                //            return `

                //            <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata' href='/App/DocumentManagements/CreateOrEdit/${full.documentManagement.id}' title='Go to Document'>
                //                 <i class=\"fal fa-edit\"></i>
                //            </a>


                //        `;
                //        }
                //        else if (full.documentManagement.creatorUserId == abp.session.userId) {
                //            return `
                //            <a href='javascript:void(0);' class='btn btn-sm  btn-icon btn-inline-block mr-1 deletedata' title='Delete Record' data-id="${full.documentManagement.id}">
                //                 <i class=\"fal fa-trash\"></i>
                //             </a>
                //            <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata' href='/App/DocumentManagements/CreateOrEdit/${full.documentManagement.id}' title='Go to Document'>
                //                 <i class=\"fal fa-edit\"></i>
                //            </a>


                //        `;
                //        }
                //        else {
                //            return "";
                //        }
                //    }
                //},
                {
                    //   width: 120,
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
                                visible: function (full) {
                                    debugger;
                                    var rev = full.record.documentReviewersName.split(',');
                                    const toNumbers = rev.map((i) => Number(i));
                                    //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                                    //    alert("hello")
                                    //}
                                    if ((($.inArray(abp.session.userId, toNumbers) != -1) || full.record.documentManagement.author == abp.session.userId) && full.record.documentManagement.creatorUserId != abp.session.userId) {
                                        return true
                                    }
                                    else if (full.record.documentManagement.creatorUserId == abp.session.userId) {
                                        return true
                                    }
                                    else {
                                        return false;
                                    }

                                },

                                action: function (data) {
                                    {
                                        debugger;
                                        _viewProjectFileModal.open({ id: data.record.documentManagement.id, isDoc: true });


                                    }
                                },
                            },

                            {
                                text: app.localize('History'),
                                visible: function () {
                                    return entityHistoryIsEnabled();
                                },
                                action: function (data) {
                                    _entityTypeHistoryModal.open({
                                        entityTypeFullName: _entityTypeFullName,
                                        entityId: data.record.documentManagement.id
                                    });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function (full) {

                                    var rev = full.record.documentReviewersName.split(',');
                                    const toNumbers = rev.map((i) => Number(i));
                                    //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                                    //    alert("hello")
                                    //}
                                    if (full.record.documentManagement.isApproved == null && (($.inArray(abp.session.userId, toNumbers) != -1) || full.record.documentManagement.approver == abp.session.userId || full.record.documentManagement.author == abp.session.userId) && full.record.documentManagement.creatorUserId != abp.session.userId) {
                                        return false
                                    }
                                    else if (full.record.documentManagement.creatorUserId == abp.session.userId) {
                                        return true
                                    }
                                    else {
                                        return false;
                                    }
                                },
                                action: function (data) {
                                    deleteDocumentManagement(data.record.documentManagement.id);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "documentTypeDocumentTypeName",
                    name: "documentTypeFk.documentTypeName"
                },
                {
                    targets: 1,
                    data: "documentManagement.documentName",
                    name: "documentName"
                },


                {
                    targets: 2,
                    data: "documentCategoryDocumentCategoryName",
                    name: "documentCategoryFk.documentCategoryName"
                },
                {
                    targets: 3,
                    data: "organizationUnitDisplayName",
                    name: "departmentFk.displayName"
                },

                {
                    targets: 4,
                    data: "",
                    render: function (userName2, type, row, meta) {
                        var html = "";
                        if (row.reviewerIds.length > 0) {
                            for (i = 0; i < row.reviewerIds.length; i++) {
                                var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + row.reviewerIds[i];

                                html += '<a href="#" class="btn-m-s"><img src = "' + profilePicture1 + '" class="profile-image-sm rounded-circle">  </a >';
                            }
                        }

                        return html;
                    }
                },

                {
                    targets: 5,
                    data: "userName3",
                    name: "userFk.FullName",
                    render: function (userName2, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.documentManagement.creatorUserId;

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
                    targets: 6,
                    data: "documentManagement.creationTime",
                    render: function (creationTime) {
                        (function () {
                            $(function () {

                                var _$projectsTable = $('#ProjectsTable');
                                var _$shareProjectsTable = $('#ShareProjectsTable');


                                var _projectsService = abp.services.app.projects;

                                $('.date-picker').datetimepicker({
                                    locale: abp.localization.currentLanguage.name,
                                    format: 'L'
                                });

                                var _permissions = {
                                    create: abp.auth.hasPermission('Pages.Projects.Create'),
                                    edit: abp.auth.hasPermission('Pages.Projects.Edit'),
                                    'delete': abp.auth.hasPermission('Pages.Projects.Delete')
                                };

                                var _createOrEditModal = new app.ModalManager({
                                    viewUrl: abp.appPath + 'App/Projects/CreateOrEditModal',
                                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_CreateOrEditModal.js',
                                    modalClass: 'CreateOrEditProjectModal'
                                });

                                var _workManagementModal = new app.FullScreenModalManager({
                                    viewUrl: abp.appPath + 'App/Projects/WorkManagement',
                                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_WorkManagementModal.js',
                                    modalClass: 'WorkManagementModal'
                                });

                                var _viewProjectModal = new app.ModalManager({
                                    viewUrl: abp.appPath + 'App/Projects/ViewprojectModal',
                                    modalClass: 'ViewProjectModal'
                                });


                                var getDateFilter = function (element) {
                                    if (element.data("DateTimePicker").date() == null) {
                                        return null;
                                    }
                                    return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
                                }

                                var dataTable = _$projectsTable.DataTable({
                                    paging: true,
                                    serverSide: true,
                                    processing: true,
                                    bFilter: false,
                                    listAction: {
                                        ajaxFunction: _projectsService.getAll,
                                        inputFilter: function () {
                                            return {
                                                filter: $('#ProjectsTableFilter').val(),
                                                nameFilter: $('#NameFilterId').val(),
                                                descriptionFilter: $('#DescriptionFilterId').val(),
                                                minAccessTypeFilter: $('#MinAccessTypeFilterId').val(),
                                                maxAccessTypeFilter: $('#MaxAccessTypeFilterId').val(),
                                                iconFilter: $('#IconFilterId').val(),
                                                colorFilter: $('#ColorFilterId').val(),
                                                //minStartdateFilter: getDateFilter($('#MinStartdateFilterId')),
                                                //maxStartdateFilter: getDateFilter($('#MaxStartdateFilterId')),
                                                //minEnddateFilter: getDateFilter($('#MinEnddateFilterId')),
                                                //maxEnddateFilter: getDateFilter($('#MaxEnddateFilterId'))
                                            };
                                        }
                                    },
                                    columnDefs: [
                                        {
                                            //  width: 120,
                                            targets: 6,
                                            data: null,
                                            orderable: false,
                                            autoWidth: false,
                                            defaultContent: '',
                                            rowAction: {
                                                cssClass: '',
                                                text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                                                items: [
                                                    {
                                                        text: app.localize('GoToSpace'),
                                                        visible: function (full) {
                                                            var rev = full.record.assignees;
                                                            // const toNumbers = rev.map((i) => Number(i));
                                                            //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                                                            //    alert("hello")
                                                            //}
                                                            if (rev.findIndex(x => x.id === abp.session.userId) != -1 || full.record.project.creatorUserId == abp.session.userId || full.record.project.accessType == 2) {
                                                                return true
                                                            }

                                                            else {
                                                                return false;
                                                            }

                                                        },
                                                        action: function (data) {
                                                            _workManagementModal.open({ id: data.record.project.id });
                                                        }
                                                    },
                                                    {
                                                        text: app.localize('Edit'),
                                                        visible: function (data) {
                                                            return _permissions.edit;
                                                        },
                                                        action: function (data) {
                                                            _createOrEditModal.open({ id: data.record.project.id, type: 1 });
                                                        }
                                                    },
                                                    {
                                                        text: app.localize('Delete'),
                                                        visible: function () {
                                                            return _permissions.delete;
                                                        },
                                                        action: function (data) {
                                                            deleteProject(data.record.project);
                                                        }
                                                    }]
                                            }
                                        },
                                        {
                                            targets: 0,
                                            data: "project.name",
                                            name: "name",
                                            render: (data, type, row, meta) => {
                                                return `<a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon" >
                              
<span class="ml-5"><i class="jstree-icon jstree-themeicon ${row.project.icon}  jstree-themeicon-custom mr-2 mt-1" style="color:${row.project.color}" role="presentation"></i>${data}</span>
                            </a> `
                                            }
                                        },
                                        {
                                            targets: 1,
                                            data: "project.description",
                                            name: "description"
                                        },
                                        //{
                                        //    targets: 2,
                                        //    data: "project.name",
                                        //    name: "name",
                                        //    render: (data, type, row, meta) => {
                                        //        return ` <div class="col-4 col-sm-3 col-md-3 col-lg-2 col-xl-1 ml-5 d-flex justify-content-center align-items-center">
                                        //                <a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon shadow-hover-2" >
                                        //                    <div class="rounded-top color-fusion-300 w-100">
                                        //                        <div class="rounded-top d-flex align-items-center justify-content-center w-100 pr-2 pl-2 fa-2x hover-bg" style="color:${row.project.color}">
                                        //                            <i class='${row.project.icon}'></i>
                                        //                        </div>
                                        //                    </div>

                                        //                </a>
                                        //            </div> `
                                        //    }
                                        //},
                                        {
                                            targets: 2,
                                            data: "userName",
                                            render: function (userName3, type, row, meta) {
                                                var $container = $("<span/>");
                                                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.project.creatorUserId;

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
                                            data: "project.creationTime",
                                            render: function (creationTime) {
                                                return moment.utc(creationTime).local().format('L LT');

                                                // return moment(creationTime).format('L LT');
                                            }
                                        },
                                        {
                                            targets: 4,
                                            data: "project.accessType",
                                            name: "accessType",
                                            render: (data, type, row, meta) => {
                                                var Type = {
                                                    1:
                                                    {
                                                        'title': 'Private',
                                                        'class': 'badge-warning'
                                                    },
                                                    2:
                                                    {
                                                        'title': 'Public',
                                                        'class': 'badge-success'
                                                    },


                                                };
                                                if (typeof Type[data] === 'undefined') {
                                                    return data;
                                                }
                                                return '<span>' + Type[data].title + '</span>';


                                            }

                                        },
                                        {
                                            targets: 5,
                                            data: "assignees",
                                            name: "assignees",

                                            render: function (assignees, type, row, meta) {
                                                var html = "<div class='dropdown fs-sm d-flex align-items-center'>";
                                                var html1 = '<div class="dropdown-menu dropdown-md">' +
                                                    '<ul class="link-list-opt no-bdr">';
                                                var html3 = "";
                                                if (assignees.length > 0) {
                                                    for (i = 0; i < assignees.length; i++) {
                                                        var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + assignees[i].id;

                                                        if (i < 4) {

                                                            html += '<a href="#" class="btn-m-s" title="' + assignees[i].fullName + '"><img src = "' + profilePicture1 + '" class="profile-image-sm rounded-circle">  </a >';
                                                        }
                                                        else if (i == 4) {
                                                            html += '<a href="#" class="btn-m-s fs-xs dropdown-toggle" data-toggle="dropdown" title="' + assignees[i].fullName + '">' +
                                                                '<span data-hasmore="+' + (i + 1) + '" class="rounded-circle profile-image-sm">' +
                                                                '<img src="' + profilePicture1 + '" title="' + assignees[i].fullName + '" class="profile-image-sm rounded-circle" alt="aa">' +
                                                                '</span>' +
                                                                '</a>';
                                                        }
                                                        else {


                                                            var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + assignees[i].id;

                                                            html3 += ' <li>' +
                                                                '<div class="user-card">';
                                                            if (assignees[i].profilePictureId != null) {
                                                                html3 += '<div class="">' +
                                                                    ' <a href="#" class="btn-m-s" title="' + assignees[i].fullName + '">' +
                                                                    '<img src="' + profilePicture1 + '" title="' + assignees[i].fullName + '" class="profile-image-sm rounded-circle" alt="' + assignees[i].fullName + '">' +
                                                                    '</a>' +
                                                                    ' </div>';
                                                            }
                                                            else {
                                                                html3 += '<div class="user-avatar sm bg-primary">' +
                                                                    '<span>"' + assignees[i].name.charAt(0).toUpperCase() + ' " "' + assignees[i].surname.charAt(0).toUpperCase() + '"</span>' +
                                                                    '</div>';
                                                            }

                                                            html3 += '<div class="user-name">' +
                                                                ' <span class="tb-lead">' + assignees[i].fullName + '</span>' +
                                                                '  </div>' +
                                                                '  </div>' +
                                                                ' </li>';
                                                        }
                                                    }


                                                    return html + html1 + html3 + '</ul>' +
                                                        '</div>';


                                                }
                                                else {
                                                    return "";

                                                }

                                            }
                                        },


                                    ]
                                });

                                var dataTable2 = _$shareProjectsTable.DataTable({
                                    paging: true,
                                    serverSide: true,
                                    processing: true,
                                    bFilter: false,
                                    listAction: {
                                        ajaxFunction: _projectsService.getAllShared,
                                        inputFilter: function () {
                                            return {
                                                filter: $('#ProjectsTableFilter').val(),
                                                nameFilter: $('#NameFilterId').val(),
                                                descriptionFilter: $('#DescriptionFilterId').val(),
                                                minAccessTypeFilter: $('#MinAccessTypeFilterId').val(),
                                                maxAccessTypeFilter: $('#MaxAccessTypeFilterId').val(),
                                                iconFilter: $('#IconFilterId').val(),
                                                colorFilter: $('#ColorFilterId').val(),
                                                //minStartdateFilter: getDateFilter($('#MinStartdateFilterId')),
                                                //maxStartdateFilter: getDateFilter($('#MaxStartdateFilterId')),
                                                //minEnddateFilter: getDateFilter($('#MinEnddateFilterId')),
                                                //maxEnddateFilter: getDateFilter($('#MaxEnddateFilterId'))
                                            };
                                        }
                                    },
                                    columnDefs: [
                                        {
                                            //  width: 120,
                                            targets: 3,
                                            data: null,
                                            orderable: false,
                                            autoWidth: false,
                                            defaultContent: '',
                                            rowAction: {
                                                cssClass: '',
                                                text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                                                items: [
                                                    {
                                                        text: app.localize('GoToFullDetails'),
                                                        visible: function (full) {
                                                            var rev = full.record.assignees;

                                                            if (rev.findIndex(x => x.id === abp.session.userId) != -1) {
                                                                return true
                                                            }

                                                            else {
                                                                return false;
                                                            }

                                                        },
                                                        action: function (data) {
                                                            if (data.record.project.type == 4) {
                                                                _createOrEditModal.open({ id: data.record.project.id, type: 4 });
                                                            }

                                                            else {
                                                                _workManagementModal.open({ id: data.record.project.id, isShared: true });
                                                            }
                                                        }
                                                    },
                                                    {
                                                        text: app.localize('Delete'),
                                                        visible: function () {
                                                            return _permissions.delete;
                                                        },
                                                        action: function (data) {
                                                            deleteProject(data.record.project);
                                                        }
                                                    }]

                                            }
                                        },
                                        {
                                            targets: 0,
                                            data: "project.name",
                                            name: "name",
                                            render: (data, type, row, meta) => {
                                                if (row.project.type == 2) {
                                                    return `<a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon" >
                              
<span class="ml-5"><i class="jstree-icon jstree-themeicon ${row.project.icon} text-success jstree-themeicon-custom mr-2 mt-1" role="presentation"></i>${data}</span>
                            </a>
                         `
                                                }
                                                else if (row.project.type == 3) {
                                                    return `<a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon" >
                              
<span class="ml-5"><i class="jstree-icon jstree-themeicon ${row.project.icon} text-warning jstree-themeicon-custom mr-2 mt-1" role="presentation"></i>${data}</span>
                            </a>
                         `
                                                }
                                                else if (row.project.type == 4) {
                                                    return `<a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon" >
                              
<span class="ml-4"><img height="22px" src="/Images/letter-t.gif" class="mr-1 mt-1"/>${data}</span>
                            </a>
                         `
                                                }
                                            }
                                        },

                                        {
                                            targets: 1,
                                            data: "userName",
                                            render: function (userName3, type, row, meta) {
                                                var $container = $("<span/>");
                                                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.project.creatorUserId;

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
                                            targets: 2,
                                            data: "project.creationTime",
                                            render: function (creationTime) {
                                                return moment.utc(creationTime).local().format('L LT');

                                                //  return moment(creationTime).format('L LT');
                                            }
                                        },

                                    ]
                                });

                                function getProjects() {
                                    dataTable.ajax.reload();
                                }

                                function deleteProject(project) {
                                    abp.message.confirm(
                                        '',
                                        app.localize('AreYouSure'),
                                        function (isConfirmed) {
                                            if (isConfirmed) {
                                                _projectsService.delete({
                                                    id: project.id
                                                }).done(function () {
                                                    getProjects(true);
                                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                });
                                            }
                                        }
                                    );
                                }

                                $(document).on('keypress', '#submitreply', function (e) {
                                    if (e.which === 13) {
                                        e.preventDefault();
                                        chat.sendAllMessage();
                                    }
                                });
                                $(document).on('click', '#submitreply', function (e) {
                                    e.preventDefault();
                                    e.stopImmediatePropagation();
                                    chat.sendAllMessage();
                                });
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

                                $('#CreateNewProjectButton').click(function () {
                                    _createOrEditModal.open({ type: 1 });
                                });

                                $('#ExportToExcelButton').click(function () {
                                    _projectsService
                                        .getProjectsToExcel({
                                            filter: $('#ProjectsTableFilter').val(),
                                            nameFilter: $('#NameFilterId').val(),
                                            descriptionFilter: $('#DescriptionFilterId').val(),
                                            minAccessTypeFilter: $('#MinAccessTypeFilterId').val(),
                                            maxAccessTypeFilter: $('#MaxAccessTypeFilterId').val(),
                                            iconFilter: $('#IconFilterId').val(),
                                            colorFilter: $('#ColorFilterId').val(),
                                            //minStartdateFilter: getDateFilter($('#MinStartdateFilterId')),
                                            //maxStartdateFilter: getDateFilter($('#MaxStartdateFilterId')),
                                            //minEnddateFilter: getDateFilter($('#MinEnddateFilterId')),
                                            //maxEnddateFilter: getDateFilter($('#MaxEnddateFilterId'))
                                        })
                                        .done(function (result) {
                                            app.downloadTempFile(result);
                                        });
                                });

                                abp.event.on('app.createOrEditProjectModalSaved', function () {
                                    getProjects();
                                });

                                $('#GetProjectsButton').click(function (e) {
                                    e.preventDefault();
                                    getProjects();
                                });

                                $(document).keypress(function (e) {
                                    if (e.which === 13) {
                                        getProjects();
                                    }
                                });




                            });
                        })();
                        return moment(creationTime).format('L LT');
                    }
                },
            ]
        });
        var dataTable1 = _$documentManagementsTable1.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _documentManagementsService.getAllMasterDoc,
                inputFilter: function () {
                    return {
                        filter: $('#DocumentManagementsTableFilter').val(),
                        documentNameFilter: $('#DocumentNameFilterId').val(),
                        documentFreeStyleFilter: $('#DocumentFreeStyleFilterId').val(),
                        filePathFilter: $('#FilePathFilterId').val(),
                        recordLocationFilter: $('#RecordLocationFilterId').val(),
                        //   minRetentionFilter:  getDateFilter($('#MinRetentionFilterId')),
                        //   maxRetentionFilter:  getDateFilter($('#MaxRetentionFilterId')),
                        minMediaTypeIdFilter: $('#MinMediaTypeIdFilterId').val(),
                        maxMediaTypeIdFilter: $('#MaxMediaTypeIdFilterId').val(),
                        disposalMethodDisposalMethodNameFilter: $('#DisposalMethodDisposalMethodNameFilterId').val(),
                        documentTypeDocumentTypeNameFilter: $('#documentTypeId').val(),
                        documentCategoryDocumentCategoryNameFilter: $('#documentCategoryId').val(),
                        organizationUnitDisplayNameFilter: $('#departmentId').val(),
                        userNameFilter: $('#UserNameFilterId').val(),
                        userName2Filter: $('#UserName2FilterId').val()
                    };
                }
            },

            //ajax: function (data, callback, settings) {
            //    debugger

            //    var filter = $('#TblBranchContactsSearchForm').serializeFormToObject(true);
            //    filter.maxResultCount = data.length;
            //    filter.skipCount = data.start;
            //    abp.ui.setBusy(_$documentManagementsTable);
            //    _documentManagementsService.getAllMasterDoc(filter).done(function (result) {
            //        callback({
            //            recordsTotal: result.totalCount,
            //            recordsFiltered: result.totalCount,
            //            data: result.items
            //        });
            //    }).always(function () {
            //        abp.ui.clearBusy(_$documentManagementsTable);
            //    });

            //},
            responsive: true,
            fixedHeader: true,
            dom:
                /*	--- Layout Structure 
                    --- Options
                    l	-	length changing input control
                    f	-	filtering input
                    t	-	The table!
                    i	-	Table information summary
                    p	-	pagination control
                    r	-	processing display element
                    B	-	buttons
                    R	-	ColReorder
                    S	-	Select

                    --- Markup
                    < and >				- div element
                    <"class" and >		- div with a class
                    <"#id" and >		- div with an ID
                    <"#id.class" and >	- div with an ID and a class

                    --- Further reading
                    https://datatables.net/reference/option/dom
                    --------------------------------------
                 */
                "<'row mb-3'<'col-sm-12 col-md-6 d-flex align-items-center justify-content-start'f><'col-sm-12 col-md-6 d-flex align-items-center justify-content-end'B>>" +
                "<'row'<'col-sm-12'tr>>" +
                "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
            buttons: [
                //{
                //    text: app.localize('CreateNewDocument'),
                //    titleAttr: app.localize('CreateNewDocument'),
                //    className: 'btn btn-success btn-sm mr-1 create'
                //},
                {
                    extend: 'colvis',
                    text: 'Column Visibility',
                    titleAttr: 'Col visibility',
                    className: 'btn-outline-default'
                },
                {
                    extend: 'pdfHtml5',
                    text: 'PDF',
                    titleAttr: 'Generate PDF',
                    className: 'btn-outline-danger btn-sm mr-1'
                },
                {
                    extend: 'excelHtml5',
                    text: 'Excel',
                    titleAttr: 'Generate Excel',
                    className: 'btn-outline-success btn-sm mr-1'
                },
                //{
                //    extend: 'csvHtml5',
                //    text: 'CSV',
                //    titleAttr: 'Generate CSV',
                //    className: 'btn-outline-primary btn-sm mr-1'
                //},
                //{
                //    extend: 'copyHtml5',
                //    text: 'Copy',
                //    titleAttr: 'Copy to clipboard',
                //    className: 'btn-outline-primary btn-sm mr-1'
                //},
                {
                    extend: 'print',
                    text: 'Print',
                    titleAttr: 'Print Table',
                    className: 'btn-outline-primary btn-sm'
                }

            ],
            //       listAction: {
            //           ajaxFunction: _documentManagementsService.getAll,
            //           inputFilter: function () {
            //               return {
            //filter: $('#DocumentManagementsTableFilter').val(),
            //documentNameFilter: $('#DocumentNameFilterId').val(),
            //documentFreeStyleFilter: $('#DocumentFreeStyleFilterId').val(),
            //filePathFilter: $('#FilePathFilterId').val(),
            //recordLocationFilter: $('#RecordLocationFilterId').val(),
            //minRetentionFilter:  getDateFilter($('#MinRetentionFilterId')),
            //maxRetentionFilter:  getDateFilter($('#MaxRetentionFilterId')),
            //minMediaTypeIdFilter: $('#MinMediaTypeIdFilterId').val(),
            //maxMediaTypeIdFilter: $('#MaxMediaTypeIdFilterId').val(),
            //disposalMethodDisposalMethodNameFilter: $('#DisposalMethodDisposalMethodNameFilterId').val(),
            //documentTypeDocumentTypeNameFilter: $('#DocumentTypeDocumentTypeNameFilterId').val(),
            //documentCategoryDocumentCategoryNameFilter: $('#DocumentCategoryDocumentCategoryNameFilterId').val(),
            //organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
            //userNameFilter: $('#UserNameFilterId').val(),
            //userName2Filter: $('#UserName2FilterId').val()
            //               };
            //           }
            //       },
            columnDefs: [
                //{
                //    targets: 11,
                //    title: 'Actions',
                //    orderable: false,
                //    render: function (data, type, full, meta) {

                //        return `

                //            <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata' href='/App/DocumentManagements/CreateOrEditForMaster/${full.documentManagement.id}' title='Go to Document'>
                //                 <i class=\"fal fa-eye\"></i>
                //            </a>
                //        <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata' href='/App/DocumentManagements/CreateOrEdit/?Id=${full.documentManagement.id}&IsMOC=true' title='Go to Document'>
                //                 <i class=\"fal fa-repeat\"></i>
                //            </a>
                //        <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 communicate' id='${full.documentManagement.id}' data-title='${full.documentManagement.documentName}' data-description='${full.documentManagement.documentCode}' title='Send for communication'>
                //                 <i class=\"fal fa-comments-alt\"></i>
                //            </a>
                //        `;

                //    }
                //},
                //   <a class='btn btn-sm  btn-icon btn-inline-block mr-1  viewMinutes' href='javascript:void(0);' data-id="${full.documentManagement.id}" title='View Document '><i class=\"fal fa-eye\"></i></a >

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
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        window.location = "/App/DocumentManagements/CreateOrEditForMaster/" + data.record.documentManagement.id;
                            //    }
                            //},
                            {
                                text: app.localize('ManagementOfChange'),
                                //visible: function () {
                                //    return _permissions.edit;
                                //},
                                action: function (data) {
                                    _createOrEditModalMOC.open({ RecordId: data.record.documentManagement.recordId });
                                }
                            },
                            {
                                text: app.localize('View'),
                                visible: function (full) {

                                    var rev = full.record.documentReviewersName.split(',');
                                    const toNumbers = rev.map((i) => Number(i));
                                    var cir = full.record.documentCirclesName.split(',');
                                    const toNumbers1 = cir.map((i) => Number(i));
                                    //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                                    //    alert("hello")
                                    //}
                                    if ((($.inArray(abp.session.userId, toNumbers) != -1) || ($.inArray(abp.session.userId, toNumbers1) != -1) || full.record.documentManagement.author == abp.session.userId) && full.record.documentManagement.creatorUserId != abp.session.userId) {
                                        return true
                                    }
                                    else if (full.record.documentManagement.creatorUserId == abp.session.userId) {
                                        return true
                                    }
                                    else {
                                        return false;
                                    }

                                },

                                action: function (data) {
                                    {
                                        debugger;
                                        _viewProjectFileModal.open({ id: data.record.documentManagement.id, isDoc: true });


                                    }
                                },
                            },

                            {
                                text: app.localize('History'),
                                visible: function () {
                                    return entityHistoryIsEnabled();
                                },
                                action: function (data) {
                                    _entityTypeHistoryModal.open({
                                        entityTypeFullName: _entityTypeFullName,
                                        entityId: data.record.documentManagement.id
                                    });
                                }
                            },
                            {
                                text: app.localize('SendForImplementation'),
                                visible: function (full) {

                                    if (full.record.documentManagement.creatorUserId == abp.session.userId) {
                                        return true
                                    }
                                    else {
                                        return false;
                                    }

                                },
                                action: function (full) {
                                    var Id = full.record.documentManagement.id;
                                    var Title = full.record.documentManagement.documentName;
                                    var Description = full.record.documentManagement.documentCode;
                                    _viewRiskModal.open({ Id: Id, Title: Title, Description: Description });
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "documentTypeDocumentTypeName",
                    name: "documentTypeFk.documentTypeName"
                },
                {
                    targets: 1,
                    data: "documentManagement.documentName",
                    name: "documentName"
                },
                {
                    targets: 2,
                    data: "documentManagement.documentNo",
                    name: "documentNo"
                },


                {
                    targets: 3,
                    data: "documentCategoryDocumentCategoryName",
                    name: "documentCategoryFk.documentCategoryName"
                },
                {
                    targets: 4,
                    data: "organizationUnitDisplayName",
                    name: "departmentFk.displayName"
                },


                {
                    targets: 5,
                    data: "userName3",
                    name: "userFk.FullName",

                    render: function (userName2, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.documentManagement.creatorUserId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName2);
                        return $container[0].outerHTML;
                    }
                },
                {
                    targets: 6,
                    data: "documentManagement.effectiveDate",
                    name: "effectiveDate",
                    render: function (effectiveDate) {
                        if (effectiveDate)
                            return moment(effectiveDate).format('L');
                        else
                            return "";
                    }
                },
                {
                    targets: 7,
                    data: "documentManagement.progress",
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
        var _viewRiskModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentManagements/SendTask',
            modalClass: 'ViewRiskModal'
        });
        $(document).on('click', '.communicate', function () {

            _viewRiskModal.open({ Id: this.id, Title: $(this).attr("data-title"), Description: $(this).attr("data-description") });
        });

        function getDocumentManagements() {
            dataTable.ajax.reload();
        }

        function getDocumentManagements1() {
            dataTable1.ajax.reload();
        }
        $('#Search').click(function () {
            getDocumentManagements()
        });
        $('#Search1').click(function () {
            getDocumentManagements1()
        });

        $(document).on('click', '.deletedata', function () {
            var userId = $(this).attr("data-id");

            deleteDocumentManagement(userId);
        });

        $(document).on('click', '.delete', function () {
            var userId = this.id;

            deleteDocumentManagement(userId);
        });

        function deleteDocumentManagement(documentManagement) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectFilesService.delete({
                            id: documentManagement
                        }).done(function () {
                            getDocumentManagements(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                            debugger;
                            abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: $("input[name = id]").val() });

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
            _documentManagementsService
                .getDocumentManagementsToExcel({
                    filter: $('#DocumentManagementsTableFilter').val(),
                    documentNameFilter: $('#DocumentNameFilterId').val(),
                    documentFreeStyleFilter: $('#DocumentFreeStyleFilterId').val(),
                    filePathFilter: $('#FilePathFilterId').val(),
                    recordLocationFilter: $('#RecordLocationFilterId').val(),
                    minRetentionFilter: getDateFilter($('#MinRetentionFilterId')),
                    maxRetentionFilter: getDateFilter($('#MaxRetentionFilterId')),
                    minMediaTypeIdFilter: $('#MinMediaTypeIdFilterId').val(),
                    maxMediaTypeIdFilter: $('#MaxMediaTypeIdFilterId').val(),
                    disposalMethodDisposalMethodNameFilter: $('#DisposalMethodDisposalMethodNameFilterId').val(),
                    documentTypeDocumentTypeNameFilter: $('#DocumentTypeDocumentTypeNameFilterId').val(),
                    documentCategoryDocumentCategoryNameFilter: $('#DocumentCategoryDocumentCategoryNameFilterId').val(),
                    organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val(),
                    userNameFilter: $('#UserNameFilterId').val(),
                    userName2Filter: $('#UserName2FilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });
        $(document).on('click', '.create', function (e) {
            e.preventDefault()

            window.location = "/App/DocumentManagements/CreateOrEdit/"
        });
        $(document).on('click', '#sendBtn', function (e) {
            e.preventDefault();
            debugger;
            _todolistsService.addDocTask({
                masterRecordId: $("#id").val(),
                moduleId: 6,
                title: $("#title").val(),
                description: $("#description").val(),
                userIds: $("#UserIds").val()
            }).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _viewRiskModal.close();


            }).always(function () {
            });

        });


        abp.event.on('app.createOrEditDocumentManagementModalSaved', function () {
            getDocumentManagements();
            getDocumentManagements1();

        });

        $('#GetDocumentManagementsButton').click(function (e) {
            e.preventDefault();
            getDocumentManagements();
        });
        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            if (target == "#js_pill_border_icon-4") {
                abp.ui.setBusy();

                $.ajax({
                    url: abp.appPath + "App/DocumentManagements/GetStatsVC",
                    type: 'POST',
                    datatype: 'html',
                    //data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
                    success: function (data) {
                        abp.ui.clearBusy();

                        $("#js_pill_border_icon-4").html("");
                        $("#js_pill_border_icon-4").html(data);


                    }

                });

            }

            if (target == "#js_pill_border_icon-3") {
                abp.ui.setBusy();

                $.ajax({
                    url: abp.appPath + "App/DocumentManagements/WorkManagement",
                    type: 'POST',
                    datatype: 'html',
                    //data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
                    success: function (data) {
                        abp.ui.clearBusy();
                        debugger
                        $("#js_pill_border_icon-3").html("");
                        $("#js_pill_border_icon-3").html(data);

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


                            setUnitCount: function (unitCount) {
                                workManagementTree.unitCount = unitCount;
                                if (unitCount) {
                                    workManagementTree.show();
                                } else {
                                    workManagementTree.hide();
                                }
                            },

                            refreshUnitCount: function () {
                                workManagementTree.setUnitCount(workManagementTree.$tree.jstree('get_json').length);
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
                                            url: abp.appPath + 'App/Projects/FileExplorer',
                                            dataType: "html",
                                            data: { id: $("#Pid").val(), action: 1 },
                                            async: false,
                                            success: function (data) {
                                                //debugger

                                                $("#fileExplorer").html("");
                                                $("#fileExplorer").html(data);
                                                new PerfectScrollbar('#fileExplorer');

                                                KTFileManagerList.init();



                                            },
                                            error: function (data) {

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
                                            //"Task": {
                                            //    "seperator_before": false,
                                            //    "seperator_after": false,
                                            //    "label": app.localize('Task'),
                                            //    icon: 'fas fa-tasks',
                                            //    _disabled: node.parent == "#" ? true : false,
                                            //    action: function () {
                                            //        workManagementTree.addUnit(node.id.includes("j") ? node.a_attr.id : node.id, 4);
                                            //    }
                                            //    //action: function (data) {
                                            //    //    debugger;
                                            //    //    var instance = $.jstree.reference(data.reference);


                                            //    //    _createOrEditModal.open({
                                            //    //        parentId: node.parent,
                                            //    //        type:4
                                            //    //    },
                                            //    //        function (updatedOu) {
                                            //    //            node.original.displayName = updatedOu.displayName;
                                            //    //            instance.rename_node(node, workManagementTree.generateTextOnTree(updatedOu));
                                            //    //        });
                                            //    //}
                                            //},
                                            //"Project": {
                                            //    "seperator_before": false,
                                            //    "seperator_after": false,
                                            //    "label": app.localize('Project'),
                                            //    _disabled: node.original.type == 2 ? true : node.original.type == 5 ? true : false,

                                            //    icon: 'fas fa-parking',
                                            //    action: function () {
                                            //        workManagementTree.addUnit(node.id.includes("j") ? node.a_attr.id : node.id, 2);
                                            //    }

                                            //},
                                            //"Project Phase / Sub Project": {
                                            //    "seperator_before": false,
                                            //    "seperator_after": false,
                                            //    "label": app.localize('SubProject'),
                                            //    _disabled: node.parent == "#" ? true : node.original.type == 3 ? true : false,
                                            //    icon: 'fas fa-caret-square-right',
                                            //    action: function () {
                                            //        workManagementTree.addUnit(node.id.includes("j") ? node.a_attr.id : node.id, 5);
                                            //    }
                                            //    //action: function (data) {
                                            //    //    debugger
                                            //    //    var instance = $.jstree.reference(data.reference);


                                            //    //    _createOrEditModal.open({
                                            //    //        parentId: node.parent,
                                            //    //        type: 2

                                            //    //    },
                                            //    //        function (updatedOu) {
                                            //    //            node.original.displayName = updatedOu.displayName;
                                            //    //            instance.rename_node(node, workManagementTree.generateTextOnTree(updatedOu));
                                            //    //        });
                                            //    //}
                                            //    //action: function (obj) {
                                            //    //    $node = tree.create_node($node, { text: app.localize('Project'), type: 'file', icon: 'fas fa-clipboard-list' });
                                            //    //    tree.deselect_all();
                                            //    //    tree.select_node($node);
                                            //    //}
                                            //},

                                            "Folder": {
                                                "seperator_before": false,
                                                "seperator_after": false,
                                                "label": app.localize('Folder'),
                                                icon: 'fas fa-folder',
                                                action: function () {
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
                                                        _documentManagementsService.deleteFolder({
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
                                var instance = $.jstree.reference(workManagementTree.$tree);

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

                                        workManagementTree.refreshUnitCount();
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
                                _documentManagementsService.getProjects({ id: $("#Sid").val() }).done(function (result) {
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
                                                    disabled: item.type == 1 ? true : false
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
                                    if (treeData.length == 1) {
                                        //   workManagementTree.setUnitCount(0);

                                        workManagementTree.$emptyInfo
                                            .on('changed.jstree', function (e, data) {
                                                if (data.selected.length != 1) {
                                                    workManagementTree.selectedOu.set(null);
                                                } else {
                                                    var selectedNode = data.instance.get_node(data.selected[0]);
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
                    }

                });

            }

        });



        $(document).keypress(function (e) {
            if (e.which === 13) {
                getDocumentManagements();
            }
        });
    });
})();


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

        tableRows.forEach(row => {
            const dateRow = row.querySelectorAll('td');
            const dateCol = dateRow[3]; // select date from 5th column in table
            const realDate = moment(dateCol.innerHTML, "DD MMM YYYY, LT").format();
            dateCol.setAttribute('data-order', realDate);
        });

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
