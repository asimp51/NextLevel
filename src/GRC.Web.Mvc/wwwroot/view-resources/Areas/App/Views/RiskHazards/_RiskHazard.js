/**
 * Risk Hazard Module - Optimized External JavaScript
 * Purpose: Centralized JavaScript for all RiskHazard functionality across 9 tabs
 * Architecture: Module pattern with namespace isolation
 * Created: 2025-01-25
 *
 * Benefits:
 * - Loaded once per page (browser cached)
 * - No re-parsing on RiskHazard switch
 * - Organized by tabs for maintainability
 * - Clean separation from HTML
 */

(function() {
    'use strict';

    /**
     * Main Risk Hazard Module
     * Manages initialization and cleanup of all tabs
     */
    window.RiskHazardModule = {
        currentRiskId: null,

        /**
         * Initialize all tabs for a new RiskHazard
         * Called after HTML is loaded via AJAX
         * @param {number} riskId - The ID of the RiskHazard being displayed
         */
        init: function(riskId) {
            console.log('RiskHazardModule: Initializing for Risk ID:', riskId);
            this.currentRiskId = riskId;

            // Initialize each tab
            this.Tab1_InherentRisk.init();
            this.Tab2_CurrentRisk.init();
            this.Tab3_Mitigation.init();
            this.Tab4_Contingency.init();
            this.Tab5_TaskManagement.init();
            this.Tab7_LinkKPI.init();
            this.Tab8_EstimatedLoss.init();
            this.Tab9_RiskSimulator.init();

            console.log('RiskHazardModule: Initialization complete');
        },

        /**
         * Cleanup when switching to different RiskHazard
         * Prevents memory leaks and event handler accumulation
         */
        cleanup: function() {
            console.log('RiskHazardModule: Cleaning up Risk ID:', this.currentRiskId);

            // Destroy all DataTables
            if ($.fn.DataTable) {
                $.fn.dataTable.tables({ visible: true, api: true }).destroy();
            }

            // Unbind all events from container
            $('#riskHazardContainer').off();

            // Clear risk ID
            this.currentRiskId = null;

            console.log('RiskHazardModule: Cleanup complete');
        },

        /**
         * Tab 1: Inherent Risk (Base Risk)
         * Handles: Causes repeater, Consequences repeater, Calculator button
         */
        Tab1_InherentRisk: {
            init: function() {
                console.log('Tab 1 (Inherent Risk): Initializing...');

                this.initCausesRepeater();
                this.initConsequencesRepeater();
                this.initCalculatorButton();

                console.log('Tab 1: Ready');
            },

            /**
             * Initialize Causes Repeater (kt_repeater_8)
             * Handles dynamic add/delete of causes with numbering
             */
            initCausesRepeater: function() {
                var $repeater = $('#kt_repeater_8');
                if ($repeater.length === 0) return;

                var hasCauses = $repeater.find('.repeat1 [data-repeater-item]').length > 0;

                $repeater.repeater({
                    initEmpty: !hasCauses,

                    defaultValues: {
                        'text-input': 'foo'
                    },

                    show: function () {
                        $(this).find("div[id='ion']").hide();
                        var repeaterItems = $("div[data-repeater-item] > div.cau").length;

                        $(this).find("span[id='incrementC1']").text(repeaterItems);
                        $(this).find(".input-group-append").attr("id", "");

                        $(this).slideDown();
                    },

                    hide: function (deleteElement) {
                        var id = $(this).find(".input-group-append")[0].id;

                        if (id != "") {
                            // Existing cause - confirm and delete from server
                            abp.message.confirm(
                                '',
                                app.localize('AreYouSure'),
                                function (isConfirmed) {
                                    if (isConfirmed) {
                                        abp.ui.setBusy();

                                        _riskPostMitigationsService.delete({
                                            id: id
                                        }).done(function () {
                                            abp.ui.clearBusy();
                                            $(this).slideUp(deleteElement);
                                            abp.notify.success(app.localize('SuccessfullyDeleted'));

                                            // Renumber remaining items
                                            RiskHazardModule.Tab1_InherentRisk.renumberCauses();
                                        });
                                    }
                                }
                            );
                        }
                        else {
                            // New cause (not saved yet) - just remove from UI
                            $(this).slideUp(deleteElement);
                            RiskHazardModule.Tab1_InherentRisk.renumberCauses();
                        }
                    }
                });

                console.log('Tab 1: Causes repeater initialized (' + (hasCauses ? 'with data' : 'empty') + ')');
            },

            /**
             * Renumber causes after add/delete
             */
            renumberCauses: function() {
                var repeaterItems = $(".repeat1").find('span[id="incrementC1"]').length;

                for (let i = 0; i < repeaterItems; i++) {
                    $(".repeat1").find("span[name='Repeated8[" + i + "][incrementC1]']").text("");
                    $(".repeat1").find("span[name='Repeated8[" + i + "][incrementC1]']").text(i + 1);
                }
            },

            /**
             * Initialize Consequences Repeater (kt_repeater_9)
             * Handles dynamic add/delete of consequences with numbering
             */
            initConsequencesRepeater: function() {
                var $repeater = $('#kt_repeater_9');
                if ($repeater.length === 0) return;

                var hasConsequences = $repeater.find('.repeat2 [data-repeater-item]').length > 0;

                $repeater.repeater({
                    initEmpty: !hasConsequences,

                    defaultValues: {
                        'text-input': 'foo'
                    },

                    show: function () {
                        $(this).find("div[id='ion']").hide();
                        var repeaterItems = $("div[data-repeater-item] > div.con").length;

                        $(this).find("span[id='incrementC2']").text(repeaterItems);
                        $(this).find(".input-group-append").attr("id", "");

                        $(this).slideDown();
                    },

                    hide: function (deleteElement) {
                        var id = $(this).find(".input-group-append")[0].id;

                        if (id != "") {
                            // Existing consequence - confirm and delete from server
                            abp.message.confirm(
                                '',
                                app.localize('AreYouSure'),
                                function (isConfirmed) {
                                    if (isConfirmed) {
                                        abp.ui.setBusy();

                                        _riskPostMitigationsService.delete({
                                            id: id
                                        }).done(function () {
                                            abp.ui.clearBusy();
                                            $(this).slideUp(deleteElement);
                                            abp.notify.success(app.localize('SuccessfullyDeleted'));

                                            // Renumber remaining items
                                            RiskHazardModule.Tab1_InherentRisk.renumberConsequences();
                                        });
                                    }
                                }
                            );
                        }
                        else {
                            // New consequence (not saved yet) - just remove from UI
                            $(this).slideUp(deleteElement);
                            RiskHazardModule.Tab1_InherentRisk.renumberConsequences();
                        }
                    }
                });

                console.log('Tab 1: Consequences repeater initialized (' + (hasConsequences ? 'with data' : 'empty') + ')');
            },

            /**
             * Renumber consequences after add/delete
             */
            renumberConsequences: function() {
                var repeaterItems = $(".repeat2").find('span[id="incrementC2"]').length;

                for (let i = 0; i < repeaterItems; i++) {
                    $(".repeat2").find("span[name='Repeated9[" + i + "][incrementC2]']").text("");
                    $(".repeat2").find("span[name='Repeated9[" + i + "][incrementC2]']").text(i + 1);
                }
            },

            /**
             * Initialize Calculator Button
             * Opens Risk Matrix Tool modal for inherent risk assessment
             */
            initCalculatorButton: function() {
                // Remove existing handler to prevent duplicates
                $(document).off('click', '.CurrentRisk');

                // Bind new handler
                $(document).on('click', '.CurrentRisk', function (e) {
                    e.preventDefault();

                    var id = $("#hazardId").val();
                    $("#BaseOrResidual").val("Current");
                    $("#BaseRiskId").val(id);
                    $("#CurrentRiskId").val(id);
                    $("#ResidualRiskId").val(id);

                    // Open Risk Matrix Tool modal
                    _createOrEditModalRT.open({
                        id: $("#RiskHazard_CurrentRiskMatrixToolId" + id).val()
                    });
                });

                console.log('Tab 1: Calculator button initialized');
            }
        },

        /**
         * Tab 2: Current Risk
         * TODO: Extract all Tab 2 JavaScript from Default.cshtml
         */
        Tab2_CurrentRisk: {
            init: function() {
                console.log('Tab 2 (Current Risk): Initializing...');

                // TODO: Add Tab 2 initialization code here

                console.log('Tab 2: Ready');
            }
        },

        /**
         * Tab 3: Risk Mitigation and Residual Risk
         * TODO: Extract all Tab 3 JavaScript from Default.cshtml
         */
        Tab3_Mitigation: {
            init: function() {
                console.log('Tab 3 (Mitigation): Initializing...');

                // TODO: Add Tab 3 initialization code here
                // Example:
                // - Initialize controls grid
                // - Setup mitigation actions
                // - Calculate residual risk

                console.log('Tab 3: Ready');
            }
        },

        /**
         * Tab 4: Contingency Planning
         * TODO: Extract all Tab 4 JavaScript from Default.cshtml
         */
        Tab4_Contingency: {
            init: function() {
                console.log('Tab 4 (Contingency): Initializing...');

                // TODO: Add Tab 4 initialization code here

                console.log('Tab 4: Ready');
            }
        },

        /**
         * Tab 5: Task Management
         * TODO: Extract all Tab 5 JavaScript from Default.cshtml
         */
        Tab5_TaskManagement: {
            init: function() {
                console.log('Tab 5 (Task Management): Initializing...');

                // TODO: Add Tab 5 initialization code here
                // Example:
                // - Initialize tasks DataTable
                // - Setup task creation modal
                // - Bind task actions

                console.log('Tab 5: Ready');
            }
        },

        /**
         * Tab 7: Link KPI/KRI
         * TODO: Extract all Tab 7 JavaScript from Default.cshtml
         */
        Tab7_LinkKPI: {
            init: function() {
                console.log('Tab 7 (Link KPI): Initializing...');

                // TODO: Add Tab 7 initialization code here

                console.log('Tab 7: Ready');
            }
        },

        /**
         * Tab 8: Estimated Loss Values
         * TODO: Extract all Tab 8 JavaScript from Default.cshtml
         */
        Tab8_EstimatedLoss: {
            init: function() {
                console.log('Tab 8 (Estimated Loss): Initializing...');

                // TODO: Add Tab 8 initialization code here
                // Example:
                // - Initialize ELV calculations
                // - Setup charts
                // - Bind calculation events

                console.log('Tab 8: Ready');
            }
        },

        /**
         * Tab 9: Risk Simulator (ERM)
         * TODO: Extract all Tab 9 JavaScript from Default.cshtml
         */
        Tab9_RiskSimulator: {
            init: function() {
                console.log('Tab 9 (Risk Simulator): Initializing...');

                // TODO: Add Tab 9 initialization code here
                // Example:
                // - Initialize ERM assessment
                // - Setup simulation controls
                // - Render results

                console.log('Tab 9: Ready');
            }
        }
    };

    // Auto-initialize if container exists on page load
    $(document).ready(function() {
        var $container = $('#riskHazardContainer');
        if ($container.length) {
            var riskId = $container.data('risk-id');
            if (riskId) {
                console.log('RiskHazardModule: Auto-initializing on page load');
                window.RiskHazardModule.init(riskId);
            }
        }
    });

})();
