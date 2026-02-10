(function ($) {
    app.modals.SendMOCForApprovalModal = function () {

        var _modalManager;
        var modalId;

        var _managementOfChangesService = abp.services.app.managementOfChanges;
        var stageCounter = 0;
        var stepCounter = 0; // Global step counter for unique IDs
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
            modalId = _modalManager.getModalId();
            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });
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
            // Get users from server-side serialized data (sendForApprovalUserData is defined in _SendForApprovalModal.cshtml)
            if (typeof sendForApprovalUserData !== 'undefined' && sendForApprovalUserData) {
                userTreeData = sendForApprovalUserData;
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
            stepCounter++; // Increment global counter for unique IDs

            // Clear "no users" message if present
            stepsContainer.find('.text-muted').remove();

            var template = $('#stepTemplate').html();
            var stepHtml = template
                .replace(/{{stepOrder}}/g, stepOrder)
                .replace(/{{uniqueId}}/g, stepCounter);

            var $step = $(stepHtml);
            stepsContainer.append($step);

            // Initialize Syncfusion DropDownTree for user selection
            var dropdownElement = $step.find('.user-dropdown')[0];
            initializeUserDropdown(dropdownElement);

            // Bind remove step event
            $step.find('.btn-remove-step').on('click', function () {
                // Destroy DropDownTree before removing
                if (dropdownElement) {
                    var instance = ej.base.getComponent(dropdownElement, 'dropdowntree');
                    if (instance) {
                        instance.destroy();
                    }
                }
                $step.remove();
                if (stepsContainer.find('.workflow-step').length === 0) {
                    stepsContainer.html('<p class="text-muted">' + app.localize('NoUsersAddedToThisStage') + '</p>');
                }
                updatePreview();
            });

            updatePreview();
        }

        function initializeUserDropdown(element) {
            if (!element || !element.id) {
                console.error('DropDownTree element not found or has no ID');
                return;
            }

            // Initialize Syncfusion DropDownTree (like ProjectFileModal)
            var dropDownTreeObj = new ej.dropdowns.DropDownTree({
                width: '100%',
                popupHeight: '350px',
                allowFiltering: true,
                cssClass: 'ddt-template',
                placeholder: app.localize('SelectAnEmployee') || 'Select an employee',
                headerTemplate: '<div class="head">' + (app.localize('EmployeeList') || 'Employee List') + '</div>',
                itemTemplate: '${conditionalTemplate(data)}',
                valueTemplate: '${valueTemplate(data)}',
                fields: {
                    dataSource: userTreeData,
                    value: 'id',
                    parentValue: 'parentId',
                    text: 'fullname',
                    hasChildren: 'hasTeam',
                    expanded: 'expanded',
                    selectable: 'selectable'
                },
                change: function () {
                    // Update preview when user selection changes
                    updatePreview();
                }
            });

            dropDownTreeObj.appendTo(element);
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
                    var dropdownElement = $step.find('.user-dropdown')[0];

                    if (dropdownElement && dropdownElement.id) {
                        var dropDownTreeInstance = ej.base.getComponent(dropdownElement, 'dropdowntree');

                        if (dropDownTreeInstance && dropDownTreeInstance.value && dropDownTreeInstance.value.length > 0) {
                            var selectedValue = dropDownTreeInstance.value[0];
                            var userId = selectedValue;
                            var userName = dropDownTreeInstance.text || '';

                            // Handle cases where value might be in format "prefix-id"
                            if (typeof selectedValue === 'string' && selectedValue.includes('-')) {
                                userId = selectedValue.split('-')[1];
                            }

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

            // Validate stages
            if (definition.stages.length === 0) {
                abp.message.warn(app.localize('PleaseAddAtLeastOneStage'));
                return;
            }

            var hasEmptyStage = false;
            var hasDuplicateUser = false;
            var duplicateStageName = '';

            definition.stages.forEach(function (stage) {
                if (stage.steps.length === 0) {
                    hasEmptyStage = true;
                }

                // Check for duplicate users within the same stage
                var userIds = [];
                stage.steps.forEach(function (step) {
                    if (userIds.indexOf(step.userId) !== -1) {
                        hasDuplicateUser = true;
                        duplicateStageName = stage.stageName;
                    }
                    userIds.push(step.userId);
                });
            });

            if (hasEmptyStage) {
                abp.message.warn(app.localize('AllStagesMustHaveAtLeastOneUser'));
                return;
            }

            if (hasDuplicateUser) {
                abp.message.warn(app.localize('DuplicateUserInStage') || 'A user can only be selected once per stage. Please check stage: ' + duplicateStageName);
                return;
            }

            // Build the input for the API call
            var input = {
                managementOfChangeId: parseInt($('#ManagementOfChangeId').val()),
                approvalTitle: $('#ApprovalTitle').val(),
                workflowDefinition: definition
            };

            _modalManager.setBusy(true);

            _managementOfChangesService.sendForApproval(input)
                .done(function (result) {
                    abp.notify.success(app.localize('MOCSentForApprovalSuccessfully') || 'MOC sent for approval successfully');
                    _modalManager.close();
                    abp.event.trigger('app.moc.approvalSent');
                })
                .fail(function (error) {
                    abp.message.error(error.message || app.localize('AnErrorOccurred'));
                })
                .always(function () {
                    _modalManager.setBusy(false);
                });
        };
    };
})(jQuery);
