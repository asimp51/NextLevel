ï»¿(function () {
    $(function () {

        var _$usersTable = $('#UsersTable');
        var _userService = abp.services.app.user;
        var _$numberOfFilteredPermission = $("#NumberOfFilteredPermission");

        var _selectedPermissionNames = [];

        var _$permissionFilterModal = app.modals.PermissionTreeModal.create({
            onSelectionDone: function (filteredPermissions) {
                _selectedPermissionNames = filteredPermissions;
                var filteredPermissionCount = filteredPermissions.length;

                _$numberOfFilteredPermission.text(filteredPermissionCount)
                abp.notify.success(app.localize('XCountPermissionFiltered', filteredPermissionCount));

                getUsers();
            }
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.Users.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.Users.Edit'),
            changePermissions: abp.auth.hasPermission('Pages.Administration.Users.ChangePermissions'),
            impersonation: abp.auth.hasPermission('Pages.Administration.Users.Impersonation'),
            unlock: abp.auth.hasPermission('Pages.Administration.Users.Unlock'),
            'delete': abp.auth.hasPermission('Pages.Administration.Users.Delete'),
            dynamicParameterEdit: abp.auth.hasPermission('Pages.Administration.EntityDynamicParameterValue.Edit')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Users/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Users/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditUserModal'
        });

        var _userPermissionsModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Users/PermissionsModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Users/_PermissionsModal.js',
            modalClass: 'UserPermissionsModal'
        });

        var _dynamicParametersModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/EntityDynamicParameterValue/ManageEntityDynamicParameterValuesModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/_Bundles/manage-entity-dynamic-parameter-values-modal-min.js',
            modalClass: 'ManageEntityDynamicParameterValuesModal'
        });

        var dataTable = _$usersTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            ajax: function (data, callback, settings) {
                debugger

                var filter = $('#TblBranchContactsSearchForm').serializeFormToObject(true);
                filter.maxResultCount = data.length;
                filter.skipCount = data.start;
                abp.ui.setBusy(_$usersTable);
                _userService.getUsers(filter).done(function (result) {
                    callback({
                        recordsTotal: result.totalCount,
                        recordsFiltered: result.totalCount,
                        data: result.items
                    });
                }).always(function () {
                    abp.ui.clearBusy(_$usersTable);
                });

            },

            //listAction: {
            //    ajaxFunction: _userService.getUsers,
            //    inputFilter: function () {
            //        return {
            //            filter: $('#UsersTableFilter').val(),
            //            permissions: _selectedPermissionNames,
            //            role: $("#RoleSelectionCombo").val(),
            //            onlyLockedUsers: $("#UsersTable_OnlyLockedUsers").is(':checked')
            //        };
            //    }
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
                {
                    extend: 'csvHtml5',
                    text: 'CSV',
                    titleAttr: 'Generate CSV',
                    className: 'btn-outline-primary btn-sm mr-1'
                },
                {
                    extend: 'copyHtml5',
                    text: 'Copy',
                    titleAttr: 'Copy to clipboard',
                    className: 'btn-outline-primary btn-sm mr-1'
                },
                {
                    extend: 'print',
                    text: 'Print',
                    titleAttr: 'Print Table',
                    className: 'btn-outline-primary btn-sm'
                }

            ],
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    targets: 8,
                    title: 'Actions',
                    orderable: false,
                    render: function (data, type, full, meta) {

                        /*
                        -- ES6
                        -- convert using https://babeljs.io online transpiler
                        return `
                        <div class='d-flex mt-2'>
                            <a href='javascript:void(0);' class='btn btn-sm btn-outline-danger mr-2' title='Delete Record'>
                                <i class="fal fa-times"></i> Delete Record
                            </a>
                            <a href='javascript:void(0);' class='btn btn-sm btn-outline-primary mr-2' title='Edit'>
                                <i class="fal fa-edit"></i> Edit
                            </a>
                            <div class='dropdown d-inline-block'>
                                <a href='#'' class='btn btn-sm btn-outline-primary mr-2' data-toggle='dropdown' aria-expanded='true' title='More options'>
                                    <i class="fal fa-plus"></i>
                                </a>
                                <div class='dropdown-menu'>
                                    <a class='dropdown-item' href='javascript:void(0);'>Change Status</a>
                                    <a class='dropdown-item' href='javascript:void(0);'>Generate Report</a>
                                </div>
                            </div>
                        </div>`;
                        	
                        ES5 example below:	
    
                        */
                        return "\n\t\t\t\t\t\t<div class='d-flex demo'>\n\t\t\t\t\t\t\t<a href='javascript:void(0);' class='btn btn-sm btn-outline-danger btn-icon btn-inline-block mr-1' title='Delete Record'><i class=\"fal fa-times\"></i></a>\n\t\t\t\t\t\t\t<a href='javascript:void(0);' class='btn btn-sm btn-outline-primary btn-icon btn-inline-block mr-1' title='Edit'><i class=\"fal fa-edit\"></i></a>\n\t\t\t\t\t\t\t<div class='dropdown d-inline-block'>\n\t\t\t\t\t\t\t\t<a href='#' class='btn btn-sm btn-outline-primary btn-icon' data-toggle='dropdown' aria-expanded='true' title='More options'><i class=\"fal fa-plus\"></i></a>\n\t\t\t\t\t\t\t\t<div class='dropdown-menu'>\n\t\t\t\t\t\t\t\t\t<a class='dropdown-item' href='javascript:void(0);'>Change Status</a>\n\t\t\t\t\t\t\t\t\t<a class='dropdown-item' href='javascript:void(0);'>Generate Report</a>\n\t\t\t\t\t\t\t\t</div>\n\t\t\t\t\t\t\t</div>\n\t\t\t\t\t\t</div>";
                    }
                },

                //{
                //    targets: 1,
                //    data: null,
                //    orderable: false,
                //    autoWidth: false,
                //    defaultContent: '',
                //    rowAction: {
                //        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                //        items: [{
                //            text: app.localize('LoginAsThisUser'),
                //            visible: function (data) {
                //                return _permissions.impersonation && data.record.id !== abp.session.userId;
                //            },
                //            action: function (data) {
                //                abp.ajax({
                //                    url: abp.appPath + 'Account/Impersonate',
                //                    data: JSON.stringify({
                //                        tenantId: abp.session.tenantId,
                //                        userId: data.record.id
                //                    })
                //                });
                //            }
                //        }, {
                //            text: app.localize('Edit'),
                //            visible: function () {
                //                return _permissions.edit;
                //            },
                //                action: function (data) {
                //                    debugger;
                //                _createOrEditModal.open({id: data.record.id});
                //            }
                //        }, {
                //            text: app.localize('Permissions'),
                //            visible: function () {
                //                return _permissions.changePermissions;
                //            },
                //            action: function (data) {
                //                _userPermissionsModal.open({id: data.record.id});
                //            }
                //        }, {
                //            text: app.localize('Unlock'),
                //            visible: function () {
                //                return _permissions.unlock;
                //            },
                //            action: function (data) {
                //                _userService.unlockUser({
                //                    id: data.record.id
                //                }).done(function () {
                //                    abp.notify.success(app.localize('UnlockedTheUser', data.record.userName));
                //                });
                //            }
                //        }, {
                //            text: app.localize('DynamicParameters'),
                //            visible: function () {
                //                return _permissions.dynamicParameterEdit;
                //            },
                //            action: function (data) {
                //                _dynamicParametersModal.open({
                //                    entityFullName: 'GRC.Authorization.Users.User',
                //                    rowId: data.record.id
                //                });
                //            }
                //        }, {
                //            text: app.localize('Delete'),
                //            visible: function () {
                //                return _permissions.delete;
                //            },
                //            action: function (data) {
                //                deleteUser(data.record);
                //            }
                //        }]
                //    }
                //},
                {
                    targets: 0,
                    data: "userName",
                    render: function (userName, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.id + "&profilePictureId=" + row.profilePictureId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("img-circle")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName);
                        return $container[0].outerHTML;
                    }
                },
                {
                    targets: 1,
                    data: "name"
                },
                {
                    targets: 2,
                    data: "surname"
                },
                {
                    targets: 3,
                    data: "roles",
                    orderable: false,
                    render: function (roles) {
                        var roleNames = '';
                        for (var j = 0; j < roles.length; j++) {
                            if (roleNames.length) {
                                roleNames = roleNames + ', ';
                            }

                            roleNames = roleNames + roles[j].roleName;
                        }

                        return roleNames;
                    }
                },
                {
                    targets: 4,
                    data: "emailAddress"
                },
                {
                    targets: 5,
                    data: "isEmailConfirmed",
                    render: function (isEmailConfirmed) {
                        var $span = $("<span/>").addClass("label");
                        if (isEmailConfirmed) {
                            $span.addClass("kt-badge kt-badge--success kt-badge--inline").text(app.localize('Yes'));
                        } else {
                            $span.addClass("kt-badge kt-badge--dark kt-badge--inline").text(app.localize('No'));
                        }
                        return $span[0].outerHTML;
                    }
                },
                {
                    targets: 6,
                    data: "isActive",
                    render: function (isActive) {
                        var $span = $("<span/>").addClass("label");
                        if (isActive) {
                            $span.addClass("kt-badge kt-badge--success kt-badge--inline").text(app.localize('Yes'));
                        } else {
                            $span.addClass("kt-badge kt-badge--dark kt-badge--inline").text(app.localize('No'));
                        }
                        return $span[0].outerHTML;
                    }
                },
                {
                    targets: 7,
                    data: "creationTime",
                    render: function (creationTime) {
                        return moment(creationTime).format('L');
                    }
                }
            ]
        });


        function getUsers() {
            dataTable.ajax.reload();
        }

        function deleteUser(user) {
            if (user.userName === app.consts.userManagement.defaultAdminUserName) {
                abp.message.warn(app.localize("{0}UserCannotBeDeleted", app.consts.userManagement.defaultAdminUserName));
                return;
            }

            abp.message.confirm(
                app.localize('UserDeleteWarningMessage', user.userName),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _userService.deleteUser({
                            id: user.id
                        }).done(function () {
                            getUsers(true);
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

        $('#CreateNewUserButton').click(function () {
            _createOrEditModal.open();
        });

        var getSortingFromDatatable = function () {
            if (dataTable.ajax.params().order.length > 0) {
                var columnIndex = dataTable.ajax.params().order[0].column;
                var dir = dataTable.ajax.params().order[0].dir;
                var columnName = dataTable.ajax.params().columns[columnIndex].data;

                return columnName + ' ' + dir;
            } else {
                return '';
            }
        };

        $('#ExportUsersToExcelButton').click(function (e) {
            e.preventDefault();
            _userService
                .getUsersToExcel({
                    filter: $('#UsersTableFilter').val(),
                    permissions: _selectedPermissionNames,
                    role: $("#RoleSelectionCombo").val(),
                    onlyLockedUsers: $("#UsersTable_OnlyLockedUsers").is(':checked'),
                    sorting: getSortingFromDatatable()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        $('#GetUsersButton, #RefreshUserListButton').click(function (e) {
            e.preventDefault();
            getUsers();
        });

        $('#UsersTableFilter').on('keydown', function (e) {
            if (e.keyCode !== 13) {
                return;
            }

            e.preventDefault();
            getUsers();
        });

        abp.event.on('app.createOrEditUserModalSaved', function () {
            getUsers();
        });

        $('#UsersTableFilter').focus();

        $('#ImportUsersFromExcelButton').fileupload({
            url: abp.appPath + 'Users/ImportFromExcel',
            dataType: 'json',
            maxFileSize: 1048576 * 100,
            dropZone: $('#UsersTable'),
            done: function (e, response) {
                var jsonResult = response.result;
                if (jsonResult.success) {
                    abp.notify.info(app.localize('ImportUsersProcessStart'));
                } else {
                    abp.notify.warn(app.localize('ImportUsersUploadFailed'));
                }
            }
        }).prop('disabled', !$.support.fileInput)
            .parent().addClass($.support.fileInput ? undefined : 'disabled');

        $("#FilterByPermissionsButton").click(function () {
            _$permissionFilterModal.open({ grantedPermissionNames: _selectedPermissionNames });
        });
    });
})();