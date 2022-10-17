(function ($) {
    app.modals.WorkManagementModal = function () {

        var _projectsService = abp.services.app.projects;

        var _modalManager;
        var _$projectInformationForm = null;

        function formatState2(state) {
            if (!state.id) {
                return state.text;
            }
            var profileId;
            if (state.id == 4) {
                profileId = '<span class="mr-3"><i class="fas fa-tasks mr-1"></i> ' + state.text + '</span>'

            }
            else if (state.id == 2) {
                profileId = '<span class="mr-3"><i class="fas fa-clipboard-list mr-1"></i> ' + state.text + '</span>'

            }
            else if (state.id == 3) {
                profileId = '<span class="mr-3"><i class="fas fa-folder mr-1"></i> ' + state.text + '</span>'

            }
            

            var $state = $(
                profileId
            );
            return $state;

        }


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

            $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
                var target = $(e.target).attr("href") // activated tab
                debugger;

                if (target == "#js_pill_border_icon-15") {
                    abp.ui.setBusy();

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/SpaceTableView',
                        dataType: "html",
                        data: { id: $("#Pid").val(), action:1 },
                        async: false,
                        success: function (data) {
                            //debugger
                            abp.ui.clearBusy();

                            $("#spaceTable").html("");
                            $("#spaceTable").html(data);
                            $("#example-advanced").treetable({ expandable: true, initialState: "expanded" });


                        },
                        error: function (data) {

                        },
                    });


                }

                if (target == "#js_pill_border_icon-11") {
                    abp.ui.setBusy();

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/SpaceTableView',
                        dataType: "html",
                        data: { id: $("#Pid").val(), action: 2 },
                        async: false,
                        success: function (data) {
                            //debugger
                            abp.ui.clearBusy();

                            $("#spaceList").html("");
                            $("#spaceList").html(data);
                            $("#type").select2({
                                templateResult: formatState2,
                                templateSelection: formatState2,
                                dropdownAutoWidth: true,
                                width: 'auto'
                            });

                        },
                        error: function (data) {

                        },
                    });


                }

                if (target == "#js_pill_border_icon-12") {
                    var Kdata;
                    debugger;
                    kanbanEl = document.querySelector('#Board');
                    abp.ui.setBusy();

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/GetBoard',
                        dataType: "json",
                        traditional: true,
                        async: false,
                        // contentType: "application/json; charset=utf-8",
                        data: { Id: $("#Pid").val()},
                        success: function (data) {
                            debugger;
                            abp.ui.clearBusy();
                            $("#kt_kanban_4").html("")

                       
                            debugger
                            Kdata = JSON.parse(data.result);

                        

                        },
                        error: function (data) {
                            abp.ui.clearBusy();

                        },
                    });

                    var kanban = new jKanban({
                        element: '#Board',
                        gutter: '0',
                        dragItems: true,                                         // if false, all items are not draggable
                        dragBoards: false,
                        addItemButton: false,
                        buttonContent: '+',
                        buttonClick: function (el, boardId) {
                            debugger;
                            console.log(el);
                            console.log(boardId);
                            // create a form to enter element
                            //  var formItem = document.createElement("form");
                            //formItem.setAttribute("class", "itemform");
                            //formItem.innerHTML =
                            //    '<div class="form-group"><textarea class="form-control" rows="2" autofocus></textarea></div><div class="form-group"><button type="submit" class="btn btn-primary btn-xs pull-right">Submit</button><button type="button" id="CancelBtn" class="btn btn-default btn-xs pull-right">Cancel</button></div>';
                            //kanban.addForm(boardId, formItem);
                            //formItem.addEventListener("submit", function (e) {
                            //    e.preventDefault();
                            //    var text = e.target[0].value;
                            //    kanban.addElement(boardId, {
                            //        title: text
                            //    });
                            //    formItem.parentNode.removeChild(formItem);
                            //});
                            //document.getElementById("CancelBtn").onclick = function () {
                            //    formItem.parentNode.removeChild(formItem);
                            //};
                        },
                        //click: function (el) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))
                        //    var data1 = parseInt(el.getAttribute('data-userid'))

                        //    if (data == abp.session.userId || data1 == abp.session.userId)
                        //        _createOrEditModal.open({ id: el.getAttribute('data-eid') });

                        //},
                        //context: function (el, event) {
                        //    // when an item is clicked
                        //    debugger;
                        //    var data = parseInt(el.getAttribute('data-creatorid'))

                        //    if (data == abp.session.userId)
                        //        deleteTodolist(el.getAttribute('data-eid'))

                        //},

                        dragEl: function (el, source) {
                            //  when an item is dragging
                            debugger;
                            document.addEventListener('mousemove', isDragging);

                            var data = parseInt(el.getAttribute('data-userid'))
                            if (data != abp.session.userId)
                                kanban.drake.cancel(true);
                            return;
                        },

                        dragendEl: function (el) {
                            debugger;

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
                            var id = el.getAttribute('data-eid');
                            if (targetId == "5") {
                                kanban.drake.cancel(true);
                            }
                            else if (data == abp.session.userId)
                                if (source === target) {
                                    kanban.drake.cancel(true);
                                }
                                else {
                                    _todolistsService.update({
                                        id: id,
                                        status: targetId
                                    }).done(function (data) {
                                        abp.notify.success(app.localize('SavedSuccessfully'));
                                        debugger;
                                        abp.event.trigger('app.UpdateTodoVC', { TaskId: id });
                                        abp.event.trigger('app.UpdateKanbanBoard');


                                    }).always(function () {
                                        abp.ui.clearBusy();
                                    });
                                }

                        },

                        dragBoard: function (el, source) {
                            // when a board is dragging
                        },

                        dragendBoard: function (el) {
                            // when a board stops dragging
                        },
                        boards: Kdata

                    });
                    //$('.kanban-drag').slimScroll({
                    //    position: 'right',
                    //    height: '500px',
                    //    railVisible: false,
                    //    alwaysVisible: true
                    //});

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
                            debugger;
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

            });


            $("#example-advanced").treetable({ expandable: true });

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
                debugger;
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
                                    workManagementTree.addUnit(node.id ,4);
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
                                icon: 'fas fa-clipboard-list',
                                action: function () {
                                    workManagementTree.addUnit(node.id, 2);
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
                                    workManagementTree.addUnit(node.id, 3);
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
                        _disabled: node.parent=="#" ? true : false,
                        action: function (data) {
                            var instance = $.jstree.reference(data.reference);
                           

                            _createOrEditModal.open({
                                id: node.id,
                                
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

            addUnit: function (parentId,type) {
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
                                icon: newOu.parentId == 0 ? " " : newOu.type == 2 ? "fas fa-clipboard-list" : "fas fa-folder", displayName: newOu.Name,
                                text: workManagementTree.generateTextOnTree(newOu),
                                state: {
                                    opened: true
                                }
                            });

                        workManagementTree.refreshUnitCount();
                    }
                });
            },

            generateTextOnTree: function (ou) {
                debugger;
                var itemClass = ou.parentId == 0 ? 'Projects and folders' : ou.name;
               
                    return '<span class="ou-text" data-ou-id="' + ou.id + '">' +
                        app.htmlUtils.htmlEncodeText(itemClass) +
                        //  ' <i class="fa fa-caret-down text-muted"></i> ' +
                        ' <span style="font-size: .82em; opacity: .5;">' +
                        '</span></span>'
                
            },


            getTreeDataFromServer: function (callback) {
                _projectsService.getProjects({ id: $("#Pid").val() }).done(function (result) {
                    if (result.items.length == 1) {
                        debugger;
                        var treeData = 0;
                      
                    }
                    else {
                         treeData = _.map(result.items, function (item) {
                            return {
                                id: item.id,
                                parent: item.parentId ? item.parentId : '#',
                                code: item.code,
                                type:item.type,
                                icon: item.parentId == 0 ? " " : item.type == 2 ? "fas fa-clipboard-list": "fas fa-folder" ,
                                displayName: item.name,
                                text: workManagementTree.generateTextOnTree(item),
                                state: {
                                    opened: true
                                },
                                li_attr: { icon: item.icon },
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
                            debugger;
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