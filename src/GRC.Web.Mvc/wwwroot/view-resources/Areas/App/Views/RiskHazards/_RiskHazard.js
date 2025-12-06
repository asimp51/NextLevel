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
         * Handles: Existing Controls repeater, Treatment Plan selection, Base Risk calculator
         */
        Tab2_CurrentRisk: {
            init: function() {
                console.log('Tab 2 (Current Risk): Initializing...');

                this.initExistingControlsRepeater();
                this.initTreatmentPlanSelection();
                this.initBaseRiskCalculator();

                // Initialize Control Effectiveness for Tab 2
                RiskHazardModule.ControlEffectiveness.init();

                console.log('Tab 2: Ready');
            },

            /**
             * Initialize Existing Controls Repeater (kt_repeater_4)
             * Handles dynamic add/delete of controls with effectiveness ratings
             */
            initExistingControlsRepeater: function() {
                var $repeater = $('#kt_repeater_4');
                if ($repeater.length === 0) return;

                var hasControls = $repeater.find('.repeat [data-repeater-item]').length > 0;

                $repeater.repeater({
                    initEmpty: !hasControls,

                    defaultValues: {
                        'text-input': 'foo'
                    },

                    show: function () {
                        $(this).find("div[id='ion']").hide();
                        var repeaterItems = $("div[data-repeater-item] > div.ctr").length;

                        $(this).find("span[id='incrementH']").text(repeaterItems);
                        var el = $(this).find(".cl1").children("input").attr("id");
                        el = Math.random() * 100;

                        // Update radio button IDs to prevent conflicts
                        $(this).find("input*[id*='customRadio1']").attr('id', "customRadio1" + (el + repeaterItems));
                        $(this).find("label*[for*='customRadio1']").attr('for', "customRadio1" + (el + repeaterItems));
                        $(this).find("input*[id*='customRadio2']").attr('id', "customRadio2" + (el + repeaterItems));
                        $(this).find("label*[for*='customRadio2']").attr('for', "customRadio2" + (el + repeaterItems));
                        $(this).find("input*[id*='customRadio3']").attr('id', "customRadio3" + (el + repeaterItems));
                        $(this).find("label*[for*='customRadio3']").attr('for', "customRadio3" + (el + repeaterItems));

                        $(this).find(".input-group-append").attr("id", "");
                        $('[data-toggle="tooltip"]').tooltip();

                        $(this).slideDown();

                        // Calculate control score
                        RiskHazardModule.Tab2_CurrentRisk.calculateControlScore();
                    },

                    hide: function (deleteElement) {
                        var id = $(this).find(".input-group-append")[0].id;

                        if (id != "") {
                            // Existing control - confirm and delete from server
                            abp.message.confirm(
                                '',
                                app.localize('AreYouSure'),
                                function (isConfirmed) {
                                    if (isConfirmed) {
                                        abp.ui.setBusy();

                                        _riskControlsService.delete({
                                            id: id
                                        }).done(function () {
                                            abp.ui.clearBusy();
                                            $(this).slideUp(deleteElement);
                                            abp.notify.success(app.localize('SuccessfullyDeleted'));

                                            // Renumber remaining items
                                            RiskHazardModule.Tab2_CurrentRisk.renumberControls();
                                            RiskHazardModule.Tab2_CurrentRisk.calculateControlScore();
                                        });
                                    }
                                }
                            );
                        }
                        else {
                            // New control (not saved yet) - just remove from UI
                            $(this).slideUp(deleteElement);
                            RiskHazardModule.Tab2_CurrentRisk.renumberControls();
                            RiskHazardModule.Tab2_CurrentRisk.calculateControlScore();
                        }
                    }
                });

                console.log('Tab 2: Existing controls repeater initialized (' + (hasControls ? 'with data' : 'empty') + ')');
            },

            /**
             * Renumber controls after add/delete
             */
            renumberControls: function() {
                var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                for (let i = 0; i < repeaterItems; i++) {
                    $(".repeat").find("span[name='Repeated1[" + i + "][incrementH]']").text("");
                    $(".repeat").find("span[name='Repeated1[" + i + "][incrementH]']").text(i + 1);
                }
            },

            /**
             * Calculate total control score based on effectiveness ratings
             * Weak (3) = 33%, Satisfactory (2) = 66%, Strong (1) = 100%
             */
            calculateControlScore: function() {
                var ctrlScore = 0;
                var totalCtrlScore = 0;
                var rVal = ($("input[type=radio].ctrl").length / 3);

                for (var i = 0; i < rVal; i++) {
                    if ($("input[type=radio].ctrl:checked")[i] != undefined) {
                        var value = $("input[type=radio].ctrl:checked")[i].value;
                        if (value == 1) {
                            ctrlScore += 100; // Strong
                        }
                        else if (value == 2) {
                            ctrlScore += 66; // Satisfactory
                        }
                        else if (value == 3) {
                            ctrlScore += 33; // Weak
                        }
                    }
                }

                if (ctrlScore != 0) {
                    totalCtrlScore = parseInt((ctrlScore / rVal));
                }
                else {
                    totalCtrlScore = 0;
                }

                $("#CT").text(totalCtrlScore + "%");
            },

            /**
             * Initialize Treatment Plan Selection
             * Updates display when user selects Mitigate/Transfer/Avoid/Accept
             */
            initTreatmentPlanSelection: function() {
                // Remove existing handler to prevent duplicates
                $('input[name="isBaseRiskAcceptable"]').off('change');

                // Bind new handler
                $('input[name="isBaseRiskAcceptable"]').on('change', function () {
                    var selectedLabel = $(this).next('.card-label');
                    var icon = selectedLabel.find('.card-icon').text();
                    var title = selectedLabel.find('.card-title').text();

                    // Update the top card pill if it exists
                    $('#selectedLabel').html('<span>' + icon + '</span> ' + title);
                });

                // Initialize selected value on page load
                $('input[name="isBaseRiskAcceptable"]:checked').each(function () {
                    var selectedLabel = $(this).next('.card-label');
                    var icon = selectedLabel.find('.card-icon').text();
                    var title = selectedLabel.find('.card-title').text();
                    $('#selectedLabel').html('<span>' + icon + '</span> ' + title);
                });

                console.log('Tab 2: Treatment plan selection initialized');
            },

            /**
             * Initialize Base Risk Calculator Button
             * Opens Risk Matrix Tool modal for base risk assessment
             */
            initBaseRiskCalculator: function() {
                // Remove existing handler to prevent duplicates
                $(document).off('click', '.BaseRisk');

                // Bind new handler
                $(document).on('click', '.BaseRisk', function (e) {
                    e.preventDefault();

                    var id = $("#hazardId").val();
                    $("#BaseOrResidual").val("Base");
                    $("#BaseRiskId").val(id);
                    $("#CurrentRiskId").val(id);
                    $("#ResidualRiskId").val(id);

                    // Open Risk Matrix Tool modal
                    _createOrEditModalRT.open({
                        id: $("#RiskHazard_BaseRiskMatrixToolId" + id).val()
                    });
                });

                console.log('Tab 2: Base risk calculator initialized');
            }
        },

        /**
         * Tab 3: Risk Mitigation and Residual Risk
         * Handles mitigation controls repeater, residual risk calculator, and approval workflow
         */
        Tab3_Mitigation: {
            init: function() {
                console.log('Tab 3 (Mitigation): Initializing...');

                this.initMitigationsRepeater();
                this.initResidualRiskCalculator();
                this.initApprovalButton();

                // Initialize Control Effectiveness for Tab 3 (handles mitigations too)
                RiskHazardModule.ControlEffectiveness.init();

                console.log('Tab 3: Ready');
            },

            /**
             * Initialize Mitigations Repeater (kt_repeater_3)
             * Handles dynamic add/delete of mitigation controls with effectiveness ratings and task assignment
             */
            initMitigationsRepeater: function() {
                var $repeater = $('#kt_repeater_3');
                if ($repeater.length === 0) return;

                var hasMitigations = $repeater.find('[data-repeater-item]').length > 0;

                $repeater.repeater({
                    initEmpty: !hasMitigations,
                    defaultValues: { 'text-input': 'foo' },

                    show: function () {
                        $(this).find("div[id='ion']").hide();

                        var repeaterItems = $('span[id="incrementH"]').length;
                        var el = $(this).prev().find(".S").children().children("input").attr("id");
                        el = Math.random();
                        $(this).find(".input-group-append").children().attr("id", "");

                        // Update checkbox IDs
                        $(this).find(".custom-checkbox").find("input[class='custom-control-input']").attr('id', "checkmeout" + el);
                        $(this).find(".custom-checkbox").find("label[class='custom-control-label']").attr('for', "checkmeout" + el);
                        $(this).find(".custom-checkbox").find("input[class='custom-control-input']").prop('disabled', false);

                        // Update radio button IDs to prevent conflicts
                        var riskId = RiskHazardModule.currentRiskId;
                        $(this).find("input*[id*='customRadio4']").attr('id', "customRadio4" + riskId + el);
                        $(this).find("label*[for*='customRadio4']").attr('for', "customRadio4" + riskId + el);
                        $(this).find("input*[id*='customRadio5']").attr('id', "customRadio5" + riskId + el);
                        $(this).find("label*[for*='customRadio5']").attr('for', "customRadio5" + riskId + el);
                        $(this).find("input*[id*='customRadio6']").attr('id', "customRadio6" + riskId + el);
                        $(this).find("label*[for*='customRadio6']").attr('for', "customRadio6" + riskId + el);

                        $(this).find(".input-group-append").attr("id", "");
                        $('[data-toggle="tooltip"]').tooltip();
                        $(this).slideDown();

                        // Calculate control score
                        RiskHazardModule.Tab3_Mitigation.calculateMitigationScore();
                    },

                    hide: function (deleteElement) {
                        var riskId = RiskHazardModule.currentRiskId;
                        var id = $(this).find(".input-group-append").children()[0].id;

                        if (id != "") {
                            // Existing mitigation - confirm and delete from server
                            abp.message.confirm('', app.localize('AreYouSure'),
                                function (isConfirmed) {
                                    if (isConfirmed) {
                                        abp.ui.setBusy();
                                        _riskMitigationsService.delete({ id: id }).done(function () {
                                            abp.ui.clearBusy();
                                            $(this).slideUp(deleteElement);
                                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                                            RiskHazardModule.Tab3_Mitigation.calculateMitigationScore();
                                        });
                                    }
                                }
                            );
                        }
                        else {
                            // New mitigation (not saved yet) - just remove from UI
                            $(this).slideUp(deleteElement);
                            RiskHazardModule.Tab3_Mitigation.calculateMitigationScore();
                        }

                        deleteElement();
                    }
                });

                console.log('Tab 3: Mitigations repeater initialized (' + (hasMitigations ? 'with data' : 'empty') + ')');
            },

            /**
             * Calculate total mitigation score based on effectiveness ratings
             * Weak (3) = 33%, Satisfactory (2) = 66%, Strong (1) = 100%
             */
            calculateMitigationScore: function() {
                var ctrlScore = 0;
                var totalCtrlScore = 0;
                var rVal = ($("input[type=radio].ctrl").length / 3);

                for (var i = 0; i < rVal; i++) {
                    if ($("input[type=radio].ctrl:checked")[i] != undefined) {
                        var value = $("input[type=radio].ctrl:checked")[i].value;
                        if (value == 1) {
                            ctrlScore += 100; // Strong
                        }
                        else if (value == 2) {
                            ctrlScore += 66; // Satisfactory
                        }
                        else if (value == 3) {
                            ctrlScore += 33; // Weak
                        }
                    }
                }

                if (ctrlScore != 0) {
                    totalCtrlScore = parseInt((ctrlScore / rVal));
                }
                else {
                    totalCtrlScore = 0;
                }

                $("#CT").text(totalCtrlScore + "%");
            },

            /**
             * Initialize Residual Risk Calculator Button
             * Opens Risk Matrix Tool modal for residual risk assessment
             */
            initResidualRiskCalculator: function() {
                // Remove existing handler to prevent duplicates
                $(document).off('click', '.ResidualRisk');

                // Bind new handler
                $(document).on('click', '.ResidualRisk', function (e) {
                    e.preventDefault();

                    var id = $("#hazardId").val();
                    $("#BaseOrResidual").val("Residual");
                    $("#BaseRiskId").val(id);
                    $("#CurrentRiskId").val(id);
                    $("#ResidualRiskId").val(id);

                    // Open Risk Matrix Tool modal
                    _createOrEditModalRT.open({
                        id: $("#RiskHazard_ResidualRiskMatrixToolId" + id).val()
                    });
                });

                console.log('Tab 3: Residual risk calculator initialized');
            },

            /**
             * Initialize Escalate Button (For high-value decisions)
             * Triggers risk escalation workflow
             */
            initApprovalButton: function() {
                // Remove existing handler to prevent duplicates
                $(document).off('click', '.RiskApproved');

                // Bind new handler
                $(document).on('click', '.RiskApproved', function (e) {
                    e.preventDefault();

                    var riskId = $(this).attr('id');

                    // Trigger escalation workflow
                    abp.message.confirm(
                        app.localize('EscalateRiskConfirmation'),
                        app.localize('AreYouSure'),
                        function (isConfirmed) {
                            if (isConfirmed) {
                                // TODO: Call escalation service
                                abp.notify.info(app.localize('EscalationWorkflowTriggered'));
                            }
                        }
                    );
                });

                console.log('Tab 3: Escalate button initialized');
            }
        },

        /**
         * Tab 4: Contingency Planning
         * Handles post-event mitigations repeater and contingency plan
         */
        Tab4_Contingency: {
            init: function () {
                console.log('Tab 4 (Contingency): Initializing...');

                this.initPostMitigationsRepeater();
                this.initEmployeeDropdownTree();

                console.log('Tab 4: Ready');
            },

            /**
             * Initialize Post-Event Mitigations Repeater (kt_repeater_7)
             * Simpler repeater with just description field (no ratings)
             */
            initPostMitigationsRepeater: function () {
                var $repeater = $('#kt_repeater_7');
                if ($repeater.length === 0) return;

                var hasPostMitigations = $repeater.find('.repeat3 [data-repeater-item]').length > 0;

                $repeater.repeater({
                    initEmpty: !hasPostMitigations,
                    defaultValues: { 'text-input': 'foo' },

                    show: function () {
                        $(this).find("div[id='ion']").hide();
                        var repeaterItems = $("div[data-repeater-item] > div.pem").length;
                        $(this).find("span[id='incrementC3']").text(repeaterItems);
                        $(this).find(".input-group-append").attr("id", "");
                        $(this).slideDown();
                    },

                    hide: function (deleteElement) {
                        var riskId = RiskHazardModule.currentRiskId;
                        var id = $(this).find(".input-group-append")[0].id;

                        if (id != "") {
                            // Existing post-mitigation - confirm and delete from server
                            abp.message.confirm('', app.localize('AreYouSure'),
                                function (isConfirmed) {
                                    if (isConfirmed) {
                                        abp.ui.setBusy();
                                        _riskPostMitigationsService.delete({ id: id }).done(function () {
                                            abp.ui.clearBusy();
                                            $(this).slideUp(deleteElement);
                                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                                            RiskHazardModule.Tab4_Contingency.renumberPostMitigations();
                                        });
                                    }
                                }
                            );
                        }
                        else {
                            // New post-mitigation (not saved yet) - just remove from UI
                            $(this).slideUp(deleteElement);
                            RiskHazardModule.Tab4_Contingency.renumberPostMitigations();
                        }
                    }
                });

                console.log('Tab 4: Post-event mitigations repeater initialized (' + (hasPostMitigations ? 'with data' : 'empty') + ')');
            },

            /**
             * Renumber post-mitigations after add/delete
             */
            renumberPostMitigations: function () {
                var repeaterItems = $(".repeat3").find('span[id="incrementC3"]').length;
                for (let i = 0; i < repeaterItems; i++) {
                    $(".repeat3").find("span[name='Repeated7[" + i + "][incrementC3]']").text("");
                    $(".repeat3").find("span[name='Repeated7[" + i + "][incrementC3]']").text(i + 1);
                }
            },

            /**
             * Initialize Syncfusion DropdownTree for Employee Selection
             */
            initEmployeeDropdownTree: function () {
                // DropdownTree is initialized via Razor tag helper
                // Just add any additional client-side customization here if needed
                console.log('Tab 4: Employee dropdown tree ready');
            }
        },


        /**
          * Tab 5: Task Management
          * Handles tasks DataTable and task creation
          */
        Tab5_TaskManagement: {
            dataTable: null,

            init: function () {
                console.log('Tab 5 (Task Management): Initializing...');

                this.initTasksDataTable();
                this.initCreateTaskButton();

                console.log('Tab 5: Ready');
            },

            /**
             * Initialize Tasks DataTable
             */
            initTasksDataTable: function () {
                var riskId = RiskHazardModule.currentRiskId;
                var $table = $('#TodolistsTable');

                if ($table.length === 0) return;

                // Destroy existing DataTable if exists
                if ($.fn.DataTable.isDataTable($table)) {
                    $table.DataTable().destroy();
                }

                this.dataTable = $table.DataTable({
                    paging: true,
                    serverSide: true,
                    processing: true,
                    listAction: {
                        ajaxFunction: _todolistsService.getAll,
                        inputFilter: function () {
                            return {
                                filter: $('#TodolistsTableFilter').val(),
                                riskHazardId: riskId
                            };
                        }
                    },
                    columnDefs: [
                        {
                            targets: 0,
                            data: 'title',
                            render: function (title) {
                                return '<span>' + title + '</span>';
                            }
                        },
                        {
                            targets: 1,
                            data: 'description',
                            render: function (description) {
                                return '<span>' + (description || '-') + '</span>';
                            }
                        },
                        {
                            targets: 2,
                            data: 'dueDate',
                            render: function (dueDate) {
                                if (dueDate) {
                                    return moment(dueDate).format('L');
                                }
                                return '-';
                            }
                        },
                        {
                            targets: 3,
                            data: 'status',
                            render: function (status) {
                                var badgeClass = 'badge-secondary';
                                if (status === 1) badgeClass = 'badge-warning'; // Pending
                                if (status === 2) badgeClass = 'badge-info'; // In Progress
                                if (status === 3) badgeClass = 'badge-success'; // Completed
                                return '<span class="badge ' + badgeClass + '">' + app.localize('TaskStatus_' + status) + '</span>';
                            }
                        },
                        {
                            targets: 4,
                            data: 'priority',
                            render: function (priority) {
                                var badgeClass = 'badge-secondary';
                                if (priority === 1) badgeClass = 'badge-danger'; // High
                                if (priority === 2) badgeClass = 'badge-warning'; // Medium
                                if (priority === 3) badgeClass = 'badge-info'; // Low
                                return '<span class="badge ' + badgeClass + '">' + app.localize('TaskPriority_' + priority) + '</span>';
                            }
                        },
                        {
                            targets: 5,
                            data: 'assignedToName',
                            render: function (assignedToName) {
                                return '<span>' + (assignedToName || '-') + '</span>';
                            }
                        },
                        {
                            targets: 6,
                            data: null,
                            orderable: false,
                            autoWidth: false,
                            render: function (data, type, row) {
                                var buttons = [];
                                buttons.push('<button class="btn btn-sm btn-icon btn-primary edit-task" data-id="' + row.id + '"><i class="fal fa-edit"></i></button>');
                                buttons.push('<button class="btn btn-sm btn-icon btn-danger delete-task ml-1" data-id="' + row.id + '"><i class="fal fa-trash"></i></button>');
                                return buttons.join(' ');
                            }
                        }
                    ]
                });

                console.log('Tab 5: Tasks DataTable initialized');
            },

            /**
             * Initialize Create Task Button
             */
            initCreateTaskButton: function () {
                // Remove existing handler to prevent duplicates
                $(document).off('click', '.addTask');

                // Bind new handler
                $(document).on('click', '.addTask', function (e) {
                    e.preventDefault();

                    var riskId = $(this).attr('id');

                    // Open task creation modal
                    _createOrEditTaskModal.open({ riskHazardId: riskId });
                });

                console.log('Tab 5: Create task button initialized');
            },

            /**
             * Refresh tasks DataTable
             */
            refreshTable: function () {
                if (this.dataTable) {
                    this.dataTable.ajax.reload();
                }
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
        },

        /**
         * Control Effectiveness Evaluation System
         * Handles modal-based 4-question evaluation for both existing controls and mitigation controls
         * Implements 4-level scoring system: Strong (4), Moderate (3), Weak (2), Ineffective (1)
         * Extracted from Default.cshtml lines 1552-1949
         */
        ControlEffectiveness: {
            chart: null,
            currentRating: 'Ineffective',
            currentColor: '#dc3545',

            /**
             * Initialize Control Effectiveness module
             * Sets up event handlers for evaluation buttons and modal interactions
             */
            init: function() {
                console.log('Control Effectiveness: Initializing...');

                this.initTooltips();
                this.bindEvaluateButtons();
                this.bindModalEvents();
                this.bindAnswerChanges();
                this.bindAssessmentModeToggle();
                this.bindQuickAssessmentButtons();
                this.initializeExistingData();

                console.log('Control Effectiveness: Ready');
            },

            /**
             * Initialize Bootstrap tooltips
             */
            initTooltips: function() {
                $('[data-toggle="tooltip"]').tooltip();
            },

            /**
             * Map score (0-4) to rating information
             * Returns: { rating, color, percentage, oldValue }
             */
            mapScoreToRating: function(score) {
                switch(score) {
                    case 4:
                        return { rating: 'Strong', color: '#28a745', percentage: 100, oldValue: 1 };
                    case 3:
                        return { rating: 'Moderate', color: '#ffc107', percentage: 75, oldValue: 2 };
                    case 2:
                        return { rating: 'Weak', color: '#fd7e14', percentage: 50, oldValue: 3 };
                    case 1:
                        return { rating: 'Ineffective', color: '#dc3545', percentage: 25, oldValue: 3 };
                    case 0:
                    default:
                        return { rating: 'Ineffective', color: '#dc3545', percentage: 0, oldValue: 3 };
                }
            },

            /**
             * Bind Assessment Mode Toggle (Quick vs Advanced)
             * Handles radio button change to show/hide appropriate sections
             */
            bindAssessmentModeToggle: function() {
                var self = this;

                // Remove existing handlers to prevent duplicates
                $('input[name="assessmentMode"]').off('change');

                // Bind new handler
                $('input[name="assessmentMode"]').on('change', function() {
                    var mode = $(this).val();

                    if (mode === 'quick') {
                        // Show Quick Assessment section
                        $('#quickAssessmentSection').show();
                        $('#advancedAssessmentSection').hide();

                        console.log('Switched to Quick Assessment mode');
                    } else if (mode === 'advanced') {
                        // Show Advanced Assessment section
                        $('#quickAssessmentSection').hide();
                        $('#advancedAssessmentSection').show();

                        console.log('Switched to Advanced Assessment mode');
                    }
                });
            },

            /**
             * Bind Quick Assessment Button Clicks
             * Handles clicking on the 4 visual rating buttons (Strong/Moderate/Weak/Ineffective)
             */
            bindQuickAssessmentButtons: function() {
                var self = this;

                // Remove existing handlers to prevent duplicates
                $(document).off('click', '.quick-rating-btn');

                // Bind new handler
                $(document).on('click', '.quick-rating-btn', function() {
                    var $btn = $(this);
                    var rating = parseInt($btn.data('rating')); // 4, 3, 2, or 1
                    var label = $btn.data('label'); // "Strong", "Moderate", "Weak", "Ineffective"

                    // Get rating info
                    var ratingInfo = self.mapScoreToRating(rating);

                    // Visual feedback: Remove selected state from all buttons
                    $('.quick-rating-btn .card').removeClass('border-primary')
                        .css('box-shadow', '')
                        .find('.fa-check-circle').remove();

                    // Add selected state to clicked button
                    $btn.find('.card')
                        .addClass('border-primary')
                        .css('box-shadow', '0 0 15px rgba(0,123,255,0.5)');

                    // Add checkmark icon
                    $btn.find('.card-body').prepend(
                        '<div style="position: absolute; top: 10px; right: 10px;"><i class="fal fa-check-circle fa-2x" style="color: white;"></i></div>'
                    );

                    // Update the score display
                    $('#totalScore').text(rating);
                    $('#effectivenessRating').text(ratingInfo.rating);
                    $('#scoreDisplay').css('backgroundColor', ratingInfo.color);
                    $('#effectivenessRating').css('color', 'white');

                    // Store the selected rating for save function
                    $('#controlEffectivenessModal').data('quickRating', rating);
                    $('#controlEffectivenessModal').data('quickLabel', label);

                    console.log('Quick Assessment: Selected ' + label + ' (Score: ' + rating + ')');
                });
            },

            /**
             * Bind click handlers for existing control evaluation buttons
             */
            bindEvaluateButtons: function () {
                var self = this;

                // Existing Controls
                $(document).off('click', '.evaluate-control-btn');
                $(document).on('click', '.evaluate-control-btn', function () {
                    var controlId = $(this).data('control-id');
                    var isMitigation = $(this).data('is-mitigation');
                    var row = $(this).closest('[data-repeater-item]');

                    // Get description from textarea for new controls (controlId = 0)
                    var description = row.find('textarea[name="description"]').val();

                    // Load modal from server
                    $.ajax({
                        url: '/App/RiskHazards/GetControlEffectivenessModal',
                        type: 'GET',
                        data: {
                            controlId: controlId,
                            isMitigation: isMitigation,
                            description: description  // Pass description for modal
                        },
                        success: function (html) {
                            // Inject modal HTML into body
                            $('#controlEffectivenessModalContainer').remove();
                            $('body').append('<div id="controlEffectivenessModalContainer">' + html + '</div>');

                            // Store row reference for save function
                            $('#controlEffectivenessModal').data('sourceRow', row);

                            // Open modal
                            $('#controlEffectivenessModal').modal('show');

                            // Re-initialize event handlers for new modal
                            self.init();
                        },
                        error: function () {
                            abp.notify.error('Failed to load effectiveness modal');
                        }
                    });
                });

                // Mitigation Controls
                $(document).off('click', '.evaluate-mitigation-btn');
                $(document).on('click', '.evaluate-mitigation-btn', function () {
                    var controlId = $(this).data('control-id');
                    var isMitigation = $(this).data('is-mitigation');
                    var row = $(this).closest('[data-repeater-item]');

                    // Get description from textarea for new mitigations
                    var description = row.find('textarea[name="description"]').val();

                    $.ajax({
                        url: '/App/RiskHazards/GetControlEffectivenessModal',
                        type: 'GET',
                        data: {
                            controlId: controlId,
                            isMitigation: isMitigation,
                            description: description  // Pass description for modal
                        },
                        success: function (html) {
                            $('#controlEffectivenessModalContainer').remove();
                            $('body').append('<div id="controlEffectivenessModalContainer">' + html + '</div>');

                            // Store row reference for save function
                            $('#controlEffectivenessModal').data('sourceRow', row);

                            $('#controlEffectivenessModal').modal('show');
                            self.init();
                        },
                        error: function () {
                            abp.notify.error('Failed to load effectiveness modal');
                        }
                    });
                });
            },


            /**
             * Bind modal events
             */
            bindModalEvents: function() {
                var self = this;

                // Reset modal state when opening
                $('#controlEffectivenessModal').on('show.bs.modal', function () {
                    self.resetModal();
                });

                // Initialize chart when modal is shown
                $('#controlEffectivenessModal').on('shown.bs.modal', function () {
                    self.updateScore();
                });
            },

            /**
             * Reset modal to default state
             * Called when modal opens
             */
            resetModal: function() {
                var self = this;

                // Reset assessment mode to Quick (default)
                $('#quickAssessmentMode').prop('checked', true);
                $('#quickAssessmentSection').show();
                $('#advancedAssessmentSection').hide();

                // Clear stored quick rating
                $('#controlEffectivenessModal').removeData('quickRating');
                $('#controlEffectivenessModal').removeData('quickLabel');

                // Remove selection styling from all quick buttons
                $('.quick-rating-btn .card').removeClass('border-primary')
                    .css('box-shadow', '')
                    .find('.fa-check-circle').remove();

                // Reset score display
                $('#totalScore').text('0');
                $('#effectivenessRating').text('Ineffective');
                $('#scoreDisplay').css('backgroundColor', '#dc3545');
                $('#effectivenessRating').css('color', 'white');

                // Reset advanced assessment dropdowns
                $('.control-eval-answer').val('0');

                console.log('Modal reset to default state (Quick Assessment mode)');
            },

            /**
             * Bind answer change events to update score in real-time
             */
            bindAnswerChanges: function() {
                var self = this;

                $(document).off('change', '.control-eval-answer');
                $(document).on('change', '.control-eval-answer', function() {
                    self.updateScore();
                });
            },

            /**
             * Update score display and chart based on current answers
             */
            updateScore: function() {
                var self = this;
                var totalScore = 0;

                $('.control-eval-answer').each(function() {
                    totalScore += parseInt($(this).val());
                });

                $('#totalScore').text(totalScore);

                // Use the 4-level mapping
                const ratingInfo = self.mapScoreToRating(totalScore);
                const rating = ratingInfo.rating;
                const color = ratingInfo.color;

                $('#effectivenessRating').text(rating);

                // Update score display color
                $('#scoreDisplay').css('backgroundColor', color);
                $('#effectivenessRating').css('color', 'white');

                self.currentRating = rating;
                self.currentColor = color;

                // Update chart
                self.updateChart(totalScore);
            },

            /**
             * Update or create ApexChart donut chart
             */
            updateChart: function(score) {
                var self = this;
                const ratingInfo = self.mapScoreToRating(score);

                // Destroy existing chart if it exists
                if (self.chart) {
                    self.chart.destroy();
                }

                // Create new ApexChart
                var options = {
                    series: [score, 4 - score],
                    chart: {
                        type: 'donut',
                        height: 250
                    },
                    colors: [ratingInfo.color, '#e9ecef'],
                    plotOptions: {
                        pie: {
                            donut: {
                                size: '75%',
                                labels: {
                                    show: true,
                                    name: {
                                        show: false
                                    },
                                    value: {
                                        show: true,
                                        fontSize: '30px',
                                        fontFamily: 'Arial, sans-serif',
                                        fontWeight: 'bold',
                                        color: '#000',
                                        formatter: function (val) {
                                            return val + "/4";
                                        }
                                    },
                                    total: {
                                        show: true,
                                        showAlways: true,
                                        label: ratingInfo.rating,
                                        fontSize: '16px',
                                        fontFamily: 'Arial, sans-serif',
                                        fontWeight: 'bold',
                                        color: ratingInfo.color,
                                        formatter: function (w) {
                                            return ratingInfo.rating;
                                        }
                                    }
                                }
                            }
                        }
                    },
                    dataLabels: {
                        enabled: false
                    },
                    legend: {
                        show: false
                    },
                    tooltip: {
                        enabled: false
                    },
                    stroke: {
                        width: 0
                    }
                };

                var chartElement = document.querySelector("#effectivenessChart");
                if (chartElement) {
                    self.chart = new ApexCharts(chartElement, options);
                    self.chart.render();
                }
            },

            /**
             * Save control evaluation and update UI
             * Called when user clicks Save button in modal
             */
            saveControlEvaluation: function () {
                var self = this;
                const controlId = $('#modalControlId').val();
                const isMitigation = $('#modalIsMitigation').val() === 'true';
                const assessmentMode = $('input[name="assessmentMode"]:checked').val();

                let score;
                if (assessmentMode === 'quick') {
                    score = $('#controlEffectivenessModal').data('quickRating');
                    if (!score) {
                        abp.notify.warn('Please select a rating');
                        return;
                    }
                } else {
                    score = parseInt($('#totalScore').text());
                }

                // Get all form values
                var controlName = $('#controlName').val();
                var controlCategory = $('#controlCategory').val();
                var controlType = $('#controlType').val();
                var controlFrequency = $('#controlFrequency').val();

                // Get responsibility from Syncfusion dropdown
                var responsibilityTree = ej.base.getComponent(document.getElementById('responsibility'), 'dropdowntree');
                var responsibilityValue = responsibilityTree ? responsibilityTree.value[0] : null;

                // Get the source row that was stored when modal opened
                var row = $('#controlEffectivenessModal').data('sourceRow');

                // UPDATE HIDDEN FIELDS in the repeater row
                row.find('.control-effectiveness-controlname').val(controlName);
                row.find('.control-effectiveness-category').val(controlCategory);
                row.find('.control-effectiveness-type').val(controlType);
                row.find('.control-effectiveness-frequency').val(controlFrequency);
                row.find('.control-effectiveness-responsibility').val(responsibilityValue);
                row.find('.control-effectiveness-assessmentmode').val(assessmentMode);
                row.find('.control-effectiveness-q1').val($('[data-question="1"]').val() || '0');
                row.find('.control-effectiveness-q2').val($('[data-question="2"]').val() || '0');
                row.find('.control-effectiveness-q3').val($('[data-question="3"]').val() || '0');
                row.find('.control-effectiveness-q4').val($('[data-question="4"]').val() || '0');
                row.find('.control-effectiveness-limit').val(score);

                // UPDATE BADGE in UI
                var badgeColor = score == 4 ? 'success' : score == 3 ? 'warning' : score == 2 ? 'orange' : 'danger';
                var ratingText = score == 4 ? 'Strong' : score == 3 ? 'Moderate' : score == 2 ? 'Weak' : 'Ineffective';

                var badgeHtml = '<span class="badge badge-' + badgeColor + '" style="font-size: 0.85rem; padding: 0.4rem 0.6rem;">' +
                                ratingText + ' (' + score + '/4)</span>';

                // Update badge (works for both ID-based and class-based badges)
                if (controlId && controlId !== '0') {
                    $('#effectivenessBadge_' + controlId).html(badgeHtml);
                } else {
                    row.find('.effectivenessBadge').html(badgeHtml);
                }

                // Update ExistingControl with weakest control
                self.updateExistingControl();

                // Close modal
                $('#controlEffectivenessModal').modal('hide');
                abp.notify.success('Effectiveness evaluation saved to form. Click Save button to persist.');
            },


            /**
             * Recalculate overall Control Total (CT) percentage
             * Combines both new evaluation system and old radio button system
             */
            recalculateCT: function() {
                var self = this;
                var totalPercentage = 0;
                var controlCount = 0;

                // NEW: Calculate using percentages from new system
                // For controls with new evaluation system
                $('.control-eval-data').each(function() {
                    try {
                        var evalData = JSON.parse($(this).val());
                        if (evalData && evalData.percentage !== undefined && evalData.percentage > 0) {
                            totalPercentage += parseInt(evalData.percentage);
                            controlCount++;
                        }
                    } catch(e) {
                        console.error('Error parsing eval data:', e);
                    }
                });

                // For mitigation controls with new evaluation system
                $('.mitigation-eval-data').each(function() {
                    try {
                        var evalData = JSON.parse($(this).val());
                        if (evalData && evalData.percentage !== undefined && evalData.percentage > 0) {
                            totalPercentage += parseInt(evalData.percentage);
                            controlCount++;
                        }
                    } catch(e) {
                        console.error('Error parsing mitigation eval data:', e);
                    }
                });

                // For controls without new evaluation data (using old system)
                // First, check existing controls
                $('.control-effectiveness-value').each(function() {
                    var row = $(this).closest('.form-row');
                    var evalDataField = row.find('.control-eval-data');
                    var percentageField = row.find('.control-percentage');

                    // Only count if no new evaluation data exists or percentage is 0
                    if (!evalDataField.val() || percentageField.val() == '0') {
                        var oldValue = parseInt($(this).val()) || 0;
                        var percentage = 0;
                        if (oldValue === 1) {
                            percentage = 100; // Strong
                        } else if (oldValue === 2) {
                            percentage = 75; // Moderate (NEW: 75% instead of 66%)
                        } else if (oldValue === 3) {
                            percentage = 25; // Ineffective (NEW: 25% instead of 33%)
                        }
                        totalPercentage += percentage;
                        controlCount++;
                    }
                });

                // For mitigation controls without new evaluation data
                $('input[name$="[controlLimit]"]').not('.control-effectiveness-value').each(function() {
                    var row = $(this).closest('.form-row');
                    var evalDataField = row.find('.mitigation-eval-data');
                    var percentageField = row.find('.mitigation-percentage');

                    // Only count if no new evaluation data exists or percentage is 0
                    if (!evalDataField.val() || percentageField.val() == '0') {
                        var oldValue = parseInt($(this).val()) || 0;
                        var percentage = 0;
                        if (oldValue === 1) {
                            percentage = 100; // Strong
                        } else if (oldValue === 2) {
                            percentage = 66; // Moderate/Satisfactory (old system - keep 66% for backward compat)
                        } else if (oldValue === 3) {
                            percentage = 33; // Weak (old system - keep 33% for backward compat)
                        }
                        totalPercentage += percentage;
                        controlCount++;
                    }
                });

                if (controlCount > 0) {
                    var overallPercentage = Math.round(totalPercentage / controlCount);
                    $('#CT').text(overallPercentage + '%');
                } else {
                    $('#CT').text('0%');
                }

                // Update MCR display
                $('#MCR').show();
                $('#MCR').addClass('d-flex flex-wrap js-update-hdr-color');
            },

            /**
             * Update ExistingControl field with weakest control rating
             * Finds the minimum ControlLimit value from both existing controls and mitigations
             * Displays weakest rating text with colored background
             */
            updateExistingControl: function() {
                var weakestScore = 5; // Start with max + 1 to detect if any controls exist
                var hasControls = false;

                // Check all existing controls
                $('[data-repeater-list="Repeated1"] [data-repeater-item]').each(function() {
                    var score = parseInt($(this).find('.control-effectiveness-limit').val());
                    if (score > 0) { // Only count evaluated controls
                        hasControls = true;
                        if (score < weakestScore) {
                            weakestScore = score;
                        }
                    }
                });

                // Check all mitigation controls
                $('#kt_repeater_3 [data-repeater-item]').each(function() {
                    var score = parseInt($(this).find('.control-effectiveness-limit').val());
                    if (score > 0) { // Only count evaluated controls
                        hasControls = true;
                        if (score < weakestScore) {
                            weakestScore = score;
                        }
                    }
                });

                // Update display based on weakest control
                var displayHtml = '';
                if (!hasControls || weakestScore === 5) {
                    // No controls evaluated
                    displayHtml = '<span class="badge badge-secondary" style="font-size: 1.2rem; padding: 0.5rem 1rem;">Not Evaluated</span>';
                } else {
                    // Map score to rating and color
                    var ratingText = '';
                    var bgColor = '';

                    if (weakestScore === 4) {
                        ratingText = 'Strong';
                        bgColor = '#28a745'; // Green
                    } else if (weakestScore === 3) {
                        ratingText = 'Moderate';
                        bgColor = '#ffc107'; // Yellow
                    } else if (weakestScore === 2) {
                        ratingText = 'Weak';
                        bgColor = '#fd7e14'; // Orange
                    } else if (weakestScore === 1) {
                        ratingText = 'Ineffective';
                        bgColor = '#dc3545'; // Red
                    }

                    displayHtml = '<span class="badge" style="background-color: ' + bgColor + '; color: white; font-size: 1.2rem; padding: 0.5rem 1rem;">' + ratingText + '</span>';
                }

                // Update the CT display (which we're repurposing for ExistingControl)
                $('#CT').html(displayHtml);
            },

            /**
             * Initialize existing controls with their percentages on page load
             */
            initializeExistingData: function() {
                var self = this;

                // Update ExistingControl with weakest control after short delay to ensure DOM is ready
                setTimeout(function() {
                    self.updateExistingControl();
                }, 500);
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

    // =======================================================================
    // GLOBAL FUNCTION EXPORTS
    // These functions need to be accessible from HTML onclick/modal buttons
    // =======================================================================

    /**
     * Save control evaluation - called from modal Save button
     * Exposed globally for onclick handlers
     */
    window.saveControlEvaluation = function() {
        window.RiskHazardModule.ControlEffectiveness.saveControlEvaluation();
    };

    /**
     * Recalculate CT - called after control changes
     * Exposed globally for inline event handlers
     */
    window.recalculateCT = function() {
        window.RiskHazardModule.ControlEffectiveness.recalculateCT();
    };

})();
