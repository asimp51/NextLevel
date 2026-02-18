(function ($) {
    app.modals.CreateOrEditProjectFileModal = function () {

        var _projectFilesService = abp.services.app.projectFiles;
        var _projectFileWorkflowsService = abp.services.app.projectFileWorkflows;

        var _modalManager;
        var _$projectFileInformationForm = null;

        var _createOrEditModal1 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditProjectFileModal'
        });
        var _transferFileModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/TransferFile',
            modalClass: 'TransferFileModal'
        });

        var _customWorkflowBuilderModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectFiles/CustomWorkflowBuilderModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_CustomWorkflowBuilderModal.js',
            modalClass: 'CustomWorkflowBuilderModal'
        });

        // Custom workflow definition - needs to be at module scope to be accessible in save function
        var customWorkflowDefinition = null;

        // Function to generate detailed workflow preview
        function generateWorkflowPreview(definition) {
            if (!definition || !definition.stages || definition.stages.length === 0) {
                return '<p class="text-muted text-center">' + app.localize('NoWorkflowConfigured') + '</p>';
            }

            var workflowTypeNames = {
                1: 'Approval',
                2: 'Acknowledgement',
                3: 'Review',
                4: 'ESign',
                5: 'DocuSign',
                6: 'EID'
            };

            var previewHtml = '<div class="alert alert-success">';
            previewHtml += '<div class="mb-2"><strong>' + app.localize('WorkflowType') + ':</strong> ' +
                          app.localize(workflowTypeNames[definition.workflowType] || 'Approval') + '</div>';
            previewHtml += '<div class="workflow-diagram">';

            definition.stages.forEach(function (stage, index) {
                var executionMode = stage.isParallelStage ?
                    '<span class="badge1 badge-info ml-2">' + app.localize('Parallel') + '</span>' :
                    '<span class="badge1 badge-success ml-2">' + app.localize('Serial') + '</span>';

                previewHtml += '<div class="stage-preview mb-3 p-2 border rounded bg-light">';
                previewHtml += '<div class="font-weight-bold mb-2">';
                previewHtml += '<i class="fa fa-layer-group"></i> ' + stage.stageName + ' ' + executionMode;
                previewHtml += '</div>';

                if (stage.steps && stage.steps.length > 0) {
                    if (stage.isParallelStage) {
                        // Show parallel execution
                        previewHtml += '<div class="d-flex flex-wrap">';
                        stage.steps.forEach(function (step) {
                            previewHtml += '<div class="badge1 badge-primary m-1 p-2">';
                            previewHtml += '<i class="fa fa-user"></i> ' + step.userName;
                            previewHtml += '</div>';
                        });
                        previewHtml += '</div>';
                    } else {
                        // Show serial execution with arrows
                        previewHtml += '<div class="d-flex flex-wrap align-items-center">';
                        stage.steps.forEach(function (step, stepIndex) {
                            previewHtml += '<div class="badge1 badge-primary m-1 p-2">';
                            previewHtml += '<i class="fa fa-user"></i> ' + step.userName;
                            previewHtml += '</div>';
                            if (stepIndex < stage.steps.length - 1) {
                                previewHtml += '<i class="fa fa-arrow-right text-muted mx-2"></i>';
                            }
                        });
                        previewHtml += '</div>';
                    }
                } else {
                    previewHtml += '<p class="text-muted small mb-0">' + app.localize('NoUsersInThisStage') + '</p>';
                }

                previewHtml += '</div>';

                // Add arrow between stages
                if (index < definition.stages.length - 1) {
                    previewHtml += '<div class="text-center my-2">';
                    previewHtml += '<i class="fa fa-arrow-down text-primary" style="font-size: 20px;"></i>';
                    previewHtml += '</div>';
                }
            });

            previewHtml += '</div>'; // Close workflow-diagram
            previewHtml += '</div>'; // Close alert

            return previewHtml;
        }

        abp.event.on('app.createOrEditProjectFileModal', function (data) {
            _createOrEditModal1.open({ id: data.Id });

        });
        //$(document).on("click", ".approval", function (event) {
        //    debugger;
        //    event.stopImmediatePropagation()
        //    _createOrEditModal1.open({ id: this.id });

        //    //   _ProjectFileApprovalModal.open({ id: this.id, type: $(this).data("type")});

        //});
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
        var modalId;
        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            modal.find('.approval').on('click', function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var fileId = $(this).attr('id');
                _createOrEditModal1.open({ id: fileId });
            });

            modalId = _modalManager.getModalId();
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });

            // Handle file input label update for resubmit
            modal.find('#ResubmitFile').on('change', function () {
                var fileName = $(this).val().split('\\').pop();
                $(this).next('.custom-file-label').html(fileName || app.localize('ChooseFile'));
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

            // Workflow Type Selection Handler
            modal.find('input[name="flowType"]').on('change', function() {
                var flowType = parseInt($(this).val());

                if (flowType === 3) {
                    // Custom workflow selected
                    modal.find('#customWorkflowSection').show();
                    modal.find('#kt_repeater_1').hide();
                } else {
                    // Parallel or Serial selected
                    modal.find('#customWorkflowSection').hide();
                    modal.find('#kt_repeater_1').show();
                }
            });

            // Initialize based on existing FlowType
            var currentFlowType = parseInt(modal.find('input[name="flowType"]:checked').val()) || 1;
            if (currentFlowType === 3) {
                modal.find('#customWorkflowSection').show();
                modal.find('#kt_repeater_1').hide();
            }

            // Custom Workflow Builder Button
            modal.find('#btnOpenWorkflowBuilder').off('click').on('click', function() {
                _customWorkflowBuilderModal.open({}, function(result) {
                    // Result contains the workflow definition
                    customWorkflowDefinition = result;

                    // Display detailed workflow preview
                    var summary = generateWorkflowPreview(result);
                    modal.find('#workflowSummary').html(summary);
                });
            });

            // Load and display custom workflow in edit mode
            var projectFileId = modal.find('#ProjectFile_Id').val();
            if (projectFileId) {
                // Edit mode - check if workflow exists
                _projectFilesService.getWorkflowDefinition(parseInt(projectFileId)).done(function(workflowDef) {
                    if (workflowDef && workflowDef.flowType === 3) {
                        // Populate the workflow definition variable
                        customWorkflowDefinition = workflowDef;

                        // Display the workflow preview
                        var summary = generateWorkflowPreview(workflowDef);
                        modal.find('#workflowSummary').html(summary);

                        // Check if can edit
                        _projectFilesService.canEditWorkflow(parseInt(projectFileId)).done(function(canEdit) {
                            if (!canEdit) {
                                // Workflow has started - make read-only
                                modal.find('#btnOpenWorkflowBuilder').prop('disabled', true);
                                modal.find('#btnOpenWorkflowBuilder').after(
                                    '<div class="alert alert-warning mt-2">' +
                                    '<i class="fa fa-lock"></i> ' +
                                    app.localize('WorkflowCannotBeEditedAfterStart') +
                                    '</div>'
                                );
                            }
                        });
                    }
                });
            }

            debugger;
            //modal.find("#ProjectFiles_Tags").select2({
            //    tags: [],
            //    tokenSeparators: [',', ' ']
            //});
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            var sortable = modal.find(".sortable").sortable();


            modal.find('#kt_repeater_1').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },
                //      isFirstItemUndeletable: true,
                show: function () {
                    $(this).slideDown();
                    //   var repeaterItems = $("div[data-repeater-item] > div.col-md-11");
                    $(this).find(".appwId").attr("id", "")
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
                    var id = $(this).find(".appwId")[0].id;

                    if (id != "") {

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
                    sortable.on("sortchange", setIndexes);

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



        abp.event.on('app.ReloadApproverModel', function (data) {
            debugger;
            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/ProjectFiles/UpdateModal",
                datatype: 'html',
                async: true,
                data: { id: data.Id },
                success: function (response) {
                    $("#pWorkflow").html("")
                    $("#pWorkflow").html(response)
                    //  initializeDropDownTree(document.getElementById($(".aprrover").attr("id")));

                    var sortable = $(".sortable").sortable();

                    $('#kt_repeater_1').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },
                        //      isFirstItemUndeletable: true,
                        show: function () {
                            $(this).slideDown();
                            //   var repeaterItems = $("div[data-repeater-item] > div.col-md-11");
                            $(this).find(".appwId").attr("id", "")
                            $(this).find(".aprrover").attr("id", "ApproverId" + $('.aprrover').length)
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
                            var id = $(this).find(".appwId")[0].id;

                            if (id != "") {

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
                            sortable.on("sortchange", setIndexes);

                            //modal.find('.aprrover').each(function (index) {
                            //    debugger;
                            //    initializeDropDownTree(this);
                            //});  
                            debugger;
                            initializeDropDownTree($('.aprrover')[0]);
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
                }
            });
        });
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
                            abp.event.trigger('app.ReloadApproverModel', { Id: $("#id").val() });
                            abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
                          //  abp.event.trigger('app.createOrEditProjectFileModal', { Id: $("#id").val() });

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
                data: { id: this.id, Type: 2, direction: 1 },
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
                data: { id: this.id, Type: 2, direction: 0 },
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

            var projectFile = _$projectFileInformationForm.serializeFormToObject();
            var _modal = _modalManager.getModal();
            var isResubmit = _modal.find('#isResubmit').val() === 'true';

            // Check if this is a resubmit and validate file upload
            if (isResubmit) {
                var fileInput = document.getElementById('ResubmitFile');
                if (!fileInput || !fileInput.files || fileInput.files.length === 0) {
                    abp.message.warn(app.localize('PleaseSelectFile'));
                    return;
                }
            }

            var Approvers = [];
            var elements = document.getElementsByClassName('aprrover');
            var duplicateFound = false;

            // Iterate through the elements and get each DropDownTree instance
            for (var i = 0; i < elements.length; i++) {
                var instance = ej.base.getComponent(elements[i], 'dropdowntree');
                // FIX: Collect ALL selected users, not just the first one
                if (instance.value && instance.value.length > 0) {
                    for (var j = 0; j < instance.value.length; j++) {
                        var selectedItem = instance.value[j].split("-");
                        var userId = selectedItem[1];
                        // Check for duplicate user
                        if (Approvers.indexOf(userId) !== -1) {
                            duplicateFound = true;
                        } else {
                            Approvers.push(userId);
                        }
                    }
                }
            }

            if (duplicateFound) {
                abp.message.warn(app.localize('DuplicateApproverSelected'));
                return;
            }

            projectFile.Approvers = Approvers;
            projectFile.FlowType = parseInt(_modal.find('input[name="flowType"]:checked').val());

            // Add custom workflow definition if FlowType=3
            if (projectFile.FlowType === 3) {
                if (customWorkflowDefinition === null) {
                    abp.message.warn(app.localize('PleaseDesignCustomWorkflow'));
                    return;
                }
                projectFile.WorkflowDefinition = customWorkflowDefinition;
                projectFile.WorkflowType = customWorkflowDefinition.workflowType;
            }

            if (projectFile.FlowType === 3 || Approvers.length > 0 || projectFile.isApproved == "true") {
                abp.ui.setBusy("#" + modalId);

                // Handle resubmit with file upload
                if (isResubmit) {
                    var formData = new FormData();
                    var fileInput = document.getElementById('ResubmitFile');
                    formData.append('File', fileInput.files[0]);
                    formData.append('DocumentName', projectFile.documentName || '');
                    formData.append('Version', projectFile.version || '1.0');
                    formData.append('Resolution', projectFile.resolution || '');
                    formData.append('FlowType', projectFile.FlowType);
                    formData.append('ParentId', projectFile.parentId || '');
                    formData.append('ProjectId', projectFile.projectId || '');
                    formData.append('ModuleId', projectFile.moduleId || '');
                    formData.append('RecordId', projectFile.recordId || '');
                    formData.append('MoveAfter', projectFile.moveAfter || 'false');
                    formData.append('MoveAfterId', projectFile.moveAfterId || '');
                    formData.append('MoveAfterName', projectFile.moveAfterName || '');

                    // Add approvers
                    for (var k = 0; k < Approvers.length; k++) {
                        formData.append('Approvers[' + k + ']', Approvers[k]);
                    }

                    // Add custom workflow definition if FlowType=3
                    if (projectFile.FlowType === 3 && customWorkflowDefinition) {
                        formData.append('WorkflowDefinition', JSON.stringify(customWorkflowDefinition));
                        formData.append('WorkflowType', customWorkflowDefinition.workflowType);
                    }

                    $.ajax({
                        url: abp.appPath + 'App/ProjectFiles/ResubmitDocument',
                        type: 'POST',
                        data: formData,
                        processData: false,
                        contentType: false,
                        success: function (result) {
                            abp.ui.clearBusy("#" + modalId);
                            abp.notify.success(app.localize('DocumentResubmittedSuccessfully'));
                            abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
                            abp.event.trigger('app.viewProjectFileModalSaved');
                            _modalManager.close();
                        },
                        error: function (error) {
                            abp.ui.clearBusy("#" + modalId);
                            abp.notify.error(app.localize('ErrorResubmittingDocument'));
                            console.error('Error resubmitting document:', error);
                        }
                    });
                } else {
                    // Normal update (not resubmit)
                    _projectFilesService.update(
                        projectFile
                    ).done(function () {
                        abp.notify.info(app.localize('SavedSuccessfully'));
                        $(".approval").text(app.localize('ViewApprovalWorkflow'))
                        $("#start").hide()
                        $("#startAndcancel").show()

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
            }
            else {
                abp.notify.warn(app.localize('SelectAtLeastOneApprover'));
            }
        };


    };
})(jQuery);