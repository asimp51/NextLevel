ï»¿(function ($) {
    app.modals.CreateOrEditBCPlanModal = function () {

        var _bcPlansService = abp.services.app.bcPlans;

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
            
            // Initialize BCP Builder functionality
            initializeBCPBuilder();
        };
        
        function initializeBCPBuilder() {
            var modal = _modalManager.getModal();
            
            // Initialize Select2 for multiselect dropdowns
            modal.find('#recoveryStrategiesSelect, #linkedProcessesSelect, #tblTeamId').select2({
                placeholder: 'Select options...',
                width: '100%'
            });
            
            // Make table rows sortable
            modal.find('#raciTableBody').sortable({
                handle: '.drag-handle',
                helper: 'clone',
                placeholder: 'ui-sortable-placeholder',
                axis: 'y',
                cursor: 'move',
                tolerance: 'pointer',
                start: function(e, ui) {
                    ui.placeholder.html('<td colspan="' + ui.item.find('td').length + '"></td>');
                }
            });
            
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

            modal.find('.cell-dropzone').droppable({
                accept: '.raci-tag',
                drop: function (event, ui) {
                    const tagType = ui.draggable.text();
                    const existingTag = $(this).find('.raci-tag.' + tagType);

                    if (existingTag.length === 0) {
                        const newTag = ui.draggable.clone();
                        newTag.removeClass('ui-draggable').draggable({
                            revert: true
                        });

                        // Add remove functionality
                        newTag.on('dblclick', function () {
                            $(this).remove();
                        });

                        $(this).append(newTag);
                    }
                }
            });

            // Add new task
            modal.find('#add-task').on('click', function (e) {
                e.preventDefault();
                const taskName = $('#new-task').val().trim();
                if (taskName) {
                    const rowCount = $('#raci-table tbody tr').length + 1;
                    const colCount = $('#raci-table thead th').length - 2; // Subtract Roles & Responsibilities and Time Frame columns

                    let cells = '';
                    for (let i = 1; i <= colCount; i++) {
                        cells += `<td><div class="cell-dropzone" data-row="${rowCount}" data-col="${i + 1}"></div></td>`;
                    }

                    const $newRow = $(`
                        <tr>
                            <td><span class="drag-handle">â†”</span>${taskName} <a href="#" class="remove-row">Ã—</a></td>
                            <td><input type="text" class="time-frame" placeholder="Enter time frame"></td>
                            ${cells}
                        </tr>
                    `);

                    modal.find('#raci-table tbody').append($newRow);

                    // Make new drop zones droppable
                    $newRow.find('.cell-dropzone').droppable({
                        accept: '.raci-tag',
                        drop: function (event, ui) {
                            const tagType = ui.draggable.text();
                            const existingTag = $(this).find('.raci-tag.' + tagType);

                            if (existingTag.length === 0) {
                                const newTag = ui.draggable.clone();
                                newTag.removeClass('ui-draggable').draggable({
                                    revert: true
                                });

                                newTag.on('dblclick', function () {
                                    $(this).remove();
                                });

                                $(this).append(newTag);
                            }
                        }
                    });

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
                        $(this).find('td:last .cell-dropzone').droppable({
                            accept: '.raci-tag',
                            drop: function (event, ui) {
                                const tagType = ui.draggable.text();
                                const existingTag = $(this).find('.raci-tag.' + tagType);

                                if (existingTag.length === 0) {
                                    const newTag = ui.draggable.clone();
                                    newTag.removeClass('ui-draggable').draggable({
                                        revert: true
                                    });

                                    newTag.on('dblclick', function () {
                                        $(this).remove();
                                    });

                                    $(this).append(newTag);
                                }
                            }
                        });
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

            // Make the table header sortable for columns (excluding first two columns)
            modal.find('#raci-table thead tr').sortable({
                items: '> th:not(:first-child):not(:nth-child(2))',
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
                            const $cells = $row.children('td').not(':first').not(':nth-child(2)').detach();
                            const $firstCell = $row.children('td:first').detach();
                            const $secondCell = $row.children('td:nth-child(2)').detach();

                            $row.append($firstCell);
                            $row.append($secondCell);

                            // Get the new order of columns from the header (excluding first two columns)
                            const newOrder = [];
                            modal.find('#raci-table thead th').each(function (index) {
                                if (index > 1) {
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
                            if (index > 1) {
                                $(this).data('column', index);
                                $(this).find('.remove-column').data('column', index);
                            }
                        });

                        // Update data-col attributes in cells
                        modal.find('#raci-table tbody td').each(function () {
                            const colIndex = $(this).index();
                            if (colIndex > 1) {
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
                if (index > 1) { // Skip first two columns (Roles & Responsibilities and Time Frame)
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
                updateBCPView();
                loadRaciMatrixForEdit();
            }, 500);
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
                        modal.find('#raciTableBody').empty();
                        
                        // Rebuild header
                        var headerHtml = '<tr><th>Activities / Roles</th>';
                        headers.forEach(function(header) {
                            headerHtml += '<th>' + header + '</th>';
                        });
                        headerHtml += '</tr>';
                        modal.find('#raciMatrix thead').html(headerHtml);
                        
                        // Rebuild table body
                        activities.forEach(function(activity) {
                            var rowHtml = '<tr data-activity="' + (activity.activity || activity.name.toLowerCase().replace(/\s+/g, '-')) + '">';
                            rowHtml += '<td><span class="drag-handle">â‹®â‹®</span>' + activity.name + '</td>';
                            
                            activity.roles.forEach(function(roleData) {
                                var responsibility = roleData.responsibility || '';
                                var cssClass = responsibility ? 'raci-cell ' + responsibility : 'raci-cell';
                                rowHtml += '<td class="' + cssClass + '">' + responsibility + '</td>';
                            });
                            
                            rowHtml += '</tr>';
                            modal.find('#raciTableBody').append(rowHtml);
                        });
                        
                        // Re-initialize sortable after rebuilding
                        modal.find('#raciTableBody').sortable('destroy');
                        modal.find('#raciTableBody').sortable({
                            handle: '.drag-handle',
                            helper: 'clone',
                            placeholder: 'ui-sortable-placeholder',
                            axis: 'y',
                            cursor: 'move',
                            tolerance: 'pointer',
                            start: function(e, ui) {
                                ui.placeholder.html('<td colspan="' + ui.item.find('td').length + '"></td>');
                            }
                        });
                    }
                } catch (e) {
                    console.log('Error parsing RACI matrix data:', e);
                    // Keep default matrix if parsing fails
                }
            }
            
            // Load pre-selected values for multi-select dropdowns
            loadMultiSelectValues();
        }
        
        function loadMultiSelectValues() {
            var modal = _modalManager.getModal();
            
            // Load recovery strategies
            var recoveryStrategiesInput = modal.find('input[name="recoveryStrategies"]');
            if (recoveryStrategiesInput.length > 0 && recoveryStrategiesInput.val()) {
                var recoveryStrategiesText = recoveryStrategiesInput.val();
                // Try to match text with option values
                modal.find('#recoveryStrategiesSelect option').each(function() {
                    if (recoveryStrategiesText.includes($(this).text())) {
                        $(this).prop('selected', true);
                    }
                });
                modal.find('#recoveryStrategiesSelect').trigger('change');
            }
            
            // Load linked processes
            var linkedProcessInput = modal.find('input[name="linkedProcess"]');
            if (linkedProcessInput.length > 0 && linkedProcessInput.val()) {
                var linkedProcessText = linkedProcessInput.val();
                modal.find('#linkedProcessesSelect option').each(function() {
                    if (linkedProcessText.includes($(this).text())) {
                        $(this).prop('selected', true);
                    }
                });
                modal.find('#linkedProcessesSelect').trigger('change');
            }
            
            // Load teams
            var teamsInput = modal.find('input[name="teams"]');
            if (teamsInput.length > 0 && teamsInput.val()) {
                var teamsText = teamsInput.val();
                modal.find('#tblTeamId option').each(function() {
                    if (teamsText.includes($(this).text())) {
                        $(this).prop('selected', true);
                    }
                });
                modal.find('#tblTeamId').trigger('change');
            }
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
            if ($('#BCPlan_TblTeamId').prop('required') && $('#BCPlan_TblTeamId').val() == '') {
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

            var modal = _modalManager.getModal();
            var bcPlan = _$bcPlanInformationForm.serializeFormToObject();
            
            // Collect RACI matrix data
            var raciMatrixData = {
                headers: [],
                activities: []
            };
            
            // Collect headers (roles)
            modal.find('#raciMatrix thead tr th').each(function(index) {
                if (index > 0) { // Skip first column (Activities/Roles)
                    raciMatrixData.headers.push($(this).text());
                }
            });
            
            // Collect activities and responsibilities
            modal.find('#raciTableBody tr').each(function() {
                var rowData = {
                    activity: $(this).data('activity'),
                    name: $(this).find('td:first').text().replace('â‹®â‹®', '').trim(),
                    roles: []
                };
                $(this).find('.raci-cell').each(function(index) {
                    var headerText = modal.find('#raciMatrix thead tr th').eq(index + 1).text();
                    rowData.roles.push({
                        role: headerText,
                        responsibility: $(this).text()
                    });
                });
                raciMatrixData.activities.push(rowData);
            });
            
            // Collect recovery strategies
            var selectedRecoveryStrategies = modal.find('#recoveryStrategiesSelect').val() || [];
            var recoveryStrategiesText = modal.find('#recoveryStrategiesSelect option:selected').map(function() {
                return $(this).text();
            }).get().join(', ');
            
            // Collect linked processes
            var selectedLinkedProcesses = modal.find('#linkedProcessesSelect').val() || [];
            var linkedProcessesText = modal.find('#linkedProcessesSelect option:selected').map(function() {
                return $(this).text();
            }).get().join(', ');
            
            // Collect teams
            var selectedTeams = modal.find('#tblTeamId').val() || [];
            var teamsText = modal.find('#tblTeamId option:selected').map(function() {
                return $(this).text();
            }).get().join(', ');
            
            // Add BCP Builder data to bcPlan object
            bcPlan.disruptionJson = JSON.stringify(raciMatrixData);
            bcPlan.recoveryStrategies = recoveryStrategiesText;
            bcPlan.linkedProcess = linkedProcessesText;
            bcPlan.teams = teamsText;
            
			 _modalManager.setBusy(true);
			 _bcPlansService.createOrEdit(
				bcPlan
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCPlanModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);