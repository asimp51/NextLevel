/**
 * RiskVC.ELV.js - Estimated Loss Values Section Module
 * Handles financial loss estimation and calculation
 * Dependencies: jQuery, jQuery Repeater, RiskVC.Core.js
 */

(function () {
    'use strict';

    window.RiskVC = window.RiskVC || {};

    RiskVC.ELV = {
        config: {
            repeaterId: '#elvRepeater',
            containerSelector: '#elvSection',
            mode: 'view',
            currency: 'USD'
        },

        state: {
            initialized: false,
            data: [],
            lookupData: []
        },

        init: function (options) {
            if (this.state.initialized) return;
            $.extend(this.config, options);
            this.state.lookupData = options.lookupData || [];
            this._initializeRepeater();
            if (options.data && options.data.length > 0) this.setData(options.data);
            this.state.initialized = true;
        },

        getData: function () {
            if (!this.state.initialized) return [];
            var data = RiskVC.RepeaterHelper.getData(this.config.repeaterId);
            return data.map(function (item) {
                return {
                    id: item.id || 0,
                    estimatedLossValueId: item.estimatedLossValueId || 0,
                    amount: parseFloat(item.amount) || 0,
                    description: item.description || '',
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
                    estimatedLossValueId: item.estimatedLossValueId || 0,
                    amount: item.amount || 0,
                    description: item.description || '',
                    riskHazardId: item.riskHazardId || 0
                };
            });
            RiskVC.RepeaterHelper.setData(this.config.repeaterId, repeaterData);
            this._updateTotalLoss();
            $(document).trigger('riskvc:elv:dataSet', [data]);
        },

        addELV: function (estimatedLossValueId, amount, description) {
            if (!amount || amount <= 0) {
                RiskVC.Utils.showWarning('Please enter a valid amount');
                return;
            }
            var currentData = this.getData();
            currentData.push({
                id: 0,
                estimatedLossValueId: estimatedLossValueId || 0,
                amount: amount,
                description: description || '',
                riskHazardId: 0
            });
            this.setData(currentData);
            $(document).trigger('riskvc:sectionChanged');
        },

        validate: function () {
            if (!this.state.initialized) return true;
            var data = this.getData();
            for (var i = 0; i < data.length; i++) {
                if (!data[i].estimatedLossValueId) {
                    RiskVC.Utils.showError('Please select loss type for item ' + (i + 1));
                    return false;
                }
                if (!data[i].amount || data[i].amount <= 0) {
                    RiskVC.Utils.showError('Please enter valid amount for item ' + (i + 1));
                    return false;
                }
            }
            return true;
        },

        getTotalLoss: function () {
            var data = this.getData();
            var total = data.reduce(function (sum, item) {
                return sum + (parseFloat(item.amount) || 0);
            }, 0);
            return total;
        },

        destroy: function () {
            if (!this.state.initialized) return;
            this.state.initialized = false;
        },

        _initializeRepeater: function () {
            var self = this;
            RiskVC.RepeaterHelper.initialize(self.config.repeaterId, {
                show: function () { $(this).slideDown(); },
                hide: function (del) {
                    RiskVC.Utils.confirm(RiskVC.Utils.L('ConfirmDelete'))
                        .done(function (c) {
                            if (c) {
                                $(this).slideUp(del);
                                self._updateTotalLoss();
                                $(document).trigger('riskvc:sectionChanged');
                            }
                        }.bind(this));
                },
                ready: function () {
                    if (self.config.mode === 'view') {
                        $(self.config.repeaterId).find('input, textarea, select, button').prop('disabled', true);
                    }
                    self._populateLookupDropdowns();
                }
            });

            // Listen for amount changes to update total
            if (self.config.mode === 'edit') {
                $(self.config.repeaterId).on('change', 'input[name$="[amount]"]', function () {
                    self._updateTotalLoss();
                    $(document).trigger('riskvc:sectionChanged');
                });
            }
        },

        _populateLookupDropdowns: function () {
            var self = this;
            if (!this.state.lookupData || this.state.lookupData.length === 0) return;

            $(this.config.repeaterId).find('select[name$="[estimatedLossValueId]"]').each(function () {
                var $select = $(this);
                $select.empty();
                $select.append('<option value="">Select...</option>');
                self.state.lookupData.forEach(function (item) {
                    $select.append('<option value="' + item.id + '">' + item.displayName + '</option>');
                });
            });
        },

        _updateTotalLoss: function () {
            var total = this.getTotalLoss();
            var formatted = RiskVC.Utils.formatCurrency(total, this.config.currency);
            $('#TotalEstimatedLoss').text(formatted);
            $(document).trigger('riskvc:elv:totalUpdated', [total]);
        }
    };

    RiskVC.Debug.log('RiskVC.ELV.js loaded successfully');
})();
