(function ($) {
    app.modals.CreateOrEditBCPlanModal = function () {

        var _bcPlansService = abp.services.app.bCPlans;

        var _modalManager;
        var _$bcPlanInformationForm = null;

		        var _BCPlantblTeamLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCPlans/TblTeamLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCPlans/_BCPlanTblTeamLookupTableModal.js',
            modalClass: 'TblTeamLookupTableModal'
        });        var _BCPlanbcRevoveryStrategyLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCPlans/BCRevoveryStrategyLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCPlans/_BCPlanBCRevoveryStrategyLookupTableModal.js',
            modalClass: 'BCRevoveryStrategyLookupTableModal'
        });        var _BCPlanbiProcessLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCPlans/BIProcessLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCPlans/_BCPlanBIProcessLookupTableModal.js',
            modalClass: 'BIProcessLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcPlanInformationForm = _modalManager.getModal().find('form[name=BCPlanInformationsForm]');
            _$bcPlanInformationForm.validate();
            $("#toggle_fullscreen").off('click').on('click', function (e) {
                e.preventDefault();
                var $this = $(this);
                var parentElement = $this.closest('.modal-dialog');
                if (parentElement.hasClass('modal-xl')) {
                    parentElement.removeClass('modal-xl');
                    parentElement.addClass('modal-fullscreen');
                }
                else if (parentElement.hasClass('modal-fullscreen')) {
                    parentElement.removeClass('modal-fullscreen');
                    parentElement.addClass('modal-xl');
                }
            });

            // Initialize team cards events
            setupTeamCardsEvents(modal);
            // Initialize BCP Builder functionality
            initializeBCPBuilder();
            
            // Check the mode and setup accordingly
            var args = _modalManager.getArgs();
            if (args && args.isUploadMode === true) {
                setupUploadMode(modal);
            } else if (args && args.isUploadMode === false) {
                setupCreateMode(modal);
            }
            
            // Initialize attachment visibility
            initializeAttachmentVisibility();
            
            // Initialize file upload functionality
            setupBCPlanAttachmentPanel();
            
            // Initialize collapsible panels
            initializeCollapsiblePanels();

            // Communication Matrix functionality
            function initializeCommunicationMatrix() {
                var modal = _modalManager.getModal();
                var communicationRowCount = modal.find('#communicationTableBody tr').length;

                // Make functions globally accessible for onclick handlers
                window.addCommunicationRow = function() {
                    addCommunicationRowHandler();
                };

                window.deleteCommunicationRow = function(button) {
                    deleteCommunicationRowHandler(button);
                };

                // Handler functions
                function addCommunicationRowHandler() {
                    communicationRowCount++;

                    var newRowHtml = `
                        <tr>
                            <td class="serial-number">${communicationRowCount}</td>
                            <td>
                                <textarea class="form-control communication-textarea" name="content[]" placeholder="What needs to be communicated" rows="3"></textarea>
                            </td>
                            <td>
                                <textarea class="form-control communication-textarea" name="parties[]" placeholder="â€¢ Party name" rows="3"></textarea>
                            </td>
                            <td>
                                <textarea class="form-control communication-textarea" name="frequency[]" placeholder="When to communicate" rows="3"></textarea>
                            </td>
                            <td>
                                <select class="form-control communication-select" name="means[]">
                                    <option value="" disabled selected>Select method</option>
                                    <option value="Email">Email</option>
                                    <option value="Newsletters">Newsletters</option>
                                    <option value="Training materials">Training materials</option>
                                    <option value="Meetings">Meetings</option>
                                    <option value="Portal">Company Portal</option>
                                    <option value="Phone">Phone</option>
                                    <option value="SMS">SMS</option>
                                    <option value="Social Media">Social Media</option>
                                </select>
                            </td>
                            <td>
                                <select class="form-control communication-select" name="responsibility[]">
                                    <option value="" disabled selected>Select responsibility</option>
                                    <option value="Legal">Legal</option>
                                    <option value="BCSC">BCSC</option>
                                    <option value="BC Manager">BC Manager</option>
                                    <option value="BCMS Manager">BCMS Manager</option>
                                    <option value="Management">Management</option>
                                    <option value="HR">HR</option>
                                    <option value="IT">IT</option>
                                    <option value="Operations">Operations</option>
                                </select>
                            </td>
                            <td class="text-center">
                                <button type="button" class="btn btn-sm communication-delete-btn" title="Delete row">
                                    <i class="fas fa-trash"></i>
                                </button>
                            </td>
                        </tr>
                    `;

                    modal.find('#communicationTableBody').append(newRowHtml);
                }

                function deleteCommunicationRowHandler(button) {
                    var $row = $(button).closest('tr');
                    var totalRows = modal.find('#communicationTableBody tr').length;

                    if (totalRows > 1) {
                        // Show confirmation dialog before deleting
                        abp.message.confirm(
                            'Are you sure you want to delete this communication item?',
                            'Delete Communication',
                            function(confirmed) {
                                if (confirmed) {
                                    $row.remove();
                                    // Update serial numbers
                                    modal.find('#communicationTableBody tr').each(function(index) {
                                        $(this).find('.serial-number').text(index + 1);
                                    });
                                    communicationRowCount = modal.find('#communicationTableBody tr').length;
                                }
                            }
                        );
                    } else {
                        abp.notify.warn('You need to have at least one communication item.');
                    }
                }

                // Delete communication row event delegation
                modal.on('click', '.communication-delete-btn', function(e) {
                    e.preventDefault();
                    deleteCommunicationRowHandler(this);
                });
            }

            // Initialize Communication Matrix
            initializeCommunicationMatrix();

            // Load existing multi-select values in edit mode
            loadMultiSelectValues();

            // Initialize Dynamic Panels
            initializeDynamicPanels();
        };
        
        function setupUploadMode(modal) {
            
            // Hide the IsAttachment radio buttons section
            modal.find('.form-group').has('input[name="isAttachment"]').hide();
            
            // Set IsAttachment to true and trigger change
            modal.find('input[name="isAttachment"][value="true"]').prop('checked', true).trigger('change');
            
            // Add a hidden input to ensure the value is submitted
            if (!modal.find('input[name="isAttachmentUploadMode"]').length) {
                modal.find('form[name="BCPlanInformationsForm"]').append('<input type="hidden" name="isAttachmentUploadMode" value="true" />');
            }
            
            // Update modal title to indicate upload mode
            modal.find('.modal-title').text('Upload Business Continuity Plan');
        }
        
        function setupCreateMode(modal) {
            
            // Hide the IsAttachment radio buttons section
            modal.find('.form-group').has('input[name="isAttachment"]').hide();
            
            // Set IsAttachment to false and trigger change
            modal.find('input[name="isAttachment"][value="false"]').prop('checked', true).trigger('change');
            
            // Add a hidden input to ensure the value is submitted
            if (!modal.find('input[name="isAttachmentCreateMode"]').length) {
                modal.find('form[name="BCPlanInformationsForm"]').append('<input type="hidden" name="isAttachmentCreateMode" value="false" />');
            }
            
            // Update modal title to indicate create mode
            modal.find('.modal-title').text('Business Continuity Plan');
        }
        
        function initializeCollapsiblePanels() {
            var modal = _modalManager.getModal();
            
            // Handle collapse events for chevron rotation
            modal.find('.collapse').on('show.bs.collapse', function() {
                var button = modal.find('[data-target="#' + this.id + '"]');
                button.removeClass('collapsed');
            });
            
            modal.find('.collapse').on('hide.bs.collapse', function() {
                var button = modal.find('[data-target="#' + this.id + '"]');
                button.addClass('collapsed');
            });
            
            // Expand first panel by default when in create mode
            var args = _modalManager.getArgs();
            if (args && args.isUploadMode === false) {
                // In create mode, expand the first panel (Purpose and Objective)
                setTimeout(function() {
                    modal.find('#purposeCollapse').collapse('show');
                }, 100);
            }
        }
        
        function initializeBCPBuilder() {
            var modal = _modalManager.getModal();
            
            // Initialize Select2 for multiselect dropdowns
            modal.find('#recoveryStrategiesSelect, #linkedProcessesSelect, #tblTeamId, #teamsIds, #vendorsIds').select2({
                placeholder: 'Select options...',
                width: '100%'
            });

            // Handle linked processes selection change to show RTO table and dependency panels
            modal.find('#linkedProcessesSelect').on('change', function() {
                var selectedProcesses = $(this).val() || [];
                if (selectedProcesses.length > 0) {
                    loadProcessRTOTable(selectedProcesses);
                    modal.find('#processRTOContainer').show();
                } else {
                    modal.find('#processRTOContainer').hide();
                    modal.find('#processRTOTableBody').empty();

                    // Clear dependency panels
                    clearDependencyPanels();
                }
            });
            
            // Make table rows sortable
            modal.find('#raci-table tbody').sortable({
                items: '> tr',
                handle: '.drag-handle',
                axis: 'y',
                cursor: 'move',
                opacity: 0.7,
                placeholder: 'ui-sortable-placeholder',
                containment: 'parent',
                start: function(e, ui) {
                    ui.placeholder.height(ui.item.height());
                    ui.placeholder.width(ui.item.width());
                },
                update: function(event, ui) {
                    // Update row indices after reordering
                    modal.find('#raci-table tbody tr').each(function(index) {
                        const rowIndex = index + 1;
                        $(this).find('.cell-dropzone').each(function() {
                            $(this).data('row', rowIndex);
                        });
                    });
                }
            }).disableSelection();
            
            // Editable title functionality
            modal.find('#bcpTitle').on('click', function() {
                if (!$(this).attr('contenteditable') || $(this).attr('contenteditable') === 'false') {
                    $(this).attr('contenteditable', 'true').addClass('editing').focus();
                    var range = document.createRange();
                    range.selectNodeContents(this);
                    var sel = window.getSelection();
                    sel.removeAllRanges();
                    sel.addRange(range);
                }
            });
            
            modal.find('#bcpTitle').on('blur keypress', function(e) {
                if (e.type === 'blur' || (e.type === 'keypress' && e.which === 13)) {
                    $(this).attr('contenteditable', 'false').removeClass('editing');
                    modal.find('#BCPlan_Title').val($(this).text());
                    e.preventDefault();
                }
            });
            
            // RACI cell click functionality
            modal.on('click', '.raci-cell', function() {
                var currentValue = $(this).text();
                var values = ['', 'R', 'A', 'C', 'I'];
                var currentIndex = values.indexOf(currentValue);
                var nextIndex = (currentIndex + 1) % values.length;
                var newValue = values[nextIndex];
                
                $(this).text(newValue);
                $(this).removeClass('R A C I').addClass(newValue);
            });


            // Add new task
            modal.find('#add-task').on('click', function (e) {
                e.preventDefault();
                const taskName = $('#new-task').val().trim();
                if (taskName) {
                    const rowCount = $('#raci-table tbody tr').length + 1;
                    const colCount = $('#raci-table thead th').length - 3; // Subtract Roles & Responsibilities, Category and Time Frame columns

                    let cells = '';
                    for (let i = 1; i <= colCount; i++) {
                        cells += `<td><div class="cell-dropzone" data-row="${rowCount}" data-col="${i + 2}"></div></td>`;
                    }

                    const $newRow = $(`
                        <tr>
                            <td><span class="drag-handle">â†”</span>${taskName} <a href="#" class="remove-row">Ã—</a></td>
                            <td>
                                <select class="category-dropdown">
                                    <option value="respond">Respond</option>
                                    <option value="communication">Communication</option>
                                    <option value="recovery">Recovery</option>
                                </select>
                            </td>
                            <td><input type="text" class="time-frame" placeholder="Enter time frame"></td>
                            ${cells}
                        </tr>
                    `);

                    modal.find('#raci-table tbody').append($newRow);

                    // Make new drop zones droppable
                    initializeDropzones($newRow.find('.cell-dropzone'));

                    // Initialize row dragging
                    initRowDrag($newRow);

                    modal.find('#new-task').val('');
                }
            });

            // Add new role
            modal.find('#add-role').on('click', function (e) {
                e.preventDefault();
                const roleName = modal.find('#new-role').val().trim();
                if (roleName) {
                    const colCount = modal.find('#raci-table thead th').length;

                    // Add column header
                    const $newHeader = $(`
                        <th><span class="drag-handle">â†•</span>${roleName} <a href="#" class="remove-column" data-column="${colCount}">Ã—</a></th>
                    `);
                    modal.find('#raci-table thead tr').append($newHeader);

                    // Add cells to each row
                    modal.find('#raci-table tbody tr').each(function () {
                        const row = $(this).find('.cell-dropzone').first().data('row');
                        $(this).append(`
                            <td><div class="cell-dropzone" data-row="${row}" data-col="${colCount}"></div></td>
                        `);
                    });

                    // Make new drop zones droppable
                    modal.find('#raci-table tbody tr').each(function () {
                        initializeDropzones($(this).find('td:last .cell-dropzone'));
                    });

                    // Initialize column dragging
                    initColumnDrag($newHeader);

                    modal.find('#new-role').val('');
                }
            });

            // Initialize row dragging
            function initRowDrag($row) {
                $row.draggable({
                    axis: 'y',
                    handle: '.drag-handle',
                    helper: 'clone',
                    cursor: 'move',
                    opacity: 0.7,
                    containment: 'parent',
                    start: function () {
                        $(this).addClass('dragging');
                    },
                    stop: function () {
                        $(this).removeClass('dragging');
                    }
                });
            }

            // Initialize column dragging
            function initColumnDrag($col) {
                $col.draggable({
                    axis: 'x',
                    handle: '.drag-handle',
                    helper: function () {
                        return $('<div class="column-drag-helper">').text($(this).text().replace(' Ã—', '').replace('â†•', ''));
                    },
                    cursor: 'move',
                    opacity: 0.7,
                    containment: 'parent',
                    start: function () {
                        $(this).addClass('dragging');
                        $(this).data('originalIndex', $(this).index());
                    },
                    stop: function () {
                        $(this).removeClass('dragging');
                    }
                });
            }

            // Initialize dropzones function
            function initializeDropzones($elements) {
                $elements.droppable({
                    accept: '.raci-tag, .fixed-raci-tag',
                    hoverClass: 'ui-droppable-hover',
                    drop: function (event, ui) {
                        const tagType = ui.draggable.text().trim();
                        const existingTag = $(this).find('.fixed-raci-tag.' + tagType + ', .raci-tag.' + tagType);

                        if (existingTag.length === 0) {
                            const newTag = ui.draggable.clone();
                            newTag.removeClass('ui-draggable ui-draggable-dragging ui-draggable-handle').addClass('fixed-raci-tag').draggable({
                                revert: true,
                                helper: 'clone'
                            });

                            // Add remove functionality
                            newTag.on('dblclick', function () {
                                $(this).remove();
                            });

                            $(this).append(newTag);
                        }
                    }
                });
            }

            // Initialize existing dropzones
            initializeDropzones(modal.find('.cell-dropzone'));

            // Make RACI tags draggable
            modal.find('.raci-tag').draggable({
                revert: true,
                helper: 'clone'
            });

            // Make the table body sortable for rows
            modal.find('#raci-table tbody').sortable({
                items: '> tr',
                handle: '.drag-handle',
                axis: 'y',
                cursor: 'move',
                opacity: 0.7,
                placeholder: 'ui-sortable-placeholder',
                containment: 'parent',
                start: function (e, ui) {
                    ui.placeholder.height(ui.item.height());
                    ui.placeholder.width(ui.item.width());
                },
                update: function (event, ui) {
                    // Update row indices after reordering
                    modal.find('#raci-table tbody tr').each(function (index) {
                        const rowIndex = index + 1;
                        $(this).find('.cell-dropzone').each(function () {
                            $(this).data('row', rowIndex);
                        });
                    });
                }
            }).disableSelection();

            // Make the table header sortable for columns (excluding first three columns)
            modal.find('#raci-table thead tr').sortable({
                items: '> th:not(:first-child):not(:nth-child(2)):not(:nth-child(3))',
                handle: '.drag-handle',
                axis: 'x',
                cursor: 'move',
                opacity: 0.7,
                placeholder: 'ui-sortable-placeholder',
                containment: 'parent',
                helper: 'clone',
                start: function (e, ui) {
                    ui.placeholder.width(ui.item.width());
                    ui.item.data('originalIndex', ui.item.index());
                },
                stop: function (e, ui) {
                    const $movedTh = ui.item;
                    const originalIndex = $movedTh.data('originalIndex');
                    const newIndex = $movedTh.index();

                    if (originalIndex !== newIndex) {
                        // Reorder the columns in all rows
                        modal.find('#raci-table tbody tr').each(function () {
                            const $row = $(this);
                            const $cells = $row.children('td').not(':first').not(':nth-child(2)').not(':nth-child(3)').detach();
                            const $firstCell = $row.children('td:first').detach();
                            const $secondCell = $row.children('td:nth-child(2)').detach();
                            const $thirdCell = $row.children('td:nth-child(3)').detach();

                            $row.append($firstCell);
                            $row.append($secondCell);
                            $row.append($thirdCell);

                            // Get the new order of columns from the header (excluding first three columns)
                            const newOrder = [];
                            modal.find('#raci-table thead th').each(function (index) {
                                if (index > 2) {
                                    newOrder.push($(this).data('originalIndex'));
                                }
                            });

                            // Reattach cells in new order
                            newOrder.forEach(function (originalColIndex) {
                                const $cell = $cells.filter(function () {
                                    return $(this).find('.cell-dropzone').data('col') === originalColIndex;
                                });
                                $row.append($cell);
                            });
                        });

                        // Update column indices and data-col attributes
                        modal.find('#raci-table thead th').each(function (index) {
                            if (index > 2) {
                                $(this).data('column', index);
                                $(this).find('.remove-column').data('column', index);
                            }
                        });

                        // Update data-col attributes in cells
                        modal.find('#raci-table tbody td').each(function () {
                            const colIndex = $(this).index();
                            if (colIndex > 2) {
                                $(this).find('.cell-dropzone').data('col', colIndex);
                            }
                        });
                    }
                }
            }).disableSelection();

            // Initialize existing rows and columns
            modal.find('#raci-table tbody tr').each(function () {
                initRowDrag($(this));
            });

            modal.find('#raci-table thead th').each(function (index) {
                if (index > 2) { // Skip first three columns (Roles & Responsibilities, Category and Time Frame)
                    $(this).data('column', index);
                    initColumnDrag($(this));
                }
            });

            // Remove row
            $(document).on('click', '.remove-row', function (e) {
                e.preventDefault();
                $(this).closest('tr').remove();
            });

            // Remove column
            $(document).on('click', '.remove-column', function (e) {
                e.preventDefault();
                const colIndex = $(this).data('column');
                $('#raci-table thead th').eq(colIndex).remove();
                $('#raci-table tbody tr').each(function () {
                    $(this).find('td').eq(colIndex).remove();
                });

                // Update column indices
                $('.remove-column').each(function () {
                    const currentCol = $(this).data('column');
                    if (currentCol > colIndex) {
                        $(this).data('column', currentCol - 1);
                    }
                });
            });
            
            //// Add activity functionality
            //modal.find('#addActivity').on('click', function() {
            //    var newActivityName = prompt('Enter activity name:');
            //    if (newActivityName) {
            //        var columnCount = modal.find('#raciMatrix thead tr th').length;
            //        var newRow = '<tr data-activity="' + newActivityName.toLowerCase().replace(/\s+/g, '-') + '">';
            //        newRow += '<td><span class="drag-handle">â‹®â‹®</span>' + newActivityName + '</td>';
            //        for (var i = 1; i < columnCount; i++) {
            //            newRow += '<td class="raci-cell"></td>';
            //        }
            //        newRow += '</tr>';
            //        modal.find('#raciTableBody').append(newRow);
            //    }
            //});
            
            //// Remove activity functionality
            //modal.find('#removeActivity').on('click', function() {
            //    var $rows = modal.find('#raciTableBody tr');
            //    if ($rows.length > 0) {
            //        $rows.last().remove();
            //    }
            //});
            
            //// Add role functionality
            //modal.find('#addRole').on('click', function() {
            //    var newRoleName = prompt('Enter role name:');
            //    if (newRoleName) {
            //        modal.find('#raciMatrix thead tr').append('<th>' + newRoleName + '</th>');
            //        modal.find('#raciTableBody tr').each(function() {
            //            $(this).append('<td class="raci-cell"></td>');
            //        });
            //    }
            //});
            
            //// Remove role functionality
            //modal.find('#removeRole').on('click', function() {
            //    var $headers = modal.find('#raciMatrix thead tr th');
            //    if ($headers.length > 1) {
            //        $headers.last().remove();
            //        modal.find('#raciTableBody tr').each(function() {
            //            $(this).find('td').last().remove();
            //        });
            //    }
            //});
            
            //// Save matrix functionality
            //modal.find('#saveMatrix').on('click', function() {
            //    var matrixData = [];
            //    modal.find('#raciTableBody tr').each(function() {
            //        var rowData = {
            //            activity: $(this).data('activity'),
            //            name: $(this).find('td:first').text().replace('â‹®â‹®', '').trim(),
            //            roles: []
            //        };
            //        $(this).find('.raci-cell').each(function(index) {
            //            var headerText = modal.find('#raciMatrix thead tr th').eq(index + 1).text();
            //            rowData.roles.push({
            //                role: headerText,
            //                responsibility: $(this).text()
            //            });
            //        });
            //        matrixData.push(rowData);
            //    });
                
            //    console.log('Matrix saved:', matrixData);
            //    abp.notify.success('Matrix saved successfully!');
            //});
            
            //// Reset matrix functionality
            //modal.find('#resetMatrix').on('click', function() {
            //    abp.message.confirm(
            //        'Are you sure you want to reset the matrix?',
            //        app.localize('AreYouSure'),
            //        function (isConfirmed) {
            //            if (isConfirmed) {
            //                modal.find('.raci-cell').each(function() {
            //                    $(this).text('').removeClass('R A C I');
            //                });
            //            }
            //        }
            //    );
            //});
            
            // Tab switching functionality
            modal.find('a[data-toggle="tab"]').on('shown.bs.tab', function(e) {
                if ($(e.target).attr('href') === '#bcp') {
                    updateBCPView();
                }
            });
            
            // Update BCP view with current form data
            function updateBCPView() {
                modal.find('#displayTitle').text(modal.find('#BCPlan_Title').val() || '-');
                modal.find('#displayDescription').text(modal.find('#BCPlan_Description').val() || '-');
                modal.find('#displayScope').text(modal.find('#BCPlan_Scope').val() || '-');
                modal.find('#displayObjective').text(modal.find('#BCPlan_Objective').val() || '-');
                modal.find('#displayCriteria').text(modal.find('#BCPlan_Criteria').val() || '-');
                
                // Update recovery strategies
                var recoveryStrategies = modal.find('#recoveryStrategiesSelect').select2('data').map(function(item) {
                    return item.text;
                }).join(', ');
                modal.find('#displayRecoveryStrategies').text(recoveryStrategies || '-');
                
                // Update linked processes
                var linkedProcesses = modal.find('#linkedProcessesSelect').select2('data').map(function(item) {
                    return item.text;
                }).join(', ');
                modal.find('#displayLinkedProcesses').text(linkedProcesses || '-');
                
                // Update teams
                var teams = modal.find('#tblTeamId').select2('data').map(function(item) {
                    return item.text;
                }).join(', ');
                modal.find('#displayTeams').text(teams || '-');
                
                // Generate matrix display
                generateMatrixDisplay();
            }
            
            // Generate matrix display for BCP tab
            function generateMatrixDisplay() {
                var matrixHtml = '<div class="table-responsive"><table class="table table-bordered table-hover">';
                
                // Header
                matrixHtml += '<thead class="thead-dark"><tr><th>Activity</th>';
                modal.find('#raciMatrix thead tr th').each(function(index) {
                    if (index > 0) {
                        matrixHtml += '<th>' + $(this).text() + '</th>';
                    }
                });
                matrixHtml += '</tr></thead><tbody>';
                
                // Body
                modal.find('#raciTableBody tr').each(function() {
                    var activityName = $(this).find('td:first').text().replace('â‹®â‹®', '').trim();
                    matrixHtml += '<tr><td><strong>' + activityName + '</strong></td>';
                    $(this).find('.raci-cell').each(function() {
                        var value = $(this).text();
                        var className = $(this).attr('class').includes('R') ? 'table-danger' :
                                       $(this).attr('class').includes('A') ? 'table-success' :
                                       $(this).attr('class').includes('C') ? 'table-warning' :
                                       $(this).attr('class').includes('I') ? 'table-info' : '';
                        matrixHtml += '<td class="' + className + ' text-center"><strong>' + value + '</strong></td>';
                    });
                    matrixHtml += '</tr>';
                });
                
                matrixHtml += '</tbody></table></div>';
                
                // Add RACI legend
                matrixHtml += '<div class="mt-3"><h6>RACI Legend:</h6>';
                matrixHtml += '<div class="row">';
                matrixHtml += '<div class="col-md-3"><span class="badge badge-danger">R</span> Responsible</div>';
                matrixHtml += '<div class="col-md-3"><span class="badge badge-success">A</span> Accountable</div>';
                matrixHtml += '<div class="col-md-3"><span class="badge badge-warning">C</span> Consulted</div>';
                matrixHtml += '<div class="col-md-3"><span class="badge badge-info">I</span> Informed</div>';
                matrixHtml += '</div></div>';
                
                modal.find('#matrixDisplay').html(matrixHtml);
            }

            // Initialize BCP view on modal open
            setTimeout(function() {
                loadRaciMatrixForEdit();
                loadCommunicationMatrixForEdit();
                loadDynamicPanels();
                populateEditModeFields();
                updateBCPView();
            }, 500);
            
            function populateEditModeFields() {
                var modal = _modalManager.getModal();
                
                // Populate form fields from hidden inputs
                var titleInput = modal.find('input[name="id"]');
                if (titleInput.length > 0) {
                    // This is edit mode
                    var form = modal.find('form[name="BCPlanInformationsForm"]');
                    
                    // Get values from model and populate fields
                    var titleValue = form.find('input[name="title"]').val() || '';
                    var scopeValue = form.find('textarea[name="scope"]').val() || '';
                    var objectiveValue = form.find('textarea[name="objective"]').val() || '';
                    var responsibilitiesValue = form.find('textarea[name="responsibilities"]').val() || '';
                    var criteriaValue = form.find('textarea[name="criteria"]').val() || '';
                    
                    // Populate the actual form fields
                    modal.find('#scenario-description').val(titleValue);
                    modal.find('#purpose-scope').val(scopeValue);
                    modal.find('#objectives').val(objectiveValue);
                    modal.find('#responsibilities').val(responsibilitiesValue);
                    modal.find('#activation-criteria').val(criteriaValue);
                    
                    // Handle IsAttachment radio buttons
                    var isAttachmentValue = form.find('input[name="isAttachmentValue"]').val();
                    if (isAttachmentValue) {
                        modal.find('input[name="isAttachment"][value="' + isAttachmentValue + '"]').prop('checked', true);
                        // Trigger visibility update after setting the value
                        modal.find('input[name="isAttachment"]:checked').trigger('change');
                    }
                }
            }
        }
        
        function initializeAttachmentVisibility() {
            var modal = _modalManager.getModal();
            
            // Handle radio button change events
            modal.find('input[name="isAttachment"]').on('change', function() {
                toggleAttachmentVisibility();
            });
            
            // Set initial visibility based on current selection
            toggleAttachmentVisibility();
            
            function toggleAttachmentVisibility() {
                var isAttachment = modal.find('input[name="isAttachment"]:checked').val() === 'true';
                
                if (isAttachment) {
                    // Show attachment panel, hide regular content
                    modal.find('#attachment-panel').show();
                    modal.find('#regular-form-content').hide();
                } else {
                    // Hide attachment panel, show regular content
                    modal.find('#attachment-panel').hide();
                    modal.find('#regular-form-content').show();
                }
            }
        }
        
        function loadRaciMatrixForEdit() {
            var modal = _modalManager.getModal();
            var disruptionJsonInput = modal.find('input[name="disruptionJson"]');
            
            if (disruptionJsonInput.length > 0 && disruptionJsonInput.val()) {
                try {
                    var raciMatrixData = JSON.parse(disruptionJsonInput.val());
                    
                    // Handle both old format (array) and new format (object with headers/activities)
                    var headers = [];
                    var activities = [];
                    
                    if (Array.isArray(raciMatrixData)) {
                        // Old format - extract from first activity
                        if (raciMatrixData.length > 0 && raciMatrixData[0].roles) {
                            headers = raciMatrixData[0].roles.map(function(role) { return role.role; });
                            activities = raciMatrixData;
                        }
                    } else if (raciMatrixData.headers && raciMatrixData.activities) {
                        // New format
                        headers = raciMatrixData.headers;
                        activities = raciMatrixData.activities;
                    }
                    
                    if (headers.length > 0 && activities.length > 0) {
                        // Clear existing table
                        modal.find('#raci-table tbody').empty();
                        
                        // Rebuild header
                        var headerHtml = '<tr><th>Roles & Responsibilities</th><th>Category</th><th>Time Frame</th>';
                        headers.forEach(function(header, index) {
                            headerHtml += '<th><span class="drag-handle">â†•</span>' + header + ' <a href="#" class="remove-column" data-column="' + (index + 3) + '">Ã—</a></th>';
                        });
                        headerHtml += '</tr>';
                        modal.find('#raci-table thead').html(headerHtml);
                        
                        // Rebuild table body
                        activities.forEach(function(activity, rowIndex) {
                            var rowHtml = '<tr>';
                            rowHtml += '<td><span class="drag-handle">â†”</span>' + activity.name + ' <a href="#" class="remove-row">Ã—</a></td>';
                            
                            // Category dropdown
                            rowHtml += '<td><select class="category-dropdown">';
                            var categories = ['respond', 'communication', 'recovery'];
                            categories.forEach(function(cat) {
                                var selected = (activity.category === cat) ? ' selected' : '';
                                var displayName = cat.charAt(0).toUpperCase() + cat.slice(1);
                                rowHtml += '<option value="' + cat + '"' + selected + '>' + displayName + '</option>';
                            });
                            rowHtml += '</select></td>';
                            
                            // Time Frame input
                            rowHtml += '<td><input type="text" class="time-frame" placeholder="Enter time frame" value="' + (activity.timeFrame || '') + '"></td>';
                            
                            // RACI cells
                            activity.roles.forEach(function(roleData, colIndex) {
                                rowHtml += '<td><div class="cell-dropzone" data-row="' + (rowIndex + 1) + '" data-col="' + (colIndex + 3) + '">';
                                
                                // Add RACI tags
                                if (roleData.responsibility) {
                                    var responsibilities = roleData.responsibility.split(',');
                                    responsibilities.forEach(function(resp) {
                                        resp = resp.trim();
                                        if (resp && ['R', 'A', 'C', 'I'].includes(resp)) {
                                            rowHtml += '<div class="fixed-raci-tag ' + resp + '">' + resp + '</div>';
                                        }
                                    });
                                }
                                
                                rowHtml += '</div></td>';
                            });
                            
                            rowHtml += '</tr>';
                            modal.find('#raci-table tbody').append(rowHtml);
                        });
                        
                        // Re-initialize all interactive elements

                        // Destroy existing draggable instances on source tags only (not newly created cells)
                        modal.find('.raci-tags .raci-tag').each(function() {
                            if ($(this).hasClass('ui-draggable')) {
                                $(this).draggable('destroy');
                            }
                        });

                        // Make source RACI tags draggable
                        modal.find('.raci-tags .raci-tag').draggable({
                            revert: true,
                            helper: 'clone'
                        });

                        // Make RACI tags in cells draggable and add delete functionality
                        modal.find('.fixed-raci-tag').each(function() {
                            $(this).draggable({
                                revert: true,
                                helper: 'clone'
                            }).on('dblclick', function() {
                                $(this).remove();
                            });
                        });

                        // Initialize ALL dropzones (newly created from JSON)
                        modal.find('.cell-dropzone').each(function() {
                            // Destroy if already initialized
                            if ($(this).hasClass('ui-droppable')) {
                                $(this).droppable('destroy');
                            }
                            // Initialize as droppable
                            $(this).droppable({
                                accept: '.raci-tag, .fixed-raci-tag',
                                hoverClass: 'ui-droppable-hover',
                                drop: function (event, ui) {
                                    const tagType = ui.draggable.text().trim();
                                    const existingTag = $(this).find('.fixed-raci-tag.' + tagType + ', .raci-tag.' + tagType);

                                    if (existingTag.length === 0) {
                                        const newTag = ui.draggable.clone();
                                        newTag.removeClass('ui-draggable ui-draggable-dragging ui-draggable-handle').addClass('fixed-raci-tag').draggable({
                                            revert: true,
                                            helper: 'clone'
                                        });

                                        // Add remove functionality
                                        newTag.on('dblclick', function () {
                                            $(this).remove();
                                        });

                                        $(this).append(newTag);
                                    }
                                }
                            });
                        });

                        // Re-initialize sortable
                        modal.find('#raci-table tbody').sortable('destroy');
                        modal.find('#raci-table tbody').sortable({
                            items: '> tr',
                            handle: '.drag-handle',
                            axis: 'y',
                            cursor: 'move',
                            opacity: 0.7,
                            placeholder: 'ui-sortable-placeholder',
                            containment: 'parent',
                            start: function (e, ui) {
                                ui.placeholder.height(ui.item.height());
                                ui.placeholder.width(ui.item.width());
                            },
                            update: function (event, ui) {
                                // Update row indices after reordering
                                modal.find('#raci-table tbody tr').each(function (index) {
                                    const rowIndex = index + 1;
                                    $(this).find('.cell-dropzone').each(function () {
                                        $(this).data('row', rowIndex);
                                    });
                                });
                            }
                        }).disableSelection();
                    }
                } catch (e) {
                    console.log('Error parsing RACI matrix data:', e);
                    // Keep default matrix if parsing fails
                }
            }
            
            // Load pre-selected values for multi-select dropdowns
            loadMultiSelectValues();
        }

        function loadCommunicationMatrixForEdit() {
            var modal = _modalManager.getModal();
            var communicationJsonInput = modal.find('input[name="communicationJson"]');

            if (communicationJsonInput.length > 0 && communicationJsonInput.val()) {
                try {
                    var communicationMatrixData = JSON.parse(communicationJsonInput.val());

                    if (Array.isArray(communicationMatrixData) && communicationMatrixData.length > 0) {
                        // Clear existing table rows
                        modal.find('#communicationTableBody').empty();

                        // Rebuild table body with saved data
                        communicationMatrixData.forEach(function(item, index) {
                            var rowHtml = `
                                <tr>
                                    <td class="serial-number">${index + 1}</td>
                                    <td>
                                        <textarea class="form-control communication-textarea" name="content[]" placeholder="What needs to be communicated" rows="3">${item.content || ''}</textarea>
                                    </td>
                                    <td>
                                        <textarea class="form-control communication-textarea" name="parties[]" placeholder="â€¢ Party name" rows="3">${item.parties || ''}</textarea>
                                    </td>
                                    <td>
                                        <textarea class="form-control communication-textarea" name="frequency[]" placeholder="When to communicate" rows="3">${item.frequency || ''}</textarea>
                                    </td>
                                    <td>
                                        <select class="form-control communication-select" name="means[]">
                                            <option value="" disabled ${!item.means ? 'selected' : ''}>Select method</option>
                                            <option value="Email" ${item.means === 'Email' ? 'selected' : ''}>Email</option>
                                            <option value="Newsletters" ${item.means === 'Newsletters' ? 'selected' : ''}>Newsletters</option>
                                            <option value="Training materials" ${item.means === 'Training materials' ? 'selected' : ''}>Training materials</option>
                                            <option value="Meetings" ${item.means === 'Meetings' ? 'selected' : ''}>Meetings</option>
                                            <option value="Portal" ${item.means === 'Portal' ? 'selected' : ''}>Company Portal</option>
                                            <option value="Phone" ${item.means === 'Phone' ? 'selected' : ''}>Phone</option>
                                            <option value="SMS" ${item.means === 'SMS' ? 'selected' : ''}>SMS</option>
                                            <option value="Social Media" ${item.means === 'Social Media' ? 'selected' : ''}>Social Media</option>
                                        </select>
                                    </td>
                                    <td>
                                        <select class="form-control communication-select" name="responsibility[]">
                                            <option value="" disabled ${!item.responsibility ? 'selected' : ''}>Select responsibility</option>
                                            <option value="Legal" ${item.responsibility === 'Legal' ? 'selected' : ''}>Legal</option>
                                            <option value="BCSC" ${item.responsibility === 'BCSC' ? 'selected' : ''}>BCSC</option>
                                            <option value="BC Manager" ${item.responsibility === 'BC Manager' ? 'selected' : ''}>BC Manager</option>
                                            <option value="BCMS Manager" ${item.responsibility === 'BCMS Manager' ? 'selected' : ''}>BCMS Manager</option>
                                            <option value="Management" ${item.responsibility === 'Management' ? 'selected' : ''}>Management</option>
                                            <option value="HR" ${item.responsibility === 'HR' ? 'selected' : ''}>HR</option>
                                            <option value="IT" ${item.responsibility === 'IT' ? 'selected' : ''}>IT</option>
                                            <option value="Operations" ${item.responsibility === 'Operations' ? 'selected' : ''}>Operations</option>
                                        </select>
                                    </td>
                                    <td class="text-center">
                                        <button type="button" class="btn btn-danger btn-sm communication-delete-btn" title="Delete row">
                                            <i class="fas fa-trash"></i>
                                        </button>
                                    </td>
                                </tr>
                            `;
                            modal.find('#communicationTableBody').append(rowHtml);
                        });

                        // Update the row counter
                        window.communicationRowCount = communicationMatrixData.length;
                    }
                } catch (e) {
                    console.log('Error parsing Communication Matrix data:', e);
                    // Keep default table if parsing fails
                }
            }
        }
        
        function loadMultiSelectValues() {
            var modal = _modalManager.getModal();

            // Load recovery strategies - now using IDs
            var recoveryStrategiesInput = modal.find('input[name="recoveryStrategies"]');
            if (recoveryStrategiesInput.length > 0 && recoveryStrategiesInput.val()) {
                var recoveryStrategiesIds = recoveryStrategiesInput.val().split(',');
                modal.find('#recoveryStrategiesSelect option').each(function() {
                    if (recoveryStrategiesIds.includes($(this).val())) {
                        $(this).prop('selected', true);
                    }
                });
                modal.find('#recoveryStrategiesSelect').trigger('change');
            }

            // Load linked processes - now using IDs
            var linkedProcessInput = modal.find('input[name="linkedProcess"]');
            if (linkedProcessInput.length > 0 && linkedProcessInput.val()) {
                var linkedProcessIds = linkedProcessInput.val().split(',');
                modal.find('#linkedProcessesSelect option').each(function() {
                    if (linkedProcessIds.includes($(this).val())) {
                        $(this).prop('selected', true);
                    }
                });
                modal.find('#linkedProcessesSelect').trigger('change');

                // Load RTO table and dependency panels for existing processes
                if (linkedProcessIds.length > 0) {
                    setTimeout(function() {
                        loadProcessRTOTable(linkedProcessIds);
                        modal.find('#processRTOContainer').show();
                    }, 500); // Small delay to ensure Select2 is fully initialized
                }
            }
            
            // Load teams - now using IDs
            var teamsInput = modal.find('input[name="teams"]');
            if (teamsInput.length > 0 && teamsInput.val()) {
                var teamsIds = teamsInput.val().split(',');
                modal.find('#tblTeamId option').each(function() {
                    if (teamsIds.includes($(this).val())) {
                        $(this).prop('selected', true);
                    }
                });
                modal.find('#tblTeamId').trigger('change');
            }

            // Load vendors
            var vendorsInput = modal.find('input[name="vendorsIds"]');
            if (vendorsInput.length > 0 && vendorsInput.val()) {
                var vendorsIds = vendorsInput.val().split(',');
                modal.find('#vendorsIds option').each(function() {
                    if (vendorsIds.includes($(this).val())) {
                        $(this).prop('selected', true);
                    }
                });
                modal.find('#vendorsIds').trigger('change');
            }

            // Load Contact Detail fields

            // Load UserId (Syncfusion single select)
            var userIdInput = modal.find('input[name="userId"]');
            if (userIdInput.length > 0 && userIdInput.val()) {
                try {
                    var userIdDropdown = modal.find('#userId').data('ej-dropdowntree');
                    if (userIdDropdown) {
                        userIdDropdown.setValue(userIdInput.val());
                    }
                } catch (e) {
                    console.log('Error setting userId value:', e);
                }
            }

            // Load TeamsIds (Select2 multi-select)
            var teamsIdsInput = modal.find('input[name="teamsIds"]');
            if (teamsIdsInput.length > 0 && teamsIdsInput.val()) {
                var teamsIds = teamsIdsInput.val().split(',');
                modal.find('#teamsIds option').each(function() {
                    if (teamsIds.includes($(this).val())) {
                        $(this).prop('selected', true);
                    }
                });
                modal.find('#teamsIds').trigger('change');
            }

            // Load BCPRoleIds (Syncfusion multi-select)
            var bcpRoleIdsInput = modal.find('input[name="bcpRoleIds"]');
            if (bcpRoleIdsInput.length > 0 && bcpRoleIdsInput.val()) {
                try {
                    var bcpRoleDropdown = modal.find('#bcpRoleIds').data('ej-dropdowntree');
                    if (bcpRoleDropdown) {
                        var roleIds = bcpRoleIdsInput.val().split(',');
                        bcpRoleDropdown.setValue(roleIds);
                    }
                } catch (e) {
                    console.log('Error setting bcpRoleIds value:', e);
                }
            }

            // Load BackUBCPRoleIds (Syncfusion multi-select)
            var backUBCPRoleIdsInput = modal.find('input[name="backUBCPRoleIds"]');
            if (backUBCPRoleIdsInput.length > 0 && backUBCPRoleIdsInput.val()) {
                try {
                    var backupRoleDropdown = modal.find('#backUBCPRoleIds').data('ej-dropdowntree');
                    if (backupRoleDropdown) {
                        var backupRoleIds = backUBCPRoleIdsInput.val().split(',');
                        backupRoleDropdown.setValue(backupRoleIds);
                    }
                } catch (e) {
                    console.log('Error setting backUBCPRoleIds value:', e);
                }
            }

            // Load existing team cards and vendor cards in edit mode
            setTimeout(function() {
                handleTeamSelectionChange();
                handleVendorIdsChange(modal);
            }, 1000); // Delay to ensure dropdowns are initialized
        }

        function loadProcessRTOTable(processIds) {
            if (!processIds || processIds.length === 0) {
                return;
            }

            // Convert to integer array
            var processIdsArray = processIds.map(function(id) {
                return parseInt(id);
            });
            debugger;
            // Call the backend method to get processes with RTO and dependencies
            _bcPlansService.getProcessesWithRTO(
                processIdsArray
            )
                .done(function(result) {
                    var modal = _modalManager.getModal();

                    // Update RTO table
                    var tableBody = modal.find('#processRTOTableBody');
                    tableBody.empty();

                    if (result && result.length > 0) {
                        result.forEach(function(item) {
                            var row = '<tr>' +
                                '<td>' + (item.processName || 'Unknown Process') + '</td>' +
                                '<td>' + (item.rto || 'Not Defined') + '</td>' +
                                '</tr>';
                            tableBody.append(row);
                        });

                        // Also update dependency panels with the same data
                        createDependencyPanels(result);
                    } else {
                        var emptyRow = '<tr><td colspan="2" class="text-center text-muted">No RTO data available for selected processes</td></tr>';
                        tableBody.append(emptyRow);

                        // Clear dependency panels
                        clearDependencyPanels();
                    }
                })
                .fail(function(error) {
                    console.error('Error loading process RTO data:', error);
                    var modal = _modalManager.getModal();
                    var tableBody = modal.find('#processRTOTableBody');
                    tableBody.empty();
                    var errorRow = '<tr><td colspan="2" class="text-center text-danger">Error loading RTO data</td></tr>';
                    tableBody.append(errorRow);

                    // Clear dependency panels on error
                    clearDependencyPanels();
                });
        }

        function createDependencyPanels(processesData) {
            var modal = _modalManager.getModal();
            var container = modal.find('#processDependencyContainer');

            // Clear existing panels
            container.empty();

            if (!processesData || processesData.length === 0) {
                container.html('<div id="noDependencyMessage" class="text-center text-muted"><i class="fas fa-info-circle"></i><p>No dependency data available for selected processes.</p></div>');
                return;
            }

            processesData.forEach(function(process) {
                createSingleDependencyPanel(process, container);
            });

            // Auto-expand first panel
            setTimeout(function() {
                container.find('.dependency-panel:first .dependency-panel-header').click();
            }, 100);
        }

        function getDependencyLevelBadge(jsonData) {
            if (!jsonData || jsonData === '') {
                return '';
            }

            try {
                var dependencies = JSON.parse(jsonData);
                if (!dependencies || dependencies.length === 0) {
                    return '';
                }

                // Find the highest dependency level
                var maxLevel = 0;
                dependencies.forEach(function(dep) {
                    var level = parseInt(dep.dependencyLevel || 0);
                    if (level > maxLevel) {
                        maxLevel = level;
                    }
                });

                // Convert level to text and badge style
                var levelText = '';
                var badgeClass = '';

                if (maxLevel >= 3) {
                    levelText = 'High';
                    badgeClass = 'badge-danger';
                } else if (maxLevel >= 2) {
                    levelText = 'Medium';
                    badgeClass = 'badge-warning';
                } else if (maxLevel >= 1) {
                    levelText = 'Low';
                    badgeClass = 'badge-success';
                } else {
                    return '';
                }

                return '<span class="badge1 ' + badgeClass + ' ml-1">' + levelText + '</span>';
            } catch (e) {
                console.error('Error parsing dependency JSON for badge:', e);
                return '';
            }
        }

        function createSingleDependencyPanel(process, container) {
            var panelId = 'dependency-panel-' + process.processId;
            var hasUpstream = process.upstreamDependenciesJson && process.upstreamDependenciesJson !== '';
            var hasDownstream = process.downstreamDependenciesJson && process.downstreamDependenciesJson !== '';
            var hasExternal = process.externalDependenciesJson && process.externalDependenciesJson !== '';

            // Get dependency level badges
            var upstreamBadge = hasUpstream ? getDependencyLevelBadge(process.upstreamDependenciesJson) : '';
            var downstreamBadge = hasDownstream ? getDependencyLevelBadge(process.downstreamDependenciesJson) : '';
            var externalBadge = hasExternal ? getDependencyLevelBadge(process.externalDependenciesJson) : '';

            var panelHtml = `
                <div class="dependency-panel" id="${panelId}">
                    <div class="dependency-panel-header collapsed" data-toggle="collapse" data-target="#${panelId}-content" aria-expanded="false">
                        <strong>${process.processName}</strong>
                        <i class="fas fa-chevron-down float-right chevron"></i>
                    </div>
                    <div id="${panelId}-content" class="collapse">
                        <div class="dependency-tabs">
                            <ul class="nav nav-tabs" role="tablist">
                                <li class="nav-item">
                                    <a class="nav-link active" data-toggle="tab" href="#${panelId}-upstream" role="tab">
                                        <i class="fas fa-arrow-up"></i> Upstream
                                        ${upstreamBadge}
                                    </a>
                                </li>
                                <li class="nav-item">
                                    <a class="nav-link" data-toggle="tab" href="#${panelId}-downstream" role="tab">
                                        <i class="fas fa-arrow-down"></i> Downstream
                                        ${downstreamBadge}
                                    </a>
                                </li>
                                <li class="nav-item">
                                    <a class="nav-link" data-toggle="tab" href="#${panelId}-external" role="tab">
                                        <i class="fas fa-external-link-alt"></i> External
                                        ${externalBadge}
                                    </a>
                                </li>
                            </ul>
                        </div>
                        <div class="tab-content dependency-tab-content">
                            <div class="tab-pane fade show active" id="${panelId}-upstream" role="tabpanel">
                                ${createDependencyTable(process.upstreamDependenciesJson, 'upstream')}
                            </div>
                            <div class="tab-pane fade" id="${panelId}-downstream" role="tabpanel">
                                ${createDependencyTable(process.downstreamDependenciesJson, 'downstream')}
                            </div>
                            <div class="tab-pane fade" id="${panelId}-external" role="tabpanel">
                                ${createDependencyTable(process.externalDependenciesJson, 'external')}
                            </div>
                        </div>
                    </div>
                </div>
            `;

            container.append(panelHtml);

            // Add click handler for panel header
            var panel = container.find('#' + panelId);
            panel.find('.dependency-panel-header').on('click', function() {
                $(this).toggleClass('collapsed');
            });
        }

        function createDependencyTable(jsonData, type) {
            if (!jsonData || jsonData === '') {
                return '<div class="no-dependencies-message"><i class="fas fa-info-circle text-muted"></i><p>No ' + type + ' dependencies defined for this process.</p></div>';
            }

            try {
                var dependencies = JSON.parse(jsonData);
                if (!dependencies || dependencies.length === 0) {
                    return '<div class="no-dependencies-message"><i class="fas fa-info-circle text-muted"></i><p>No ' + type + ' dependencies found.</p></div>';
                }

                return createDependencyTableHTML(dependencies, type);
            } catch (e) {
                console.error('Error parsing ' + type + ' dependencies JSON:', e);
                return '<div class="no-dependencies-message text-danger"><i class="fas fa-exclamation-triangle"></i><p>Error loading ' + type + ' dependencies data.</p></div>';
            }
        }

        function createDependencyTableHTML(dependencies, type) {
            if (type === 'external') {
                return createExternalDependencyTable(dependencies);
            } else {
                return createInternalDependencyTable(dependencies, type);
            }
        }

        function createInternalDependencyTable(dependencies, type) {
            var tableHtml = `
                <div class="table-responsive">
                    <table class="table table-bordered dependency-table">
                        <thead>
                            <tr>
                                <th width="25%">Department</th>
                                <th width="45%">Process</th>
                                <th width="30%">Dependency Level</th>
                            </tr>
                        </thead>
                        <tbody>
            `;

            // Group dependencies by department for rowspan
            var groupedDependencies = {};
            var validDeps = [];

            dependencies.forEach(function(dep) {
                var depType = dep.type || dep.Type;
                var expectedType = type === 'upstream' ? 'Upstream' : 'Downstream';

                if (depType === expectedType) {
                    var deptName = dep.departmentName || dep.DepartmentName || 'Unknown Department';
                    var processTitle = dep.processTitle || dep.ProcessTitle || 'Unknown Process';
                    var dependencyLevel = dep.dependencyLevel || dep.DependencyLevel || 1;

                    var depData = {
                        departmentName: deptName,
                        processTitle: processTitle,
                        dependencyLevel: dependencyLevel
                    };

                    validDeps.push(depData);

                    if (!groupedDependencies[deptName]) {
                        groupedDependencies[deptName] = [];
                    }
                    groupedDependencies[deptName].push(depData);
                }
            });

            if (validDeps.length === 0) {
                tableHtml += '<tr><td colspan="3" class="text-center text-muted">No dependencies found</td></tr>';
            } else {
                Object.keys(groupedDependencies).forEach(function(deptName) {
                    var deptProcesses = groupedDependencies[deptName];
                    deptProcesses.forEach(function(process, index) {
                        var isFirstInDept = index === 0;
                        var rowspan = deptProcesses.length;

                        tableHtml += '<tr>';

                        if (isFirstInDept) {
                            if (rowspan > 1) {
                                tableHtml += `<td rowspan="${rowspan}" class="align-middle"><strong>${deptName}</strong></td>`;
                            } else {
                                tableHtml += `<td class="align-middle"><strong>${deptName}</strong></td>`;
                            }
                        }

                        var levelText = process.dependencyLevel == 3 ? 'High' : (process.dependencyLevel == 2 ? 'Medium' : 'Low');
                        var levelClass = process.dependencyLevel == 3 ? 'badge-danger' : (process.dependencyLevel == 2 ? 'badge-warning' : 'badge-success');

                        tableHtml += `
                            <td class="align-middle">${process.processTitle}</td>
                            <td class="text-center">
                                <span class="badge1 ${levelClass}">${levelText}</span>
                            </td>
                        </tr>`;
                    });
                });
            }

            tableHtml += '</tbody></table></div>';
            return tableHtml;
        }

        // Load dynamic panels from JSON
        function loadDynamicPanels() {
            const dynamicJsonValue = $('#dynamicJson').val();

            if (!dynamicJsonValue || dynamicJsonValue.trim() === '') {
                return;
            }

            try {
                const data = JSON.parse(dynamicJsonValue);

                if (data.panels && data.panels.length > 0) {
                    // Remove empty state
                    $('.empty-state').hide();

                    // Clear existing panels
                    $('.dynamic-panel').remove();

                    // Recreate panels from JSON
                    data.panels.forEach(function (panelData) {
                        recreatePanel(panelData);
                    });

                    console.log('Loaded Dynamic Panels:', data.panels.length + ' panels restored');
                }
            } catch (error) {
                console.error('Error loading dynamic panels:', error);
                abp.notify.error('Error loading saved dynamic panels');
            }
        }
        function createExternalDependencyTable(dependencies) {
            var tableHtml = `
                <div class="table-responsive">
                    <table class="table table-bordered dependency-table">
                        <thead>
                            <tr>
                                <th width="30%">Vendor</th>
                                <th width="40%">Service</th>
                                <th width="30%">Dependency Level</th>
                            </tr>
                        </thead>
                        <tbody>
            `;

            var validDeps = dependencies.filter(function(dep) {
                var depType = dep.type || dep.Type;
                return depType === 'External';
            });

            if (validDeps.length === 0) {
                tableHtml += '<tr><td colspan="3" class="text-center text-muted">No external dependencies found</td></tr>';
            } else {
                // Group dependencies by vendor for rowspan
                var groupedDependencies = {};
                var processedDeps = [];

                validDeps.forEach(function(dep) {
                    var vendorName = dep.vendorName || dep.VendorName || 'Unknown Vendor';
                    var serviceName = dep.serviceName || dep.ServiceName || 'Unknown Service';
                    var dependencyLevel = dep.dependencyLevel || dep.DependencyLevel || 1;

                    var depData = {
                        vendorName: vendorName,
                        serviceName: serviceName,
                        dependencyLevel: dependencyLevel
                    };

                    processedDeps.push(depData);

                    if (!groupedDependencies[vendorName]) {
                        groupedDependencies[vendorName] = [];
                    }
                    groupedDependencies[vendorName].push(depData);
                });

                Object.keys(groupedDependencies).forEach(function(vendorName) {
                    var vendorServices = groupedDependencies[vendorName];
                    vendorServices.forEach(function(service, index) {
                        var isFirstInVendor = index === 0;
                        var rowspan = vendorServices.length;

                        tableHtml += '<tr>';

                        if (isFirstInVendor) {
                            if (rowspan > 1) {
                                tableHtml += `<td rowspan="${rowspan}" class="align-middle"><strong>${vendorName}</strong></td>`;
                            } else {
                                tableHtml += `<td class="align-middle"><strong>${vendorName}</strong></td>`;
                            }
                        }

                        var levelText = service.dependencyLevel == 3 ? 'High' : (service.dependencyLevel == 2 ? 'Medium' : 'Low');
                        var levelClass = service.dependencyLevel == 3 ? 'badge-danger' : (service.dependencyLevel == 2 ? 'badge-warning' : 'badge-success');

                        tableHtml += `
                            <td class="align-middle">${service.serviceName}</td>
                            <td class="text-center">
                                <span class="badge1 ${levelClass}">${levelText}</span>
                            </td>
                        </tr>`;
                    });
                });
            }

            tableHtml += '</tbody></table></div>';
            return tableHtml;
        }

        function clearDependencyPanels() {
            var modal = _modalManager.getModal();
            var container = modal.find('#processDependencyContainer');
            container.html('<div id="noDependencyMessage" class="text-center text-muted"><i class="fas fa-info-circle"></i><p>Select processes in the Linked Processes section to view their dependencies.</p></div>');
        }

		          $('#OpenTblTeamLookupTableButton').click(function () {

            var bcPlan = _$bcPlanInformationForm.serializeFormToObject();

            _BCPlantblTeamLookupTableModal.open({ id: bcPlan.tblTeamId, displayName: bcPlan.tblTeamTeamName }, function (data) {
                _$bcPlanInformationForm.find('input[name=tblTeamTeamName]').val(data.displayName); 
                _$bcPlanInformationForm.find('input[name=tblTeamId]').val(data.id); 
            });
        });
		
		$('#ClearTblTeamTeamNameButton').click(function () {
                _$bcPlanInformationForm.find('input[name=tblTeamTeamName]').val(''); 
                _$bcPlanInformationForm.find('input[name=tblTeamId]').val(''); 
        });
		
        $('#OpenBCRevoveryStrategyLookupTableButton').click(function () {

            var bcPlan = _$bcPlanInformationForm.serializeFormToObject();

            _BCPlanbcRevoveryStrategyLookupTableModal.open({ id: bcPlan.bcRevoveryStrategyId, displayName: bcPlan.bcRevoveryStrategyTitle }, function (data) {
                _$bcPlanInformationForm.find('input[name=bcRevoveryStrategyTitle]').val(data.displayName); 
                _$bcPlanInformationForm.find('input[name=bcRevoveryStrategyId]').val(data.id); 
            });
        });
		
		$('#ClearBCRevoveryStrategyTitleButton').click(function () {
                _$bcPlanInformationForm.find('input[name=bcRevoveryStrategyTitle]').val(''); 
                _$bcPlanInformationForm.find('input[name=bcRevoveryStrategyId]').val(''); 
        });
		
        $('#OpenBIProcessLookupTableButton').click(function () {

            var bcPlan = _$bcPlanInformationForm.serializeFormToObject();

            _BCPlanbiProcessLookupTableModal.open({ id: bcPlan.biProcessId, displayName: bcPlan.biProcessTitle }, function (data) {
                _$bcPlanInformationForm.find('input[name=biProcessTitle]').val(data.displayName); 
                _$bcPlanInformationForm.find('input[name=biProcessId]').val(data.id); 
            });
        });
		
		$('#ClearBIProcessTitleButton').click(function () {
                _$bcPlanInformationForm.find('input[name=biProcessTitle]').val(''); 
                _$bcPlanInformationForm.find('input[name=biProcessId]').val(''); 
        });
		


        this.save = function () {
            if (!_$bcPlanInformationForm.valid()) {
                return;
            }
            if ($('#tblTeamId').prop('required') && (!$('#tblTeamId').val() || $('#tblTeamId').val().length === 0)) {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblTeam')));
                return;
            }
            if ($('#BCPlan_BCRevoveryStrategyId').prop('required') && $('#BCPlan_BCRevoveryStrategyId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BCRevoveryStrategy')));
                return;
            }
            if ($('#BCPlan_BIProcessId').prop('required') && $('#BCPlan_BIProcessId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BIProcess')));
                return;
            }

            // Serialize dynamic panels before saving
            if (typeof window.serializeDynamicPanels === 'function') {
                window.serializeDynamicPanels();
            }

            var modal = _modalManager.getModal();
            var bcPlan = _$bcPlanInformationForm.serializeFormToObject();
            
            // Collect RACI matrix data
            var raciMatrixData = {
                headers: [],
                activities: []
            };
            
            // Collect headers (roles) - skip first 3 columns (Roles & Responsibilities, Category, Time Frame)
            modal.find('#raci-table thead tr th').each(function(index) {
                if (index > 2) {
                    var headerText = $(this).text().replace('â†•', '').replace('Ã—', '').trim();
                    raciMatrixData.headers.push(headerText);
                }
            });
            
            // Collect activities and responsibilities
            modal.find('#raci-table tbody tr').each(function() {
                var $row = $(this);
                var activityName = $row.find('td:first').text().replace('â†”', '').replace('Ã—', '').trim();
                var category = $row.find('.category-dropdown').val() || '';
                var timeFrame = $row.find('.time-frame').val() || '';
                
                var rowData = {
                    activity: activityName.toLowerCase().replace(/\s+/g, '-'),
                    name: activityName,
                    category: category,
                    timeFrame: timeFrame,
                    roles: []
                };
                
                // Collect RACI assignments for each role
                $row.find('.cell-dropzone').each(function(index) {
                    var roleIndex = index;
                    if (roleIndex < raciMatrixData.headers.length) {
                        var raciTags = [];
                        $(this).find('.raci-tag, .fixed-raci-tag').each(function() {
                            raciTags.push($(this).text().trim());
                        });
                        
                        rowData.roles.push({
                            role: raciMatrixData.headers[roleIndex],
                            responsibility: raciTags.join(',')
                        });
                    }
                });
                
                raciMatrixData.activities.push(rowData);
            });
            
            // Collect recovery strategies - save IDs instead of text
            var selectedRecoveryStrategies = modal.find('#recoveryStrategiesSelect').val() || [];
            var recoveryStrategiesIds = selectedRecoveryStrategies.join(',');

            // Collect linked processes - save IDs instead of text
            var selectedLinkedProcesses = modal.find('#linkedProcessesSelect').val() || [];
            var linkedProcessesIds = selectedLinkedProcesses.join(',');
            
            // Collect teams - save IDs instead of names
            var selectedTeams = modal.find('#tblTeamId').val() || [];
            var teamsIds = selectedTeams.join(',');

            // Collect vendors - save IDs without spaces
            var selectedVendors = modal.find('#vendorsIds').val() || [];
            var vendorsIds = selectedVendors.join(',');

            // Collect Contact Detail fields
            // Primary Responsibility (Single select Syncfusion dropdown)
            var userIdValue = null;
            var element = document.getElementById('userId');
            if (element) {
                var dropDownTreeInstance = ej.base.getComponent(element, 'dropdowntree');
                console.log('userId dropdown instance:', dropDownTreeInstance);
                if (dropDownTreeInstance && dropDownTreeInstance.value != null) {
                    var selectedId = dropDownTreeInstance.value;
                    console.log('userId selected value:', selectedId);

                    // Handle both array and string values
                    if (Array.isArray(selectedId)) {
                        selectedId = selectedId[0]; // Take first element if array
                    }

                    // Extract user ID from format "orgUnit-userId"
                    if (selectedId && typeof selectedId === 'string') {
                        var parts = selectedId.split('-');
                        userIdValue = parts.length > 1 ? parseInt(parts[1]) : parseInt(selectedId);
                        console.log('userId extracted value:', userIdValue);
                    }
                }
            }

            // Teams (Select2 multi-select) - this is different from the other teams dropdown
            var selectedTeamsIds = modal.find('#teamsIds').val() || [];
            var teamsIdsValue = selectedTeamsIds.join(',');

            // BCP Role IDs (Multi-select Syncfusion dropdown)
            var bcpRoleIdsValue = '';
            var bcpRoleElement = document.getElementById('bcpRoleIds');
            if (bcpRoleElement) {
                var bcpRoleDropdownInstance = ej.base.getComponent(bcpRoleElement, 'dropdowntree');
                if (bcpRoleDropdownInstance && bcpRoleDropdownInstance.value != null) {
                    var selectedIds = bcpRoleDropdownInstance.value;
                    // Extract user IDs from format "orgUnit-userId"
                    var transformedValues = selectedIds.map(function(val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : val;
                    }).filter(function(val) {
                        return val !== null;
                    });
                    bcpRoleIdsValue = transformedValues.join(',');
                }
            }

            // Backup BCP Role IDs (Multi-select Syncfusion dropdown)
            var backUBCPRoleIdsValue = '';
            var backupRoleElement = document.getElementById('backUBCPRoleIds');
            if (backupRoleElement) {
                var backupRoleDropdownInstance = ej.base.getComponent(backupRoleElement, 'dropdowntree');
                if (backupRoleDropdownInstance && backupRoleDropdownInstance.value != null) {
                    var selectedIds = backupRoleDropdownInstance.value;
                    // Extract user IDs from format "orgUnit-userId"
                    var transformedValues = selectedIds.map(function(val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : val;
                    }).filter(function(val) {
                        return val !== null;
                    });
                    backUBCPRoleIdsValue = transformedValues.join(',');
                }
            }

            // Collect Communication Matrix data
            var communicationMatrixData = [];
            modal.find('#communicationTableBody tr').each(function() {
                var $row = $(this);
                var communicationItem = {
                    serialNumber: parseInt($row.find('.serial-number').text()) || 0,
                    content: $row.find('textarea[name="content[]"]').val() || '',
                    parties: $row.find('textarea[name="parties[]"]').val() || '',
                    frequency: $row.find('textarea[name="frequency[]"]').val() || '',
                    means: $row.find('select[name="means[]"]').val() || '',
                    responsibility: $row.find('select[name="responsibility[]"]').val() || ''
                };
                communicationMatrixData.push(communicationItem);
            });

            // Add BCP Builder data to bcPlan object
            bcPlan.disruptionJson = JSON.stringify(raciMatrixData);
            bcPlan.communicationJson = JSON.stringify(communicationMatrixData);
            bcPlan.recoveryStrategies = recoveryStrategiesIds;
            bcPlan.linkedProcess = linkedProcessesIds;
            bcPlan.teams = teamsIds;
            bcPlan.vendorsIds = vendorsIds;

            // Add Contact Detail fields - use PascalCase to match C# DTOs
            // Remove any auto-serialized values and set our manually extracted values
            //delete bcPlan.userId;
            //delete bcPlan['bcpRoleIds[]'];
            //delete bcPlan['backUBCPRoleIds[]'];
            debugger;
            bcPlan.userId = userIdValue;
          //  bcPlan.TeamsIds = teamsIdsValue;
            bcPlan.bcpRoleIds = bcpRoleIdsValue;
            bcPlan.backUBCPRoleIds = backUBCPRoleIdsValue;
            
            // Check for upload mode, create mode, or regular attachment mode
            var isUploadMode = modal.find('input[name="isAttachmentUploadMode"]').length > 0;
            var isCreateMode = modal.find('input[name="isAttachmentCreateMode"]').length > 0;
            
            if (isUploadMode) {
                bcPlan.isAttachment = true;
            } else if (isCreateMode) {
                bcPlan.isAttachment = false;
            } else {
                bcPlan.isAttachment = modal.find('input[name="isAttachment"]:checked').val() === 'true';
            }

            // Debug: Log Contact Detail values before sending
            console.log('Contact Detail Values:', {
                UserId: bcPlan.UserId,
                TeamsIds: bcPlan.TeamsIds,
                BCPRoleIds: bcPlan.BCPRoleIds,
                BackUBCPRoleIds: bcPlan.BackUBCPRoleIds
            });
            console.log('Complete bcPlan object:', bcPlan);

			 _modalManager.setBusy(true);
			 _bcPlansService.createOrEdit(
				bcPlan
			 ).done(function (result) {
                 // Get the returned BCP ID
                 var bcPlanId = result;

                 // Check if there are files to upload
                 if (bcplanAllFiles && bcplanAllFiles.length > 0) {
                     console.log('BCP saved with ID:', bcPlanId, 'Now uploading', bcplanAllFiles.length, 'files...');
                     uploadBCPlanFiles(bcPlanId).then(function(uploadResult) {
                         if (uploadResult.success) {
                             abp.notify.info('BCP and files saved successfully!');
                         } else {
                             abp.notify.warn('BCP saved but file upload failed: ' + uploadResult.message);
                         }
                         _modalManager.close();
                         abp.event.trigger('app.createOrEditBCPlanModalSaved');
                         _modalManager.setBusy(false);
                     }).catch(function(error) {
                         abp.notify.error('BCP saved but file upload failed: ' + error);
                         _modalManager.close();
                         abp.event.trigger('app.createOrEditBCPlanModalSaved');
                         _modalManager.setBusy(false);
                     });
                 } else {
                     // No files to upload, just complete the save
                     abp.notify.info(app.localize('SavedSuccessfully'));
                     _modalManager.close();
                     abp.event.trigger('app.createOrEditBCPlanModalSaved');
                     _modalManager.setBusy(false);
                 }
			 }).fail(function () {
               _modalManager.setBusy(false);
			});
        };


        // Global array for file uploads
        var bcplanAllFiles = [];

        // Function to upload files to BCP record
        function uploadBCPlanFiles(bcPlanId) {
            return new Promise(function(resolve, reject) {
                if (!bcplanAllFiles || bcplanAllFiles.length === 0) {
                    resolve({ success: true, message: 'No files to upload' });
                    return;
                }

                var formData = new FormData();

                // Add all files to FormData
                bcplanAllFiles.forEach(function(file) {
                    formData.append('files', file);
                });

                console.log('Uploading', bcplanAllFiles.length, 'files for BCP ID:', bcPlanId);

                $.ajax({
                    url: abp.appPath + 'App/BCPlans/AddFile?bcPlanId=' + bcPlanId,
                    type: 'POST',
                    data: formData,
                    processData: false,
                    contentType: false,
                    success: function(result) {
                        console.log('File upload result:', result);
                        if (result.success) {
                            // Clear the files array after successful upload
                            bcplanAllFiles = [];
                            updateBCPlanInputFiles('#BCPlanFiles', bcplanAllFiles);
                            $('#BCPlanFilesPreview').empty();
                            resolve(result);
                        } else {
                            reject(result.message || 'File upload failed');
                        }
                    },
                    error: function(xhr, status, error) {
                        console.error('File upload error:', error);
                        reject('File upload error: ' + error);
                    }
                });
            });
        }
        
        // File upload functionality
        function setupBCPlanAttachmentPanel() {
            var $area = $('#bcplanUploadArea');
            var $input = $('#BCPlanFiles');
            var $preview = $('#BCPlanFilesPreview');

            // Prevent click bubbling from input to area
            $input.on('click', function (e) {
                e.stopPropagation();
            });

            // Click to open file dialog
            $area.on('click', function () { 
                $input.click(); 
            });

            // Drag and drop handlers
            $area.on('dragover', function (e) {
                e.preventDefault();
                $area.addClass('highlight');
            });

            $area.on('dragleave', function () {
                $area.removeClass('highlight');
            });

            $area.on('drop', function (e) {
                e.preventDefault();
                $area.removeClass('highlight');
                var newFiles = Array.from(e.originalEvent.dataTransfer.files);
                addBCPlanFiles(newFiles);
            });

            $input.on('change', function () {
                var newFiles = Array.from(this.files);
                addBCPlanFiles(newFiles);
            });

            function addBCPlanFiles(newFiles) {
                newFiles.forEach(function (file) {
                    if (isValidBCPlanFileType(file)) {
                        // Check for duplicates
                        var isDuplicate = bcplanAllFiles.some(function (existingFile) {
                            return existingFile.name === file.name && existingFile.size === file.size;
                        });

                        if (!isDuplicate) {
                            bcplanAllFiles.push(file);
                            displayBCPlanFile(file, $preview);
                        } else {
                            abp.notify.warn('File already added: ' + file.name);
                        }
                    }
                });
                
                updateBCPlanInputFiles('#BCPlanFiles', bcplanAllFiles);
            }
        }

        function displayBCPlanFile(file, $preview) {
            var fileId = 'file_' + Date.now() + '_' + Math.random().toString(36).substr(2, 9);
            var iconClass = getBCPlanFileIcon(file.name);
            var isImage = file.type.startsWith('image/');

            var fileHtml = `
                <div class="file-item" id="${fileId}">
                    <div class="file-preview">
                        ${isImage ? 
                            `<img src="${URL.createObjectURL(file)}" alt="${file.name}" class="preview-img" />` : 
                            `<i class="${iconClass}"></i>`
                        }
                    </div>
                    <span class="file-name" title="${file.name}">
                        ${file.name.length > 20 ? file.name.substring(0, 17) + '...' : file.name}
                    </span>
                    <button type="button" class="btn btn-sm btn-danger delete-cross" onclick="removeBCPlanFile('${fileId}', '${file.name}')">
                        <i class="fas fa-times"></i>
                    </button>
                </div>
            `;

            $preview.append(fileHtml);
        }

        function getBCPlanFileIcon(fileName) {
            var extension = fileName.toLowerCase().split('.').pop();
            switch (extension) {
                case 'pdf': return 'fas fa-file-pdf text-danger';
                case 'doc':
                case 'docx': return 'fas fa-file-word text-primary';
                case 'xls':
                case 'xlsx': return 'fas fa-file-excel text-success';
                case 'ppt':
                case 'pptx': return 'fas fa-file-powerpoint text-warning';
                case 'jpg':
                case 'jpeg':
                case 'png':
                case 'gif':
                case 'bmp':
                case 'webp': return 'fas fa-file-image text-info';
                default: return 'fas fa-file text-secondary';
            }
        }

        function isValidBCPlanFileType(file) {
            var allowedTypes = [
                'application/msword',
                'application/vnd.openxmlformats-officedocument.wordprocessingml.document',
                'application/vnd.ms-excel',
                'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
                'application/vnd.ms-powerpoint',
                'application/vnd.openxmlformats-officedocument.presentationml.presentation',
                'application/pdf',
                'image/jpeg',
                'image/jpg',
                'image/png',
                'image/gif',
                'image/bmp',
                'image/webp'
            ];
            
            if (!allowedTypes.includes(file.type)) {
                abp.notify.error('Invalid file type: ' + file.name);
                return false;
            }
            
            if (file.size > 10 * 1024 * 1024) { // 10MB limit
                abp.notify.error('File too large: ' + file.name + '. Maximum size is 10MB.');
                return false;
            }
            
            return true;
        }

        function updateBCPlanInputFiles(inputSelector, filesArray) {
            var $input = $(inputSelector);
            var dt = new DataTransfer();
            
            filesArray.forEach(function(file) {
                dt.items.add(file);
            });
            
            $input[0].files = dt.files;
        }

        // Global function to remove files
        window.removeBCPlanFile = function(fileId, fileName) {
            // Remove from DOM
            $('#' + fileId).remove();
            
            // Remove from files array
            bcplanAllFiles = bcplanAllFiles.filter(function(file) {
                return file.name !== fileName;
            });
            
            // Update input files
            updateBCPlanInputFiles('#BCPlanFiles', bcplanAllFiles);
            
            abp.notify.success('File removed: ' + fileName);
        };

        // Team Cards Functionality
        function setupTeamCardsEvents(modal) {
           // var modal = _modalManager.getModal();

            // Event handlers for each team dropdown separately
            modal.find('#tblTeamId').on('change', function() {
                handleTblTeamIdChange(modal);
            });

            modal.find('#teamsIds').on('change', function() {
                handleTeamsIdsChange(modal);
            });

            modal.find('#vendorsIds').on('change', function() {
                handleVendorIdsChange(modal);
            });
        }

        function handleTblTeamIdChange(modal) {
            var tblTeamIds = modal.find('#tblTeamId').val() || [];
            console.log('handleTblTeamIdChange - tblTeamIds:', tblTeamIds);

            if (tblTeamIds.length > 0) {
                console.log('Loading team cards for tblTeamId into #tblTeamCards');
                loadTeamCards(tblTeamIds, '#tblTeamCards');
            } else {
                console.log('No teams selected, hiding #tblTeamCards');
                hideTeamCards('#tblTeamCards');
            }
        }

        function handleTeamsIdsChange(modal) {
            var teamsIds = modal.find('#teamsIds').val() || [];

            if (teamsIds.length > 0) {
                loadTeamCards(teamsIds, '#teamsIdsCards');
            } else {
                hideTeamCards('#teamsIdsCards');
            }
        }

        function handleVendorIdsChange(modal) {
            var vendorIds = modal.find('#vendorsIds').val() || [];

            if (vendorIds.length > 0) {
                loadVendorCards(vendorIds, '#vendorCards');
            } else {
                hideVendorCards('#vendorCards');
            }
        }

        // Legacy function for backward compatibility - now calls all handlers
        function handleTeamSelectionChange(modal) {
            handleTblTeamIdChange(modal);
            handleTeamsIdsChange(modal);
            handleVendorIdsChange(modal);
        }

        function loadTeamCards(teamIds, containerSelector) {
            console.log('loadTeamCards called with teamIds:', teamIds, 'containerSelector:', containerSelector);

            // Show loading state
            $(containerSelector).show();
            $(containerSelector).html('<div class="text-center p-3"><i class="fas fa-spinner fa-spin"></i> Loading teams...</div>');

            // Make AJAX call to get team details
            $.ajax({
                url: '/App/BCPlans/GetTeamDetails',
                type: 'POST',
                data: { teamIds: teamIds },
                success: function(response) {
                    console.log('GetTeamDetails response:', response);
                    if (response.success) {
                        console.log('Generating team cards for:', response.result.data);
                        generateTeamCards(response.result.data, containerSelector);
                    } else {
                        console.log('Error in response:', response.message);
                        $(containerSelector).html('<div class="alert alert-danger">Error: ' + response.message + '</div>');
                    }
                },
                error: function(xhr, status, error) {
                    console.log('AJAX error:', status, error);
                    $(containerSelector).html('<div class="alert alert-danger">Failed to load team details</div>');
                }
            });
        }

        function generateTeamCards(teams, containerSelector) {
            var cardsHtml = '';

            teams.forEach(function(team) {
                cardsHtml += createTeamCardHtml(team);
            });

            $(containerSelector).html(cardsHtml);
        }

        function createTeamCardHtml(team) {
            var leadSection = '';
            if (team.teamLeader) {
                leadSection = `
                    <div class="team-lead">
                        <img alt="Team lead" src="${team.teamLeader.profilePictureUrl}" onerror="this.src='/images/default-avatar.png'" />
                        <div class="team-lead-text">
                            <span class="">Team Lead</span>
                            <span class="name">${team.teamLeader.fullName}</span>
                        </div>
                    </div>
                `;
            }

            var avatarsHtml = '';
            var memberCount = 0;

            if (team.teamMembers && team.teamMembers.length > 0) {
                memberCount = team.teamMembers.length;
                var visibleMembers = team.teamMembers.slice(0, 3);

                // Generate avatars for first 3 members
                visibleMembers.forEach(function(member) {
                    avatarsHtml += `<img alt="${member.fullName}" src="${member.profilePictureUrl}" onerror="this.src='/images/default-avatar.png'" />`;
                });

                // Always show dropdown if there are members, showing ALL members with details
                if (memberCount > 0) {
                    var allMembersHtml = '';
                    team.teamMembers.forEach(function(member) {
                        var email = member.email || 'No email';
                        var phone = member.phoneNumber || 'No phone';

                        allMembersHtml += `
                            <div class="enhanced-member-item">
                                <img src="${member.profilePictureUrl}" alt="${member.fullName}" onerror="this.src='/images/default-avatar.png'" />
                                <div class="member-details">
                                    <span class="member-name">${member.fullName}</span>
                                    <span class="member-email">${email}</span>
                                    <span class="member-phone">${phone}</span>
                                </div>
                            </div>
                        `;
                    });

                    var moreText = memberCount > 3 ? `+${memberCount - 3}` : 'View All';
                    avatarsHtml += `
                        <div class="team-more-container">
                            <span class="team-more" onclick="toggleRemainingMembers(this)">${moreText}</span>
                            <div class="remaining-members-dropdown" style="display: none;">
                                <div class="remaining-members-header">All Team Members (${memberCount})</div>
                                <div class="remaining-members-list">
                                    ${allMembersHtml}
                                </div>
                            </div>
                        </div>
                    `;
                }
            }

            var createdDate = team.createdDate ? new Date(team.createdDate).toLocaleDateString() : 'N/A';

            return `
                <article class="team-card">
                    <div class="team-card-body">
                        <div class="team-name">
                            <span class="team-badge"></span>
                            <h4 class="team-title">${team.teamName}</h4>
                        </div>

                        ${leadSection}

                        <div class="team-meta">
                            <div class="team-avatars">
                                ${avatarsHtml}
                            </div>
                            <span class="team-count">${memberCount} member${memberCount !== 1 ? 's' : ''}</span>
                        </div>
                    </div>
                </article>
            `;
        }

        function hideTeamCards(containerSelector) {
            $(containerSelector).hide();
        }

        function loadVendorCards(vendorIds, containerSelector) {
            // Show loading state
            $(containerSelector).show();
            $(containerSelector).html('<div class="text-center p-3"><i class="fas fa-spinner fa-spin"></i> Loading vendors...</div>');

            // Make AJAX call to get vendor details
            $.ajax({
                url: '/App/BCPlans/GetVendorDetails',
                type: 'POST',
                data: { vendorIds: vendorIds },
                success: function(response) {
                    if (response.success) {
                        generateVendorCards(response.result.data, containerSelector);
                    } else {
                        $(containerSelector).html('<div class="alert alert-danger">Error: ' + response.message + '</div>');
                    }
                },
                error: function() {
                    $(containerSelector).html('<div class="alert alert-danger">Failed to load vendor details</div>');
                }
            });
        }

        function generateVendorCards(vendors, containerSelector) {
            var cardsHtml = '';

            vendors.forEach(function(vendor) {
                cardsHtml += createVendorCardHtml(vendor);
            });

            $(containerSelector).html(cardsHtml);
        }

        function hideVendorCards(containerSelector) {
            $(containerSelector).hide();
        }

        function createVendorCardHtml(vendor) {
            // Build contacts dropdown content
            var contactsHtml = '';
            var contactCount = 0;

            if (vendor.primaryContact && vendor.primaryContact.contactPersonName) {
                contactCount++;
                contactsHtml += `
                    <div class="contact-item">
                        <div class="contact-type">PRIMARY CONTACT</div>
                        <div class="contact-name">${vendor.primaryContact.contactPersonName}</div>
                        <div class="contact-info">
                            ${vendor.primaryContact.email ? `<div class="contact-email"><i class="fas fa-envelope"></i> ${vendor.primaryContact.email}</div>` : ''}
                            ${vendor.primaryContact.phone ? `<div class="contact-phone"><i class="fas fa-phone"></i> ${vendor.primaryContact.phone}</div>` : ''}
                        </div>
                    </div>
                `;
            }

            if (vendor.secondaryContact && vendor.secondaryContact.contactPersonName) {
                contactCount++;
                contactsHtml += `
                    <div class="contact-item">
                        <div class="contact-type">SECONDARY CONTACT</div>
                        <div class="contact-name">${vendor.secondaryContact.contactPersonName}</div>
                        <div class="contact-info">
                            ${vendor.secondaryContact.email ? `<div class="contact-email"><i class="fas fa-envelope"></i> ${vendor.secondaryContact.email}</div>` : ''}
                            ${vendor.secondaryContact.phone ? `<div class="contact-phone"><i class="fas fa-phone"></i> ${vendor.secondaryContact.phone}</div>` : ''}
                        </div>
                    </div>
                `;
            }

            var contactsSection = '';
            if (contactCount > 0) {
                contactsSection = `
                    <div class="vendor-contacts-container">
                        <span class="vendor-contacts-btn" onclick="toggleVendorContacts(this)">
                            <i class="fas fa-address-book"></i> Contacts (${contactCount})
                            <i class="fas fa-chevron-down"></i>
                        </span>
                        <div class="vendor-contacts-dropdown" style="display: none;">
                            <div class="contacts-header">Contact Information</div>
                            <div class="contacts-list">
                                ${contactsHtml}
                            </div>
                        </div>
                    </div>
                `;
            }

            return `
                <article class="vendor-card">
                    <div class="vendor-card-body">
                        <div class="vendor-name">
                            <span class="vendor-badge"><i class="fas fa-building"></i></span>
                            <h4 class="vendor-title">${vendor.vendorName}</h4>
                        </div>

                        ${vendor.address ? `
                        <div class="vendor-address">
                            <i class="fas fa-map-marker-alt text-info"></i>
                            <span class="address-text">${vendor.address}</span>
                        </div>
                        ` : ''}

                        ${vendor.services ? `
                        <div class="vendor-services">
                            <div class="services-header">
                                <i class="fas fa-cogs text-success"></i>
                                <span class="services-label">Services:</span>
                            </div>
                            <div class="services-list">
                                ${vendor.services.split(';').map(service => service.trim()).filter(service => service).map(service => `<div class="service-item">â€¢ ${service}</div>`).join('')}
                            </div>
                        </div>
                        ` : ''}

                        ${contactsSection}
                    </div>
                </article>
            `;
        }

        // Global function to toggle remaining members dropdown
        window.toggleRemainingMembers = function(element) {
            var dropdown = $(element).siblings('.remaining-members-dropdown');
            var isVisible = dropdown.is(':visible');
            var teamCard = $(element).closest('.team-card');

            // Close all other dropdowns and reset elevations first
            $('.remaining-members-dropdown').hide();
            $('.team-card').removeClass('team-card-elevated');

            if (!isVisible) {
                // Elevate the current team card above others
                teamCard.addClass('team-card-elevated');

                dropdown.show();

                // Close dropdown when clicking outside
                $(document).on('click.remainingMembers', function(e) {
                    if (!$(e.target).closest('.team-more-container').length) {
                        dropdown.hide();
                        teamCard.removeClass('team-card-elevated');
                        $(document).off('click.remainingMembers');
                    }
                });
            }
        };

        // Global function to toggle vendor contacts dropdown
        window.toggleVendorContacts = function(element) {
            var dropdown = $(element).siblings('.vendor-contacts-dropdown');
            var isVisible = dropdown.is(':visible');
            var vendorCard = $(element).closest('.vendor-card');

            // Close all other dropdowns and reset elevations first
            $('.vendor-contacts-dropdown').hide();
            $('.remaining-members-dropdown').hide();
            $('.vendor-card').removeClass('vendor-card-elevated');
            $('.team-card').removeClass('team-card-elevated');

            if (!isVisible) {
                // Elevate the current vendor card above others
                vendorCard.addClass('vendor-card-elevated');

                dropdown.show();

                // Close dropdown when clicking outside
                $(document).on('click.vendorContacts', function(e) {
                    if (!$(e.target).closest('.vendor-contacts-container').length) {
                        dropdown.hide();
                        vendorCard.removeClass('vendor-card-elevated');
                        $(document).off('click.vendorContacts');
                    }
                });
            }
        };

        // Dynamic Panel Generator functionality (copied from BIA)
        function initializeDynamicPanels() {
            let panelCounter = 0;
            let currentEditingInput = null;

            // Elements
            const panelsContainer = $('#panels-container');
            const addPanelBtn = $('#add-panel-btn');
            const addFirstPanelBtn = $('#add-first-panel');
            const optionsModal = $('#options-modal');
            const optionsContainer = $('#options-container');
            const addOptionBtn = $('#add-option-btn');
            const saveOptionsBtn = $('#save-options');

            // Event listeners
            addPanelBtn.on('click', addPanel);
            addFirstPanelBtn.on('click', addPanel);

            $('.input-option').on('click', function () {
                const type = $(this).data('type');
                addInputToActivePanel(type);
            });

            addOptionBtn.on('click', addOptionField);
            saveOptionsBtn.on('click', saveOptions);

            function addPanel() {
                panelCounter++;
                const panelId = `dynamic-panel-${panelCounter}`;

                // Remove empty state if it exists
                $('.empty-state').hide();

                const panelHtml = `
                    <div class="card mb-3 dynamic-panel" id="${panelId}" data-panel-id="${panelCounter}">
                        <div class="card-header panel-header">
                            <h6 class="mb-0 d-flex justify-content-between align-items-center">
                                <span class="panel-title" ondblclick="editPanelTitle(this)">Panel ${panelCounter}</span>
                                <div class="panel-controls">
                                    <button type="button" class="btn btn-sm toggle-panel" title="Collapse/Expand">
                                        <i class="fas fa-minus"></i>
                                    </button>
                                    <button type="button" class="btn btn-sm delete-panel" title="Delete Panel">
                                        <i class="fas fa-trash"></i>
                                    </button>
                                </div>
                            </h6>
                        </div>
                        <div class="card-body panel-body">
                            <div class="row">
                                <div class="col-12">
                                    <p class="text-muted">Click on input types above to add elements to this panel.</p>
                                </div>
                            </div>
                        </div>
                    </div>
                `;

                panelsContainer.append(panelHtml);
                setActivePanel(panelId);

                // Add event listeners for the new panel
                $(`#${panelId} .toggle-panel`).on('click', function () {
                    const icon = $(this).find('i');
                    const panelBody = $(this).closest('.card').find('.card-body');

                    if (icon.hasClass('fa-minus')) {
                        icon.removeClass('fa-minus').addClass('fa-plus');
                        panelBody.hide();
                    } else {
                        icon.removeClass('fa-plus').addClass('fa-minus');
                        panelBody.show();
                    }
                });

                $(`#${panelId} .delete-panel`).on('click', function () {
                    if (confirm('Are you sure you want to delete this panel?')) {
                        $(this).closest('.card').remove();
                        if ($('.dynamic-panel').length === 0) {
                            showEmptyState();
                        }
                    }
                });
            }

            function setActivePanel(panelId) {
                $('.dynamic-panel').removeClass('active-panel').find('.card-header');
                $(`#${panelId}`).addClass('active-panel').find('.card-header');
            }

            function addInputToActivePanel(type) {
                const activePanel = $('.active-panel');
                if (activePanel.length === 0) {
                    abp.notify.warn('Please select a panel first by clicking on it');
                    return;
                }

                const panelBody = activePanel.find('.card-body');
                const inputId = `input-${Date.now()}`;

                let inputHtml = '';

                switch (type) {
                    case 'text':
                        inputHtml = createTextInput(inputId, 'Text Input');
                        break;
                    case 'number':
                        inputHtml = createNumberInput(inputId, 'Number Input');
                        break;
                    case 'email':
                        inputHtml = createEmailInput(inputId, 'Email Input');
                        break;
                    case 'password':
                        inputHtml = createPasswordInput(inputId, 'Password Input');
                        break;
                    case 'date':
                        inputHtml = createDateInput(inputId, 'Date Input');
                        break;
                    case 'textarea':
                        inputHtml = createTextareaInput(inputId, 'Text Area');
                        break;
                    case 'range':
                        inputHtml = createRangeInput(inputId, 'Range Slider');
                        break;
                    case 'color':
                        inputHtml = createColorInput(inputId, 'Color Picker');
                        break;
                    case 'file':
                        inputHtml = createFileInput(inputId, 'File Upload');
                        break;
                    case 'checkbox':
                        inputHtml = createCheckboxInput(inputId, 'Checkbox Options');
                        break;
                    case 'radio':
                        inputHtml = createRadioInput(inputId, 'Radio Options');
                        break;
                }

                // Remove the placeholder text if it exists
                panelBody.find('p.text-muted').remove();
                panelBody.append(inputHtml);

                // Add event listeners for the new input
                addInputEventListeners(inputId, type);
            }

            function createTextInput(inputId, label) {
                return `
                    <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="text">
                        <label for="${inputId}" class="form-label">${label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label " title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <input type="text" class="form-control" id="${inputId}" placeholder="Enter text">
                    </div>
                `;
            }

            function createNumberInput(inputId, label) {
                return `
                    <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="number">
                        <label for="${inputId}" class="form-label">${label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <input type="number" class="form-control" id="${inputId}" placeholder="Enter number">
                    </div>
                `;
            }

            function createEmailInput(inputId, label) {
                return `
                    <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="email">
                        <label for="${inputId}" class="form-label">${label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <input type="email" class="form-control" id="${inputId}" placeholder="Enter email">
                    </div>
                `;
            }

            function createPasswordInput(inputId, label) {
                return `
                    <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="password">
                        <label for="${inputId}" class="form-label">${label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <input type="password" class="form-control" id="${inputId}" placeholder="Enter password">
                    </div>
                `;
            }

            function createDateInput(inputId, label) {
                return `
                    <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="date">
                        <label for="${inputId}" class="form-label">${label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <input type="date" class="form-control" id="${inputId}">
                    </div>
                `;
            }

            function createTextareaInput(inputId, label) {
                return `
                    <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="textarea">
                        <label for="${inputId}" class="form-label">${label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <textarea class="form-control" id="${inputId}" rows="3" placeholder="Enter text"></textarea>
                    </div>
                `;
            }

            function createRangeInput(inputId, label) {
                return `
                    <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="range">
                        <label for="${inputId}" class="form-label">${label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <input type="range" class="form-control-range" id="${inputId}" min="0" max="100" value="50">
                        <small class="form-text text-muted">Value: <span id="${inputId}-value">50</span></small>
                    </div>
                `;
            }

            function createColorInput(inputId, label) {
                return `
                    <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="color">
                        <label for="${inputId}" class="form-label">${label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <input type="color" class="form-control form-control-color" id="${inputId}" value="#007bff">
                    </div>
                `;
            }

            function createFileInput(inputId, label) {
                return `
                    <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="file">
                        <label for="${inputId}" class="form-label">${label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <input type="file" class="form-control-file" id="${inputId}">
                    </div>
                `;
            }

            function createCheckboxInput(inputId, label) {
                return `
                    <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="checkbox">
                        <label class="form-label">${label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm configure-options" title="Configure Options">
                                <i class="fas fa-cog"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <div class="checkbox-options">
                            <div class="form-check">
                                <input class="form-check-input" type="checkbox" id="${inputId}-1" value="option1">
                                <label class="form-check-label" for="${inputId}-1">Option 1</label>
                            </div>
                            <div class="form-check">
                                <input class="form-check-input" type="checkbox" id="${inputId}-2" value="option2">
                                <label class="form-check-label" for="${inputId}-2">Option 2</label>
                            </div>
                        </div>
                    </div>
                `;
            }

            function createRadioInput(inputId, label) {
                return `
                    <div class="form-group input-group-custom" data-input-id="${inputId}" data-type="radio">
                        <label class="form-label">${label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm configure-options" title="Configure Options">
                                <i class="fas fa-cog"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <div class="radio-options">
                            <div class="form-check">
                                <input class="form-check-input" type="radio" name="${inputId}" id="${inputId}-1" value="option1">
                                <label class="form-check-label" for="${inputId}-1">Option 1</label>
                            </div>
                            <div class="form-check">
                                <input class="form-check-input" type="radio" name="${inputId}" id="${inputId}-2" value="option2">
                                <label class="form-check-label" for="${inputId}-2">Option 2</label>
                            </div>
                        </div>
                    </div>
                `;
            }

            function addInputEventListeners(inputId, type) {
                const inputGroup = $(`.input-group-custom[data-input-id="${inputId}"]`);

                // Remove input button
                inputGroup.find('.remove-input').on('click', function () {
                    if (confirm('Are you sure you want to remove this input?')) {
                        inputGroup.remove();
                    }
                });

                // Edit label button
                inputGroup.find('.edit-label').on('click', function () {
                    const label = inputGroup.find('.form-label');
                    const currentText = label.text();
                    const newText = prompt('Enter new label:', currentText);
                    if (newText && newText.trim() !== '') {
                        label.text(newText.trim());
                    }
                });

                // Configure options button (for checkbox and radio)
                inputGroup.find('.configure-options').on('click', function () {
                    currentEditingInput = inputGroup;
                    showOptionsModal(type);
                });

                // Range input value display
                if (type === 'range') {
                    inputGroup.find('input[type="range"]').on('input', function () {
                        inputGroup.find(`#${inputId}-value`).text($(this).val());
                    });
                }
            }

            function showOptionsModal(type) {
                optionsContainer.empty();

                const currentOptions = currentEditingInput.find('.form-check');
                currentOptions.each(function () {
                    const label = $(this).find('.form-check-label').text();
                    const value = $(this).find('.form-check-input').val();
                    addOptionField(label, value);
                });

                if (currentOptions.length === 0) {
                    addOptionField('Option 1', 'option1');
                    addOptionField('Option 2', 'option2');
                }

                optionsModal.modal('show');
            }

            function addOptionField(text = '', value = '') {
                const optionHtml = `
                    <div class="form-row align-items-center mb-2 option-item">
                        <div class="col-5">
                            <input type="text" class="form-control option-text" placeholder="Option text" value="${text}">
                        </div>
                        <div class="col-5">
                            <input type="text" class="form-control option-value" placeholder="Option value" value="${value}">
                        </div>
                        <div class="col-2">
                            <button type="button" class="btn btn-sm  remove-option">
                                <i class="fas fa-times"></i>
                            </button>
                        </div>
                    </div>
                `;

                optionsContainer.append(optionHtml);

                // Add remove option event listener
                optionsContainer.find('.remove-option').last().on('click', function () {
                    $(this).closest('.option-item').remove();
                });
            }

            function saveOptions() {
                if (!currentEditingInput) return;

                const type = currentEditingInput.data('type');
                const inputId = currentEditingInput.data('input-id');
                const optionsDiv = currentEditingInput.find(type === 'checkbox' ? '.checkbox-options' : '.radio-options');

                optionsDiv.empty();

                let optionCounter = 1;
                optionsContainer.find('.option-item').each(function () {
                    const text = $(this).find('.option-text').val().trim();
                    const value = $(this).find('.option-value').val().trim();

                    if (text && value) {
                        const optionId = `${inputId}-${optionCounter}`;
                        const inputType = type === 'checkbox' ? 'checkbox' : 'radio';
                        const nameAttr = type === 'radio' ? `name="${inputId}"` : '';

                        const optionHtml = `
                            <div class="form-check">
                                <input class="form-check-input" type="${inputType}" ${nameAttr} id="${optionId}" value="${value}">
                                <label class="form-check-label" for="${optionId}">${text}</label>
                            </div>
                        `;

                        optionsDiv.append(optionHtml);
                        optionCounter++;
                    }
                });

                optionsModal.modal('hide');
                currentEditingInput = null;
            }

            function showEmptyState() {
                panelsContainer.html(`
                    <div class="empty-state text-center py-4">
                        <i class="fas fa-inbox text-muted" style="font-size: 48px;"></i>
                        <p class="text-muted mt-3 mb-3">No panels created yet. Add your first panel to get started.</p>
                        <button type="button" id="add-first-panel" class="btn btn-primary btn-sm">
                            <i class="fas fa-plus mr-2"></i>Create First Panel
                        </button>
                    </div>
                `);

                $('#add-first-panel').on('click', addPanel);
            }

            // Click event to set active panel
            $(document).on('click', '.dynamic-panel', function () {
                setActivePanel($(this).attr('id'));
            });

            // Global function for editing panel titles
            window.editPanelTitle = function (element) {
                const currentTitle = $(element).text();
                const newTitle = prompt('Enter new panel title:', currentTitle);
                if (newTitle && newTitle.trim() !== '') {
                    $(element).text(newTitle.trim());
                }
            };

            // Serialize dynamic panels to JSON
            function serializeDynamicPanels() {
                const panels = [];

                $('.dynamic-panel').each(function () {
                    const panel = $(this);
                    const panelData = {
                        id: panel.attr('id'),
                        title: panel.find('.panel-title').text(),
                        collapsed: panel.find('.card-body').is(':hidden'),
                        inputs: []
                    };

                    // Serialize each input in the panel
                    panel.find('.input-group-custom').each(function () {
                        const inputGroup = $(this);
                        const inputData = {
                            id: inputGroup.data('input-id'),
                            type: inputGroup.data('type'),
                            label: inputGroup.find('.form-label').text()
                        };

                        // Get input value based on type
                        const inputElement = inputGroup.find('input, textarea, select').first();
                        if (inputElement.length) {
                            if (inputData.type === 'checkbox') {
                                inputData.options = [];
                                inputGroup.find('.checkbox-options .form-check').each(function () {
                                    const checkbox = $(this).find('input[type="checkbox"]');
                                    const label = $(this).find('.form-check-label').text();
                                    inputData.options.push({
                                        text: label,
                                        value: checkbox.val(),
                                        checked: checkbox.is(':checked')
                                    });
                                });
                            } else if (inputData.type === 'radio') {
                                inputData.options = [];
                                inputData.selectedValue = null;
                                inputGroup.find('.radio-options .form-check').each(function () {
                                    const radio = $(this).find('input[type="radio"]');
                                    const label = $(this).find('.form-check-label').text();
                                    inputData.options.push({
                                        text: label,
                                        value: radio.val()
                                    });
                                    if (radio.is(':checked')) {
                                        inputData.selectedValue = radio.val();
                                    }
                                });
                            } else {
                                inputData.value = inputElement.val();
                            }
                        }

                        panelData.inputs.push(inputData);
                    });

                    panels.push(panelData);
                });

                const dynamicJson = JSON.stringify({ panels: panels });
                $('#dynamicJson').val(dynamicJson);
                console.log('Serialized Dynamic Panels:', dynamicJson);
            }

            

            // Recreate a panel from saved data
            function recreatePanel(panelData) {
                const panelHtml = `
                    <div class="card mb-3 dynamic-panel" id="${panelData.id}" data-panel-id="${panelData.id.replace('dynamic-panel-', '')}">
                        <div class="card-header panel-header">
                            <h6 class="mb-0 d-flex justify-content-between align-items-center">
                                <span class="panel-title" ondblclick="editPanelTitle(this)">${panelData.title}</span>
                                <div class="panel-controls">
                                    <button type="button" class="btn btn-sm toggle-panel" title="Collapse/Expand">
                                        <i class="fas fa-${panelData.collapsed ? 'plus' : 'minus'}"></i>
                                    </button>
                                    <button type="button" class="btn btn-sm delete-panel" title="Delete Panel">
                                        <i class="fas fa-trash"></i>
                                    </button>
                                </div>
                            </h6>
                        </div>
                        <div class="card-body panel-body" style="${panelData.collapsed ? 'display: none;' : ''}">
                            <div class="row">
                                <div class="col-12">
                                    <!-- Inputs will be added here -->
                                </div>
                            </div>
                        </div>
                    </div>
                `;

                panelsContainer.append(panelHtml);

                const panel = $(`#${panelData.id}`);

                // Add event listeners for the recreated panel
                panel.find('.toggle-panel').on('click', function () {
                    const icon = $(this).find('i');
                    const panelBody = $(this).closest('.card').find('.card-body');

                    if (icon.hasClass('fa-minus')) {
                        icon.removeClass('fa-minus').addClass('fa-plus');
                        panelBody.hide();
                    } else {
                        icon.removeClass('fa-plus').addClass('fa-minus');
                        panelBody.show();
                    }
                });

                panel.find('.delete-panel').on('click', function () {
                    if (confirm('Are you sure you want to delete this panel?')) {
                        $(this).closest('.card').remove();
                        if ($('.dynamic-panel').length === 0) {
                            showEmptyState();
                        }
                    }
                });

                // Recreate inputs
                if (panelData.inputs && panelData.inputs.length > 0) {
                    const panelBody = panel.find('.card-body');
                    panelBody.find('p.text-muted').remove(); // Remove placeholder text

                    panelData.inputs.forEach(function (inputData) {
                        recreateInput(panelBody, inputData);
                    });
                }

                // Update panel counter to avoid ID conflicts
                const panelNumber = parseInt(panelData.id.replace('dynamic-panel-', ''));
                if (panelNumber >= panelCounter) {
                    panelCounter = panelNumber + 1;
                }
            }

            // Recreate an input from saved data
            function recreateInput(panelBody, inputData) {
                let inputHtml = '';

                switch (inputData.type) {
                    case 'text':
                        inputHtml = createTextInput(inputData.id, inputData.label);
                        break;
                    case 'number':
                        inputHtml = createNumberInput(inputData.id, inputData.label);
                        break;
                    case 'email':
                        inputHtml = createEmailInput(inputData.id, inputData.label);
                        break;
                    case 'password':
                        inputHtml = createPasswordInput(inputData.id, inputData.label);
                        break;
                    case 'date':
                        inputHtml = createDateInput(inputData.id, inputData.label);
                        break;
                    case 'textarea':
                        inputHtml = createTextareaInput(inputData.id, inputData.label);
                        break;
                    case 'range':
                        inputHtml = createRangeInput(inputData.id, inputData.label);
                        break;
                    case 'color':
                        inputHtml = createColorInput(inputData.id, inputData.label);
                        break;
                    case 'file':
                        inputHtml = createFileInput(inputData.id, inputData.label);
                        break;
                    case 'checkbox':
                        inputHtml = createCheckboxInputFromData(inputData);
                        break;
                    case 'radio':
                        inputHtml = createRadioInputFromData(inputData);
                        break;
                }

                panelBody.append(inputHtml);

                // Set the value for simple inputs
                if (inputData.value !== undefined && ['text', 'number', 'email', 'password', 'date', 'textarea', 'range', 'color'].includes(inputData.type)) {
                    const inputElement = panelBody.find(`#${inputData.id}`);
                    inputElement.val(inputData.value);

                    // Update range display if needed
                    if (inputData.type === 'range') {
                        panelBody.find(`#${inputData.id}-value`).text(inputData.value);
                    }
                }

                // Add event listeners for the recreated input
                addInputEventListeners(inputData.id, inputData.type);
            }

            // Create checkbox input from saved data
            function createCheckboxInputFromData(inputData) {
                let optionsHtml = '';
                if (inputData.options) {
                    inputData.options.forEach(function (option, index) {
                        const optionId = `${inputData.id}-${index + 1}`;
                        const checkedAttr = option.checked ? 'checked' : '';
                        optionsHtml += `
                            <div class="form-check">
                                <input class="form-check-input" type="checkbox" id="${optionId}" value="${option.value}" ${checkedAttr}>
                                <label class="form-check-label" for="${optionId}">${option.text}</label>
                            </div>
                        `;
                    });
                }

                return `
                    <div class="form-group input-group-custom" data-input-id="${inputData.id}" data-type="checkbox">
                        <label class="form-label">${inputData.label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm configure-options" title="Configure Options">
                                <i class="fas fa-cog"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <div class="checkbox-options">
                            ${optionsHtml}
                        </div>
                    </div>
                `;
            }

            // Create radio input from saved data
            function createRadioInputFromData(inputData) {
                let optionsHtml = '';
                if (inputData.options) {
                    inputData.options.forEach(function (option, index) {
                        const optionId = `${inputData.id}-${index + 1}`;
                        const checkedAttr = option.value === inputData.selectedValue ? 'checked' : '';
                        optionsHtml += `
                            <div class="form-check">
                                <input class="form-check-input" type="radio" name="${inputData.id}" id="${optionId}" value="${option.value}" ${checkedAttr}>
                                <label class="form-check-label" for="${optionId}">${option.text}</label>
                            </div>
                        `;
                    });
                }

                return `
                    <div class="form-group input-group-custom" data-input-id="${inputData.id}" data-type="radio">
                        <label class="form-label">${inputData.label}</label>
                        <div class="input-actions mb-2">
                            <button type="button" class="btn btn-sm edit-label" title="Edit Label">
                                <i class="fas fa-edit"></i>
                            </button>
                            <button type="button" class="btn btn-sm configure-options" title="Configure Options">
                                <i class="fas fa-cog"></i>
                            </button>
                            <button type="button" class="btn btn-sm remove-input" title="Remove Input">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                        <div class="radio-options">
                            ${optionsHtml}
                        </div>
                    </div>
                `;
            }

            // Serialize dynamic panels before saving (will be called during form submission)
            window.serializeDynamicPanels = serializeDynamicPanels;
        }

    };
})(jQuery);