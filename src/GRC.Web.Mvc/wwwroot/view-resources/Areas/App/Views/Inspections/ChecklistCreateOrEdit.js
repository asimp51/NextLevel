(function () {
    $(function () {
        var _checklistDetailsService = abp.services.app.checklistDetails;

        // Initialize
        setupEventHandlers();
        loadExistingChecklist();

        // Load existing checklist for editing
        function loadExistingChecklist() {
            var existingJsonData = $('#ExistingJsonData').val();
            if (existingJsonData) {
                try {
                    var jsonData = JSON.parse(existingJsonData);
                    populateTableFromJson(jsonData);
                } catch (e) {
                    console.error('Failed to parse existing JSON data:', e);
                    // Add one empty row for new checklist
                    addRowWithData('', '', '');
                }
            } else {
                // Add one empty row for new checklist
                addRowWithData('', '', '');
            }
        }

        // Populate HTML table from hierarchical JSON
        function populateTableFromJson(jsonData) {
            // Check if data has the new titles structure
            if (jsonData.titles && jsonData.titles.length > 0) {
                populateTitleData(jsonData.titles);
            }
            // Also support old clauses structure for backward compatibility
            else if (jsonData.clauses && jsonData.clauses.length > 0) {
                populateClauseData(jsonData.clauses);
            } else {
                // No data, add empty row
                addRowWithData('', '', '');
            }
        }

        // Populate table with title data (new structure)
        function populateTitleData(titles) {
            var lastTitle = '';
            var lastSubtitle = '';

            titles.forEach(function (title) {
                if (title.subtitles) {
                    title.subtitles.forEach(function (subtitle) {
                        if (subtitle.questions) {
                            subtitle.questions.forEach(function (questionObj) {
                                // Only show title on first question of this title
                                var displayTitle = '';
                                if (title.title !== lastTitle) {
                                    displayTitle = title.title;
                                    lastTitle = title.title;
                                    lastSubtitle = '';
                                }

                                // Only show subtitle on first question of this subtitle
                                var displaySubtitle = '';
                                if (subtitle.subtitle !== lastSubtitle) {
                                    displaySubtitle = subtitle.subtitle;
                                    lastSubtitle = subtitle.subtitle;
                                }

                                addRowWithData(displayTitle, displaySubtitle, questionObj.question);
                            });
                        }
                    });
                }
            });
        }

        // Populate table with clause data (backward compatibility)
        function populateClauseData(clauses) {
            var lastMainClause = '';
            var lastSubClause = '';

            clauses.forEach(function (clause) {
                if (clause.subClauses) {
                    clause.subClauses.forEach(function (subClause) {
                        if (subClause.questions) {
                            subClause.questions.forEach(function (questionObj) {
                                var displayMainClause = '';
                                if (clause.mainClause !== lastMainClause) {
                                    displayMainClause = clause.mainClause;
                                    lastMainClause = clause.mainClause;
                                    lastSubClause = '';
                                }

                                var displaySubClause = '';
                                if (subClause.subClause !== lastSubClause) {
                                    displaySubClause = subClause.subClause;
                                    lastSubClause = subClause.subClause;
                                }

                                addRowWithData(displayMainClause, displaySubClause, questionObj.question);
                            });
                        }
                    });
                }
            });
        }

        // Add a row with pre-filled data
        function addRowWithData(title, subtitle, question) {
            var rowIndex = $('#checklistTableBody tr').length;

            var rowHtml = '<tr data-row-index="' + rowIndex + '">';

            // Actions column
            rowHtml += '<td style="text-align: center;">';
            rowHtml += '<button type="button" class="btn btn-sm btn-danger remove-row-btn" title="Remove Row">';
            rowHtml += '<i class="fa fa-trash"></i>';
            rowHtml += '</button>';
            rowHtml += '</td>';

            // Title, Subtitle, Questions (editable)
            rowHtml += '<td contenteditable="true" class="title-cell">' + (title || '') + '</td>';
            rowHtml += '<td contenteditable="true" class="subtitle-cell">' + (subtitle || '') + '</td>';
            rowHtml += '<td contenteditable="true" class="question-cell">' + (question || '') + '</td>';

            rowHtml += '</tr>';

            $('#checklistTableBody').append(rowHtml);

            // Attach event handlers to new row
            attachRowEventHandlers($('#checklistTableBody tr:last'));
        }

        // Setup all event handlers
        function setupEventHandlers() {
            // Button handlers
            $('#addRowBtn').click(addNewRow);
            $('#saveBtn').click(saveChecklist);

            // Setup column paste context menu
            setupColumnPasteContextMenu();
        }

        // Setup right-click context menu for pasting column data
        function setupColumnPasteContextMenu() {
            // Create custom context menu
            var contextMenuHtml = '<div id="columnPasteMenu" class="column-paste-menu" style="display: none; position: absolute; z-index: 10000; background: white; border: 1px solid #ccc; border-radius: 4px; box-shadow: 0 2px 10px rgba(0,0,0,0.2);">';
            contextMenuHtml += '<div class="paste-menu-item" style="padding: 8px 15px; cursor: pointer;">';
            contextMenuHtml += '<i class="fa fa-paste"></i> ' + app.localize('Paste');
            contextMenuHtml += '</div>';
            contextMenuHtml += '<div class="add-row-above-menu-item" style="padding: 8px 15px; cursor: pointer; display: none;">';
            contextMenuHtml += '<i class="fa fa-arrow-up"></i> ' + app.localize('AddRowAbove');
            contextMenuHtml += '</div>';
            contextMenuHtml += '<div class="add-row-below-menu-item" style="padding: 8px 15px; cursor: pointer; display: none;">';
            contextMenuHtml += '<i class="fa fa-arrow-down"></i> ' + app.localize('AddRowBelow');
            contextMenuHtml += '</div>';
            contextMenuHtml += '<div class="delete-selected-menu-item" style="padding: 8px 15px; cursor: pointer; display: none;">';
            contextMenuHtml += '<i class="fa fa-trash"></i> ' + app.localize('DeleteSelected');
            contextMenuHtml += '</div>';
            contextMenuHtml += '</div>';
            $('body').append(contextMenuHtml);

            // Add hover effect
            $('#columnPasteMenu > div').hover(
                function () { $(this).css('background-color', '#f0f0f0'); },
                function () { $(this).css('background-color', 'white'); }
            );

            var currentColumn = null;
            var startRowIndex = 0;
            var isHeaderClick = false;

            // Right-click on column headers (paste from row 0)
            $(document).on('contextmenu', '.title-header, .subtitle-header, #tableHeaderRow th:nth-child(4)', function (e) {
                e.preventDefault();

                // Determine which column was clicked
                if ($(this).hasClass('title-header')) {
                    currentColumn = 'title';
                } else if ($(this).hasClass('subtitle-header')) {
                    currentColumn = 'subtitle';
                } else {
                    currentColumn = 'question';
                }

                startRowIndex = 0;
                isHeaderClick = true;

                // Select entire column
                selectColumn(currentColumn);

                // Show only paste option for headers
                $('.add-row-above-menu-item, .add-row-below-menu-item, .delete-selected-menu-item').hide();

                // Show context menu at mouse position
                $('#columnPasteMenu').css({
                    top: e.pageY + 'px',
                    left: e.pageX + 'px'
                }).show();
            });

            // Right-click on cells
            $(document).on('contextmenu', '.title-cell, .subtitle-cell, .question-cell', function (e) {
                e.preventDefault();

                // Determine which column was clicked
                if ($(this).hasClass('title-cell')) {
                    currentColumn = 'title';
                } else if ($(this).hasClass('subtitle-cell')) {
                    currentColumn = 'subtitle';
                } else {
                    currentColumn = 'question';
                }

                startRowIndex = $(this).closest('tr').index();
                isHeaderClick = false;

                // If cell is not already selected, select it
                if (!e.ctrlKey && !$(this).hasClass('cell-selected')) {
                    clearCellSelection();
                    $(this).addClass('cell-selected');
                } else if (!$(this).hasClass('cell-selected')) {
                    $(this).addClass('cell-selected');
                }

                // Show all options for cells
                $('.add-row-above-menu-item, .add-row-below-menu-item, .delete-selected-menu-item').show();

                // Show context menu at mouse position
                $('#columnPasteMenu').css({
                    top: e.pageY + 'px',
                    left: e.pageX + 'px'
                }).show();
            });

            // Mouse drag selection variables
            var isDragging = false;
            var dragStartCell = null;
            var lastSelectedCell = null;

            // Mouse down - start drag selection
            $(document).on('mousedown', '.title-cell, .subtitle-cell, .question-cell', function (e) {
                if (e.button !== 0) return; // Only left click

                dragStartCell = $(this);

                if (e.ctrlKey || e.shiftKey) {
                    isDragging = true;
                    e.preventDefault();

                    if (e.ctrlKey) {
                        $(this).toggleClass('cell-selected');
                    } else if (e.shiftKey && lastSelectedCell) {
                        selectCellRange(lastSelectedCell, $(this));
                    }
                } else {
                    if ($(this).hasClass('cell-selected') && $('.cell-selected').length === 1) {
                        $(this).removeClass('cell-selected');
                        isDragging = false;
                    } else {
                        clearCellSelection();
                        $(this).addClass('cell-selected');
                        isDragging = false;
                    }
                }
                lastSelectedCell = $(this);
            });

            // Mouse move - continue drag selection
            $(document).on('mouseover', '.title-cell, .subtitle-cell, .question-cell', function (e) {
                if (isDragging && dragStartCell) {
                    clearCellSelection();
                    selectDragRange(dragStartCell, $(this));
                }
            });

            // Mouse up - end drag selection
            $(document).on('mouseup', function (e) {
                isDragging = false;
                dragStartCell = null;
            });

            // Hide context menu on click elsewhere
            $(document).on('click', function () {
                $('#columnPasteMenu').hide();
            });

            // Delete key handler
            $(document).on('keydown', function (e) {
                if (e.key === 'Delete' && $('.cell-selected').length > 0) {
                    deleteSelectedRows();
                }
                if (e.key === 'Escape') {
                    clearCellSelection();
                }
            });

            // Handle paste menu item click
            $('#columnPasteMenu .paste-menu-item').click(function () {
                $('#columnPasteMenu').hide();
                if (currentColumn) {
                    pasteColumnData(currentColumn, startRowIndex);
                }
            });

            // Handle add row above
            $('#columnPasteMenu .add-row-above-menu-item').click(function () {
                $('#columnPasteMenu').hide();
                addRowAtPosition(startRowIndex, 'above');
            });

            // Handle add row below
            $('#columnPasteMenu .add-row-below-menu-item').click(function () {
                $('#columnPasteMenu').hide();
                addRowAtPosition(startRowIndex, 'below');
            });

            // Handle delete selected
            $('#columnPasteMenu .delete-selected-menu-item').click(function () {
                $('#columnPasteMenu').hide();
                deleteSelectedRows();
            });
        }

        // Clear all cell selections
        function clearCellSelection() {
            $('.cell-selected').removeClass('cell-selected');
        }

        // Select entire column
        function selectColumn(columnType) {
            clearCellSelection();
            var cellClass = '';
            switch (columnType) {
                case 'title': cellClass = '.title-cell'; break;
                case 'subtitle': cellClass = '.subtitle-cell'; break;
                case 'question': cellClass = '.question-cell'; break;
            }
            $(cellClass).addClass('cell-selected');
        }

        // Select range of cells (Shift+Click)
        function selectCellRange(startCell, endCell) {
            var $rows = $('#checklistTableBody tr');
            var startRowIdx = startCell.closest('tr').index();
            var endRowIdx = endCell.closest('tr').index();

            var minRow = Math.min(startRowIdx, endRowIdx);
            var maxRow = Math.max(startRowIdx, endRowIdx);

            var columnClass = '';
            if (endCell.hasClass('title-cell')) columnClass = '.title-cell';
            else if (endCell.hasClass('subtitle-cell')) columnClass = '.subtitle-cell';
            else if (endCell.hasClass('question-cell')) columnClass = '.question-cell';

            for (var i = minRow; i <= maxRow; i++) {
                $rows.eq(i).find(columnClass).addClass('cell-selected');
            }
        }

        // Select drag range (mouse drag across rows and columns)
        function selectDragRange(startCell, endCell) {
            var $rows = $('#checklistTableBody tr');
            var startRowIdx = startCell.closest('tr').index();
            var endRowIdx = endCell.closest('tr').index();

            var minRow = Math.min(startRowIdx, endRowIdx);
            var maxRow = Math.max(startRowIdx, endRowIdx);

            var columnOrder = ['title-cell', 'subtitle-cell', 'question-cell'];
            var startColIdx = columnOrder.indexOf(getColumnClass(startCell));
            var endColIdx = columnOrder.indexOf(getColumnClass(endCell));

            var minCol = Math.min(startColIdx, endColIdx);
            var maxCol = Math.max(startColIdx, endColIdx);

            for (var i = minRow; i <= maxRow; i++) {
                var $row = $rows.eq(i);
                for (var j = minCol; j <= maxCol; j++) {
                    $row.find('.' + columnOrder[j]).addClass('cell-selected');
                }
            }
        }

        // Get column class name from cell
        function getColumnClass(cell) {
            if (cell.hasClass('title-cell')) return 'title-cell';
            if (cell.hasClass('subtitle-cell')) return 'subtitle-cell';
            if (cell.hasClass('question-cell')) return 'question-cell';
            return '';
        }

        // Add row at specific position
        function addRowAtPosition(rowIndex, position) {
            var $rows = $('#checklistTableBody tr');
            var $targetRow = $rows.eq(rowIndex);

            var newRowIndex = position === 'above' ? rowIndex : rowIndex + 1;

            var rowHtml = '<tr data-row-index="' + newRowIndex + '">';
            rowHtml += '<td style="text-align: center;">';
            rowHtml += '<button type="button" class="btn btn-sm btn-danger remove-row-btn" title="Remove Row">';
            rowHtml += '<i class="fa fa-trash"></i>';
            rowHtml += '</button>';
            rowHtml += '</td>';
            rowHtml += '<td contenteditable="true" class="title-cell"></td>';
            rowHtml += '<td contenteditable="true" class="subtitle-cell"></td>';
            rowHtml += '<td contenteditable="true" class="question-cell"></td>';
            rowHtml += '</tr>';

            if (position === 'above') {
                $targetRow.before(rowHtml);
            } else {
                $targetRow.after(rowHtml);
            }

            var $newRow = position === 'above' ? $targetRow.prev() : $targetRow.next();
            attachRowEventHandlers($newRow);
            updateRowIndexes();
        }

        // Delete rows that contain selected cells
        function deleteSelectedRows() {
            var $selectedCells = $('.cell-selected');
            if ($selectedCells.length === 0) {
                abp.notify.warn(app.localize('NoRowsSelected'));
                return;
            }

            var rowsToDelete = [];
            $selectedCells.each(function () {
                var $row = $(this).closest('tr');
                if (rowsToDelete.indexOf($row[0]) === -1) {
                    rowsToDelete.push($row[0]);
                }
            });

            abp.message.confirm(
                app.localize('DeleteHierarchyConfirmation').replace('{0}', rowsToDelete.length),
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        rowsToDelete.forEach(function (row) {
                            $(row).remove();
                        });
                        clearCellSelection();
                        updateRowIndexes();
                        abp.notify.success(app.localize('RowsDeletedSuccessfully').replace('{0}', rowsToDelete.length));
                    }
                }
            );
        }

        // Update row indexes after insert/delete
        function updateRowIndexes() {
            $('#checklistTableBody tr').each(function (index) {
                $(this).attr('data-row-index', index);
            });
        }

        // Paste column data from clipboard
        function pasteColumnData(columnType, startRowIndex) {
            if (navigator.clipboard && navigator.clipboard.readText) {
                navigator.clipboard.readText().then(function (clipboardText) {
                    processClipboardData(clipboardText, columnType, startRowIndex);
                }).catch(function (err) {
                    console.error('Failed to read clipboard:', err);
                    abp.notify.error(app.localize('ClipboardAccessDenied'));
                });
            } else {
                var userInput = prompt(app.localize('PasteDataHere'));
                if (userInput) {
                    processClipboardData(userInput, columnType, startRowIndex);
                }
            }
        }

        // Process clipboard data and fill column
        function processClipboardData(clipboardText, columnType, startRowIndex) {
            if (!clipboardText) {
                abp.notify.warn(app.localize('NoDataToPaste'));
                return;
            }

            var lines = clipboardText.split(/\r?\n/);

            if (lines.length > 0 && lines[lines.length - 1] === '') {
                lines.pop();
            }

            if (lines.length === 0) {
                abp.notify.warn(app.localize('NoDataToPaste'));
                return;
            }

            var $rows = $('#checklistTableBody tr');
            var currentRowCount = $rows.length;

            lines.forEach(function (line, index) {
                var cellValue = line.trim();
                var targetRowIndex = startRowIndex + index;

                if (targetRowIndex < currentRowCount) {
                    var $row = $rows.eq(targetRowIndex);
                    updateCellValue($row, columnType, cellValue);
                } else {
                    addRowWithData('', '', '');
                    var $newRow = $('#checklistTableBody tr').last();
                    updateCellValue($newRow, columnType, cellValue);
                }
            });

            abp.notify.success(app.localize('DataPastedSuccessfully').replace('{0}', lines.length));
        }

        // Update cell value based on column type
        function updateCellValue($row, columnType, value) {
            switch (columnType) {
                case 'title':
                    $row.find('.title-cell').text(value);
                    break;
                case 'subtitle':
                    $row.find('.subtitle-cell').text(value);
                    break;
                case 'question':
                    $row.find('.question-cell').text(value);
                    break;
            }
        }

        // Add new row to table
        function addNewRow() {
            addRowWithData('', '', '');
        }

        // Attach event handlers to a row
        function attachRowEventHandlers($row) {
            $row.find('.remove-row-btn').click(function () {
                deleteRowWithChildren($row);
            });
        }

        // Delete row with hierarchical children
        function deleteRowWithChildren($row) {
            var title = $row.find('.title-cell').text().trim();
            var subtitle = $row.find('.subtitle-cell').text().trim();

            var rowsToDelete = [$row];

            // If row has Title value, delete all children until next Title
            if (title) {
                var $nextRows = $row.nextAll('tr');
                $nextRows.each(function () {
                    var nextTitle = $(this).find('.title-cell').text().trim();
                    if (nextTitle) {
                        return false;
                    }
                    rowsToDelete.push($(this));
                });
            }
            // If row has Subtitle value (but no Title), delete all children until next Subtitle or Title
            else if (subtitle) {
                var $nextRows = $row.nextAll('tr');
                $nextRows.each(function () {
                    var nextTitle = $(this).find('.title-cell').text().trim();
                    var nextSubtitle = $(this).find('.subtitle-cell').text().trim();
                    if (nextTitle || nextSubtitle) {
                        return false;
                    }
                    rowsToDelete.push($(this));
                });
            }

            if (rowsToDelete.length > 1) {
                abp.message.confirm(
                    app.localize('DeleteHierarchyConfirmation').replace('{0}', rowsToDelete.length),
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            rowsToDelete.forEach(function ($r) {
                                $r.remove();
                            });
                            abp.notify.success(app.localize('RowsDeletedSuccessfully').replace('{0}', rowsToDelete.length));
                        }
                    }
                );
            } else {
                $row.remove();
            }
        }

        // Save checklist
        function saveChecklist() {
            var checklistData = collectChecklistData();

            if (!validateChecklistData(checklistData)) {
                return;
            }

            abp.ui.setBusy();

            _checklistDetailsService.createOrEdit(checklistData).done(function () {
                abp.notify.success(app.localize('SavedSuccessfully'));
                window.location.href = '/App/Inspections/Setup';
            }).always(function () {
                abp.ui.clearBusy();
            });
        }

        // Collect all checklist data - BUILD HIERARCHICAL JSON
        function collectChecklistData() {
            var idValue = $('#InspectionChecklistForm input[name="id"]').val();
            var checklistId = (idValue && idValue.trim() !== '') ? parseInt(idValue) : null;

            var jsonData = {
                titles: buildTitleHierarchy()
            };

            return {
                id: checklistId,
                checklistName: $('#ChecklistName').val(),
                description: $('#Description').val(),
                isClause: false,
                isProcess: false,
                jsonData: JSON.stringify(jsonData)
            };
        }

        // Generate GUID
        function generateGuid() {
            return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
                var r = Math.random() * 16 | 0;
                var v = c === 'x' ? r : (r & 0x3 | 0x8);
                return v.toString(16);
            });
        }

        // Build hierarchical title structure: Title -> Subtitle -> Questions
        function buildTitleHierarchy() {
            var titleMap = {}; // title -> subtitle -> questions[]
            var currentTitle = '';
            var currentSubtitle = '';

            $('#checklistTableBody tr').each(function () {
                var $row = $(this);
                var titleText = $row.find('.title-cell').text().trim();
                var subtitleText = $row.find('.subtitle-cell').text().trim();
                var question = $row.find('.question-cell').text().trim();

                if (!question) return; // Skip empty rows

                // Track current Title (inherit if empty)
                if (titleText) {
                    currentTitle = titleText;
                    currentSubtitle = '';
                }

                // Track current Subtitle (inherit if empty within same title)
                if (subtitleText) {
                    currentSubtitle = subtitleText;
                }

                var title = currentTitle;
                var subtitle = currentSubtitle;

                // Initialize title if not exists
                if (!titleMap[title]) {
                    titleMap[title] = {};
                }

                // Initialize subtitle if not exists
                if (!titleMap[title][subtitle]) {
                    titleMap[title][subtitle] = [];
                }

                // Add question with GUID as id
                titleMap[title][subtitle].push({
                    id: generateGuid(),
                    question: question
                });
            });

            // Convert map to array structure
            var titles = [];
            Object.keys(titleMap).sort().forEach(function (titleKey) {
                var subtitlesMap = titleMap[titleKey];
                var subtitlesArray = [];

                Object.keys(subtitlesMap).sort().forEach(function (subtitleKey) {
                    subtitlesArray.push({
                        id: generateGuid(),
                        subtitle: subtitleKey,
                        questions: subtitlesMap[subtitleKey]
                    });
                });

                titles.push({
                    id: generateGuid(),
                    title: titleKey,
                    subtitles: subtitlesArray
                });
            });

            return titles;
        }

        // Validate checklist data
        function validateChecklistData(data) {
            if (!data.checklistName || data.checklistName.trim() === '') {
                abp.notify.warn(app.localize('ChecklistNameRequired'));
                $('#ChecklistName').focus();
                return false;
            }

            var jsonData = JSON.parse(data.jsonData);

            if (!jsonData.titles || jsonData.titles.length === 0) {
                abp.notify.warn(app.localize('PleaseAddAtLeastOneQuestion'));
                return false;
            }

            return true;
        }
    });
})();
