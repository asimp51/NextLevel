(function ($) {
    app.modals.CustomWorkflowBuilderModal = function () {

        var _modalManager;
        var _projectFilesService = abp.services.app.projectFiles;
        var stageCounter = 0;
        var workflowDefinition = {
            flowType: 3, // Custom
            workflowType: 1, // Default to Approval
            stages: []
        };

        // User tree data - will be populated from server
        var userTreeData = [];

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

            // Initialize workflow type selection
            $('#WorkflowType').on('change', function () {
                workflowDefinition.workflowType = parseInt($(this).val());
                updatePreview();
            });

            // Add Stage button
            $('#btnAddStage').on('click', function () {
                addStage();
            });

            // Add initial stage
            addStage();

            // Load user tree data
            loadUserTreeData();
        };

        function loadUserTreeData() {
            // Get users from server-side serialized data (workflowBuilderUserData is defined in _CustomWorkflowBuilderModal.cshtml)
            if (typeof workflowBuilderUserData !== 'undefined' && workflowBuilderUserData) {
                userTreeData = workflowBuilderUserData;
            }
        }

        function addStage() {
            stageCounter++;
            var template = $('#stageTemplate').html();
            var stageHtml = template.replace(/{{stageNumber}}/g, stageCounter);

            var $stage = $(stageHtml);
            $('#stagesList').append($stage);

            // Bind events for this stage
            bindStageEvents($stage);

            updatePreview();
        }

        function bindStageEvents($stage) {
            var stageNumber = $stage.data('stage-number');

            // Add step button
            $stage.find('.btn-add-step').on('click', function () {
                addStepToStage($stage);
            });

            // Remove stage button
            $stage.find('.btn-remove-stage').on('click', function () {
                if ($('#stagesList .workflow-stage').length > 1) {
                    $stage.remove();
                    updatePreview();
                } else {
                    abp.message.warn(app.localize('AtLeastOneStageRequired'));
                }
            });

            // Stage name change
            $stage.find('.stage-name').on('change', function () {
                updatePreview();
            });

            // Parallel execution checkbox
            $stage.find('.is-parallel-stage').on('change', function () {
                updatePreview();
            });
        }

        function addStepToStage($stage) {
            var stepsContainer = $stage.find('.steps-container');
            var stepOrder = stepsContainer.find('.workflow-step').length + 1;

            // Clear "no users" message if present
            stepsContainer.find('.text-muted').remove();

            var template = $('#stepTemplate').html();
            var stepHtml = template.replace(/{{stepOrder}}/g, stepOrder);

            var $step = $(stepHtml);
            stepsContainer.append($step);

            // Initialize Syncfusion DropDownTree for user selection
            initializeUserDropdown($step.find('.user-selector-container')[0], stepOrder);

            // Bind remove step event
            $step.find('.btn-remove-step').on('click', function () {
                $step.remove();
                if (stepsContainer.find('.workflow-step').length === 0) {
                    stepsContainer.html('<p class="text-muted">' + app.localize('NoUsersAddedToThisStage') + '</p>');
                }
                updatePreview();
            });

            updatePreview();
        }

        function initializeUserDropdown(element, stepOrder) {
            // Create a unique ID for this dropdown
            var dropdownId = 'userDropdown_' + Date.now() + '_' + stepOrder;
            $(element).attr('id', dropdownId);

            // Initialize Syncfusion DropDownTree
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
                    dataSource: workflowBuilderUserData,
                    value: 'id',
                    parentValue: 'parentId',
                    text: 'fullname',
                    hasChildren: 'hasTeam',
                    expanded: 'expanded',
                    selectable: 'selectable'
                },
                change: function (args) {
                    // Check for duplicate user selection WITHIN THE SAME STAGE only
                    // Same user CAN be in different stages (they approve stage by stage)
                    if (args.value && args.value.length > 0) {
                        var selectedValue = args.value[0];
                        var selectedUserId = selectedValue.split('-')[1];
                        var currentDropdownId = dropdownId;
                        var isDuplicate = false;

                        // Only check other dropdowns in the SAME stage
                        var $currentStage = $('#' + currentDropdownId).closest('.workflow-stage');
                        $currentStage.find('.user-selector-container').each(function () {
                            if (this.id && this.id !== currentDropdownId) {
                                var otherInstance = ej.base.getComponent(this, 'dropdowntree');
                                if (otherInstance && otherInstance.value && otherInstance.value.length > 0) {
                                    var otherUserId = otherInstance.value[0].split('-')[1];
                                    if (otherUserId === selectedUserId) {
                                        isDuplicate = true;
                                    }
                                }
                            }
                        });

                        if (isDuplicate) {
                            var currentInstance = ej.base.getComponent(document.getElementById(currentDropdownId), 'dropdowntree');
                            if (currentInstance) {
                                currentInstance.value = null;
                                currentInstance.text = '';
                                currentInstance.dataBind();
                            }
                            abp.message.warn(app.localize('DuplicateUserInStage'));
                            return;
                        }
                    }
                    // Update preview when user selection changes
                    updatePreview();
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

            dropDownTreeObj.appendTo('#' + dropdownId);
        }

        function buildWorkflowDefinition() {
            workflowDefinition.stages = [];

            $('#stagesList .workflow-stage').each(function (index) {
                var $stage = $(this);
                var stageName = $stage.find('.stage-name').val() || ('Stage ' + (index + 1));
                var isParallel = $stage.find('.is-parallel-stage').is(':checked');

                var stage = {
                    stageNumber: index + 1,
                    stageName: stageName,
                    isParallelStage: isParallel,
                    steps: []
                };

                $stage.find('.workflow-step').each(function (stepIndex) {
                    var $step = $(this);
                    var dropdownElement = $step.find('.user-selector-container')[0];

                    if (dropdownElement && dropdownElement.id) {
                        var dropDownTreeInstance = ej.base.getComponent(dropdownElement, 'dropdowntree');

                        if (dropDownTreeInstance && dropDownTreeInstance.value && dropDownTreeInstance.value.length > 0) {
                            var selectedValue = dropDownTreeInstance.value[0];
                            var userId = selectedValue.split('-')[1];
                            var userName = dropDownTreeInstance.text || '';

                            stage.steps.push({
                                userId: parseInt(userId),
                                userName: userName,
                                stepOrder: stepIndex + 1
                            });
                        }
                    }
                });

                if (stage.steps.length > 0) {
                    workflowDefinition.stages.push(stage);
                }
            });

            return workflowDefinition;
        }

        function updatePreview() {
            var definition = buildWorkflowDefinition();
            var previewHtml = '';

            if (definition.stages.length === 0) {
                previewHtml = '<p class="text-muted text-center">' + app.localize('AddStagesToSeePreview') + '</p>';
            } else {
                var workflowTypeName = $('#WorkflowType option:selected').text();
                previewHtml += '<div class="mb-2"><strong>' + app.localize('WorkflowType') + ':</strong> ' + workflowTypeName + '</div>';
                previewHtml += '<div class="workflow-diagram">';

                definition.stages.forEach(function (stage, index) {
                    var executionMode = stage.isParallelStage ?
                        '<span class="badge1 badge-info">' + app.localize('Parallel') + '</span>' :
                        '<span class="badge1 badge-success">' + app.localize('Serial') + '</span>';

                    previewHtml += '<div class="stage-preview mb-3 p-2 border rounded">';
                    previewHtml += '<div class="font-weight-bold mb-2">';
                    previewHtml += '<i class="fa fa-layer-group"></i> ' + stage.stageName + ' ' + executionMode;
                    previewHtml += '</div>';

                    if (stage.steps.length > 0) {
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
                            stage.steps.forEach(function (step, stepIndex) {
                                previewHtml += '<div class="badge1 badge-primary m-1 p-2">';
                                previewHtml += '<i class="fa fa-user"></i> ' + step.userName;
                                previewHtml += '</div>';
                                if (stepIndex < stage.steps.length - 1) {
                                    previewHtml += ' <i class="fa fa-arrow-right text-muted"></i> ';
                                }
                            });
                        }
                    }

                    previewHtml += '</div>';

                    // Add arrow between stages
                    if (index < definition.stages.length - 1) {
                        previewHtml += '<div class="text-center my-2"><i class="fa fa-arrow-down fa-2x text-success"></i></div>';
                    }
                });

                previewHtml += '</div>';
            }

            $('#workflowPreview').html(previewHtml);
        }

        this.save = function () {
            var definition = buildWorkflowDefinition();

            // Validate
            if (definition.stages.length === 0) {
                abp.message.warn(app.localize('PleaseAddAtLeastOneStage'));
                return;
            }

            var hasEmptyStage = false;
            definition.stages.forEach(function (stage) {
                if (stage.steps.length === 0) {
                    hasEmptyStage = true;
                }
            });

            if (hasEmptyStage) {
                abp.message.warn(app.localize('AllStagesMustHaveAtLeastOneUser'));
                return;
            }

            // Check for duplicate users WITHIN each stage (same user in different stages is allowed)
            var hasDuplicates = false;
            definition.stages.forEach(function (stage) {
                var stageUserIds = {};
                stage.steps.forEach(function (step) {
                    if (stageUserIds[step.userId]) {
                        hasDuplicates = true;
                        abp.message.warn(app.localize('DuplicateUserInStage'));
                    } else {
                        stageUserIds[step.userId] = true;
                    }
                });
            });

            if (hasDuplicates) {
                return;
            }

            // Return the definition to be used by the calling modal
            _modalManager.setResult(definition);
            _modalManager.close();
        };
    };
})(jQuery);
