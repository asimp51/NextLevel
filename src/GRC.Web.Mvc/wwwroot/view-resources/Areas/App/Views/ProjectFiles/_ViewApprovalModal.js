(function ($) {
    app.modals.ViewApprovalModal = function () {

        var _projectFilesService = abp.services.app.projectFiles;
        var _projectFileWorkflowsService = abp.services.app.projectFileWorkflows;
        var _remindersService = abp.services.app.reminders;

        var _modalManager;
        var _$projectFileInformationForm = null;

		      
        var _transferFileModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/TransferFile',
            modalClass: 'TransferFileModal'
        });
        

        var modalId;
        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            modalId = _modalManager.getModalId();
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });

            modal.find("input[name='moveAfter']").on('change', function (event, state) {
                debugger;
                if (event.target.checked) {
                    $("#ProjectFile_MoveAfter").val(true);

                    $("#ProjectFile_MoveAfterId").show();
                }
                else {
                    $("#ProjectFile_MoveAfter").val(true);

                    $("#ProjectFile_MoveAfterId").hide();

                }


            });
            debugger;
            //modal.find("#ProjectFiles_Tags").select2({
            //    tags: [],
            //    tokenSeparators: [',', ' ']
            //});
             modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });




            modal.find('#kt_repeater_1').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },
          //      isFirstItemUndeletable: true,
                show: function () {
                    $(this).slideDown();
                    //   var repeaterItems = $("div[data-repeater-item] > div.col-md-11");
                    $(this).find(".appId").attr("id", "")
                    $(this).find(".aprrover").attr("id", "ApproverId" + modal.find('.aprrover').length)
                    /*var cnt = modal.find('.aprrover').length;*/
                    debugger;
                    //modal.find('.aprrover').each(function (index) {
                    //    debugger
                    //    //var instance = this.ej2_instances.length;
                    //    //var instance1 = ej.base.getComponent(this, 'ej.dropdowns.DropDownTree');

                    //    //console.log(instance);
                    //    //var instance = $(this).data('ej2_instances') && $(this).data('ej2_instances')[0];
                    //  //  if (cnt ==1) {

                    //    initializeDropDownTree($(this).find(".aprrover").attr("id").val());

                    // //   }
                    // //   cnt = cnt - 1;
                    //});  
                    initializeDropDownTree(document.getElementById($(this).find(".aprrover").attr("id")));

                 //  initializeDropDownTree($(this).find('.aprrover')[0]);
                    //modal.find('.aprrover').each(function (index) {
                    //    $(this).removeAttr('id');
                    //    if ($(this).attr("type") != "hidden") {
                    //        $(this).select2({
                    //            placeholder: "select user",
                    //            allowClear: true,
                    //            dropdownParent: $('#' + modalId),
                    //            templateResult: formatState,
                    //            templateSelection: formatState
                    //        });
                    //    }


                    //});
                    //$(this).find('.select2').removeClass('select2-hidden-accessible');
                    //$(this).find('.select2-container').remove();
                    //var name = $(this).find('select')[0].name;
                    //$("select[name='" + name + "']").select2({
                    //    placeholder: "select user",
                    //    allowClear: true,
                    //    dropdownParent: $('#' + modalId),
                    //    templateResult: formatState,
                    //    templateSelection: formatState
                    //});


                },

                hide: function (deleteElement) {
                    var params = [this];
                    debugger
                    var id = $(this).find(".appId")[0].id;
                    
                    if(id != "") {

                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    _projectFileWorkflowsService.delete({
                                        id: id
                                    }).done(function (response) {
                                        if (response) {
                                            $(this).slideUp(deleteElement);
                                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                                            abp.event.trigger('app.createOrEditDocumentManagementModalSaved');

                                        }
                                        else
                                            abp.notify.success(app.localize('Youcannotdelete'));

                                    });
                                }
                            }
                        );
                    }
                    else {

                        $(this).slideUp(deleteElement);

                    }
                },
                ready: function (setIndexes) {

                    //modal.find('.aprrover').each(function (index) {
                    //    debugger;
                    //    initializeDropDownTree(this);
                    //});  
                    debugger;
                    initializeDropDownTree(modal.find('.aprrover')[0]);
                    //modal.find('.aprrover').each(function (index) {
                    //    $(this).removeAttr('id');
                    //    if ($(this).attr("type") != "hidden") {
                    //        $(this).select2({
                    //            placeholder: "select user",
                    //            allowClear: true,
                    //            dropdownParent: $('#' + modalId),
                    //            templateResult: formatState,
                    //            templateSelection: formatState
                    //        });
                    //    }

                    //});
                }
            });
            _$projectFileInformationForm = _modalManager.getModal().find('form[name=ProjectFileInformationsForm]');
            _$projectFileInformationForm.validate();
            debugger;
        //    $("span[id=MyApprovalMenu]").after('<span class="dl-ref bg-primary-500 hidden-nav-function-minify hidden-nav-function-top">7,500+</span>');
            

        };
        //function conditionalTemplate(data) {

        //    debugger
        //    if (data.UserId != null) {
        //        return `
        //                    <div>
        //                        <img class='profile-image-sm eimage' src='/Profile/GetProfilePictureByUser?userId=${data.UserId}' alt='${data.Fullname}'/>
        //                        <div>
        //                            <div class='ename'>${data.Fullname}</div>
        //                            <div class='ejob'>${data.DesignationTitle}</div>
        //                        </div>
        //                    </div>
        //                `;
        //    }
        //    else if (data.ParentId != null) {
        //        return `
        //                            <div>
        //                                        <img class='profile-image-sm eimage' src='https://cdn-icons-png.flaticon.com/512/1204/1204098.png' alt='${data.Fullname}'/>
        //                                    <div>
        //                                    <div class='ename'>${data.Fullname}</div>
        //                                </div>
        //                            </div>
        //                        `;
        //    }
        //    else {
        //        return `
        //                        <div>
        //                                    <img class='profile-image-sm eimage' src='https://cdn-icons-png.flaticon.com/512/1570/1570970.png' alt='${data.Fullname}'/>
        //                                <div>
        //                                <div class='ename'>${data.Fullname}</div>
        //                            </div>
        //                        </div>
        //                    `;
        //    }


        //}
         function initializeDropDownTree(element) {
             debugger
             console.log('Initializing DropDownTree for element:', element);
             console.log('Data source:', dataSource);  
             var dropDownTreeObj = new ej.dropdowns.DropDownTree({
                // showCheckBox: true,
                 width: '100%',
                 popupHeight: '350px',
                 allowFiltering: true,
                 cssClass: 'ddt-template',
                 placeholder: 'Select an employee',
                 headerTemplate: '<div class="head">Employee List</div>',
                 itemTemplate: '${conditionalTemplate(data) }',
                 valueTemplate: '${valueTemplate(data) }',
                 fields: {
                     dataSource: dataSource, // Replace with your data source
                     value: 'id',
                     parentValue: 'parentId',
                     text: 'fullname',
                     hasChildren: 'hasTeam',
                     expanded: 'expanded',
                     selectable: 'selectable'
                 },
                 //created: function () {
                 //    // Use the create event to dynamically set the item template  
                 //    this.itemTemplate = function (data) {
                 //        if (data.UserId != null) {
                 //            return `
                 //           <div>
                 //               <img class='profile-image-sm eimage' src='/Profile/GetProfilePictureByUser?userId=${data.UserId}' alt='${data.Fullname}'/>
                 //               <div>
                 //                   <div class='ename'>${data.Fullname}</div>
                 //                   <div class='ejob'>${data.DesignationTitle}</div>
                 //               </div>
                 //           </div>
                 //       `;
                 //        }
                 //        else if (data.ParentId != null) {
                 //            return `
                 //                   <div>
                 //                               <img class='profile-image-sm eimage' src='https://cdn-icons-png.flaticon.com/512/1204/1204098.png' alt='${data.Fullname}'/>
                 //                           <div>
                 //                           <div class='ename'>${data.Fullname}</div>
                 //                       </div>
                 //                   </div>
                 //               `;
                 //        }
                 //        else {
                 //            return `
                 //               <div>
                 //                           <img class='profile-image-sm eimage' src='https://cdn-icons-png.flaticon.com/512/1570/1570970.png' alt='${data.Fullname}'/>
                 //                       <div>
                 //                       <div class='ename'>${data.Fullname}</div>
                 //                   </div>
                 //               </div>
                 //           `;
                 //        }

                 //    };
                 //}  
             });
             debugger
             dropDownTreeObj.appendTo(element);
            
            }
       

        //$('.aprrover').each(function () {
        //    debugger;
        //    initializeDropDownTree(this);
        //});  
      

        function deleteProjectFileWorkflow(projectFileWorkflow) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectFileWorkflowsService.delete({
                            id: projectFileWorkflow
                        }).done(function () {
                            _modalManager.close();

                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                            abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: $("#id").val() });
                            abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
                            abp.event.trigger('app.createOrEditProjectFileModal', { Id: $("#id").val() });

                        //    _createOrEditModal1.open({ id: $("#id").val() });


                        });
                    }
                }
            );
        }

        //var _createOrEditModal11 = new app.ModalManager({
        //    viewUrl: abp.appPath + 'App/ProjectFiles/CreateOrEditModal',
        //    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js',
        //    modalClass: 'CreateOrEditProjectFileModal'
        //});
        $(document).on("click", ".appId", function (event) {
            event.stopImmediatePropagation()
            deleteProjectFileWorkflow(this.id)


        });


        $('#OpenProjectLookupTableButton').click(function () {
            debugger;
            var projectFile = _$projectFileInformationForm.serializeFormToObject();

            _transferFileModal.open({ id: projectFile.projectId, Type: projectFile.type }, function (data) {
                debugger
                _$projectFileInformationForm.find('input[name=MoveAfterName]').val(data.displayName);
                _$projectFileInformationForm.find('input[name=MoveAfterId]').val(data.id);
            });
        });
        $(document).on("click", ".subfolderP", function (event) {
            event.stopImmediatePropagation()
            debugger;
            abp.ui.setBusy("#Movesubfolder");

            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Projects/TransferFileSub",
                datatype: 'html',
                async: false,
                data: { id: this.id, Type: 2 ,direction :1 },
                success: function (response) {
                    abp.ui.clearBusy("#Movesubfolder");
                    debugger
                    if (response.trim().length !== 0) {
                        $(".Movesubfolder").html("")
                        $(".Movesubfolder").html(response)
                    }
                    else {
                        abp.notify.info(app.localize('FurtherDataNotExist'));

                    }
                }
            });

        });
        $(document).on("click", ".subfolderN", function (event) {
            event.stopImmediatePropagation()
            abp.ui.setBusy("#Movesubfolder");

            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Projects/TransferFileSub",
                datatype: 'html',
                async: false,
                data: { id: this.id, Type: 2, direction: 0},
                success: function (response) {
                    abp.ui.clearBusy("#Movesubfolder");
                    debugger;
                    if (response.trim().length !== 0) {
                        $(".Movesubfolder").html("")
                        $(".Movesubfolder").html(response)
                    }
                    else {
                        abp.notify.info(app.localize('FurtherDataNotExist'));

                    }
                }
            });

        });

        $('.cancel-button').on('click', function () {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectFilesService.deleteWorkflow({
                            id: $("#id").val()
                        }).done(function (result) {
                            if (result) {
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: $("#id").val() });
                                abp.event.trigger('app.createOrEditDocumentManagementModalSaved');

                                _modalManager.close();
                            }
                            else
                                abp.notify.success(app.localize('Youcannotcancel'));

                        });
                    }
                }
            );

        });

        $('.Review-button').on('click', function () {
           
            _projectFilesService.review({
                id: this.id
                        }).done(function (result) {
                                abp.notify.success(app.localize('RequestIsSent'));
                               abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: $("#id").val() });
                             //   abp.event.trigger('app.createOrEditDocumentManagementModalSaved');

                           
                        });
               
        });

        $(document).on('change', 'input:radio[name="moveAfterradioId"]', function (e) {
            debugger;
            $("#MoveAfterId").val(this.value)
            $("#MoveAfterName").val(this.id)

            _transferFileModal.close();


        });
        $('#ProjectTable tbody').on('click', '[id*=selectbtn]', function () {
            var data = dataTable.row($(this).parents('tr')).data();
            _modalManager.setResult(data);
            _modalManager.close();
        });
        $(document).on("click", '#ClearProjectNameButton', function () {
            debugger;
            $("#MoveAfterId").val("");
            $("#MoveAfterName").val("");
        });
        
       

        this.save = function () {
            if (!_$projectFileInformationForm.valid()) {
                return;
            }
            debugger;


            var projectFile = _$projectFileInformationForm.serializeFormToObject();
            var Approvers = [];
            var elements = document.getElementsByClassName('aprrover');

            // Initialize an array to hold the DropDownTree instances  

            // Iterate through the elements and get each DropDownTree instance  
            for (var i = 0; i < elements.length; i++) {
                var instance = ej.base.getComponent(elements[i], 'dropdowntree');
                var selectedItem = instance.value[0].split("-"); 
                Approvers.push(selectedItem[1]);
            }  
          //  var dropDownTreeInstance = ej.base.getComponent(document.getElementsByClassName('aprrover'), 'dropdowntree');

            //$(".aprrover").each(function () {
            //    debugger;

            //});
            //$.each(projectFile.Repeated, function (i, val) {

            //    console.log(val.Approvees);
            //    Approvers.push(val.Approvees);
            //});

            projectFile.Approvers = Approvers
            if (Approvers.length > 0 || projectFile.isApproved== "true") {
                abp.ui.setBusy("#" + modalId);

                _projectFilesService.update(
                    projectFile
                ).done(function () {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    $(".approval").text(app.localize('ViewApprovalWorkflow'))
                    $("#start").hide()
                    $("#startAndcancel").show()
                    debugger;

                    var href = document.location.href;
                    var lastPathSegment = href.substr(href.lastIndexOf('/') + 1);
                    if (lastPathSegment == "DocumentManagements" || lastPathSegment == "DocumentManagements#") {
                        abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
                        abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: $("#id").val() });

                    }
                    else
                        abp.event.trigger('app.OpenWorkflow', { isClose: true });
                    _modalManager.close();

                }).always(function () {
                    abp.ui.clearBusy("#" + modalId);
                    _modalManager.close();

                });
            }
            else {
                abp.notify.warn("Select the atleast one approver");

            }
        };


        var _uploadFiles = new app.ModalManager({
            viewUrl: abp.appPath + "App/Projects/UploadFiles",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/Projects/FileExplorer.js",
            modalClass: "UploadFileModal"
        });
        var _uploadFile = new app.ModalManager({
            viewUrl: abp.appPath + "App/DocumentManagements/UploadFile",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/DocumentManagements/SingleFileExplorer.js",
            modalClass: "UploadSingleFileModal"
        });
        var _retentionFile = new app.ModalManager({
            viewUrl: abp.appPath + "App/ProjectFiles/RetentionFile",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/Projects/Retention.js",
            modalClass: "RetentionFileModal"
        });

      
        var _transferFileModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/TransferFile',
            modalClass: 'TransferFileModal'
        });

       

        var _ProjectFileApprovalModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/ProjectFileApprovalModal',
            modalClass: 'ViewProjectFileModal'
        });


        // NOTE: The .approval click handler was removed to prevent double popup issues.
        // This handler was duplicating the functionality already present in _ViewProjectFileModal.js
        // which correctly uses .off().on() pattern to prevent handler accumulation.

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
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/ProjectFiles/RestoreProjectFile",
                datatype: 'html',
                async: true,
                data: { id: data.Id },
                success: function (response) {
                    $("#ProjectFileInformationsTab").html("")
                    $("#ProjectFileInformationsTab").html(response)
                    $('.date-picker').datetimepicker({
                        locale: abp.localization.currentLanguage.name,
                        format: 'L'
                    });

                    // Initialize tabs for the restore modal
                    initializeRestoreTabs();

                    // Initialize DataTable for version history if exists
                    initializeRestoreDataTable();

                    // Load reminders for the restore modal
                    var restoredProjectFileId = $('input[name="id"]').val();
                    if (restoredProjectFileId) {
                        loadRemindersRestore(restoredProjectFileId);
                    }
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
            abp.ui.setBusy();

            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/ProjectFiles/RestoreProjectFile",
                datatype: 'html',
                async: true,
                data: { id: this.id },
                success: function (response) {
                    abp.ui.clearBusy();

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

                    // Initialize tabs for the restore modal
                    initializeRestoreTabs();

                    // Initialize DataTable for version history if exists
                    initializeRestoreDataTable();

                    // Load reminders for the restore modal
                    var restoredProjectFileId = $('input[name="id"]').val();
                    if (restoredProjectFileId) {
                        loadRemindersRestore(restoredProjectFileId);
                    }
                }
            });

        });

        // Delete version handler - deletes a version (only non-parent versions can be deleted)
        $(document).on("click", ".delete", function (event) {
            event.preventDefault();
            event.stopImmediatePropagation();
            var fileId = this.id;

            abp.message.confirm(
                app.localize('DeleteVersionConfirmMessage', 'Are you sure you want to delete this version? This action cannot be undone.'),
                app.localize('DeleteVersion'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.ui.setBusy();

                        _projectFilesService.delete({ id: parseInt(fileId) })
                            .done(function () {
                                abp.ui.clearBusy();
                                abp.notify.success(app.localize('SuccessfullyDeleted'));

                                // Reload the current view to reflect the deletion
                                var currentProjectFileId = $('input[name="id"]').val();
                                if (currentProjectFileId) {
                                    // Trigger restore to reload the view with updated version list
                                    $.ajax({
                                        method: 'POST',
                                        url: abp.appPath + "App/ProjectFiles/RestoreProjectFile",
                                        datatype: 'html',
                                        async: true,
                                        data: { id: currentProjectFileId },
                                        success: function (response) {
                                            $("#ProjectFileInformationsTab").html(response);
                                            $("#ProjectFiles_Tags").select2({
                                                tags: true,
                                                tokenSeparators: [',', ' ']
                                            });
                                            $('.date-picker').datetimepicker({
                                                locale: abp.localization.currentLanguage.name,
                                                format: 'L'
                                            });
                                            initializeRestoreTabs();
                                            initializeRestoreDataTable();
                                            var restoredProjectFileId = $('input[name="id"]').val();
                                            if (restoredProjectFileId) {
                                                loadRemindersRestore(restoredProjectFileId);
                                            }
                                        }
                                    });
                                }
                            })
                            .fail(function (error) {
                                abp.ui.clearBusy();
                                abp.notify.error(app.localize('ErrorDeletingVersion', 'Error deleting version'));
                                console.error('Failed to delete version:', error);
                            });
                    }
                }
            );
        });

        // Initialize tabs for restore modal
        function initializeRestoreTabs() {
            $('.view-project-file-modal .pf-tab-btn').off('click').on('click', function() {
                var tabId = $(this).data('tab');

                // Update active states
                $(this).closest('.pf-tabs-header').find('.pf-tab-btn').removeClass('active');
                $(this).addClass('active');

                // Show/hide content
                $(this).closest('.pf-card').find('.pf-tab-content').removeClass('active');
                $('#' + tabId + '-tab').addClass('active');
            });
        }

        // Initialize DataTable for restore modal version history
        function initializeRestoreDataTable() {
            var table = $('#FileHistoryVersionRestore');
            if (table.length && !$.fn.DataTable.isDataTable(table)) {
                table.DataTable({
                    info: false,
                    order: [],
                    serverSide: false,
                    pageLength: 5,
                    lengthChange: false,
                    ordering: false,
                    searching: false,
                    language: {
                        emptyTable: '<div class="d-flex flex-column flex-center"><i class="fas fa-inbox fa-3x text-muted mb-3"></i><div class="text-muted">No versions found</div></div>'
                    }
                });
            }
        }

        // Load reminders for the restore modal
        function loadRemindersRestore(projectFileId) {
            if (!_remindersService) {
                $('#reminderRestore').html('<div class="empty-state"><i class="far fa-bell"></i><p>' + app.localize('NoRemindersFound') + '</p></div>');
                return;
            }
            // ModuleId 8 is for Document Management / ProjectFiles
            _remindersService.getRemindersByRecordId(parseInt(projectFileId), 8)
                .done(function (reminders) {
                    displayRemindersRestore(reminders);
                })
                .fail(function () {
                    $('#reminderRestore').html('<div class="empty-state"><i class="far fa-bell"></i><p>' + app.localize('NoRemindersFound') + '</p></div>');
                });
        }

        // Display reminders in the restore modal footer card
        function displayRemindersRestore(reminders) {
            if (!reminders || reminders.length === 0) {
                $('#reminderRestore').html('<div class="empty-state"><i class="far fa-bell"></i><p>' + app.localize('NoRemindersFound') + '</p></div>');
                return;
            }

            var html = '';
            reminders.forEach(function (reminder) {
                var reminderDate = moment(reminder.reminderDate).format('MMM DD, YYYY');
                var isPast = moment(reminder.reminderDate).isBefore(moment());
                var statusClass = isPast ? 'text-danger' : 'text-success';

                html += '<div class="reminder-item">';
                html += '<div>';
                html += '<i class="fas fa-bell ' + statusClass + ' mr-1"></i>';
                html += '<strong>' + reminderDate + '</strong><br/>';
                html += '<small class="text-muted">' + (reminder.message || '') + '</small>';
                html += '</div>';
                html += '<div>';
                html += '<a href="#" class="edit-reminder-restore action-link mr-1" data-reminder-id="' + reminder.id + '" title="' + app.localize('Edit') + '">';
                html += '<i class="fas fa-edit"></i></a>';
                html += '<a href="#" class="delete-reminder-restore action-link text-danger" data-reminder-id="' + reminder.id + '" title="' + app.localize('Delete') + '">';
                html += '<i class="fas fa-trash-alt"></i></a>';
                html += '</div>';
                html += '</div>';
            });

            $('#reminderRestore').html(html);

            // Bind edit/delete handlers for restore modal
            $('.edit-reminder-restore').off('click').on('click', function (e) {
                e.preventDefault();
                var reminderId = $(this).data('reminder-id');
                // Open reminder edit modal - you may need to implement this
                console.log('Edit reminder:', reminderId);
            });

            $('.delete-reminder-restore').off('click').on('click', function (e) {
                e.preventDefault();
                var reminderId = $(this).data('reminder-id');
                deleteReminderRestore(reminderId);
            });
        }

        // Delete reminder for restore modal
        function deleteReminderRestore(reminderId) {
            abp.message.confirm(
                app.localize('ReminderDeleteWarningMessage'),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _remindersService.delete({ id: reminderId })
                            .done(function () {
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                // Reload reminders
                                var projectFileId = $('input[name="id"]').val();
                                if (projectFileId) {
                                    loadRemindersRestore(projectFileId);
                                }
                            });
                    }
                }
            );
        }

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

    };
})(jQuery);