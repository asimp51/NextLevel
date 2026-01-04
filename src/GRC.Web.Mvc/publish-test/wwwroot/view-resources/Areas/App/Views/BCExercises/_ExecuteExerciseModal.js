(function ($) {
    app.modals.ExecuteExerciseModal = function () {
        var _modalManager;
        var _$executeExerciseForm = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;
            var modal = _modalManager.getModal();
            _$executeExerciseForm = modal.find('form[name=ExecuteExerciseForm]');
            _$executeExerciseForm.validate();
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


            // Initialize date range picker
            const dateRange = flatpickr("#dateRange", {
                mode: "range",
                dateFormat: "Y-m-d",
                altInput: true,
                altFormat: "F j, Y",
                placeholder: "Select date range"
            });

            // Set current time as default
            const now = new Date();
            const timeString = now.toTimeString().substring(0, 5);
            $('#timeFrom').val(timeString);

            // Set time to 1 hour from now
            const oneHourLater = new Date(now.getTime() + 60 * 60 * 1000);
            const timeStringLater = oneHourLater.toTimeString().substring(0, 5);
            $('#timeTo').val(timeStringLater);

            // Initialize Select2 for BCPlanIds
            $('#BCPlanIds').select2({
                placeholder: "Select BC Plans",
                allowClear: true
            });

            // Small delay to ensure Select2 is fully initialized
            setTimeout(function() {
                initializePlanSelection();
            }, 100);

            initializeEventHandlers();
        };

        function initializePlanSelection() {
            const planReviewContainer = document.getElementById('planReviewContainer');
            let selectedPlans = [];

            console.log('initializePlanSelection - Setting up change handler');
            console.log('BCPlanIds element exists:', $('#BCPlanIds').length > 0);
            console.log('Is Select2 initialized:', $('#BCPlanIds').hasClass('select2-hidden-accessible'));

            // Use jQuery .on() for Select2 change event
            $('#BCPlanIds').on('change', function() {
                console.log('BCPlanIds change event triggered!');
                const selectedValues = $(this).val() || [];
                console.log('Selected values:', selectedValues);

                // Add new plans
                selectedValues.forEach(planId => {
                    if (!selectedPlans.includes(planId)) {
                        console.log('Adding plan:', planId);
                        selectedPlans.push(planId);
                        const planText = $('#BCPlanIds option[value="' + planId + '"]').text();
                        addPlanReviewSection(planId, planText);
                    }
                });

                // Remove plans that were deselected
                selectedPlans = selectedPlans.filter(planId => {
                    const shouldKeep = selectedValues.includes(planId);
                    if (!shouldKeep) {
                        console.log('Removing plan:', planId);
                        const sectionToRemove = document.getElementById(`plan-${planId}`);
                        if (sectionToRemove) {
                            sectionToRemove.remove();
                        }
                    }
                    return shouldKeep;
                });
            });
        }

        function addPlanReviewSection(planId, planName) {
            const planReviewContainer = document.getElementById('planReviewContainer');
            const planReviewSection = document.createElement('div');
            planReviewSection.className = 'plan-review-container';
            planReviewSection.id = `plan-${planId}`;
            
            planReviewSection.innerHTML = `
                <div class="plan-header">
                    <div class="plan-title">${planName}</div>
                </div>
                
                <table class="execute-table">
                    <thead>
                        <tr>
                            <th width="25%">Document Section</th>
                            <th width="25%">Review Findings</th>
                            <th width="45%">Notes</th>
                            <th width="5%">Action</th>
                        </tr>
                    </thead>
                    <tbody>
                        <tr>
                            <td><textarea rows="3" class="form-control" placeholder="Section name and description"></textarea></td>
                            <td>
                                <select class="review-findings form-control">
                                    <option value="">-- Select finding --</option>
                                    <option value="accurate">Accurate & Current: No changes needed; information is correct</option>
                                    <option value="outdated">Outdated: Contains incorrect or obsolete information</option>
                                    <option value="unclear">Unclear: Language is vague, confusing, or open to misinterpretation</option>
                                    <option value="incomplete">Incomplete: Key information is missing; it doesn't fully cover the topic</option>
                                    <option value="not-feasible">Not Feasible: A step is unrealistic or can't be performed as written</option>
                                </select>
                            </td>
                            <td><textarea rows="3" class="form-control" placeholder="Enter notes"></textarea></td>
                            <td class="checkbox-cell"><button type="button" class="btn btn-outline-danger"><i class="fas fa-trash"></i></button></td>
                        </tr>
                    </tbody>
                </table>
                
                <div class="row-actions">
                    <button type="button" class="btn btn-outline-primary"><i class="fas fa-plus icon"></i>Add Row</button>
                </div>
                
                <h3>Overall Assessment</h3>
                <label for="readiness-${planId}" class="required">How would you rate the overall readiness of this plan?</label>
                <select id="readiness-${planId}" name="readiness-${planId}" class="readiness-dropdown form-control" required>
                    <option value="">-- Select rating --</option>
                    <option value="1">1 - Not Ready (Significant issues)</option>
                    <option value="2">2 - Partially Ready (Several concerns)</option>
                    <option value="3">3 - Moderately Ready (Minor issues)</option>
                    <option value="4">4 - Mostly Ready (Minimal issues)</option>
                    <option value="5">5 - Fully Ready (No issues identified)</option>
                </select>
                
                <label for="summary-${planId}">Summary of walkthrough outcomes and next steps:</label>
                <textarea id="summary-${planId}" class="form-control" name="summary-${planId}" placeholder="Provide a brief summary of the session outcomes and planned next steps"></textarea>
                
                <div class="analytics-container">
                    <div class="analytics-title">Review Findings Analytics</div>
                    <div id="analytics-${planId}">
                        <p>Analytics will appear here as you add review findings.</p>
                    </div>
                </div>
            `;
            
            planReviewContainer.appendChild(planReviewSection);
            
            // Initialize event listeners for this section
            initializeSectionEventListeners(planReviewSection, planId);
        }

        function initializeSectionEventListeners(section, planId) {
            // Remove buttons
            const removeButtons = section.querySelectorAll('.btn-outline-danger');
            removeButtons.forEach(button => {
                button.addEventListener('click', function() {
                    this.closest('tr').remove();
                    updateAnalytics(planId);
                });
            });
            
            // Review findings dropdowns
            const findingsDropdowns = section.querySelectorAll('.review-findings');
            findingsDropdowns.forEach(dropdown => {
                dropdown.addEventListener('change', function() {
                    updateAnalytics(planId);
                });
            });
            
            // Readiness dropdown
            const readinessDropdown = section.querySelector('.readiness-dropdown');
            readinessDropdown.addEventListener('change', function() {
                updateAnalytics(planId);
            });
            
            // Add Row button
            const addRowButton = section.querySelector('.btn-outline-primary');
            addRowButton.addEventListener('click', function() {
                addRow(this, planId);
            });
        }

        function addRow(button, planId) {
            const table = button.closest('.plan-review-container').querySelector('.execute-table tbody');
            const newRow = document.createElement('tr');
            
            newRow.innerHTML = `
                <td><textarea rows="3" class="form-control" placeholder="Section name and description"></textarea></td>
                <td>
                    <select class="review-findings form-control">
                        <option value="">-- Select finding --</option>
                        <option value="accurate">Accurate & Current: No changes needed; information is correct</option>
                        <option value="outdated">Outdated: Contains incorrect or obsolete information</option>
                        <option value="unclear">Unclear: Language is vague, confusing, or open to misinterpretation</option>
                        <option value="incomplete">Incomplete: Key information is missing; it doesn't fully cover the topic</option>
                        <option value="not-feasible">Not Feasible: A step is unrealistic or can't be performed as written</option>
                    </select>
                </td>
                <td><textarea rows="3" class="form-control" placeholder="Enter notes"></textarea></td>
                <td class="checkbox-cell"><button type="button" class="btn btn-outline-danger"><i class="fas fa-trash"></i></button></td>
            `;
            
            table.appendChild(newRow);
            
            // Add event listeners to the new row
            newRow.querySelector('.btn-outline-danger').addEventListener('click', function() {
                this.closest('tr').remove();
                updateAnalytics(planId);
            });
            
            newRow.querySelector('.review-findings').addEventListener('change', function() {
                updateAnalytics(planId);
            });
        }

        function updateAnalytics(planId) {
            const container = document.getElementById(`plan-${planId}`);
            const analyticsDiv = document.getElementById(`analytics-${planId}`);
            
            if (!container) return;
            
            // Count review findings
            const findings = {
                accurate: 0,
                outdated: 0,
                unclear: 0,
                incomplete: 0,
                'not-feasible': 0,
                total: 0
            };
            
            const findingsDropdowns = container.querySelectorAll('.review-findings');
            findingsDropdowns.forEach(dropdown => {
                if (dropdown.value && findings.hasOwnProperty(dropdown.value)) {
                    findings[dropdown.value]++;
                    findings.total++;
                }
            });
            
            // Get readiness rating
            const readinessDropdown = container.querySelector('.readiness-dropdown');
            const readinessRating = readinessDropdown ? readinessDropdown.value : '';
            
            // Generate analytics HTML
            let analyticsHTML = '';
            
            if (findings.total > 0) {
                analyticsHTML += '<div class="analytics-title">Review Findings Distribution</div>';
                
                for (const [key, value] of Object.entries(findings)) {
                    if (key !== 'total' && value > 0) {
                        const percentage = Math.round((value / findings.total) * 100);
                        let barColor = '';
                        let statusText = '';
                        
                        switch(key) {
                            case 'accurate': 
                                barColor = '#28a745';
                                statusText = 'Accurate & Current';
                                break;
                            case 'outdated': 
                                barColor = '#dc3545';
                                statusText = 'Outdated';
                                break;
                            case 'unclear': 
                                barColor = '#ff9800';
                                statusText = 'Unclear';
                                break;
                            case 'incomplete': 
                                barColor = '#fd7e14';
                                statusText = 'Incomplete';
                                break;
                            case 'not-feasible': 
                                barColor = '#6f42c1';
                                statusText = 'Not Feasible';
                                break;
                        }
                        
                        analyticsHTML += `
                            <div style="display: flex; justify-content: space-between; margin-bottom: 5px;">
                                <span>${statusText}</span>
                                <span>${value} (${percentage}%)</span>
                            </div>
                            <div class="analytics-bar">
                                <div class="analytics-fill" style="width: ${percentage}%; background-color: ${barColor};">
                                    ${percentage}%
                                </div>
                            </div>
                        `;
                    }
                }
            }
            
            if (readinessRating) {
                let readinessColor = '';
                let readinessText = '';
                
                switch(readinessRating) {
                    case '1': 
                        readinessColor = '#dc3545';
                        readinessText = 'Not Ready';
                        break;
                    case '2': 
                        readinessColor = '#fd7e14';
                        readinessText = 'Partially Ready';
                        break;
                    case '3': 
                        readinessColor = '#ff9800';
                        readinessText = 'Moderately Ready';
                        break;
                    case '4': 
                        readinessColor = '#90EE90';
                        readinessText = 'Mostly Ready';
                        break;
                    case '5': 
                        readinessColor = '#28a745';
                        readinessText = 'Fully Ready';
                        break;
                }
                
                analyticsHTML += `
                    <div class="analytics-title" style="margin-top: 15px;">Overall Readiness</div>
                    <div style="display: flex; align-items: center;">
                        <div style="width: 20px; height: 20px; border-radius: 50%; background-color: ${readinessColor}; margin-right: 10px;"></div>
                        <div>${readinessRating} - ${readinessText}</div>
                    </div>
                `;
            }
            
            if (!analyticsHTML) {
                analyticsHTML = '<p>Analytics will appear here as you add review findings.</p>';
            }
            
            analyticsDiv.innerHTML = analyticsHTML;
        }

        function initializeEventHandlers() {
            // Add Task button (first one in general gaps section)
            $('.task-section .btn-outline-primary').on('click', function() {
                abp.message.info('Task creation functionality would be integrated here.');
            });
        }

        this.save = function () {
            if (!_$executeExerciseForm.valid()) {
                return;
            }

            var executeExerciseData = _$executeExerciseForm.serializeFormToObject();
            
            // Handle DevExpress dropdown tree attendees selection
            var attendeesElement = document.getElementById('ExecuteExercise_Attendees');
            if (attendeesElement) {
                var dropDownTreeInstance = ej.base.getComponent(document.getElementById('ExecuteExercise_Attendees'), 'dropdowntree');
                if (dropDownTreeInstance && dropDownTreeInstance.value != null) {
                    var selectedIds = dropDownTreeInstance.value;
                    var transformedValues = selectedIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : null;
                    }).filter(function (val) {
                        return val !== null;
                    });
                    executeExerciseData.attendees = transformedValues.join(',');
                } else {
                    executeExerciseData.attendees = '';
                }
            }
            
            // Handle BCPlanIds selection
            var selectedBCPlanIds = $('#BCPlanIds').val();
            if (selectedBCPlanIds && selectedBCPlanIds.length > 0) {
                executeExerciseData.bcPlanIds = selectedBCPlanIds.join(',');
            } else {
                executeExerciseData.bcPlanIds = '';
            }
            
            // Handle Facilitator selection
            var facilitatorElement = document.getElementById('facilitator');
            if (facilitatorElement) {
                var facilitatorDropdownInstance = ej.base.getComponent(document.getElementById('facilitator'), 'dropdowntree');
                if (facilitatorDropdownInstance && facilitatorDropdownInstance.value) {
                    executeExerciseData.facilitatorId = facilitatorDropdownInstance.value;
                } else {
                    executeExerciseData.facilitatorId = null;
                }
            }
            
            _modalManager.setBusy(true);
            
            // Here you would call the execute exercise service
            // For now, just show success message
            setTimeout(function() {
                abp.notify.info('Exercise walkthrough completed successfully!');
                abp.notify.info('Attendees: ' + (executeExerciseData.attendees || 'None selected'));
                abp.notify.info('BC Plan IDs: ' + (executeExerciseData.bcPlanIds || 'None selected'));
                _modalManager.close();
                abp.event.trigger('app.executeExerciseCompleted');
                _modalManager.setBusy(false);
            }, 1000);
        };
    };
})(jQuery);