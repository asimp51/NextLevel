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
                                    workManagementTree.addUnit(node.id.includes("j") ? node.a_attr.id : node.id, 4);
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
                                _disabled: node.parent == "#" ? true : node.original.type == 3 ? true : false,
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
                            {
                                text: app.localize('View'),
                                action: function (data) {
                                    window.location = "/App/DocumentManagements/CreateOrEditForMaster/" + data.record.documentManagement.id;
                                }
                            },
                            {
                                text: app.localize('ManagementOfChange'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = '/App/DocumentManagements/CreateOrEdit/?Id=' + data.record.documentManagement.id + '&IsMOC=true';
                                }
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
                                text: app.localize('Sendforcommunication'),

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
                    data: "documentManagement.documentCode",
                    name: "documentCode"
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
                        return moment(effectiveDate).format('L');
                    }
                },
                {
                    targets: 7,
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