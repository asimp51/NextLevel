(function () {
    $(function () {

        var _$documentManagementsTable = $('#DocumentManagementsTable');
        var _$documentManagementsTable1 = $('#DocumentManagementsTable1');
        var _todolistsService = abp.services.app.todolists;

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
                    targets: 8,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v"></i> <span class="caret"></span>',
                        items: [

                            {
                                text: app.localize('Edit'),
                                visible: function (full) {
                                    debugger;
                                    var rev = full.record.documentReviewersName.split(',');
                                    const toNumbers = rev.map((i) => Number(i));
                                    //if ((toNumbers.indexOf(abp.session.userId) > -1)) {
                                    //    alert("hello")
                                    //}
                                    if (full.record.documentManagement.isApproved == null && (($.inArray(abp.session.userId, toNumbers) != -1) || full.record.documentManagement.approver == abp.session.userId || full.record.documentManagement.author == abp.session.userId) && full.record.documentManagement.creatorUserId != abp.session.userId) {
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

                                        window.location = "/App/DocumentManagements/CreateOrEdit/" + data.record.documentManagement.id;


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
                                    debugger;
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
                                    deleteDocumentManagement(data.record.documentManagement);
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
                    data: "userName2",
                    render: function (userName, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.documentManagement.approver;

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
                    targets: 5,
                    data: "userName",
                    render: function (userName3, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.documentManagement.author;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle")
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
                    data: "",
                    render: function (userName2, type, row, meta) {
                        var html = "";
                        if (row.reviewerIds.length > 0) {
                            for (i = 0; i < row.reviewerIds.length; i++) {
                                var profilePicture1 = "/Profile/GetProfilePictureByUser?userId=" + row.reviewerIds[i];

                                html += '<a href="#" class="btn-m-s"><img src = "' + profilePicture1 + '"}" class="profile-image-sm rounded-circle">  </a >';
                            }
                        }

                        return html;
                    }
                },

                {
                    targets: 7,
                    data: "userName3",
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
                }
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
                {
                    targets: 11,
                    title: 'Actions',
                    orderable: false,
                    render: function (data, type, full, meta) {

                        return `
                          
                            <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata' href='/App/DocumentManagements/CreateOrEditForMaster/${full.documentManagement.id}' title='Go to Document'>
                                 <i class=\"fal fa-eye\"></i>
                            </a>
                        <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata' href='/App/DocumentManagements/CreateOrEdit/?Id=${full.documentManagement.id}&IsMOC=true' title='Go to Document'>
                                 <i class=\"fal fa-repeat\"></i>
                            </a>
                        <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 communicate' id='${full.documentManagement.id}' data-title='${full.documentManagement.documentName}' data-description='${full.documentManagement.documentCode}' title='Send for communication'>
                                 <i class=\"fal fa-comments-alt\"></i>
                            </a>
                        `;

                    }
                },
                //   <a class='btn btn-sm  btn-icon btn-inline-block mr-1  viewMinutes' href='javascript:void(0);' data-id="${full.documentManagement.id}" title='View Document '><i class=\"fal fa-eye\"></i></a >

                //          {
                //              width: 120,
                //              targets: 6,
                //              data: null,
                //              orderable: false,
                //              autoWidth: false,
                //              defaultContent: '',
                //              rowAction: {
                //                  cssClass: 'btn btn-brand dropdown-toggle',
                //                  text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                //                  items: [
                //{
                //                          text: app.localize('View'),
                //                          action: function (data) {
                //                              window.location="/App/DocumentManagements/ViewDocumentManagement/" + data.record.documentManagement.id;
                //                          }
                //                  },
                //{
                //                      text: app.localize('Edit'),
                //                      visible: function () {
                //                          return _permissions.edit;
                //                      },
                //                      action: function (data) {
                //                      window.location="/App/DocumentManagements/CreateOrEdit/" + data.record.documentManagement.id;                                
                //                      }
                //                  },
                //                  {
                //                      text: app.localize('History'),
                //                      visible: function () {
                //                          return entityHistoryIsEnabled();
                //                      },
                //                      action: function (data) {
                //                          _entityTypeHistoryModal.open({
                //                              entityTypeFullName: _entityTypeFullName,
                //                              entityId: data.record.documentManagement.id
                //                          });
                //                      }
                //}, 
                //{
                //                      text: app.localize('Delete'),
                //                      visible: function () {
                //                          return _permissions.delete;
                //                      },
                //                      action: function (data) {
                //                          deleteDocumentManagement(data.record.documentManagement);
                //                      }
                //                  }]
                //              }
                //          },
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
                    data: "documentManagement.documentCode",
                    name: "documentCode"
                },
                {
                    targets: 3,
                    data: "documentManagement.documentVersion",
                    name: "documentVersion"
                },

                {
                    targets: 4,
                    data: "documentCategoryDocumentCategoryName",
                    name: "documentCategoryFk.documentCategoryName"
                },
                {
                    targets: 5,
                    data: "organizationUnitDisplayName",
                    name: "departmentFk.displayName"
                },
                {
                    targets: 6,
                    data: "userName2",
                    render: function (userName, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.documentManagement.approver;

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
                    targets: 7,
                    data: "userName",
                    render: function (userName3, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.documentManagement.author;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName3);
                        return $container[0].outerHTML;
                    }
                },


                {
                    targets: 8,
                    data: "userName3",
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
                    targets: 9,
                    data: "documentManagement.effectiveDate",
                    name: "effectiveDate",
                    render: function (effectiveDate) {
                        return moment(effectiveDate).format('L');
                    }
                },
                {
                    targets: 10,
                    data: "documentManagement.progress",
                    name: "progress",
                    render: function (progress) {
                        debugger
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

        function deleteDocumentManagement(documentManagement) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _documentManagementsService.delete({
                            id: documentManagement
                        }).done(function () {
                            getDocumentManagements(true);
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
                moduleId: 5,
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
        });



        $(document).keypress(function (e) {
            if (e.which === 13) {
                getDocumentManagements();
            }
        });
    });
})();