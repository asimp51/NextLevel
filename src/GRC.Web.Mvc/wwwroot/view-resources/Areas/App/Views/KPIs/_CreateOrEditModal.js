ï»¿(function ($) {
    app.modals.CreateOrEditKPIModal = function () {

        var _kpIsService = abp.services.app.kPIs;

        var _modalManager;
        var _$kpiInformationForm = null;

		        var _KPIorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIs/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIs/_KPIOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });

        var _formulaBuilderModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIs/FormulaBuilderModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIs/_FormulaBuilderModal.js',
            modalClass: 'FormulaBuilderModal'
        });
		
		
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
        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            $("#organizationUnitId").select2();
            $(".status-input").select2();

            $(".select2-employee").select2({
                templateResult: formatState,
                templateSelection: formatState

            });
            _$kpiInformationForm = _modalManager.getModal().find('form[name=KPIInformationsForm]');
            _$kpiInformationForm.validate();

            // Initialize formula validation
            initializeFormulaValidation();

            // Open Formula Builder Modal button
            $('#openFormulaBuilderBtn').click(function () {
                openFormulaBuilderModal();
            });

             $(document).on('change', 'input:radio[name="visualization"]', function (e) {
                debugger;
                
                if (this.value == 1) {
                    $("#Thresholds").hide()
                    $("#KPI_StartValuelbl").text(app.localize('StartValue'))
                    $("#KPI_TargetValuelbl").text(app.localize('TargetValue'))

                }
                else {
                    $("#Thresholds").show()
                     $("#KPI_StartValuelbl").text(app.localize('MinValue'))
                    $("#KPI_TargetValuelbl").text(app.localize('MaxValue'))
                }


            });
        };

		          $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var kpi = _$kpiInformationForm.serializeFormToObject();

            _KPIorganizationUnitLookupTableModal.open({ id: kpi.organizationUnitId, displayName: kpi.organizationUnitDisplayName }, function (data) {
                _$kpiInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$kpiInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$kpiInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$kpiInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		


        this.save = function () {
            if (!_$kpiInformationForm.valid()) {
                return;
            }
            if ($('#KPI_OrganizationUnitId').prop('required') && $('#KPI_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }

            // Validate formula if present
            var formula = getFormulaText();
            if (formula) {
                var validation = validateFormulaSyntax(formula);
                if (!validation.isValid) {
                    abp.message.error('Formula validation failed: ' + validation.errors.join('; '));
                    return;
                }
            }

            var WorkingDays = [];

            var kpi = _$kpiInformationForm.serializeFormToObject();
                                kpi.organizationUnitId = $("#organizationUnitId").val();
                                var dropDownTreeInstance = ej.base.getComponent(document.getElementById('assignedTo'), 'dropdowntree');  
            if (dropDownTreeInstance.value != null) {
                var selectedItem = data.find(item => item.id == dropDownTreeInstance.value).id.split("-");
                kpi.assignedTo = selectedItem[1];
            }
            $('input:checkbox[name="WorkingDays"]:checked').each(function () {

                WorkingDays.push(this.value);

            });
            debugger
            kpi.WorkingDaysList = WorkingDays;

            
			
			 _modalManager.setBusy(true);
			 _kpIsService.createOrEdit(
				kpi
			 ).done(function () {
               abp.notify.success(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditKPIModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };

        // Open Formula Builder Modal
        function openFormulaBuilderModal() {
            // Get current formula from inline editor
            var currentFormula = getFormulaText();

            _formulaBuilderModal.open({ currentFormula: currentFormula }, function (resultFormula) {
                if (resultFormula) {
                    // Apply formula to inline editor
                    applyFormulaToEditor(resultFormula);
                    validateFormulaRealTime();
                    abp.notify.success('Formula applied successfully');
                }
            });
        }

        // Apply formula text to the inline editor with KPI badges
        function applyFormulaToEditor(formulaText) {
            var $editor = $('#formulaEditor');
            $editor.empty(); // Clear existing content

            // Parse formula and create badges for KPI references
            var parts = formulaText.split(/(\[[^\]]+\])/g); // Split by [KPI Name] pattern

            parts.forEach(function(part) {
                if (part.match(/^\[(.+)\]$/)) {
                    // This is a KPI reference - create badge
                    var kpiName = part.substring(1, part.length - 1);

                    // Try to find KPI ID from dropdown
                    var kpiId = null;
                    $('#IsFormula option').each(function() {
                        if ($(this).text() === kpiName) {
                            kpiId = $(this).val();
                            return false; // break
                        }
                    });

                    var kpiBadgeHtml = `<span class="kpi-badge badge badge-primary mr-1"
                                             data-kpi-id="${kpiId || ''}"
                                             data-kpi-name="${kpiName}"
                                             contenteditable="false"
                                             style="user-select: none;">
                                            ${kpiName}
                                            <i class="fas fa-times ml-1 kpi-remove" style="cursor: pointer;" title="Remove KPI"></i>
                                        </span>`;
                    $editor.append(kpiBadgeHtml);
                } else if (part.trim()) {
                    // This is regular text (operators, numbers, spaces)
                    $editor.append(document.createTextNode(part));
                }
            });

            // Move cursor to end
            moveCaretToEnd($editor[0]);
        }

        // Formula Validation System
        var lastCaretPosition = null;

        function initializeFormulaValidation() {
            var $formulaEditor = $('#formulaEditor');
            var $formulaPreview = createFormulaPreviewArea();
            var $formulaStatus = createFormulaStatusIndicator();
            
            // Real-time validation on input
            $formulaEditor.on('input keyup paste', function() {
                validateFormulaRealTime();
            });

            // Save cursor position when editor loses focus
            $formulaEditor.on('blur', function() {
                lastCaretPosition = saveCaretPosition($formulaEditor[0]);
            });

            // Save cursor position on click and key events
            $formulaEditor.on('click keyup', function() {
                lastCaretPosition = saveCaretPosition($formulaEditor[0]);
            });

            // Handle formula button clicks
            $('.kpi-formula-button').on('click', function(e) {
                e.preventDefault();
                var operator = $(this).data('value');
                insertFormulaOperator(operator);
                validateFormulaRealTime();
            });

            // Handle KPI selection dropdown
            $('#IsFormula').on('change', function() {
                var selectedKPI = $(this).find('option:selected');
                if (selectedKPI.val()) {
                    insertKPIReference(selectedKPI.text(), selectedKPI.val());
                    validateFormulaRealTime();
                }
            });

            // Handle KPI badge removal
            $(document).on('click', '.kpi-remove', function(e) {
                e.preventDefault();
                e.stopPropagation();
                $(this).closest('.kpi-badge').remove();
                validateFormulaRealTime();
            });

            // Prevent focus inside KPI badges - redirect to just after the badge
            $(document).on('click', '.kpi-badge', function(e) {
                e.preventDefault();
                e.stopPropagation();
                
                var editor = document.getElementById('formulaEditor');
                var badge = this;
                
                // Set cursor right after this badge
                var range = document.createRange();
                var sel = window.getSelection();
                range.setStartAfter(badge);
                range.setEndAfter(badge);
                sel.removeAllRanges();
                sel.addRange(range);
                editor.focus();
            });
        }

        function createFormulaPreviewArea() {
            var previewHtml = `
                <div id="formula-preview-container" class="mt-3">
                    <div class="row">
                        <div class="col-md-6">
                            <label class="form-label"><i class="fas fa-eye mr-1"></i>Formula Preview</label>
                            <div id="formula-preview" class="form-control" style="min-height: 60px; background: #f8f9fa; border: 1px solid #e3e6f0;">
                                <span class="text-muted">Enter formula to see preview...</span>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <label class="form-label"><i class="fas fa-calculator mr-1"></i>Test Result</label>
                            <div id="formula-test-result" class="form-control" style="min-height: 60px; background: #f8f9fa; border: 1px solid #e3e6f0;">
                                <span class="text-muted">Test with sample data...</span>
                            </div>
                        </div>
                    </div>
                </div>
            `;
            
            $('#formulaEditor').after(previewHtml);
            return $('#formula-preview');
        }

        function createFormulaStatusIndicator() {
            var statusHtml = `
                <div id="formula-status" class="mt-2">
                    <div id="formula-validation-feedback" class="invalid-feedback" style="display: none;"></div>
                    <div id="formula-success-feedback" class="valid-feedback" style="display: none;"></div>
                </div>
            `;
            
            $('#formula-preview-container').after(statusHtml);
            return $('#formula-status');
        }

        function validateFormulaRealTime() {
            var formula = getFormulaText();
            var $preview = $('#formula-preview');
            var $testResult = $('#formula-test-result');
            var $errorFeedback = $('#formula-validation-feedback');
            var $successFeedback = $('#formula-success-feedback');

            if (!formula) {
                showPreview('Enter formula to see preview...', 'muted');
                showTestResult('Test with sample data...', 'muted');
                hideValidationFeedback();
                return;
            }

            var validation = validateFormulaSyntax(formula);
            
            if (validation.isValid) {
                showPreview(formatFormulaPreview(formula), 'success');
                showTestResult(calculateFormulaWithSampleData(formula), 'info');
                showSuccessFeedback('Formula syntax is valid');
                $('#formulaEditor').removeClass('is-invalid').addClass('is-valid');
            } else {
                showPreview(formatFormulaPreview(formula), 'danger');
                showTestResult('Cannot calculate: Invalid formula', 'danger');
                showErrorFeedback(validation.errors.join('; '));
                $('#formulaEditor').removeClass('is-valid').addClass('is-invalid');
            }
        }

        function getFormulaText() {
            var $editor = $('#formulaEditor');
            var formula = '';
            
            $editor.contents().each(function() {
                if (this.nodeType === Node.TEXT_NODE) {
                    formula += this.textContent;
                } else if ($(this).hasClass('kpi-badge')) {
                    formula += '[' + $(this).data('kpi-name') + ']';
                }
            });
            
            return formula.trim();
        }

        function validateFormulaSyntax(formula) {
            var errors = [];
            var isValid = true;

            // Check for balanced parentheses
            var openParens = (formula.match(/\(/g) || []).length;
            var closeParens = (formula.match(/\)/g) || []).length;
            if (openParens !== closeParens) {
                errors.push('Unbalanced parentheses');
                isValid = false;
            }

            // Check for invalid characters
            var validPattern = /^[A-Za-z0-9\s\+\-\*\/\(\)\.\[\]_]+$/;
            if (!validPattern.test(formula)) {
                errors.push('Contains invalid characters');
                isValid = false;
            }

            // Check for consecutive operators
            var consecutiveOpsPattern = /[\+\-\*\/]{2,}/;
            if (consecutiveOpsPattern.test(formula)) {
                errors.push('Consecutive operators not allowed');
                isValid = false;
            }

            // Check if formula starts or ends with operator
            var startsWithOp = /^[\+\-\*\/]/.test(formula);
            var endsWithOp = /[\+\-\*\/]$/.test(formula);
            if (startsWithOp || endsWithOp) {
                errors.push('Formula cannot start or end with an operator');
                isValid = false;
            }

            // Check for empty parentheses
            if (formula.includes('()')) {
                errors.push('Empty parentheses not allowed');
                isValid = false;
            }

            return { isValid, errors };
        }

        function formatFormulaPreview(formula) {
            // Clean preview - just show the formula text without HTML
            return formula;
        }

        function calculateFormulaWithSampleData(formula) {
            try {
                // Replace KPI references with sample values
                var testFormula = formula.replace(/\[([^\]]+)\]/g, function(match, kpiName) {
                    return getSampleKPIValue(kpiName);
                });

                // Basic security check - only allow numbers, operators, and parentheses
                var safePattern = /^[0-9\s\+\-\*\/\(\)\.]+$/;
                if (!safePattern.test(testFormula)) {
                    return 'Invalid formula for calculation';
                }

                // Evaluate the formula
                var result = Function('"use strict"; return (' + testFormula + ')')();
                return 'Sample Result: ' + parseFloat(result.toFixed(2));
            } catch (e) {
                return 'Calculation Error: ' + e.message;
            }
        }

        function getSampleKPIValue(kpiName) {
            // Return sample values for different KPI types
            var sampleValues = {
                'Revenue': 50000,
                'Sales': 1250,
                'Customers': 100,
                'Orders': 75,
                'Cost': 25000,
                'default': 10
            };

            for (var key in sampleValues) {
                if (kpiName.toLowerCase().includes(key.toLowerCase())) {
                    return sampleValues[key];
                }
            }
            return sampleValues.default;
        }

        function insertFormulaOperator(operator) {
            var editor = document.getElementById('formulaEditor');
            if (editor) {
                editor.focus();
                
                // If no saved position or editor is empty, go to end
                if (!lastCaretPosition || editor.textContent.trim() === '') {
                    moveCaretToEnd(editor);
                } else {
                    // Restore cursor position if we have one saved
                    restoreCaretPosition(editor, lastCaretPosition);
                }
                
                // Small delay to ensure cursor is positioned
                setTimeout(function() {
                    // Insert at current cursor position with extra space after
                    if (document.execCommand) {
                        document.execCommand('insertText', false, ' ' + operator + '  ');
                    } else {
                        // Fallback for browsers that don't support execCommand
                        insertTextAtCursor(editor, ' ' + operator + '  ');
                    }
                    
                    // Save new position
                    lastCaretPosition = saveCaretPosition(editor);
                    
                    // Trigger validation
                    validateFormulaRealTime();
                }, 10);
            }
        }

        function insertKPIReference(kpiName, kpiId) {
            var editor = document.getElementById('formulaEditor');
            if (editor && kpiName) {
                editor.focus();
                
                // Restore cursor position if we have one saved
                if (lastCaretPosition) {
                    restoreCaretPosition(editor, lastCaretPosition);
                }
                
                // Try to use execCommand first (more reliable for contenteditable)
                var kpiBadgeHtml = `<span class="kpi-badge badge badge-primary mr-1" 
                                         data-kpi-id="${kpiId}" 
                                         data-kpi-name="${kpiName}"
                                         contenteditable="false"
                                         style="user-select: none;">
                                        ${kpiName}
                                        <i class="fas fa-times ml-1 kpi-remove" style="cursor: pointer;" title="Remove KPI"></i>
                                    </span>&nbsp;&nbsp;`;
                
                if (document.execCommand) {
                    // This should work better for contenteditable elements
                    document.execCommand('insertHTML', false, kpiBadgeHtml);
                } else {
                    // Fallback to manual insertion
                    var kpiBadge = $(kpiBadgeHtml.replace('&nbsp;&nbsp;', ''))[0];
                    insertElementAtCursor(editor, kpiBadge);
                    insertTextAtCursor(editor, '  ');
                }
                
                // Save new position
                lastCaretPosition = saveCaretPosition(editor);
                
                // Reset dropdown
                $('#IsFormula').val('').trigger('change');
                
                // Trigger validation
                validateFormulaRealTime();
            }
        }

        function showPreview(content, type) {
            var $preview = $('#formula-preview');
            $preview.removeClass('text-muted text-success text-danger text-info');
            $preview.addClass('text-' + type);
            $preview.html(content);
        }

        function showTestResult(content, type) {
            var $testResult = $('#formula-test-result');
            $testResult.removeClass('text-muted text-success text-danger text-info');
            $testResult.addClass('text-' + type);
            $testResult.html(content);
        }

        function showErrorFeedback(message) {
            $('#formula-validation-feedback').text(message).show();
            $('#formula-success-feedback').hide();
        }

        function showSuccessFeedback(message) {
            $('#formula-success-feedback').text(message).show();
            $('#formula-validation-feedback').hide();
        }

        function hideValidationFeedback() {
            $('#formula-validation-feedback').hide();
            $('#formula-success-feedback').hide();
        }

        function moveCaretToEnd(element) {
            element.focus();
            
            if (typeof window.getSelection != "undefined" && typeof document.createRange != "undefined") {
                var range = document.createRange();
                range.selectNodeContents(element);
                range.collapse(false);
                var sel = window.getSelection();
                sel.removeAllRanges();
                sel.addRange(range);
            } else if (typeof document.body.createTextRange != "undefined") {
                var textRange = document.body.createTextRange();
                textRange.moveToElementText(element);
                textRange.collapse(false);
                textRange.select();
            }
        }

        function insertTextAtCursor(container, text) {
            container.focus();
            
            var sel = window.getSelection();
            var range;
            
            if (sel.getRangeAt && sel.rangeCount) {
                range = sel.getRangeAt(0);
            } else {
                // If no selection, create range at end of container
                range = document.createRange();
                range.selectNodeContents(container);
                range.collapse(false);
            }
            
            // Ensure the range is within our container
            if (!container.contains(range.commonAncestorContainer)) {
                range = document.createRange();
                range.selectNodeContents(container);
                range.collapse(false);
            }
            
            range.deleteContents();
            var textNode = document.createTextNode(text);
            range.insertNode(textNode);
            
            // Move cursor after the inserted text
            range.setStartAfter(textNode);
            range.setEndAfter(textNode);
            
            sel.removeAllRanges();
            sel.addRange(range);
        }

        function insertElementAtCursor(container, element) {
            container.focus();
            
            var sel = window.getSelection();
            var range;
            
            if (sel.getRangeAt && sel.rangeCount) {
                range = sel.getRangeAt(0);
            } else {
                // If no selection, create range at end of container
                range = document.createRange();
                range.selectNodeContents(container);
                range.collapse(false);
            }
            
            // Ensure the range is within our container
            if (!container.contains(range.commonAncestorContainer)) {
                range = document.createRange();
                range.selectNodeContents(container);
                range.collapse(false);
            }
            
            range.deleteContents();
            range.insertNode(element);
            
            // Move cursor after the inserted element
            range.setStartAfter(element);
            range.setEndAfter(element);
            
            sel.removeAllRanges();
            sel.addRange(range);
        }

        function saveCaretPosition(containerEl) {
            var sel = window.getSelection();
            if (sel.getRangeAt && sel.rangeCount) {
                var range = sel.getRangeAt(0);
                var preCaretRange = range.cloneRange();
                preCaretRange.selectNodeContents(containerEl);
                preCaretRange.setEnd(range.endContainer, range.endOffset);
                return preCaretRange.toString().length;
            }
            return 0;
        }

        function restoreCaretPosition(containerEl, savedCaretPosition) {
            var charIndex = 0, range = document.createRange();
            range.setStart(containerEl, 0);
            range.collapse(true);
            var nodeStack = [containerEl], node, foundStart = false, stop = false;

            while (!stop && (node = nodeStack.pop())) {
                if (node.nodeType == 3) {
                    var nextCharIndex = charIndex + node.length;
                    if (!foundStart && savedCaretPosition >= charIndex && savedCaretPosition <= nextCharIndex) {
                        range.setStart(node, savedCaretPosition - charIndex);
                        foundStart = true;
                    }
                    if (foundStart && savedCaretPosition >= charIndex && savedCaretPosition <= nextCharIndex) {
                        range.setEnd(node, savedCaretPosition - charIndex);
                        stop = true;
                    }
                    charIndex = nextCharIndex;
                } else {
                    var i = node.childNodes.length;
                    while (i--) {
                        nodeStack.push(node.childNodes[i]);
                    }
                }
            }

            var sel = window.getSelection();
            sel.removeAllRanges();
            sel.addRange(range);
        }
        
    };
})(jQuery);