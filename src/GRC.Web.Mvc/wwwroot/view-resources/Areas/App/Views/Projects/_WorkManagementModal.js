var _projectsService = abp.services.app.projects;

(function ($) {
    app.modals.WorkManagementModal = function () {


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
                profileId = '<span class="mr-3"><i class="fas fa-parking mr-1"></i> ' + state.text + '</span>'

            }
            else if (state.id == 3) {
                profileId = '<span class="mr-3"><i class="fas fa-folder mr-1"></i> ' + state.text + '</span>'

            }
            

            var $state = $(
                profileId
            );
            return $state;

        }

        function renderBoardDropdown() {
            return ("<div class='kanban-title-content'>" +
                "<div class='drodown'>" +
                " <a href='#' class='btn rounded-circle btn-icon waves-effect waves-themed' data-toggle='dropdown' aria-expanded='false'><em class='icon ni ni-more-h'></em></a>" +
                "<div class='dropdown-menu dropdown-sm'>" +
                "<a class='dropdown-item' href='javascript:void(0)'><i class='fas fa-edit mr-1'></i>Edit Board</a>" +
                "<a class='dropdown-item' href='javascript:void(0)'><i class='fas fa-plus mr-1'></i>Add Task</a>" +
                "<a class='dropdown-item' href='javascript:void(0)'><i class='fas fa-trash mr-1'></i>Delete</a>" +
                "</div>" +

                "  </div>" +
                " </div>" +
                " </div>"

            );
        }

        // Render item dropdown
        function renderDropdown() {
            return (
                "<div class='dropdown item-dropdown px-1'>" +
                feather.icons['more-vertical'].toSvg({
                    class: 'dropdown-toggle cursor-pointer me-0 font-medium-1',
                    id: 'item-dropdown',
                    ' data-bs-toggle': 'dropdown',
                    'aria-haspopup': 'true',
                    'aria-expanded': 'false'
                }) +
                "<div class='dropdown-menu dropdown-menu-end' aria-labelledby='item-dropdown'>" +
                "<a class='dropdown-item' href='#'>Copy task link</a>" +
                "<a class='dropdown-item' href='#'>Duplicate task</a>" +
                "<a class='dropdown-item delete-task' href='#'>Delete</a>" +
                '</div>' +
                '</div>'
            );
        }
        // Render header
        function renderHeader(color, text) {
            return (
                "<div class='d-flex justify-content-between flex-wrap align-items-center mb-1'>" +
                "<div class='item-badges'> " +
                "<div class='badge rounded-pill badge-light-" +
                color +
                "'> " +
                text +
                '</div>' +
                '</div>' +
                renderDropdown() +
                '</div>'
            );
        }

        // Render avatar
        function renderAvatar(images, pullUp, margin, members, size) {
            var $transition = pullUp ? ' pull-up' : '',
                member = members !== undefined ? members.split(',') : '';

            return images !== undefined
                ? images
                    .split(',')
                    .map(function (img, index, arr) {
                        var $margin = margin !== undefined && index !== arr.length - 1 ? ' me-' + margin + '' : '';

                        return (
                            "<li class='avatar kanban-item-avatar" +
                            ' ' +
                            $transition +
                            ' ' +
                            $margin +
                            "'" +
                            "data-bs-toggle='tooltip' data-bs-placement='top'" +
                            "title='" +
                            member[index] +
                            "'" +
                            '>' +
                            "<img src='" +
                            assetPath +
                            'images/portrait/small/' +
                            img +
                            "' alt='Avatar' height='" +
                            size +
                            "'>" +
                            '</li>'
                        );
                    })
                    .join(' ')
                : '';
        }

        // Render footer
        function renderFooter(attachments, comments, assigned, members) {
            return (
                "<div class='d-flex justify-content-between align-items-center flex-wrap mt-1'>" +
                "<div> <span class='align-middle me-50'>" +
                feather.icons['paperclip'].toSvg({ class: 'font-medium-1 align-middle me-25' }) +
                "<span class='attachments align-middle'>" +
                attachments +
                '</span>' +
                "</span> <span class='align-middle'>" +
                feather.icons['message-square'].toSvg({ class: 'font-medium-1 align-middle me-25' }) +
                '<span>' +
                comments +
                '</span>' +
                '</span></div>' +
                "<ul class='avatar-group mb-0'>" +
                renderAvatar(assigned, true, 0, members, 28) +
                '</ul>' +
                '</div>'
            );

          
        }
        var _createModal = new app.RightModalManager({
            viewUrl: abp.appPath + "App/Projecta/GetProjectActivityModel",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/Project/_ProjectActivityModel.js",
            modalClass: "CreateOrEditProjectActivityModal"
        });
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

                if (target == "#js_pill_border_icon-14") {
                    _modalManager.setBusy(true);

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/GanttView',
                        dataType: "html",
                        data: { id: $("#Pid").val()},
                        async: false,
                        success: function (data) {
                            _modalManager.setBusy(false);

                            $("#GanttView").html("");
                            $("#GanttView").html(data);
                         

                        },
                        error: function (data) {
                            _modalManager.setBusy(false);

                        },
                    });


                }
                if (target == "#js_pill_border_icon-15") {
                    _modalManager.setBusy(true);

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/SpaceTableView',
                        dataType: "html",
                        data: { id: $("#Pid").val(), action:1 },
                        async: false,
                        success: function (data) {
                            //debugger
                            _modalManager.setBusy(false);

                            $("#spaceTable").html("");
                            $("#spaceTable").html(data);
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
                            $(".tblData").click(function () {

                                _editModal.open({ id: this.id, type: 0 });

                            })

                            
                        },
                        error: function (data) {

                        },
                    });


                }
                if (target == "#js_pill_border_icon-16") {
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
                          


                        },
                        error: function (data) {

                        },
                    });


                }

                if (target == "#js_pill_border_icon-11") {
                    _modalManager.setBusy(true);

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/SpaceTableView',
                        dataType: "html",
                        data: { id: $("#Pid").val(), action: 2 },
                        async: true,
                        success: function (data) {
                            _modalManager.setBusy(false);
                            debugger

                            $("#spaceList").html("");
                            $("#spaceList").html(data);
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

                if (target == "#js_pill_border_icon-12") {
                    var Kdata,
                        kanbanWrapper = $('.nk-kanban'),
                        addNewForm = $('.add-new-board'),
                        addNewInput = $('.add-new-board-input');
                    kanbanEl = document.querySelector('.nk-kanban');
                    _modalManager.setBusy(true);

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/GetBoard',
                        dataType: "json",
                        traditional: true,
                        async: false,
                        // contentType: "application/json; charset=utf-8",
                        data: { Id: $("#Pid").val()},
                        success: function (data) {
                            _modalManager.setBusy(false);
                            $("#Board").html("")

                       
                            Kdata = JSON.parse(data.result);

                        

                        },
                        error: function (data) {
                            abp.ui.clearBusy();

                        },
                    });

                    var kanban = new jKanban({
                        element: '.nk-kanban',
                        gutter: '0',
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
                        click: function (el) {
                            var el = $(el);
                            var flag = false;
                            var title = el.attr('data-eid') ? el.find('.kanban-text').text() : el.text(),
                                date = el.attr('data-due-date'),
                                dateObj = new Date(),
                                year = dateObj.getFullYear(),
                                dateToUse = date
                                    ? date + ', ' + year
                                    : dateObj.getDate() +
                                    ' ' +
                                    dateObj.toLocaleString('en', {
                                        month: 'long'
                                    }) +
                                    ', ' +
                                    year,
                                label = el.attr('data-badge-text'),
                                avatars = el.attr('data-assigned');

                            if (el.find('.kanban-item-avatar').length) {
                                el.find('.kanban-item-avatar').on('click', function (e) {
                                    e.stopPropagation();
                                });
                            }
                            $(document).on('click', '.item-dropdown', function (e) {
                                flag = true
                            })
                            setTimeout(function () {
                                if (flag === false) {
                                    sidebar.modal('show');
                                }
                            }, 50)
                            sidebar.find('.update-item-form').on('submit', function (e) {
                                e.preventDefault();
                            });
                            sidebar.find('#title').val(title);
                            sidebar.find(datePicker).next('.form-control').val(dateToUse);
                            sidebar.find(select2).val(label).trigger('change');
                            sidebar.find('.assigned').empty();
                            sidebar
                                .find('.assigned')
                                .append(
                                    renderAvatar(avatars, false, '50', el.attr('data-members'), 32) +
                                    "<li class='avatar avatar-add-member ms-50'>" +
                                    "<span class='avatar-content'>" +
                                    feather.icons['plus'].toSvg({ class: 'avatar-icon' }) +
                                    '</li>'
                                );
                        },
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
                                var currentBoard = $(".kanban-board[data-id='" + boardId + "']");
                                kanban.addElement(boardId, {
                                    title: "<span class='kanban-text'>" + e.target[0].value + '</span>',
                                    id: boardId + '-' + currentBoard.find('.kanban-item').length + 1
                                });

                              //  currentBoard.find('.kanban-item:last-child .kanban-text').before(renderDropdown());
                                addNew.remove();
                            });
                            $(document).on('click', '.cancel-add-item', function () {
                                $(this).closest(addNew).toggle();
                            });
                        },
                      
                        dragEl: function (el, source) {
                            //  when an item is dragging
                            document.addEventListener('mousemove', isDragging);

                            var data = parseInt(el.getAttribute('data-userid'))
                            if (data != abp.session.userId)
                                kanban.drake.cancel(true);
                            return;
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

                    });
                   
                    if (kanbanWrapper.length) {
                        new PerfectScrollbar(kanbanWrapper[0]);
                    }

                    //// Render add new inline with boards
                    $('.kanban-container').append(addNewForm);

                    //// Change add item button to flat button
                    $.each($('.kanban-title-button'), function () {
                        $(this).removeClass().addClass('kanban-title-button btn btn-flat-secondary btn-sm ms-50');
                        Waves.init();
                        Waves.attach("[class*='btn-flat-']");
                    });

                    //// Makes kanban title editable
                    $(document).on('mouseenter', '.title', function () {
                        $(this).attr('contenteditable', 'true');
                    });

                    //// Appends delete icon with title
                    //$.each($('.kanban-board-header'), function () {
                    //    $(this).append(renderBoardDropdown());
                    //});

                    //// Deletes Board
                    //$(document).on('click', '.delete-board', function () {
                    //    var id = $(this).closest('.kanban-board').data('id');
                    //    kanban.removeBoard(id);
                    //});

                    //// Delete task
                    //$(document).on('click', '.dropdown-item.delete-task', function () {
                    //    openSidebar = true;
                    //    var id = $(this).closest('.kanban-item').data('eid');
                    //    kanban.removeElement(id);
                    //});

                    //// Open/Cancel add new input
                    $('.add-new-btn, .cancel-add-new').on('click', function () {
                        addNewInput.toggle();
                    });

                    //// Add new board
                    addNewForm.on('submit', function (e) {
                        e.preventDefault();
                        var $this = $(this),
                            value = $this.find('.form-control').val(),
                            id = value.replace(/\s+/g, '-').toLowerCase();
                        kanban.addBoards([
                            {
                                id: id,
                                title: value
                            }
                        ]);
                    //    // Adds delete board option to new board & updates data-order
                          $('.kanban-board:last-child').find('.kanban-board-header').append(renderBoardDropdown());

                    //    // Remove current append new add new form
                        addNewInput.val('').css('display', 'none');
                        $('.kanban-container').append(addNewForm);

                    //    // Update class & init waves
                    //    $.each($('.kanban-title-button'), function () {
                    //        $(this).removeClass().addClass('kanban-title-button btn btn-flat-secondary btn-sm ms-50');
                    //        Waves.init();
                    //        Waves.attach("[class*='btn-flat-']");
                    //    });
                     });

                    //// Render custom items
                    //$.each($('.kanban-item'), function () {
                    //    var $this = $(this),
                    //        $text = "<span class='kanban-text'>" + $this.text() + '</span>';
                    //    if ($this.attr('data-badge') !== undefined && $this.attr('data-badge-text') !== undefined) {
                    //        $this.html(renderHeader($this.attr('data-badge'), $this.attr('data-badge-text')) + $text);
                    //    }
                    //    if (
                    //        $this.attr('data-comments') !== undefined ||
                    //        $this.attr('data-due-date') !== undefined ||
                    //        $this.attr('data-assigned') !== undefined
                    //    ) {
                    //        $this.append(
                    //            renderFooter(
                    //                $this.attr('data-attachments'),
                    //                $this.attr('data-comments'),
                    //                $this.attr('data-assigned'),
                    //                $this.attr('data-members')
                    //            )
                    //        );
                    //    }
                    //    if ($this.attr('data-image') !== undefined) {
                    //        $this.html(
                    //            renderHeader($this.attr('data-badge'), $this.attr('data-badge-text')) +
                    //            "<img class='img-fluid rounded mb-50' src='" +
                    //            assetPath +
                    //            'images/slider/' +
                    //            $this.attr('data-image') +
                    //            "' height='32'/>" +
                    //            $text +
                    //            renderFooter(
                    //                $this.attr('data-due-date'),
                    //                $this.attr('data-comments'),
                    //                $this.attr('data-assigned'),
                    //                $this.attr('data-members')
                    //            )
                    //        );
                    //    }
                    //    $this.on('mouseenter', function () {
                    //        $this.find('.item-dropdown, .item-dropdown .dropdown-menu.show').removeClass('show');
                    //    });
                    //});

                    //if (updateItemSidebar.length) {
                    //    updateItemSidebar.on('hidden.bs.modal', function () {
                    //        updateItemSidebar.find('.file-attachments').val('');
                    //    });
                    //}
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


          
           

          
           

           
        };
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


        //////////////////////////////// Start side panel ////////////////////////////////////////////////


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
                    if (ouInTree!=null)
                    $("#Pid").val(ouInTree.id)
                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Projects/SpaceTableView',
                        dataType: "html",
                        data: { id: $("#Pid").val(), action: 2 },
                        async: false,
                        success: function (data) {
                            debugger

                            _modalManager.setBusy(false);
                            var id = $(".workMng").find("a.nav-link.active").attr("href")
                            if (id != "#js_pill_border_icon-11") {
                                $(".workMng").find("a.nav-link.active").removeClass("active")
                                $(id).removeClass("active show")
                                var active=$(".workMng").find("a.nav-link").attr("id")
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
                                    debugger;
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
                                _disabled: node.original.type == 2 ? true : node.original.type == 5 ? true : false,

                                icon: 'fas fa-parking',
                                action: function () {
                                    workManagementTree.addUnit(node.id, 2);
                                }
                             
                            },
                            "Project Phase / Sub Project": {
                                "seperator_before": false,
                                "seperator_after": false,
                                "label": app.localize('SubProject'),
                                _disabled: node.parent == "#" ? true :  node.original.type == 3 ? true : false,
                                icon: 'fas fa-caret-square-right',
                                action: function () {
                                    workManagementTree.addUnit(node.id, 5);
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
                           

                            _editModal.open({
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
                                icon: newOu.parentId == 0 ? " " : newOu.type == 2 ? "fas fa-parking text-success" : newOu.type == 3 ? "fas fa-folder text-warning" :"fas fa-caret-square-right text-danger", displayName: newOu.Name,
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
                                _modalManager.setBusy(false);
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
                        app.htmlUtils.htmlEncodeText(itemClass) +
                        //  ' <i class="fa fa-caret-down text-muted"></i> ' +
                        ' <span style="font-size: .82em; opacity: .5;">' +
                        '</span></span>'
                
            },


            getTreeDataFromServer: function (callback) {
                _projectsService.getProjects({ id: $("#Pid").val() }).done(function (result) {
                    if (result.items.length == 1) {
                        var treeData = 0;
                      
                    }
                    else {
                         treeData = _.map(result.items, function (item) {
                            return {
                                id: item.id,
                                parent: item.parentId ? item.parentId : '#',
                                code: item.code,
                                type:item.type,
                                icon: item.parentId == null ? " " : item.type == 2 ? "fas fa-parking text-success" : item.type == 3 ? "fas fa-folder text-warning" :"fas fa-caret-square-right text-danger" ,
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


        /////////////////////////////////////////  End side panel  /////////////////////////////////////////////////////////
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




function actionComplete(args) {
    debugger
    //To update on indent,outdent,taskbar editing and predecessor drawn action
    if (args.requestType == "indent" || args.requestType == "outdent" || args.requestType == "recordUpdate" || (args.requestType === 'save' && args.modifiedRecords) || args.requestType == "drawConnectorLine") {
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
        //$.ajax({
        //    type: "POST",
        //    url: '/Gantt/Add',
        //    data: data,
        //    dataType: "json",
        //});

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


