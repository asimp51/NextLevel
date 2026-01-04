/**
 * RiskVC.Causes.js
 * Risk Causes Section Module
 *
 * This module handles:
 * - Causes repeater initialization
 * - AI-powered cause suggestions
 * - Validation and data collection
 * - Add/Remove/Edit functionality
 *
 * Dependencies: jQuery, jQuery Repeater, RiskVC.Core.js
 * Version: 1.0.0
 */

(function () {
    'use strict';

    // Namespace
    window.RiskVC = window.RiskVC || {};

    /**
     * Causes Section Module
     */
    RiskVC.Causes = {
        // Configuration
        config: {
            repeaterId: '#causesRepeater',
            containerSelector: '#causesSection',
            aiButtonSelector: '#btnGenerateCauses',
            mode: 'view' // 'view' or 'edit'
        },

        // State
        state: {
            initialized: false,
            data: [],
            hazard: '',
            activity: ''
        },

        /**
         * Initialize the Causes section
         * @param {Object} options - Configuration options
         * @param {Array} options.data - Initial causes data
         * @param {string} options.hazard - Risk hazard description
         * @param {string} options.activity - Risk activity description
         * @param {string} options.mode - 'view' or 'edit'
         * @param {string} options.repeaterId - Custom repeater ID (optional)
         */
        init: function (options) {
            if (this.state.initialized) {
                RiskVC.Debug.warn('Causes section already initialized');
                return;
            }

            // Merge options
            $.extend(this.config, options);
            this.state.hazard = options.hazard || '';
            this.state.activity = options.activity || '';

            RiskVC.Debug.log('Initializing Causes section with:', options);

            // Initialize repeater
            this._initializeRepeater();

            // Load data if provided
            if (options.data && options.data.length > 0) {
                this.setData(options.data);
            }

            // Setup AI button
            if (this.config.mode === 'edit') {
                this._setupAIButton();
            }

            // Mark as initialized
            this.state.initialized = true;

            RiskVC.Debug.log('Causes section initialized successfully');
        },

        /**
         * Get current causes data
         * @returns {Array} Array of cause objects
         */
        getData: function () {
            if (!this.state.initialized) {
                RiskVC.Debug.warn('Causes section not initialized');
                return [];
            }

            var data = RiskVC.RepeaterHelper.getData(this.config.repeaterId);

            // Transform repeater data to DTO format
            return data.map(function (item) {
                return {
                    id: item.id || 0,
                    description: item.description || '',
                    type: 1, // Type 1 = Causes
                    riskHazardId: item.riskHazardId || 0
                };
            });
        },

        /**
         * Set causes data
         * @param {Array} data - Array of cause objects
         */
        setData: function (data) {
            if (!this.state.initialized) {
                RiskVC.Debug.warn('Causes section not initialized');
                return;
            }

            RiskVC.Debug.log('Setting causes data:', data);

            this.state.data = data;

            // Transform DTO to repeater format
            var repeaterData = data.map(function (item) {
                return {
                    id: item.id || 0,
                    description: item.description || '',
                    riskHazardId: item.riskHazardId || 0
                };
            });

            RiskVC.RepeaterHelper.setData(this.config.repeaterId, repeaterData);

            // Trigger data set event
            $(document).trigger('riskvc:causes:dataSet', [data]);
        },

        /**
         * Add a new cause
         * @param {string} description - Cause description
         */
        addCause: function (description) {
            if (!this.state.initialized) {
                RiskVC.Debug.warn('Causes section not initialized');
                return;
            }

            if (!description || description.trim() === '') {
                RiskVC.Utils.showWarning(RiskVC.Utils.L('FieldRequired', 'Cause'));
                return;
            }

            // Add to repeater
            var currentData = this.getData();
            currentData.push({
                id: 0,
                description: description,
                type: 1,
                riskHazardId: 0
            });

            this.setData(currentData);

            // Mark as changed
            $(document).trigger('riskvc:sectionChanged');

            RiskVC.Debug.log('Cause added:', description);
        },

        /**
         * Validate causes section
         * @returns {boolean} True if valid
         */
        validate: function () {
            if (!this.state.initialized) {
                return true;
            }

            var data = this.getData();

            // Check if at least one cause exists (optional requirement)
            // Uncomment if causes are required:
            // if (data.length === 0) {
            //     RiskVC.Utils.showWarning('Please add at least one cause');
            //     return false;
            // }

            // Validate each cause has description
            for (var i = 0; i < data.length; i++) {
                if (!data[i].description || data[i].description.trim() === '') {
                    RiskVC.Utils.showError(RiskVC.Utils.L('FieldRequired', 'Cause ' + (i + 1)));
                    return false;
                }

                // Validate length
                if (!RiskVC.Utils.validateLength(data[i].description, 'Cause ' + (i + 1), 500)) {
                    return false;
                }
            }

            return true;
        },

        /**
         * Clear all causes
         */
        clear: function () {
            if (!this.state.initialized) {
                return;
            }

            RiskVC.Utils.confirm(RiskVC.Utils.L('ConfirmDelete'))
                .done(function (confirmed) {
                    if (confirmed) {
                        RiskVC.RepeaterHelper.clearAll(this.config.repeaterId);
                        this.state.data = [];
                        $(document).trigger('riskvc:sectionChanged');
                        RiskVC.Debug.log('All causes cleared');
                    }
                }.bind(this));
        },

        /**
         * Generate AI suggestions for causes
         */
        generateAISuggestions: function () {
            if (!this.state.initialized) {
                return;
            }

            // Validate inputs
            if (!this.state.hazard || this.state.hazard.trim() === '') {
                RiskVC.Utils.showWarning(RiskVC.Utils.L('FieldRequired', 'Hazard'));
                return;
            }

            if (!this.state.activity || this.state.activity.trim() === '') {
                RiskVC.Utils.showWarning(RiskVC.Utils.L('FieldRequired', 'Activity'));
                return;
            }

            RiskVC.Debug.log('Generating AI cause suggestions for:', {
                hazard: this.state.hazard,
                activity: this.state.activity
            });

            RiskVC.AIHelper.generateSuggestions(
                function () {
                    return RiskVC.API.AI.getCauseSuggestions(
                        this.state.hazard,
                        this.state.activity
                    );
                }.bind(this),
                function (suggestions) {
                    this._showSuggestionsModal(suggestions);
                }.bind(this)
            );
        },

        /**
         * Update hazard and activity context
         * @param {string} hazard - New hazard description
         * @param {string} activity - New activity description
         */
        updateContext: function (hazard, activity) {
            this.state.hazard = hazard || '';
            this.state.activity = activity || '';
            RiskVC.Debug.log('Causes context updated:', {
                hazard: hazard,
                activity: activity
            });
        },

        /**
         * Destroy and cleanup
         */
        destroy: function () {
            if (!this.state.initialized) {
                return;
            }

            RiskVC.Debug.log('Destroying Causes section');

            // Remove event listeners
            $(this.config.aiButtonSelector).off('click');

            // Clear state
            this.state = {
                initialized: false,
                data: [],
                hazard: '',
                activity: ''
            };
        },

        /**
         * Private: Initialize repeater
         */
        _initializeRepeater: function () {
            var self = this;

            RiskVC.RepeaterHelper.initialize(self.config.repeaterId, {
                show: function () {
                    $(this).slideDown();
                },
                hide: function (deleteElement) {
                    RiskVC.Utils.confirm(RiskVC.Utils.L('ConfirmDelete'))
                        .done(function (confirmed) {
                            if (confirmed) {
                                $(this).slideUp(deleteElement);
                                $(document).trigger('riskvc:sectionChanged');
                            }
                        }.bind(this));
                },
                isFirstItemUndeletable: false,
                ready: function () {
                    // Disable if view mode
                    if (self.config.mode === 'view') {
                        $(self.config.repeaterId).find('input, textarea, select, button').prop('disabled', true);
                    }
                }
            });

            // Listen for changes in repeater fields
            if (self.config.mode === 'edit') {
                $(self.config.repeaterId).on('change', 'input, textarea, select', function () {
                    $(document).trigger('riskvc:sectionChanged');
                });
            }
        },

        /**
         * Private: Setup AI button
         */
        _setupAIButton: function () {
            var self = this;

            $(self.config.aiButtonSelector).on('click', function (e) {
                e.preventDefault();
                self.generateAISuggestions();
            });

            RiskVC.Debug.log('AI button configured:', self.config.aiButtonSelector);
        },

        /**
         * Private: Show AI suggestions modal
         */
        _showSuggestionsModal: function (suggestions) {
            var self = this;

            RiskVC.AIHelper.showSuggestionsModal(suggestions, function (selected) {
                RiskVC.Debug.log('User selected causes:', selected);

                // Add selected causes
                selected.forEach(function (cause) {
                    self.addCause(cause);
                });

                RiskVC.Utils.showSuccess(
                    selected.length + ' ' + RiskVC.Utils.L('RiskCauses') + ' ' + RiskVC.Utils.L('Added')
                );
            });
        }
    };

    // Log module loaded
    RiskVC.Debug.log('RiskVC.Causes.js loaded successfully');

})();
