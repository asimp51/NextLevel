(function ($) {
    app.modals.WorkManagementModal = function () {

        var _projectsService = abp.services.app.projects;

        var _modalManager;
        var _$projectInformationForm = null;

		

        this.init = function (modalManager) {
            _modalManager = modalManager;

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

          
           

            //modal.find('#kt_tree').jstree({
            //    "core": {
            //        "themes": {
            //            "responsive": false
            //        },
            //        check_callback: function (operation, node, node_parent, node_position, more) {
            //            return true;
            //        }                },
               
            //    "types": {
                   
            //        "default": {
            //            "icon": "fas fa-folder"
            //        },
            //        "file": {
            //            "icon": "fas fa-clipboard-list"
            //        }
            //    },
            //    "plugins": [
            //        "contextmenu", "dnd","sort",
            //        "state", "types", "wholerow","node_customize"
            //    ],
            //    "contextmenu": {
            //        "items": function ($node) {
            //            var tree = $("#tree").jstree(true);
            //            return {
            //                "Create": {
            //                    "separator_before": false,
            //                    "separator_after": false,
            //                    "label": "Create",
            //                    "action": function (obj) {
            //                        $node = tree.create_node($node);
            //                        tree.edit($node);
            //                    }
            //                },
            //                "Rename": {
            //                    "separator_before": false,
            //                    "separator_after": false,
            //                    "label": "Rename",
            //                    "action": function (obj) {
            //                        tree.edit($node);
            //                    }
            //                },
            //                "Remove": {
            //                    "separator_before": false,
            //                    "separator_after": false,
            //                    "label": "Remove",
            //                    "action": function (obj) {
            //                        tree.delete_node($node);
            //                    }
            //                }
            //            };
            //        }
            //    }
            //});

           

           
        };
        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Projects/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectModal'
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
                    }

                }
            },

            contextMenu: function (node) {

                var items = {
                    addItem: {
                        label: app.localize('Additem'),
                        icon: 'la la-pencil',
                        //     _disabled: !_permissions.manageworkManagementTree,
                        action: false,
                        "submenu": {
                            "Task": {
                                "seperator_before": false,
                                "seperator_after": false,
                                "label": app.localize('Task'),
                                icon: 'fas fa-tasks',
                                //action: function (obj) {
                                //    $node = tree.create_node($node, { text: app.localize('Task'), type: 'file', icon: 'glyphicon glyphicon-file' });
                                //    tree.deselect_all();
                                //    tree.select_node($node);
                                //}
                            },
                            "Project": {
                                "seperator_before": false,
                                "seperator_after": false,
                                "label": app.localize('Project'),
                                icon: 'fas fa-clipboard-list',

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
                   //     _disabled: !_permissions.manageworkManagementTree,
                        action: function (data) {
                            var instance = $.jstree.reference(data.reference);
                           

                            _createOrEditModal.open({
                                id: node.id
                            },
                                function (updatedOu) {
                                    node.original.displayName = updatedOu.displayName;
                                    instance.rename_node(node, workManagementTree.generateTextOnTree(updatedOu));
                                });
                        }
                    },

                    addSubUnit: {
                        label: app.localize('AddSubUnit'),
                        icon: 'la la-plus',
                   //     _disabled: !_permissions.manageworkManagementTree,
                        action: function () {
                            workManagementTree.addUnit(node.id);
                        }
                    },

                   

                    'delete': {
                        label: app.localize("Delete"),
                        icon: 'la la-remove',
                     //   _disabled: !_permissions.manageworkManagementTree,
                        action: function (data) {
                            var instance = $.jstree.reference(data.reference);

                            abp.message.confirm(
                                app.localize('OrganizationUnitDeleteWarningMessage', node.original.displayName),
                                app.localize('AreYouSure'),
                                function (isConfirmed) {
                                    if (isConfirmed) {
                                        _projectsService.delete({
                                            id: node.id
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

            addUnit: function (parentId) {
                var instance = $.jstree.reference(workManagementTree.$tree);

                _createOrEditModal.open({
                    parentId: parentId,
                    type: 0
                }, function (newOu) {
                    instance.create_node(
                        parentId ? instance.get_node(parentId) : '#',
                        {
                            id: newOu.id,
                            parent: newOu.parentId ? newOu.parentId : '#',
                            code: newOu.code,
                            displayName: newOu.Name,
                            text: workManagementTree.generateTextOnTree(newOu),
                            state: {
                                opened: true
                            }
                        });

                    workManagementTree.refreshUnitCount();
                });
            },

            generateTextOnTree: function (ou) {
                debugger;
                var itemClass = ' ou-text-no-members';
                return '<span title="' + ou.code + '" class="ou-text text-dark' + itemClass + '" data-ou-id="' + ou.id + '">' +
                    app.htmlUtils.htmlEncodeText(ou.name) +
                  //  ' <i class="fa fa-caret-down text-muted"></i> ' +
                    ' <span style="font-size: .82em; opacity: .5;">' +
                   '</span></span>';
            },


            getTreeDataFromServer: function (callback) {
                _projectsService.getProjects({ id: $("#Pid").val() }).done(function (result) {
                    if (result.items.length == 1) {
                        debugger;
                        var treeData = 0;
                        //data = {
                        //    id: result.items[0].id,
                        //    parent: result.items[0].parentId ? result.items[0].parentId : '#',
                        //    icon:"",
                        //    code: result.items[0].code,
                        //    displayName: "Projects and folders",
                        //    text: '<span>Projects and folders</span><span id="${result.items[0].id}" class="fas fa-plus shadow-0 waves-effect waves-themed addPF"></span></a>',
                        //    state: {
                        //        opened: false,
                        //    },
                        //    li_attr: {icon :""} , 
                        //    a_attr: { text: "Projects and folders"}
                        //};
                        //treeData.push(data);
                        //data = {
                        //    id: 0,
                        //    parent: result.items[0].id,
                        //    icon:"",
                        //    code: result.items[0].code,
                        //    displayName: "There is nothing",
                        //    text: "<span>There is nothing</span>",
                        //    state: {
                        //        opened: false,
                        //        disabled: true

                        //    },
                        //    li_attr: { icon: "" },
                        //};
                        //treeData.push(data);

                    }
                    else {
                         treeData = _.map(result.items, function (item) {
                            return {
                                id: item.id,
                                parent: item.parentId ? item.parentId : '#',
                                code: item.code,
                                displayName: item.name,
                                text: workManagementTree.generateTextOnTree(item),
                                state: {
                                    opened: true
                                }
                            };
                        });

                    }
                    callback(treeData);

                });
            },

            init: function () {
                workManagementTree.getTreeDataFromServer(function (treeData) {

                    if (treeData == 0) {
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
                                  //  data: treeData,
                                    multiple: false,
                                    check_callback: function (operation, node, node_parent, node_position, more) {
                                        return true;
                                    }
                                },
                                types: {
                                    "default": {
                                        "icon": "fas fa-folder"
                                    },
                                    "file": {
                                        "icon": "fas fa-clipboard-list"
                                    }
                                },
                                contextmenu: {
                                    items: workManagementTree.contextMenu
                                },
                                plugins: [
                                    "contextmenu",
                                    "dnd",
                                    "sort",
                                    "state",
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
                    else
                    {
                        workManagementTree.setUnitCount(treeData.length);
                        debugger;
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
                                        "icon": "fas fa-folder"
                                    },
                                    "file": {
                                        "icon": "fas fa-clipboard-list"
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
                                    "sort",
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