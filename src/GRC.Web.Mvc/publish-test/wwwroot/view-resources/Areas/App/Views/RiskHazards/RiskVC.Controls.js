/**
 * RiskVC.Controls.js
 * Risk Controls Section Module
 *
 * This module handles:
 * - Controls repeater initialization
 * - AI-powered control suggestions
 * - Validation and data collection
 * - Control effectiveness tracking
 *
 * Dependencies: jQuery, jQuery Repeater, RiskVC.Core.js
 * Version: 1.0.0
 */

(function () {
    'use strict';

    window.RiskVC = window.RiskVC || {};

    RiskVC.Controls = {
        config: {
            repeaterId: '#controlsRepeater',
            containerSelector: '#controlsSection',
            aiButtonSelector: '#btnGenerateControls',
            mode: 'view'
        },

        state: {
            initialized: false,
            data: [],
            hazard: '',
            activity: ''
        },

        init: function (options) {
            if (this.state.initialized) {
                RiskVC.Debug.warn('Controls section already initialized');
                return;
            }

            $.extend(this.config, options);
            this.state.hazard = options.hazard || '';
            this.state.activity = options.activity || '';

            RiskVC.Debug.log('Initializing Controls section');

            this._initializeRepeater();

            if (options.data && options.data.length > 0) {
                this.setData(options.data);
            }

            if (this.config.mode === 'edit') {
                this._setupAIButton();
            }

            this.state.initialized = true;
        },

        getData: function () {
            if (!this.state.initialized) return [];

            var data = RiskVC.RepeaterHelper.getData(this.config.repeaterId);

            return data.map(function (item) {
                return {
                    id: item.id || 0,
                    description: item.description || '',
                    color: item.color || '',
                    controlLimit: item.controlLimit ? parseInt(item.controlLimit) : null,
                    riskHazardId: item.riskHazardId || 0
                };
            });
        },

        setData: function (data) {
            if (!this.state.initialized) return;

            RiskVC.Debug.log('Setting controls data:', data);

            this.state.data = data;

            var repeaterData = data.map(function (item) {
                return {
                    id: item.id || 0,
                    description: item.description || '',
                    color: item.color || '',
                    controlLimit: item.controlLimit || null,
                    riskHazardId: item.riskHazardId || 0
                };
            });

            RiskVC.RepeaterHelper.setData(this.config.repeaterId, repeaterData);
            $(document).trigger('riskvc:controls:dataSet', [data]);
        },

        addControl: function (description) {
            if (!this.state.initialized) return;

            if (!description || description.trim() === '') {
                RiskVC.Utils.showWarning(RiskVC.Utils.L('FieldRequired', 'Control'));
                return;
            }

            var currentData = this.getData();
            currentData.push({
                id: 0,
                description: description,
                color: '',
                controlLimit: null,
                riskHazardId: 0
            });

            this.setData(currentData);
            $(document).trigger('riskvc:sectionChanged');

            RiskVC.Debug.log('Control added:', description);
        },

        validate: function () {
            if (!this.state.initialized) return true;

            var data = this.getData();

            for (var i = 0; i < data.length; i++) {
                if (!data[i].description || data[i].description.trim() === '') {
                    RiskVC.Utils.showError(RiskVC.Utils.L('FieldRequired', 'Control ' + (i + 1)));
                    return false;
                }

                if (!RiskVC.Utils.validateLength(data[i].description, 'Control ' + (i + 1), 500)) {
                    return false;
                }
            }

            return true;
        },

        clear: function () {
            if (!this.state.initialized) return;

            RiskVC.Utils.confirm(RiskVC.Utils.L('ConfirmDelete'))
                .done(function (confirmed) {
                    if (confirmed) {
                        RiskVC.RepeaterHelper.clearAll(this.config.repeaterId);
                        this.state.data = [];
                        $(document).trigger('riskvc:sectionChanged');
                    }
                }.bind(this));
        },

        generateAISuggestions: function () {
            if (!this.state.initialized) return;

            if (!this.state.hazard || !this.state.activity) {
                RiskVC.Utils.showWarning('Please enter hazard and activity');
                return;
            }

            RiskVC.AIHelper.generateSuggestions(
                function () {
                    return RiskVC.API.AI.getControlSuggestions(
                        this.state.hazard,
                        this.state.activity
                    );
                }.bind(this),
                function (suggestions) {
                    this._showSuggestionsModal(suggestions);
                }.bind(this)
            );
        },

        updateContext: function (hazard, activity) {
            this.state.hazard = hazard || '';
            this.state.activity = activity || '';
        },

        destroy: function () {
            if (!this.state.initialized) return;

            $(this.config.aiButtonSelector).off('click');
            this.state = {
                initialized: false,
                data: [],
                hazard: '',
                activity: ''
            };
        },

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
                    if (self.config.mode === 'view') {
                        $(self.config.repeaterId).find('input, textarea, select, button').prop('disabled', true);
                    }
                }
            });

            if (self.config.mode === 'edit') {
                $(self.config.repeaterId).on('change', 'input, textarea, select', function () {
                    $(document).trigger('riskvc:sectionChanged');
                });
            }
        },

        _setupAIButton: function () {
            var self = this;

            $(self.config.aiButtonSelector).on('click', function (e) {
                e.preventDefault();
                self.generateAISuggestions();
            });
        },

        _showSuggestionsModal: function (suggestions) {
            var self = this;

            RiskVC.AIHelper.showSuggestionsModal(suggestions, function (selected) {
                selected.forEach(function (control) {
                    self.addControl(control);
                });

                RiskVC.Utils.showSuccess(
                    selected.length + ' ' + RiskVC.Utils.L('RiskControls') + ' ' + RiskVC.Utils.L('Added')
                );
            });
        }
    };

    RiskVC.Debug.log('RiskVC.Controls.js loaded successfully');

})();
