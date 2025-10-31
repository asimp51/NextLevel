/**
 * RiskVC Integration Example
 *
 * This file demonstrates how to integrate the new modular RiskVC JavaScript files
 * into your existing Default.cshtml view file.
 *
 * DO NOT USE THIS FILE DIRECTLY - It's just an example/reference
 * Copy the relevant parts into your actual view file
 */

// ============================================================================
// STEP 1: Add script references to your Default.cshtml
// ============================================================================

/*
Add these script tags at the bottom of your Default.cshtml file, before the closing </body> tag:

<script src="~/view-resources/Areas/App/Views/RiskHazards/RiskVC.Core.js"></script>
<script src="~/view-resources/Areas/App/Views/RiskHazards/RiskVC.Main.js"></script>

OR if you're using ASP.NET Core Tag Helpers:

<script asp-src-include="~/view-resources/Areas/App/Views/RiskHazards/RiskVC.Core.js"></script>
<script asp-src-include="~/view-resources/Areas/App/Views/RiskHazards/RiskVC.Main.js"></script>
*/


// ============================================================================
// STEP 2: Initialize RiskVC in your page-specific script
// ============================================================================

/*
Add this code in a <script> block or your page-specific JS file:
*/

(function () {
    'use strict';

    // Example 1: Simple initialization for VIEW mode
    $(document).ready(function () {
        RiskVC.Main.init({
            riskId: 123,  // Replace with actual risk ID from your model
            mode: 'view'  // Read-only mode
        });
    });

    // Example 2: Initialize for EDIT mode with auto-save
    $(document).ready(function () {
        RiskVC.Main.init({
            riskId: 123,      // Replace with actual risk ID
            mode: 'edit',     // Editable mode
            autoSave: true,   // Enable auto-save
            autoSaveInterval: 30000  // Auto-save every 30 seconds
        });
    });

    // Example 3: Using Razor syntax to pass risk ID from server
    /*
    @{
        var riskId = Model.RiskId;
    }

    <script>
        $(document).ready(function () {
            RiskVC.Main.init({
                riskId: @riskId,
                mode: '@(Model.IsReadOnly ? "view" : "edit")'
            });
        });
    </script>
    */

})();


// ============================================================================
// STEP 3: Working with the API
// ============================================================================

(function () {
    'use strict';

    // Example 1: Load risk data for viewing
    RiskVC.API.getCompleteRiskDataForView(123)
        .done(function (data) {
            console.log('Risk data:', data);
            // Access different sections:
            console.log('Causes:', data.causes);
            console.log('Consequences:', data.consequences);
            console.log('Controls:', data.controls);
            console.log('Statistics:', data.statistics);
        });

    // Example 2: Load risk data for editing
    RiskVC.API.getCompleteRiskDataForEdit(123)
        .done(function (data) {
            console.log('Editable risk data:', data);
            // Now you can modify and save
        });

    // Example 3: Get cached lookup data
    RiskVC.API.getCachedRiskImpacts()
        .done(function (impacts) {
            // Populate dropdown
            $('#RiskImpactId').empty();
            $.each(impacts, function (i, impact) {
                $('#RiskImpactId').append(
                    $('<option></option>')
                        .val(impact.id)
                        .text(impact.displayName)
                );
            });
        });

    // Example 4: Get risk types for specific activity
    var activityId = 5;
    RiskVC.API.getCachedRiskTypes(activityId)
        .done(function (types) {
            console.log('Risk types for activity:', types);
        });

})();


// ============================================================================
// STEP 4: Using AI Features
// ============================================================================

(function () {
    'use strict';

    // Example 1: Get AI suggestions for causes with modal
    $('#btnGenerateCauses').on('click', function () {
        var hazard = $('#RiskDescription').val();
        var activity = $('#RiskActivity').text();

        if (!hazard || !activity) {
            RiskVC.Utils.showWarning('Please enter hazard and activity');
            return;
        }

        RiskVC.AIHelper.generateSuggestions(
            function () {
                return RiskVC.API.AI.getCauseSuggestions(hazard, activity);
            },
            function (suggestions) {
                // Show modal to select suggestions
                RiskVC.AIHelper.showSuggestionsModal(suggestions, function (selected) {
                    // Add selected suggestions to repeater
                    $.each(selected, function (i, cause) {
                        // Your repeater add logic here
                        console.log('Adding cause:', cause);
                    });
                });
            }
        );
    });

    // Example 2: Get control suggestions
    $('#btnGenerateControls').on('click', function () {
        var hazard = $('#RiskDescription').val();
        var activity = $('#RiskActivity').text();

        RiskVC.API.AI.getControlSuggestions(hazard, activity)
            .done(function (suggestions) {
                RiskVC.AIHelper.showSuggestionsModal(suggestions, function (selected) {
                    console.log('Selected controls:', selected);
                    // Add to your UI
                });
            })
            .fail(function (error) {
                RiskVC.Utils.showError(error.message);
            });
    });

    // Example 3: Get contingency plan
    $('#btnGenerateContingency').on('click', function () {
        var hazard = $('#RiskDescription').val();
        var activity = $('#RiskActivity').text();

        RiskVC.Utils.showLoading('Generating contingency plan...');

        RiskVC.API.AI.getContingencyPlan(hazard, activity)
            .done(function (plan) {
                RiskVC.Utils.hideLoading();
                $('#ContingencyPlan').val(plan);
                RiskVC.Utils.showSuccess('Contingency plan generated');
            })
            .fail(function (error) {
                RiskVC.Utils.hideLoading();
                RiskVC.Utils.showError(error.message);
            });
    });

})();


// ============================================================================
// STEP 5: Using Utility Functions
// ============================================================================

(function () {
    'use strict';

    // Example 1: Validation
    function validateForm() {
        var description = $('#RiskDescription').val();
        if (!RiskVC.Utils.validateRequired(description, 'Risk Description')) {
            return false;
        }

        if (!RiskVC.Utils.validateLength(description, 'Risk Description', 500)) {
            return false;
        }

        return true;
    }

    // Example 2: Formatting
    var totalLoss = 1234567.89;
    var formatted = RiskVC.Utils.formatCurrency(totalLoss, 'USD');
    console.log('Formatted loss:', formatted); // "$1,234,567.89"

    var score = 85.7;
    var formattedScore = RiskVC.Utils.formatNumber(score, 1);
    console.log('Formatted score:', formattedScore); // "85.7"

    // Example 3: Date formatting
    var date = new Date();
    console.log('Formatted date:', RiskVC.Utils.formatDate(date));
    console.log('Formatted datetime:', RiskVC.Utils.formatDateTime(date));

    // Example 4: Notifications
    $('#btnSave').on('click', function () {
        if (!validateForm()) {
            return;
        }

        RiskVC.Utils.showLoading('Saving...');

        // Your save logic
        setTimeout(function () {
            RiskVC.Utils.hideLoading();
            RiskVC.Utils.showSuccess('Risk saved successfully');
        }, 1000);
    });

    // Example 5: Confirmation dialogs
    $('#btnDelete').on('click', function () {
        RiskVC.Utils.confirm('Are you sure you want to delete this risk?')
            .done(function (confirmed) {
                if (confirmed) {
                    // Delete logic
                    console.log('Deleting risk...');
                }
            });
    });

    // Example 6: Debounced search
    var searchRisks = RiskVC.Utils.debounce(function () {
        var query = $('#SearchBox').val();
        console.log('Searching for:', query);
        // Your search logic
    }, 300);

    $('#SearchBox').on('keyup', searchRisks);

})();


// ============================================================================
// STEP 6: Event Handling
// ============================================================================

(function () {
    'use strict';

    // Listen for data loaded event
    $(document).on('riskvc:dataLoaded', function (event, data) {
        console.log('Risk data loaded:', data);
        // Perform custom actions after data loads
    });

    // Listen for data changed event
    $(document).on('riskvc:changed', function () {
        console.log('Risk data has unsaved changes');
        // Show unsaved indicator
        $('#UnsavedIndicator').show();
    });

    // Listen for statistics displayed event
    $(document).on('riskvc:statisticsDisplayed', function (event, stats) {
        console.log('Statistics displayed:', stats);
        // Custom statistics visualization
    });

    // Listen for UI populated event
    $(document).on('riskvc:uiPopulated', function (event, data) {
        console.log('UI populated with data');
        // Custom UI enhancements
    });

})();


// ============================================================================
// STEP 7: Working with Repeaters
// ============================================================================

(function () {
    'use strict';

    // Example 1: Initialize repeater for causes
    RiskVC.RepeaterHelper.initialize('#causesRepeater', {
        show: function () {
            $(this).slideDown();
        },
        hide: function (deleteElement) {
            RiskVC.Utils.confirm('Delete this cause?').done(function (confirmed) {
                if (confirmed) {
                    $(this).slideUp(deleteElement);
                }
            }.bind(this));
        }
    });

    // Example 2: Get repeater data
    function getCausesData() {
        return RiskVC.RepeaterHelper.getData('#causesRepeater');
    }

    // Example 3: Set repeater data
    function loadCauses(causes) {
        RiskVC.RepeaterHelper.setData('#causesRepeater', causes);
    }

    // Example 4: Add new item
    $('#btnAddCause').on('click', function () {
        RiskVC.RepeaterHelper.addItem('#causesRepeater');
    });

    // Example 5: Clear all items
    $('#btnClearCauses').on('click', function () {
        RiskVC.Utils.confirm('Clear all causes?').done(function (confirmed) {
            if (confirmed) {
                RiskVC.RepeaterHelper.clearAll('#causesRepeater');
            }
        });
    });

})();


// ============================================================================
// STEP 8: Complete Integration Example
// ============================================================================

(function () {
    'use strict';

    var MyRiskPage = {
        riskId: 123, // Replace with actual ID

        init: function () {
            // Initialize RiskVC
            RiskVC.Main.init({
                riskId: this.riskId,
                mode: 'edit'
            });

            // Setup event listeners
            this.setupEventListeners();

            // Setup repeaters
            this.setupRepeaters();
        },

        setupEventListeners: function () {
            var self = this;

            // Save button
            $('#btnSave').on('click', function () {
                self.save();
            });

            // Generate AI buttons
            $('#btnGenerateCauses').on('click', function () {
                self.generateCauses();
            });

            $('#btnGenerateControls').on('click', function () {
                self.generateControls();
            });

            // Data loaded event
            $(document).on('riskvc:dataLoaded', function (event, data) {
                self.onDataLoaded(data);
            });
        },

        setupRepeaters: function () {
            // Initialize all repeaters
            RiskVC.RepeaterHelper.initialize('#causesRepeater');
            RiskVC.RepeaterHelper.initialize('#consequencesRepeater');
            RiskVC.RepeaterHelper.initialize('#controlsRepeater');
            RiskVC.RepeaterHelper.initialize('#mitigationsRepeater');
        },

        save: function () {
            if (!this.validate()) {
                return;
            }

            var data = this.collectData();

            RiskVC.Utils.showLoading('Saving risk...');

            // Your actual save API call
            // abp.services.app.riskHazards.update(data)
            //     .done(function() {
            //         RiskVC.Utils.hideLoading();
            //         RiskVC.Utils.showSuccess();
            //     });
        },

        validate: function () {
            // Your validation logic
            return true;
        },

        collectData: function () {
            return {
                riskHazard: {
                    id: this.riskId,
                    description: $('#RiskDescription').val()
                    // ... other fields
                },
                causes: RiskVC.RepeaterHelper.getData('#causesRepeater'),
                controls: RiskVC.RepeaterHelper.getData('#controlsRepeater')
                // ... other sections
            };
        },

        generateCauses: function () {
            var hazard = $('#RiskDescription').val();
            var activity = $('#RiskActivity').text();

            RiskVC.AIHelper.generateSuggestions(
                function () {
                    return RiskVC.API.AI.getCauseSuggestions(hazard, activity);
                },
                function (suggestions) {
                    RiskVC.AIHelper.showSuggestionsModal(suggestions, function (selected) {
                        // Add to repeater
                        var currentData = RiskVC.RepeaterHelper.getData('#causesRepeater');
                        $.each(selected, function (i, cause) {
                            currentData.push({
                                id: 0,
                                description: cause,
                                riskHazardId: this.riskId
                            });
                        }.bind(this));
                        RiskVC.RepeaterHelper.setData('#causesRepeater', currentData);
                    }.bind(this));
                }.bind(this)
            );
        },

        generateControls: function () {
            // Similar to generateCauses
        },

        onDataLoaded: function (data) {
            console.log('Risk data loaded:', data);

            // Populate repeaters
            RiskVC.RepeaterHelper.setData('#causesRepeater', data.causes);
            RiskVC.RepeaterHelper.setData('#consequencesRepeater', data.consequences);
            RiskVC.RepeaterHelper.setData('#controlsRepeater', data.controls);

            // Display statistics
            $('#TotalCauses').text(data.statistics.totalCauses);
            $('#TotalControls').text(data.statistics.totalControls);
            $('#ControlEffectiveness').text(data.statistics.controlEffectivenessScore + '%');
        }
    };

    // Initialize on document ready
    $(document).ready(function () {
        MyRiskPage.init();
    });

})();


// ============================================================================
// DEBUGGING
// ============================================================================

// Enable debug mode to see console logs
RiskVC.Debug.enabled = true;

// Check if RiskVC is loaded
console.log('RiskVC loaded:', typeof RiskVC !== 'undefined');
console.log('RiskVC.Core loaded:', typeof RiskVC.API !== 'undefined');
console.log('RiskVC.Main loaded:', typeof RiskVC.Main !== 'undefined');
