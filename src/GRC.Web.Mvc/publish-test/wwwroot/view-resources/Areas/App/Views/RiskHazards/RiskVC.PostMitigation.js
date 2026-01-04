/**
 * RiskVC.PostMitigation.js - Post-Event Mitigations Section Module
 * Dependencies: jQuery, jQuery Repeater, RiskVC.Core.js
 */

(function () {
    'use strict';

    window.RiskVC = window.RiskVC || {};

    RiskVC.PostMitigation = {
        config: {
            repeaterId: '#postMitigationsRepeater',
            containerSelector: '#postMitigationsSection',
            aiButtonSelector: '#btnGeneratePostMitigations',
            mode: 'view'
        },

        state: {
            initialized: false,
            data: [],
            hazard: '',
            activity: ''
        },

        init: function (options) {
            if (this.state.initialized) return;
            $.extend(this.config, options);
            this.state.hazard = options.hazard || '';
            this.state.activity = options.activity || '';
            this._initializeRepeater();
            if (options.data && options.data.length > 0) this.setData(options.data);
            if (this.config.mode === 'edit') this._setupAIButton();
            this.state.initialized = true;
        },

        getData: function () {
            if (!this.state.initialized) return [];
            var data = RiskVC.RepeaterHelper.getData(this.config.repeaterId);
            return data.map(function (item) {
                return {
                    id: item.id || 0,
                    description: item.description || '',
                    type: 3, // Type 3 = Post-Event Mitigations
                    riskHazardId: item.riskHazardId || 0
                };
            });
        },

        setData: function (data) {
            if (!this.state.initialized) return;
            this.state.data = data;
            var repeaterData = data.map(function (item) {
                return {
                    id: item.id || 0,
                    description: item.description || '',
                    riskHazardId: item.riskHazardId || 0
                };
            });
            RiskVC.RepeaterHelper.setData(this.config.repeaterId, repeaterData);
            $(document).trigger('riskvc:postMitigations:dataSet', [data]);
        },

        addPostMitigation: function (description) {
            if (!description || description.trim() === '') return;
            var currentData = this.getData();
            currentData.push({
                id: 0,
                description: description,
                type: 3,
                riskHazardId: 0
            });
            this.setData(currentData);
            $(document).trigger('riskvc:sectionChanged');
        },

        validate: function () {
            if (!this.state.initialized) return true;
            var data = this.getData();
            for (var i = 0; i < data.length; i++) {
                if (!data[i].description) {
                    RiskVC.Utils.showError(RiskVC.Utils.L('FieldRequired', 'Post-Mitigation ' + (i + 1)));
                    return false;
                }
            }
            return true;
        },

        generateAISuggestions: function () {
            if (!this.state.hazard || !this.state.activity) return;
            RiskVC.AIHelper.generateSuggestions(
                function () {
                    return RiskVC.API.AI.getPostEventMitigationSuggestions(this.state.hazard, this.state.activity);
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
            this.state.initialized = false;
        },

        _initializeRepeater: function () {
            var self = this;
            RiskVC.RepeaterHelper.initialize(self.config.repeaterId, {
                show: function () { $(this).slideDown(); },
                hide: function (del) {
                    RiskVC.Utils.confirm(RiskVC.Utils.L('ConfirmDelete'))
                        .done(function (c) { if (c) { $(this).slideUp(del); $(document).trigger('riskvc:sectionChanged'); } }.bind(this));
                },
                ready: function () {
                    if (self.config.mode === 'view') {
                        $(self.config.repeaterId).find('input, textarea, select, button').prop('disabled', true);
                    }
                }
            });
        },

        _setupAIButton: function () {
            $(this.config.aiButtonSelector).on('click', function (e) {
                e.preventDefault();
                this.generateAISuggestions();
            }.bind(this));
        },

        _showSuggestionsModal: function (suggestions) {
            var self = this;
            RiskVC.AIHelper.showSuggestionsModal(suggestions, function (selected) {
                selected.forEach(function (pm) { self.addPostMitigation(pm); });
                RiskVC.Utils.showSuccess(selected.length + ' post-mitigations added');
            });
        }
    };

    RiskVC.Debug.log('RiskVC.PostMitigation.js loaded successfully');
})();
