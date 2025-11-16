(function () {
    $(function () {
        var _checklistDetailsService = abp.services.app.checklistDetails;

        var departments = []; // Will hold all departments from API
        var departmentColumns = []; // Track added department columns
        var currentProcessCell = null; // Track which cell is being edited for process selection

        // Initialize
        loadDepartments();
        setupEventHandlers();

        // Load departments from API
        function loadDepartments() {
            _checklistDetailsService.getAllDepartmentsForLookup().done(function (result) {
                departments = result;
            });
        }

        // Setup all event handlers
        function setupEventHandlers() {
            // Checkbox change handlers
            $('#IsClause').change(handleClauseCheckboxChange);
            $('#IsProcess').change(handleProcessCheckboxChange);

            // Button handlers
            $('#addRowBtn').click(addNewRow);
            $('#addDepartmentBtn').click(showDepartmentAutocomplete);
            $('#saveBtn').click(saveChecklist);

            // Initialize table visibility
            handleClauseCheckboxChange();
            handleProcessCheckboxChange();
        }

        // Handle Clause checkbox change
        function handleClauseCheckboxChange() {
            var isClauseChecked = $('#IsClause').is(':checked');

            if (isClauseChecked) {
                // Show table and toolbar
                $('#tableToolbar').show();
                $('#checklistTableContainer').show();

                // Add Select Clause column if not exists
                if ($('.clause-column-header').length === 0) {
                    $('#tableHeaderRow').append('<th class="clause-column-header" style="width: 100px;">Select Clause</th>');

                    // Add clause cells to existing rows
                    $('#checklistTableBody tr').each(function() {
                        $(this).append('<td class="clause-cell" data-selected="false"></td>');
                    });
                }
            } else {
                // Remove Select Clause column
                $('.clause-column-header').remove();
                $('.clause-cell').remove();

                // Hide table if process is also unchecked
                if (!$('#IsProcess').is(':checked')) {
                    $('#tableToolbar').hide();
                    $('#checklistTableContainer').hide();
                }
            }
        }

        // Handle Process checkbox change
        function handleProcessCheckboxChange() {
            var isProcessChecked = $('#IsProcess').is(':checked');

            if (isProcessChecked) {
                // Show table, toolbar, and add department button
                $('#tableToolbar').show();
                $('#checklistTableContainer').show();
                $('#addDepartmentBtn').show();
            } else {
                // Hide add department button and remove all department columns
                $('#addDepartmentBtn').hide();
                removeDepartmentColumns();

                // Hide table if clause is also unchecked
                if (!$('#IsClause').is(':checked')) {
                    $('#tableToolbar').hide();
                    $('#checklistTableContainer').hide();
                }
            }
        }

        // Remove all department columns
        function removeDepartmentColumns() {
            $('.dept-column-header').remove();
            $('.process-cell').remove();
            departmentColumns = [];
        }

        // Add new row to table
        function addNewRow() {
            var isClauseChecked = $('#IsClause').is(':checked');
            var rowIndex = $('#checklistTableBody tr').length;

            var rowHtml = '<tr data-row-index="' + rowIndex + '">';

            // Actions column
            rowHtml += '<td style="text-align: center;">';
            rowHtml += '<button type="button" class="btn btn-sm btn-danger remove-row-btn" title="Remove Row">';
            rowHtml += '<i class="fa fa-trash"></i>';
            rowHtml += '</button>';
            rowHtml += '</td>';

            // Main Clause, Sub Clause, Questions (editable)
            rowHtml += '<td contenteditable="true" class="main-clause-cell"></td>';
            rowHtml += '<td contenteditable="true" class="sub-clause-cell"></td>';
            rowHtml += '<td contenteditable="true" class="question-cell"></td>';

            // Select Clause column (if clause mode)
            if (isClauseChecked) {
                rowHtml += '<td class="clause-cell" data-selected="false"></td>';
            }

            // Department columns (if process mode)
            departmentColumns.forEach(function(dept) {
                rowHtml += '<td class="process-cell" data-dept-id="' + dept.id + '" data-process-ids=""></td>';
            });

            rowHtml += '</tr>';

            $('#checklistTableBody').append(rowHtml);

            // Attach event handlers to new row
            attachRowEventHandlers($('#checklistTableBody tr:last'));
        }

        // Attach event handlers to a row
        function attachRowEventHandlers($row) {
            // Remove row button
            $row.find('.remove-row-btn').click(function() {
                $row.remove();
            });

            // Clause cell click
            $row.find('.clause-cell').click(function() {
                toggleClauseSelection($(this));
            });

            // Process cell click
            $row.find('.process-cell').click(function() {
                showProcessDropdown($(this));
            });
        }

        // Toggle clause selection (X mark)
        function toggleClauseSelection($cell) {
            var isSelected = $cell.data('selected') === 'true';

            if (isSelected) {
                $cell.html('');
                $cell.data('selected', 'false');
            } else {
                $cell.html('<span class="selected-clause-badge">✓</span>');
                $cell.data('selected', 'true');
            }
        }

        // Show department autocomplete
        function showDepartmentAutocomplete() {
            // Create autocomplete input
            var autocompleteHtml = '<div class="dept-autocomplete-container">';
            autocompleteHtml += '<input type="text" class="form-control form-control-sm" id="deptAutocompleteInput" placeholder="Type to search department...">';
            autocompleteHtml += '<div class="dept-autocomplete-results" id="deptAutocompleteResults"></div>';
            autocompleteHtml += '</div>';

            abp.message.info('', 'Add Department', {
                html: autocompleteHtml,
                buttons: {
                    cancel: {
                        text: 'Cancel',
                        className: 'btn-secondary'
                    }
                }
            });

            // Setup autocomplete behavior
            setTimeout(function() {
                setupDepartmentAutocomplete();
            }, 100);
        }

        // Setup department autocomplete behavior
        function setupDepartmentAutocomplete() {
            var $input = $('#deptAutocompleteInput');
            var $results = $('#deptAutocompleteResults');

            $input.on('input', function() {
                var searchTerm = $(this).val().toLowerCase();

                if (searchTerm.length < 2) {
                    $results.hide();
                    return;
                }

                var filteredDepts = departments.filter(function(dept) {
                    return dept.displayText.toLowerCase().indexOf(searchTerm) !== -1;
                });

                if (filteredDepts.length > 0) {
                    var resultsHtml = '';
                    filteredDepts.forEach(function(dept) {
                        resultsHtml += '<div class="dept-autocomplete-item" data-dept-id="' + dept.id + '" data-dept-name="' + dept.displayText + '">';
                        resultsHtml += dept.displayText;
                        resultsHtml += '</div>';
                    });

                    $results.html(resultsHtml).show();

                    // Click handler for autocomplete items
                    $('.dept-autocomplete-item').click(function() {
                        var deptId = $(this).data('dept-id');
                        var deptName = $(this).data('dept-name');
                        addDepartmentColumn(deptId, deptName);
                        $('.bootbox').modal('hide');
                    });
                } else {
                    $results.hide();
                }
            });

            $input.focus();
        }

        // Add department column to table
        function addDepartmentColumn(deptId, deptName) {
            // Check if department already added
            if (departmentColumns.some(function(d) { return d.id === deptId; })) {
                abp.notify.warn('Department already added');
                return;
            }

            departmentColumns.push({ id: deptId, name: deptName });

            // Add header
            var headerHtml = '<th class="dept-column-header department-header" data-dept-id="' + deptId + '">';
            headerHtml += deptName;
            headerHtml += '<button type="button" class="btn btn-xs btn-danger remove-dept-btn" data-dept-id="' + deptId + '" title="Remove Department">';
            headerHtml += '<i class="fa fa-times"></i>';
            headerHtml += '</button>';
            headerHtml += '</th>';

            $('#tableHeaderRow').append(headerHtml);

            // Add cells to existing rows
            $('#checklistTableBody tr').each(function() {
                var cellHtml = '<td class="process-cell" data-dept-id="' + deptId + '" data-process-ids=""></td>';
                $(this).append(cellHtml);

                // Attach click handler
                $(this).find('.process-cell:last').click(function() {
                    showProcessDropdown($(this));
                });
            });

            // Attach remove button handler
            $('.remove-dept-btn[data-dept-id="' + deptId + '"]').click(function() {
                removeDepartmentColumn(deptId);
            });
        }

        // Remove department column
        function removeDepartmentColumn(deptId) {
            // Remove from array
            departmentColumns = departmentColumns.filter(function(d) { return d.id !== deptId; });

            // Remove header
            $('.dept-column-header[data-dept-id="' + deptId + '"]').remove();

            // Remove cells
            $('.process-cell[data-dept-id="' + deptId + '"]').remove();
        }

        // Show process dropdown for a cell
        function showProcessDropdown($cell) {
            var deptId = $cell.data('dept-id');
            currentProcessCell = $cell;

            // Load processes for this department
            _checklistDetailsService.getProcessesByDepartment(deptId).done(function(processes) {
                if (processes.length === 0) {
                    abp.notify.info('No processes found for this department');
                    return;
                }

                // Get currently selected process IDs
                var selectedIds = ($cell.data('process-ids') || '').split(',').filter(function(id) { return id !== ''; });

                // Create dropdown HTML
                var dropdownHtml = '<div style="max-height: 300px; overflow-y: auto;">';
                processes.forEach(function(process) {
                    var isChecked = selectedIds.indexOf(process.id.toString()) !== -1;
                    dropdownHtml += '<div class="custom-control custom-checkbox">';
                    dropdownHtml += '<input type="checkbox" class="custom-control-input process-checkbox" id="proc_' + process.id + '" value="' + process.id + '" ' + (isChecked ? 'checked' : '') + '>';
                    dropdownHtml += '<label class="custom-control-label" for="proc_' + process.id + '">' + process.processName + '</label>';
                    dropdownHtml += '</div>';
                });
                dropdownHtml += '</div>';

                abp.message.info('', 'Select Processes', {
                    html: dropdownHtml,
                    buttons: {
                        cancel: {
                            text: 'Cancel',
                            className: 'btn-secondary'
                        },
                        ok: {
                            text: 'Save',
                            className: 'btn-primary',
                            callback: function() {
                                saveProcessSelection();
                            }
                        }
                    }
                });
            });
        }

        // Save selected processes
        function saveProcessSelection() {
            var selectedIds = [];
            var selectedNames = [];

            $('.process-checkbox:checked').each(function() {
                selectedIds.push($(this).val());
                selectedNames.push($(this).next('label').text());
            });

            // Update cell data
            currentProcessCell.data('process-ids', selectedIds.join(','));

            // Update cell display
            if (selectedIds.length > 0) {
                var tagsHtml = '<div class="process-tags">';
                selectedNames.forEach(function(name) {
                    tagsHtml += '<span class="process-tag">' + name + '</span>';
                });
                tagsHtml += '</div>';
                currentProcessCell.html(tagsHtml);
            } else {
                currentProcessCell.html('');
            }
        }

        // Save checklist
        function saveChecklist() {
            var checklistData = collectChecklistData();

            if (!validateChecklistData(checklistData)) {
                return;
            }

            abp.ui.setBusy();

            _checklistDetailsService.createOrEdit(checklistData).done(function() {
                abp.notify.success('Checklist saved successfully');
                window.location.href = '/App/InternalAuditSchedules/Setup';
            }).always(function() {
                abp.ui.clearBusy();
            });
        }

        // Collect all checklist data
        function collectChecklistData() {
            var checklistId = $('#ChecklistDetailInformationsForm input[name="id"]').val() || null;

            // Build JSON structure
            var jsonData = {
                isClause: $('#IsClause').is(':checked'),
                isProcess: $('#IsProcess').is(':checked'),
                departments: [],
                rows: []
            };

            // Add departments
            departmentColumns.forEach(function(dept) {
                jsonData.departments.push({
                    id: dept.id,
                    name: dept.name
                });
            });

            // Add rows
            $('#checklistTableBody tr').each(function() {
                var $row = $(this);
                var mainClause = $row.find('.main-clause-cell').text().trim();
                var subClause = $row.find('.sub-clause-cell').text().trim();
                var question = $row.find('.question-cell').text().trim();

                if (!question) return; // Skip empty rows

                var rowData = {
                    mainClause: mainClause,
                    subClause: subClause,
                    question: question,
                    isClauseSelected: false,
                    processes: []
                };

                // Get clause selection
                if (jsonData.isClause) {
                    rowData.isClauseSelected = $row.find('.clause-cell').data('selected') === 'true';
                }

                // Get process selections per department
                if (jsonData.isProcess) {
                    $row.find('.process-cell').each(function() {
                        var deptId = $(this).data('dept-id');
                        var processIds = $(this).data('process-ids') || '';

                        if (processIds) {
                            rowData.processes.push({
                                departmentId: deptId,
                                processIds: processIds
                            });
                        }
                    });
                }

                jsonData.rows.push(rowData);
            });

            // Return DTO structure
            return {
                id: checklistId,
                checklistName: $('#ChecklistDetailInformationsForm input[name="ChecklistName"]').val(),
                description: $('#ChecklistDetailInformationsForm input[name="Description"]').val(),
                isClause: jsonData.isClause,
                isProcess: jsonData.isProcess,
                jsonData: JSON.stringify(jsonData)
            };
        }

        // Validate checklist data
        function validateChecklistData(data) {
            if (!data.isClause && !data.isProcess) {
                abp.notify.warn('Please select at least one mode (Clause or Process)');
                return false;
            }

            var jsonData = JSON.parse(data.jsonData);
            if (jsonData.rows.length === 0) {
                abp.notify.warn('Please add at least one question');
                return false;
            }

            return true;
        }
    });
})();
