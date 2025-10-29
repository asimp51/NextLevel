/**
 * KPI Formula Builder with Autocomplete
 * Provides visual formula editor with KPI name suggestions
 */

(function ($) {
    app.modals.FormulaBuilderModal = function () {
        var _modalManager;
        var _kpIsService = abp.services.app.kPIs;
        var _availableKPIs = [];
        var _formulaEditor;
        var _modalManager;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();

            // Load available KPIs for autocomplete
            loadAvailableKPIs();

            // Initialize formula editor
            initializeFormulaEditor();

            // Setup event handlers
            setupEventHandlers();
        };

        // Load all available KPIs for autocomplete
        function loadAvailableKPIs() {
            _kpIsService.getAll({
                maxResultCount: 1000
            }).done(function (result) {
                _availableKPIs = result.items.map(function (kpi) {
                    return {
                        id: kpi.kpi.id,
                        name: kpi.kpi.kpiName,
                        description: kpi.kpi.description,
                        displayText: kpi.kpi.kpiName + (kpi.kpi.description ? ' - ' + kpi.kpi.description : '')
                    };
                });

                console.log('Loaded ' + _availableKPIs.length + ' KPIs for autocomplete');
            });
        }

        // Initialize formula editor with autocomplete
        function initializeFormulaEditor() {
            _formulaEditor = $('#FormulaInput');

            // Initialize autocomplete using jQuery UI or similar
            if (typeof $.fn.autocomplete !== 'undefined') {
                _formulaEditor.autocomplete({
                    source: function (request, response) {
                        console.log('Autocomplete triggered. Available KPIs:', _availableKPIs.length);

                        // Get text before cursor to find partial KPI name
                        var cursorPos = _formulaEditor[0].selectionStart;
                        var textBeforeCursor = _formulaEditor.val().substring(0, cursorPos);
                        var lastBracket = textBeforeCursor.lastIndexOf('[');

                        console.log('Text before cursor:', textBeforeCursor);
                        console.log('Last bracket position:', lastBracket);

                        if (lastBracket === -1) {
                            console.log('No [ bracket found, returning empty');
                            response([]);
                            return;
                        }

                        var searchTerm = textBeforeCursor.substring(lastBracket + 1).toLowerCase();
                        console.log('Search term:', searchTerm);

                        // Filter KPIs matching search term
                        var matches = _availableKPIs.filter(function (kpi) {
                            return kpi.name.toLowerCase().indexOf(searchTerm) !== -1;
                        }).map(function (kpi) {
                            return {
                                label: kpi.displayText,
                                value: kpi.name,
                                kpiId: kpi.id
                            };
                        });

                        console.log('Matches found:', matches.length);
                        console.log('Returning matches:', matches);
                        response(matches.slice(0, 10)); // Limit to 10 suggestions
                    },
                    select: function (event, ui) {
                        event.preventDefault();
                        insertKPIReference(ui.item.value);
                        return false;
                    },
                    open: function() {
                        console.log('Autocomplete dropdown opened!');
                        // Ensure the dropdown is visible
                        $('.ui-autocomplete').css({
                            'z-index': 10000,
                            'display': 'block',
                            'position': 'absolute'
                        });
                    },
                    close: function() {
                        console.log('Autocomplete dropdown closed!');
                    },
                    minLength: 0,
                    delay: 100,
                    appendTo: '#ProjectFileInformationsModal' // Append to modal body container
                });

                // Trigger autocomplete on '[' key
                _formulaEditor.on('keyup', function (e) {
                    if (e.key === '[') {
                        _formulaEditor.autocomplete('search', '');
                    }
                });
            }

            // Load current formula if editing
            var currentFormula = $('#HiddenFormulaField').val();
            if (currentFormula) {
                _formulaEditor.val(currentFormula);
                validateFormula();
            }
        }

        // Insert KPI reference at cursor position
        function insertKPIReference(kpiName) {
            var editor = _formulaEditor[0];
            var cursorPos = editor.selectionStart;
            var currentValue = _formulaEditor.val();
            var lastBracket = currentValue.lastIndexOf('[', cursorPos - 1);

            // Replace from last '[' to cursor with [KPIName]
            var before = currentValue.substring(0, lastBracket);
            var after = currentValue.substring(cursorPos);
            var newValue = before + '[' + kpiName + ']' + after;

            _formulaEditor.val(newValue);

            // Set cursor after inserted reference
            var newPos = (before + '[' + kpiName + ']').length;
            editor.setSelectionRange(newPos, newPos);
            editor.focus();

            // Validate formula after insertion
            validateFormula();
        }

        // Setup event handlers for buttons and inputs
        function setupEventHandlers() {
            // Insert operator buttons
            $('.formula-operator').on('click', function () {
                insertAtCursor(' ' + $(this).data('operator') + ' ');
                validateFormula();
            });

            // Insert number button
            $('#insertNumberBtn').on('click', function () {
                var number = prompt('Enter number:');
                if (number && !isNaN(number)) {
                    insertAtCursor(number);
                    validateFormula();
                }
            });

            // Clear formula
            $('#clearFormulaBtn').on('click', function () {
                _formulaEditor.val('');
                clearValidation();
            });

            // Validate on input
            _formulaEditor.on('input', function () {
                validateFormula();
            });

            // Show KPI list modal
            $('#showKPIListBtn').on('click', function () {
                showKPIListModal();
            });
        }

        // Insert text at cursor position
        function insertAtCursor(text) {
            var editor = _formulaEditor[0];
            var cursorPos = editor.selectionStart;
            var currentValue = _formulaEditor.val();

            var newValue = currentValue.substring(0, cursorPos) + text + currentValue.substring(cursorPos);
            _formulaEditor.val(newValue);

            // Set cursor after inserted text
            var newPos = cursorPos + text.length;
            editor.setSelectionRange(newPos, newPos);
            editor.focus();
        }

        // Validate formula syntax
        function validateFormula() {
            var formula = _formulaEditor.val();

            if (!formula || formula.trim() === '') {
                clearValidation();
                return;
            }

            var errors = [];

            // Check for balanced brackets
            var openBrackets = (formula.match(/\[/g) || []).length;
            var closeBrackets = (formula.match(/\]/g) || []).length;
            if (openBrackets !== closeBrackets) {
                errors.push('Unbalanced brackets: ' + openBrackets + ' open, ' + closeBrackets + ' close');
            }

            // Check for valid KPI references
            var kpiReferences = formula.match(/\[([^\]]+)\]/g);
            if (kpiReferences) {
                kpiReferences.forEach(function (ref) {
                    var kpiName = ref.substring(1, ref.length - 1);
                    var exists = _availableKPIs.some(function (kpi) {
                        return kpi.name === kpiName;
                    });
                    if (!exists) {
                        errors.push('Unknown KPI: ' + kpiName);
                    }
                });
            }

            // Check for valid operators
            var invalidChars = formula.replace(/[\[\]\w\s\+\-\*\/\(\)\.0-9]/g, '');
            if (invalidChars.length > 0) {
                errors.push('Invalid characters: ' + invalidChars);
            }

            // Display validation results
            if (errors.length > 0) {
                showValidationErrors(errors);
            } else {
                showValidationSuccess();
            }
        }

        // Display validation errors
        function showValidationErrors(errors) {
            var html = '<ul class="mb-0">';
            errors.forEach(function (error) {
                html += '<li>' + error + '</li>';
            });
            html += '</ul>';

            $('#formulaValidation')
                .removeClass('alert-success')
                .addClass('alert alert-danger')
                .html('<strong>Formula Errors:</strong>' + html)
                .show();
        }

        // Display validation success
        function showValidationSuccess() {
            $('#formulaValidation')
                .removeClass('alert-danger')
                .addClass('alert alert-success')
                .html('<i class="fa fa-check"></i> Formula is valid')
                .show();
        }

        // Clear validation message
        function clearValidation() {
            $('#formulaValidation').hide();
        }

        // Show modal with all available KPIs
        function showKPIListModal() {
            var html = '<div class="list-group" style="max-height: 400px; overflow-y: auto;">';

            _availableKPIs.forEach(function (kpi) {
                html += '<a href="javascript:void(0)" class="list-group-item list-group-item-action kpi-list-item" data-kpi-name="' + kpi.name + '">';
                html += '<strong>' + kpi.name + '</strong>';
                if (kpi.description) {
                    html += '<br><small class="text-muted">' + kpi.description + '</small>';
                }
                html += '</a>';
            });

            html += '</div>';

            abp.message.info(html, 'Available KPIs', {
                isHtml: true
            });

            // Handle KPI selection from list
            $(document).on('click', '.kpi-list-item', function () {
                var kpiName = $(this).data('kpi-name');
                insertKPIReference(kpiName);
                $('.swal2-container').remove(); // Close sweetalert modal
            });
        }

        // Save formula
        this.save = function () {
            var formula = _formulaEditor.val();

            // Validate before save
            var errors = [];
            if (!formula || formula.trim() === '') {
                errors.push('Formula cannot be empty');
            }

            if (errors.length > 0) {
                abp.message.error(errors.join('<br>'), 'Validation Failed', { isHtml: true });
                return;
            }

            // Set hidden field value
            $('#HiddenFormulaField').val(formula);

            // Pass formula back to parent modal via setResult
            _modalManager.setResult(formula);

            // Close modal
            _modalManager.close();
        };
    };
})(jQuery);
