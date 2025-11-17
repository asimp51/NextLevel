(function () {
    $(function () {
        var _checklistDetailsService = abp.services.app.checklistDetails;

        var departments = []; // Will hold all departments from API
        var departmentColumns = []; // Track added department columns
        var currentProcessCell = null; // Track which cell is being edited for process selection
        var processNamesCache = {}; // Cache process names {processId: processName}

        // Initialize
        loadDepartments();
        setupEventHandlers();
        loadExistingChecklist(); // Load existing data if editing

        // Load departments from API
        function loadDepartments() {
            _checklistDetailsService.getAllDepartmentsForLookup().done(function (result) {
                departments = result;
            });
        }

        // Load existing checklist for editing
        function loadExistingChecklist() {
            var existingJsonData = $('#ExistingJsonData').val();
            if (existingJsonData) {
                try {
                    var jsonData = JSON.parse(existingJsonData);
                    populateTableFromJson(jsonData);
                } catch (e) {
                    console.error('Failed to parse existing JSON data:', e);
                }
            }
            // If no JSON data (new checklist), don't auto-check any checkbox
            // User must manually select Clause or Process mode
        }

        // Populate HTML table from hierarchical JSON
        function populateTableFromJson(jsonData) {
            // Set checkboxes based on what type of data exists (only when editing existing data)
            var hasClauseData = jsonData.clauses && jsonData.clauses.length > 0;
            var hasProcessData = jsonData.departments && jsonData.departments.length > 0;

            // Only auto-check checkboxes if there is actual data
            if (hasClauseData) {
                $('#IsClause').prop('checked', true).trigger('change');
                populateClauseData(jsonData.clauses);
            }

            if (hasProcessData) {
                $('#IsProcess').prop('checked', true).trigger('change');
                populateProcessData(jsonData.departments);
            }

            // If no data exists in JSON (empty object), don't check any checkbox
            // User will manually select which mode to use
        }

        // Populate table with clause data
        function populateClauseData(clauses) {
            var lastMainClause = '';
            var lastSubClause = '';

            clauses.forEach(function(clause) {
                clause.subClauses.forEach(function(subClause) {
                    subClause.questions.forEach(function(questionObj, questionIndex) {
                        // Only show mainClause on first question of this main clause
                        var displayMainClause = '';
                        if (clause.mainClause !== lastMainClause) {
                            displayMainClause = clause.mainClause;
                            lastMainClause = clause.mainClause;
                            lastSubClause = ''; // Reset sub clause tracking when main clause changes
                        }

                        // Only show subClause on first question of this sub clause
                        var displaySubClause = '';
                        if (subClause.subClause !== lastSubClause) {
                            displaySubClause = subClause.subClause;
                            lastSubClause = subClause.subClause;
                        }

                        addRowWithData(
                            displayMainClause,
                            displaySubClause,
                            questionObj.question,
                            questionObj.isClauseSelected || false,
                            {}
                        );
                    });
                });
            });
        }

        // Populate table with process data
        function populateProcessData(depts) {
            // First, add all department columns
            depts.forEach(function(dept) {
                addDepartmentColumn(dept.departmentId, dept.departmentName);
            });

            // Build a map of all questions with their process assignments
            var questionMap = {}; // key: question text -> { processSelections }
            var questionOrder = [];

            depts.forEach(function(dept) {
                dept.processes.forEach(function(process) {
                    // Cache process names
                    processNamesCache[process.processId] = process.processName;

                    process.questions.forEach(function(questionObj) {
                        var key = questionObj.question;

                        if (!questionMap[key]) {
                            questionMap[key] = {
                                question: questionObj.question,
                                processSelections: {} // deptId -> [processIds]
                            };
                            questionOrder.push(key); // Maintain order for new questions
                        }

                        if (!questionMap[key].processSelections[dept.departmentId]) {
                            questionMap[key].processSelections[dept.departmentId] = [];
                        }
                        questionMap[key].processSelections[dept.departmentId].push({
                            id: process.processId,
                            name: process.processName
                        });
                    });
                });
            });

            // Check if there are existing rows (from clause data)
            var $existingRows = $('#checklistTableBody tr');

            if ($existingRows.length > 0) {
                // Update existing rows with process selections
                $existingRows.each(function() {
                    var $row = $(this);
                    var questionText = $row.find('.question-cell').text().trim();

                    if (questionMap[questionText]) {
                        // Found matching question, update process cells
                        var processSelections = questionMap[questionText].processSelections;

                        $row.find('.process-cell').each(function() {
                            var $cell = $(this);
                            var deptId = $cell.data('dept-id');

                            if (processSelections[deptId]) {
                                var ids = [];
                                var names = [];
                                processSelections[deptId].forEach(function(p) {
                                    ids.push(p.id);
                                    names.push(p.name);
                                    processNamesCache[p.id] = p.name;
                                });

                                // Update cell data
                                $cell.data('process-ids', ids.join(','));

                                // Update cell display
                                if (names.length > 0) {
                                    var tagsHtml = '<div class="process-tags">';
                                    names.forEach(function(name) {
                                        tagsHtml += '<span class="process-tag">' + name + '</span>';
                                    });
                                    tagsHtml += '</div>';
                                    $cell.html(tagsHtml);
                                }
                            }
                        });

                        // Mark as processed
                        delete questionMap[questionText];
                    }
                });

                // Add rows for questions that don't exist in table yet
                questionOrder.forEach(function(key) {
                    if (questionMap[key]) {
                        var qData = questionMap[key];
                        addRowWithData(
                            '',
                            '',
                            qData.question,
                            false,
                            qData.processSelections
                        );
                    }
                });
            } else {
                // No existing rows, add all questions as new rows
                questionOrder.forEach(function(key) {
                    var qData = questionMap[key];
                    addRowWithData(
                        '',
                        '',
                        qData.question,
                        false,
                        qData.processSelections
                    );
                });
            }
        }

        // Add a row with pre-filled data
        function addRowWithData(mainClause, subClause, question, isClauseSelected, processSelections) {
            var isClauseChecked = $('#IsClause').is(':checked');
            var isProcessChecked = $('#IsProcess').is(':checked');
            var rowIndex = $('#checklistTableBody tr').length;

            var rowHtml = '<tr data-row-index="' + rowIndex + '">';

            // Actions column
            rowHtml += '<td style="text-align: center;">';
            rowHtml += '<button type="button" class="btn btn-sm btn-danger remove-row-btn" title="Remove Row">';
            rowHtml += '<i class="fa fa-trash"></i>';
            rowHtml += '</button>';
            rowHtml += '</td>';

            // Main Clause, Sub Clause, Questions (editable)
            // Hide Main Clause and Sub Clause if only Process mode is active
            var hideClauseColumns = isProcessChecked && !isClauseChecked;
            var clauseColumnStyle = hideClauseColumns ? ' style="display: none;"' : '';

            rowHtml += '<td contenteditable="true" class="main-clause-cell"' + clauseColumnStyle + '>' + (mainClause || '') + '</td>';
            rowHtml += '<td contenteditable="true" class="sub-clause-cell"' + clauseColumnStyle + '>' + (subClause || '') + '</td>';
            rowHtml += '<td contenteditable="true" class="question-cell">' + (question || '') + '</td>';

            // Select Clause column (if clause mode) - Always insert after Question column
            if (isClauseChecked) {
                var selectedAttr = isClauseSelected ? 'true' : 'false';
                var selectedHtml = isClauseSelected ? '<span class="selected-clause-badge">✓</span>' : '';
                rowHtml += '<td class="clause-cell" data-selected="' + selectedAttr + '">' + selectedHtml + '</td>';
            }

            // Department columns (if process mode)
            departmentColumns.forEach(function(dept) {
                var processIds = '';
                var processTagsHtml = '';

                if (processSelections && processSelections[dept.id]) {
                    var ids = [];
                    var names = [];
                    processSelections[dept.id].forEach(function(p) {
                        ids.push(p.id);
                        names.push(p.name);
                        processNamesCache[p.id] = p.name;
                    });
                    processIds = ids.join(',');

                    if (names.length > 0) {
                        processTagsHtml = '<div class="process-tags">';
                        names.forEach(function(name) {
                            processTagsHtml += '<span class="process-tag">' + name + '</span>';
                        });
                        processTagsHtml += '</div>';
                    }
                }

                rowHtml += '<td class="process-cell" data-dept-id="' + dept.id + '" data-process-ids="' + processIds + '">' + processTagsHtml + '</td>';
            });

            rowHtml += '</tr>';

            $('#checklistTableBody').append(rowHtml);

            // Attach event handlers to new row
            attachRowEventHandlers($('#checklistTableBody tr:last'));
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

            // Initialize table visibility (skip validation on initial load)
            initializeTableVisibility();

            // Setup column paste context menu
            setupColumnPasteContextMenu();
        }

        // Initialize table visibility without enforcing "at least one checked" rule
        function initializeTableVisibility() {
            var isClauseChecked = $('#IsClause').is(':checked');
            var isProcessChecked = $('#IsProcess').is(':checked');

            // Only show table and columns if checkboxes are already checked (from existing data)
            if (isClauseChecked || isProcessChecked) {
                $('#tableToolbar').show();
                $('#checklistTableContainer').show();

                if (isClauseChecked) {
                    $('.main-clause-header, .main-clause-cell').show();
                    $('.sub-clause-header, .sub-clause-cell').show();
                }

                if (isProcessChecked) {
                    $('#addDepartmentBtn').show();
                    if (!isClauseChecked) {
                        $('.main-clause-header, .main-clause-cell').hide();
                        $('.sub-clause-header, .sub-clause-cell').hide();
                    }
                }
            }
            // If no checkbox is checked (new checklist), keep everything hidden
            // User must manually select a mode
        }

        // Setup right-click context menu for pasting column data
        function setupColumnPasteContextMenu() {
            // Create custom context menu
            var contextMenuHtml = '<div id="columnPasteMenu" class="column-paste-menu" style="display: none; position: absolute; z-index: 10000; background: white; border: 1px solid #ccc; border-radius: 4px; box-shadow: 0 2px 10px rgba(0,0,0,0.2);">';
            contextMenuHtml += '<div class="paste-menu-item" style="padding: 8px 15px; cursor: pointer; hover: background-color: #f0f0f0;">';
            contextMenuHtml += '<i class="fa fa-paste"></i> ' + app.localize('Paste');
            contextMenuHtml += '</div>';
            contextMenuHtml += '</div>';
            $('body').append(contextMenuHtml);

            // Add hover effect
            $('#columnPasteMenu .paste-menu-item').hover(
                function() { $(this).css('background-color', '#f0f0f0'); },
                function() { $(this).css('background-color', 'white'); }
            );

            var currentColumn = null;

            // Right-click on column headers
            $(document).on('contextmenu', '.main-clause-header, .sub-clause-header, #tableHeaderRow th:nth-child(4)', function(e) {
                e.preventDefault();

                // Determine which column was clicked
                if ($(this).hasClass('main-clause-header')) {
                    currentColumn = 'main-clause';
                } else if ($(this).hasClass('sub-clause-header')) {
                    currentColumn = 'sub-clause';
                } else {
                    currentColumn = 'question';
                }

                // Show context menu at mouse position
                $('#columnPasteMenu').css({
                    top: e.pageY + 'px',
                    left: e.pageX + 'px'
                }).show();
            });

            // Hide context menu on click elsewhere
            $(document).on('click', function() {
                $('#columnPasteMenu').hide();
            });

            // Handle paste menu item click
            $('#columnPasteMenu .paste-menu-item').click(function() {
                $('#columnPasteMenu').hide();

                if (currentColumn) {
                    pasteColumnData(currentColumn);
                }
            });
        }

        // Paste column data from clipboard
        function pasteColumnData(columnType) {
            // Request clipboard access
            if (navigator.clipboard && navigator.clipboard.readText) {
                navigator.clipboard.readText().then(function(clipboardText) {
                    processClipboardData(clipboardText, columnType);
                }).catch(function(err) {
                    console.error('Failed to read clipboard:', err);
                    abp.notify.error(app.localize('ClipboardAccessDenied'));
                });
            } else {
                // Fallback for older browsers - prompt user to paste
                var userInput = prompt(app.localize('PasteDataHere'));
                if (userInput) {
                    processClipboardData(userInput, columnType);
                }
            }
        }

        // Process clipboard data and fill column
        function processClipboardData(clipboardText, columnType) {
            if (!clipboardText) {
                abp.notify.warn(app.localize('NoDataToPaste'));
                return;
            }

            // Split by newlines (Excel uses \r\n or \n)
            var lines = clipboardText.split(/\r?\n/);

            // Remove last empty line if exists (Excel often adds trailing newline)
            if (lines.length > 0 && lines[lines.length - 1] === '') {
                lines.pop();
            }

            if (lines.length === 0) {
                abp.notify.warn(app.localize('NoDataToPaste'));
                return;
            }

            // Get current rows
            var $rows = $('#checklistTableBody tr');
            var currentRowCount = $rows.length;

            // Process each line
            lines.forEach(function(line, index) {
                var cellValue = line.trim();

                if (index < currentRowCount) {
                    // Update existing row
                    var $row = $rows.eq(index);
                    updateCellValue($row, columnType, cellValue);
                } else {
                    // Create new row
                    addRowWithData('', '', '', false, {});
                    var $newRow = $('#checklistTableBody tr').last();
                    updateCellValue($newRow, columnType, cellValue);
                }
            });

            abp.notify.success(app.localize('DataPastedSuccessfully').replace('{0}', lines.length));
        }

        // Update cell value based on column type
        function updateCellValue($row, columnType, value) {
            switch (columnType) {
                case 'main-clause':
                    $row.find('.main-clause-cell').text(value);
                    break;
                case 'sub-clause':
                    $row.find('.sub-clause-cell').text(value);
                    break;
                case 'question':
                    $row.find('.question-cell').text(value);
                    break;
            }
        }

        // Handle Clause checkbox change
        function handleClauseCheckboxChange() {
            var isClauseChecked = $('#IsClause').is(':checked');
            var isProcessChecked = $('#IsProcess').is(':checked');

            // Ensure at least one checkbox is checked
            if (!isClauseChecked && !isProcessChecked) {
                $('#IsClause').prop('checked', true);
                abp.notify.warn(app.localize('AtLeastOneModeMustBeSelected'));
                isClauseChecked = true;
            }

            if (isClauseChecked) {
                // Show table and toolbar
                $('#tableToolbar').show();
                $('#checklistTableContainer').show();

                // Show Main Clause and Sub Clause columns
                $('.main-clause-header, .main-clause-cell').show();
                $('.sub-clause-header, .sub-clause-cell').show();

                // Show Select Clause column if exists, otherwise create it
                if ($('.clause-column-header').length === 0) {
                    // Insert after Question header (4th column - Actions, Main Clause, Sub Clause, Question)
                    var $questionHeader = $('#tableHeaderRow th').eq(3);
                    $('<th class="clause-column-header" style="width: 100px;">' + app.localize('SelectClause') + '</th>').insertAfter($questionHeader);

                    // Add clause cells to existing rows (insert after Question cell)
                    $('#checklistTableBody tr').each(function() {
                        var $questionCell = $(this).find('td').eq(3);
                        var $clauseCell = $('<td class="clause-cell" data-selected="false"></td>');
                        $clauseCell.insertAfter($questionCell);

                        // Attach click handler
                        $clauseCell.click(function() {
                            toggleClauseSelection($(this));
                        });
                    });
                } else {
                    // Show existing clause column (was hidden)
                    $('.clause-column-header, .clause-cell').show();
                }
            } else {
                // Hide Select Clause column (don't remove - preserve data)
                $('.clause-column-header, .clause-cell').hide();

                // If only Process mode is active, hide Main Clause and Sub Clause columns
                if (isProcessChecked) {
                    $('.main-clause-header, .main-clause-cell').hide();
                    $('.sub-clause-header, .sub-clause-cell').hide();
                }

                // Hide table if process is also unchecked
                if (!isProcessChecked) {
                    $('#tableToolbar').hide();
                    $('#checklistTableContainer').hide();
                }
            }
        }

        // Handle Process checkbox change
        function handleProcessCheckboxChange() {
            var isProcessChecked = $('#IsProcess').is(':checked');
            var isClauseChecked = $('#IsClause').is(':checked');

            // Ensure at least one checkbox is checked
            if (!isProcessChecked && !isClauseChecked) {
                $('#IsProcess').prop('checked', true);
                abp.notify.warn(app.localize('AtLeastOneModeMustBeSelected'));
                isProcessChecked = true;
            }

            if (isProcessChecked) {
                // Show table, toolbar, and add department button
                $('#tableToolbar').show();
                $('#checklistTableContainer').show();
                $('#addDepartmentBtn').show();

                // Show existing department columns (if they were hidden)
                $('.dept-column-header, .process-cell').show();

                // If Clause is not checked, hide Main Clause and Sub Clause columns
                if (!isClauseChecked) {
                    $('.main-clause-header, .main-clause-cell').hide();
                    $('.sub-clause-header, .sub-clause-cell').hide();
                }
            } else {
                // Hide add department button and hide all department columns (don't remove - preserve data)
                $('#addDepartmentBtn').hide();
                $('.dept-column-header, .process-cell').hide();

                // Show Main Clause and Sub Clause columns if Clause is checked
                if (isClauseChecked) {
                    $('.main-clause-header, .main-clause-cell').show();
                    $('.sub-clause-header, .sub-clause-cell').show();
                }

                // Hide table if clause is also unchecked
                if (!isClauseChecked) {
                    $('#tableToolbar').hide();
                    $('#checklistTableContainer').hide();
                }
            }
        }

        // Remove all department columns (only called when explicitly needed, not on uncheck)
        function removeDepartmentColumns() {
            $('.dept-column-header').remove();
            $('.process-cell').remove();
            departmentColumns = [];
        }

        // Add new row to table
        function addNewRow() {
            addRowWithData('', '', '', false, {});
        }

        // Attach event handlers to a row
        function attachRowEventHandlers($row) {
            // Remove row button with hierarchical delete
            $row.find('.remove-row-btn').click(function() {
                deleteRowWithChildren($row);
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

        // Delete row with hierarchical children
        function deleteRowWithChildren($row) {
            var mainClause = $row.find('.main-clause-cell').text().trim();
            var subClause = $row.find('.sub-clause-cell').text().trim();
            var question = $row.find('.question-cell').text().trim();

            var rowsToDelete = [$row];

            // If row has Main Clause value, delete all children until next Main Clause
            if (mainClause) {
                var $nextRows = $row.nextAll('tr');
                $nextRows.each(function() {
                    var nextMainClause = $(this).find('.main-clause-cell').text().trim();
                    if (nextMainClause) {
                        // Stop at next Main Clause
                        return false;
                    }
                    rowsToDelete.push($(this));
                });
            }
            // If row has Sub Clause value (but no Main Clause), delete all children until next Sub Clause or Main Clause
            else if (subClause) {
                var $nextRows = $row.nextAll('tr');
                $nextRows.each(function() {
                    var nextMainClause = $(this).find('.main-clause-cell').text().trim();
                    var nextSubClause = $(this).find('.sub-clause-cell').text().trim();
                    if (nextMainClause || nextSubClause) {
                        // Stop at next Main Clause or Sub Clause
                        return false;
                    }
                    rowsToDelete.push($(this));
                });
            }
            // If row has only Question, delete just this row (already in rowsToDelete)

            // Confirm deletion if multiple rows
            if (rowsToDelete.length > 1) {
                abp.message.confirm(
                    app.localize('DeleteHierarchyConfirmation').replace('{0}', rowsToDelete.length),
                    app.localize('AreYouSure'),
                    function(isConfirmed) {
                        if (isConfirmed) {
                            rowsToDelete.forEach(function($r) {
                                $r.remove();
                            });
                            abp.notify.success(app.localize('RowsDeletedSuccessfully').replace('{0}', rowsToDelete.length));
                        }
                    }
                );
            } else {
                // Single row, delete immediately
                $row.remove();
            }
        }

        // Toggle clause selection (X mark)
        function toggleClauseSelection($cell) {
            var isSelected = $cell.attr('data-selected') === 'true';

            if (isSelected) {
                $cell.html('');
                $cell.attr('data-selected', 'false');
            } else {
                $cell.html('<span class="selected-clause-badge">✓</span>');
                $cell.attr('data-selected', 'true');
            }
        }

        // Show department autocomplete
        function showDepartmentAutocomplete() {
            // Create autocomplete input
            var autocompleteHtml = '<div class="dept-autocomplete-container">';
            autocompleteHtml += '<input type="text" class="form-control form-control-sm" id="deptAutocompleteInput" placeholder="' + app.localize('TypeToSearchDepartment') + '">';
            autocompleteHtml += '<div class="dept-autocomplete-results" id="deptAutocompleteResults"></div>';
            autocompleteHtml += '</div>';

            swal({
                title: app.localize('AddDepartment'),
                content: {
                    element: 'div',
                    attributes: {
                        innerHTML: autocompleteHtml
                    }
                },
                buttons: {
                    cancel: {
                        text: app.localize('Cancel'),
                        visible: true,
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

            // Show all departments on input focus/click
            $input.on('focus click', function() {
                showDepartmentList('');
            });

            // Filter departments on input
            $input.on('input', function() {
                var searchTerm = $(this).val().toLowerCase();
                showDepartmentList(searchTerm);
            });

            // Function to show/filter department list
            function showDepartmentList(searchTerm) {
                var filteredDepts = departments;

                // Filter if search term is provided
                if (searchTerm) {
                    filteredDepts = departments.filter(function(dept) {
                        return dept.displayText.toLowerCase().indexOf(searchTerm) !== -1;
                    });
                }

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
                        swal.close();
                    });
                } else {
                    $results.html('<div style="padding: 10px; color: #999;">' + app.localize('NoDepartmentsFound') + '</div>').show();
                }
            }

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
            $('.dept-column-header[data-dept-id="' + deptId + '\"]').remove();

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
                    abp.notify.info(app.localize('NoProcessesFoundForDepartment'));
                    return;
                }

                // Get currently selected process IDs
                var selectedIds = ($cell.data('process-ids') || '').toString().split(',').filter(function(id) { return id !== ''; });

                // Detect RTL mode
                var isRTL = $('html').attr('dir') === 'rtl';
                var textAlign = isRTL ? 'text-align: right;' : 'text-align: left;';
                var paddingDir = isRTL ? 'padding-right: 30px;' : 'padding-left: 30px;';

                // Create dropdown HTML with proper alignment
                var dropdownHtml = '<div style="max-height: 300px; overflow-y: auto; ' + textAlign + '">';
                processes.forEach(function(process) {
                    var isChecked = selectedIds.indexOf(process.id.toString()) !== -1;
                    // Cache process name
                    processNamesCache[process.id] = process.processName;

                    dropdownHtml += '<div style="padding: 8px 10px; border-bottom: 1px solid #eee; ' + paddingDir + ' position: relative;">';
                    dropdownHtml += '<input type="checkbox" class="process-checkbox" id="proc_' + process.id + '" value="' + process.id + '" data-process-name="' + process.processName + '" ' + (isChecked ? 'checked' : '') + ' style="position: absolute; ' + (isRTL ? 'right: 10px;' : 'left: 10px;') + ' top: 50%; transform: translateY(-50%);">';
                    dropdownHtml += '<label for="proc_' + process.id + '" style="margin: 0; cursor: pointer; display: block;">' + process.processName + '</label>';
                    dropdownHtml += '</div>';
                });
                dropdownHtml += '</div>';

                swal({
                    title: app.localize('SelectProcesses'),
                    content: {
                        element: 'div',
                        attributes: {
                            innerHTML: dropdownHtml
                        }
                    },
                    buttons: {
                        cancel: {
                            text: app.localize('Cancel'),
                            visible: true,
                            className: 'btn-secondary'
                        },
                        confirm: {
                            text: app.localize('Save'),
                            className: 'btn-primary'
                        }
                    }
                }).then(function(value) {
                    if (value) {
                        saveProcessSelection();
                    }
                });
            });
        }

        // Save selected processes
        function saveProcessSelection() {
            var selectedIds = [];
            var selectedNames = [];

            $('.process-checkbox:checked').each(function() {
                var id = $(this).val();
                var name = $(this).data('process-name') || processNamesCache[id] || '';
                selectedIds.push(id);
                selectedNames.push(name);
                processNamesCache[id] = name;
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

        // Collect all checklist data - BUILD HIERARCHICAL JSON
        function collectChecklistData() {
            var idValue = $('#ChecklistDetailInformationsForm input[name="id"]').val();
            var checklistId = (idValue && idValue.trim() !== '') ? parseInt(idValue) : null;
            var isClauseMode = $('#IsClause').is(':checked');
            var isProcessMode = $('#IsProcess').is(':checked');

            var jsonData = {};

            // Build hierarchical structure based on mode
            if (isClauseMode) {
                jsonData.clauses = buildClauseHierarchy();
            }

            if (isProcessMode) {
                jsonData.departments = buildProcessHierarchy();
            }

            // Return DTO structure
            return {
                id: checklistId,
                checklistName: $('#ChecklistName').val(),
                description: $('#Description').val(),
                isClause: isClauseMode,
                isProcess: isProcessMode,
                jsonData: JSON.stringify(jsonData)
            };
        }

        // Build hierarchical clause structure: MainClause -> SubClause -> Questions
        function buildClauseHierarchy() {
            var clauseMap = {}; // mainClause -> subClause -> questions[]
            var currentMainClause = '';
            var currentSubClause = '';

            $('#checklistTableBody tr').each(function() {
                var $row = $(this);
                var mainClauseText = $row.find('.main-clause-cell').text().trim();
                var subClauseText = $row.find('.sub-clause-cell').text().trim();
                var question = $row.find('.question-cell').text().trim();
                var isClauseSelected = $row.find('.clause-cell').attr('data-selected') === 'true';

                if (!question) return; // Skip empty rows

                // Track current Main Clause (inherit if empty)
                if (mainClauseText) {
                    currentMainClause = mainClauseText;
                    currentSubClause = ''; // Reset sub clause when main clause changes
                }

                // Track current Sub Clause (inherit if empty within same main clause)
                if (subClauseText) {
                    currentSubClause = subClauseText;
                }

                // Use inherited values
                var mainClause = currentMainClause;
                var subClause = currentSubClause;

                // Initialize main clause if not exists
                if (!clauseMap[mainClause]) {
                    clauseMap[mainClause] = {};
                }

                // Initialize sub clause if not exists
                if (!clauseMap[mainClause][subClause]) {
                    clauseMap[mainClause][subClause] = [];
                }

                // Add question
                clauseMap[mainClause][subClause].push({
                    question: question,
                    isClauseSelected: isClauseSelected
                });
            });

            // Convert map to array structure
            var clauses = [];
            Object.keys(clauseMap).sort().forEach(function(mainClauseKey) {
                var subClausesMap = clauseMap[mainClauseKey];
                var subClausesArray = [];

                Object.keys(subClausesMap).sort().forEach(function(subClauseKey) {
                    subClausesArray.push({
                        subClause: subClauseKey,
                        questions: subClausesMap[subClauseKey]
                    });
                });

                clauses.push({
                    mainClause: mainClauseKey,
                    subClauses: subClausesArray
                });
            });

            return clauses;
        }

        // Build hierarchical process structure: Department -> Process -> Questions
        function buildProcessHierarchy() {
            var deptMap = {}; // deptId -> processId -> questions[]

            $('#checklistTableBody tr').each(function() {
                var $row = $(this);
                var question = $row.find('.question-cell').text().trim();

                if (!question) return; // Skip empty rows

                // Process each department column
                $row.find('.process-cell').each(function() {
                    var $cell = $(this);
                    var deptId = $cell.data('dept-id');
                    var processIdsStr = ($cell.data('process-ids') || '').toString();

                    if (!processIdsStr) return; // No processes selected for this dept

                    var processIds = processIdsStr.split(',').filter(function(id) { return id !== ''; });

                    processIds.forEach(function(processId) {
                        // Initialize department if not exists
                        if (!deptMap[deptId]) {
                            deptMap[deptId] = {};
                        }

                        // Initialize process if not exists
                        if (!deptMap[deptId][processId]) {
                            deptMap[deptId][processId] = [];
                        }

                        // Add question (avoid duplicates)
                        var exists = deptMap[deptId][processId].some(function(q) {
                            return q.question === question;
                        });

                        if (!exists) {
                            deptMap[deptId][processId].push({
                                question: question
                            });
                        }
                    });
                });
            });

            // Convert map to array structure
            var departments = [];
            departmentColumns.forEach(function(dept) {
                if (!deptMap[dept.id]) return; // No processes for this dept

                var processesMap = deptMap[dept.id];
                var processesArray = [];

                Object.keys(processesMap).forEach(function(processId) {
                    processesArray.push({
                        processId: parseInt(processId),
                        processName: processNamesCache[processId] || 'Process ' + processId,
                        questions: processesMap[processId]
                    });
                });

                if (processesArray.length > 0) {
                    departments.push({
                        departmentId: dept.id,
                        departmentName: dept.name,
                        processes: processesArray
                    });
                }
            });

            return departments;
        }

        // Validate checklist data
        function validateChecklistData(data) {
            if (!data.checklistName || data.checklistName.trim() === '') {
                abp.notify.warn(app.localize('ChecklistNameRequired'));
                $('#ChecklistName').focus();
                return false;
            }

            if (!data.isClause && !data.isProcess) {
                abp.notify.warn(app.localize('AtLeastOneModeMustBeSelected'));
                return false;
            }

            var jsonData = JSON.parse(data.jsonData);

            if (data.isClause && (!jsonData.clauses || jsonData.clauses.length === 0)) {
                abp.notify.warn(app.localize('PleaseAddAtLeastOneClause'));
                return false;
            }

            if (data.isProcess && (!jsonData.departments || jsonData.departments.length === 0)) {
                abp.notify.warn(app.localize('PleaseAddAtLeastOneDepartment'));
                return false;
            }

            return true;
        }
    });
})();
