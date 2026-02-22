/**
 * RiskVC.Core.js
 * Core utilities and API client for Risk ViewComponent
 *
 * This module provides:
 * - API client for backend communication
 * - Shared utilities (validation, formatting, etc.)
 * - Error handling and notifications
 * - Localization support
 * - AI service integration
 *
 * Dependencies: jQuery, ABP Framework
 * Version: 1.0.0
 * Author: Risk Management Module
 */

(function () {
    'use strict';

    // Namespace
    window.RiskVC = window.RiskVC || {};

    /**
     * API Client for Risk Management Backend
     */
    RiskVC.API = {
        // Base service proxy
        _service: abp.services.app.riskHazards,
        _aiService: null, // Will be initialized when needed

        /**
         * Get complete risk data for viewing (read-only, faster)
         * Uses optimized backend method with caching
         */
        getCompleteRiskDataForView: function (riskId) {
            return RiskVC.API._service.getCompleteRiskDataForView({
                riskId: riskId
            });
        },

        /**
         * Get complete risk data for editing (tracked, can save)
         */
        getCompleteRiskDataForEdit: function (riskId) {
            return RiskVC.API._service.getCompleteRiskDataForEdit({
                riskId: riskId
            });
        },

        /**
         * Get cached risk impacts (1 hour cache)
         */
        getCachedRiskImpacts: function () {
            return RiskVC.API._service.getCachedRiskImpacts();
        },

        /**
         * Get cached risk types (1 hour cache)
         */
        getCachedRiskTypes: function (activityId) {
            return RiskVC.API._service.getCachedRiskTypes({
                activityId: activityId
            });
        },

        /**
         * Get cached participants/users (1 hour cache)
         */
        getCachedParticipants: function () {
            return RiskVC.API._service.getCachedParticipants();
        },

        /**
         * Get cached estimated loss values (1 hour cache)
         */
        getCachedEstimatedLossValues: function () {
            return RiskVC.API._service.getCachedEstimatedLossValues();
        },

        /**
         * AI Service Methods (7-day cache on backend)
         */
        AI: {
            getRiskSuggestions: function (activity) {
                // Initialize AI service if not already done
                if (!RiskVC.API._aiService) {
                    RiskVC.API._aiService = abp.services.app.azureOpenAI || {};
                }
                return RiskVC.API._aiService.getRiskSuggestions({
                    activity: activity
                });
            },

            getCauseSuggestions: function (hazard, activity) {
                if (!RiskVC.API._aiService) {
                    RiskVC.API._aiService = abp.services.app.azureOpenAI || {};
                }
                return RiskVC.API._aiService.getCauseSuggestions({
                    hazard: hazard,
                    activity: activity
                });
            },

            getConsequenceSuggestions: function (hazard, activity) {
                if (!RiskVC.API._aiService) {
                    RiskVC.API._aiService = abp.services.app.azureOpenAI || {};
                }
                return RiskVC.API._aiService.getConsequenceSuggestions({
                    hazard: hazard,
                    activity: activity
                });
            },

            getControlSuggestions: function (hazard, activity) {
                if (!RiskVC.API._aiService) {
                    RiskVC.API._aiService = abp.services.app.azureOpenAI || {};
                }
                return RiskVC.API._aiService.getControlSuggestions({
                    hazard: hazard,
                    activity: activity
                });
            },

            getMitigationSuggestions: function (hazard, activity) {
                if (!RiskVC.API._aiService) {
                    RiskVC.API._aiService = abp.services.app.azureOpenAI || {};
                }
                return RiskVC.API._aiService.getMitigationSuggestions({
                    hazard: hazard,
                    activity: activity
                });
            },

            getPostEventMitigationSuggestions: function (hazard, activity) {
                if (!RiskVC.API._aiService) {
                    RiskVC.API._aiService = abp.services.app.azureOpenAI || {};
                }
                return RiskVC.API._aiService.getPostEventMitigationSuggestions({
                    hazard: hazard,
                    activity: activity
                });
            },

            getContingencyPlan: function (hazard, activity) {
                if (!RiskVC.API._aiService) {
                    RiskVC.API._aiService = abp.services.app.azureOpenAI || {};
                }
                return RiskVC.API._aiService.getContingencyPlan({
                    hazard: hazard,
                    activity: activity
                });
            }
        }
    };

    /**
     * Utility Functions
     */
    RiskVC.Utils = {
        /**
         * Localization helper (uses ABP localization)
         */
        L: function (key) {
            return app.localize(key);
        },

        /**
         * Validate required field
         */
        validateRequired: function (value, fieldName) {
            if (!value || value.trim() === '') {
                abp.message.error(
                    app.localize('FieldRequired', fieldName),
                    app.localize('ValidationError')
                );
                return false;
            }
            return true;
        },

        /**
         * Validate field length
         */
        validateLength: function (value, fieldName, maxLength) {
            if (value && value.length > maxLength) {
                abp.message.error(
                    app.localize('ValueTooLarge', fieldName, maxLength),
                    app.localize('ValidationError')
                );
                return false;
            }
            return true;
        },

        /**
         * Show loading indicator (uses RiskAI overlay if available, falls back to setBusy)
         */
        showLoading: function (message) {
            message = message || app.localize('PleaseWait');
            if (typeof RiskAI !== 'undefined' && RiskAI.show) {
                RiskAI.show(app.localize('ZakiIsThinking'), message, 'causes');
            } else {
                abp.ui.setBusy(message);
            }
        },

        /**
         * Hide loading indicator
         */
        hideLoading: function () {
            if (typeof RiskAI !== 'undefined' && RiskAI.hide) {
                RiskAI.hide();
            } else {
                abp.ui.clearBusy();
            }
        },

        /**
         * Show success notification
         */
        showSuccess: function (message) {
            abp.notify.success(message || app.localize('SavedSuccessfully'));
        },

        /**
         * Show error notification
         */
        showError: function (message) {
            abp.notify.error(message || app.localize('AnErrorOccurred'));
        },

        /**
         * Show warning notification
         */
        showWarning: function (message) {
            abp.notify.warn(message);
        },

        /**
         * Show info notification
         */
        showInfo: function (message) {
            abp.notify.info(message);
        },

        /**
         * Confirm dialog
         */
        confirm: function (message, title) {
            return abp.message.confirm(
                message || app.localize('AreYouSure'),
                title || app.localize('Confirmation')
            );
        },

        /**
         * Format currency
         */
        formatCurrency: function (value, currency) {
            currency = currency || 'USD';
            return new Intl.NumberFormat('en-US', {
                style: 'currency',
                currency: currency
            }).format(value);
        },

        /**
         * Format number
         */
        formatNumber: function (value, decimals) {
            decimals = decimals || 0;
            return new Intl.NumberFormat('en-US', {
                minimumFractionDigits: decimals,
                maximumFractionDigits: decimals
            }).format(value);
        },

        /**
         * Format date
         */
        formatDate: function (date) {
            if (!date) return '';
            return moment(date).format('L');
        },

        /**
         * Format datetime
         */
        formatDateTime: function (date) {
            if (!date) return '';
            return moment(date).format('L LT');
        },

        /**
         * Sanitize HTML to prevent XSS
         */
        sanitizeHtml: function (html) {
            var div = document.createElement('div');
            div.textContent = html;
            return div.innerHTML;
        },

        /**
         * Generate unique ID
         */
        generateId: function () {
            return 'riskvc_' + Date.now() + '_' + Math.random().toString(36).substr(2, 9);
        },

        /**
         * Deep clone object
         */
        clone: function (obj) {
            return JSON.parse(JSON.stringify(obj));
        },

        /**
         * Check if object is empty
         */
        isEmpty: function (obj) {
            return Object.keys(obj).length === 0;
        },

        /**
         * Debounce function (for search, etc.)
         */
        debounce: function (func, wait) {
            var timeout;
            return function () {
                var context = this, args = arguments;
                clearTimeout(timeout);
                timeout = setTimeout(function () {
                    func.apply(context, args);
                }, wait);
            };
        }
    };

    /**
     * AI Helper Functions
     */
    RiskVC.AIHelper = {
        /**
         * Show AI suggestions modal
         * @param {Array} suggestions - List of AI-generated suggestions
         * @param {Function} onSelect - Callback when suggestions are selected
         */
        showSuggestionsModal: function (suggestions, onSelect) {
            if (!suggestions || suggestions.length === 0) {
                RiskVC.Utils.showWarning(app.localize('NoDataAvailable'));
                return;
            }

            var html = '<div class="ai-suggestions-modal">';
            html += '<p class="mb-3">' + app.localize('SelectSuggestions') + '</p>';
            html += '<div class="list-group">';

            suggestions.forEach(function (suggestion, index) {
                html += '<label class="list-group-item">';
                html += '<input type="checkbox" class="mr-2" value="' + index + '">';
                html += '<span>' + RiskVC.Utils.sanitizeHtml(suggestion) + '</span>';
                html += '</label>';
            });

            html += '</div></div>';

            abp.message.confirm(
                html,
                app.localize('AISuggestions'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        var selected = [];
                        $('.ai-suggestions-modal input:checked').each(function () {
                            var index = parseInt($(this).val());
                            selected.push(suggestions[index]);
                        });

                        if (selected.length === 0) {
                            RiskVC.Utils.showWarning(app.localize('PleaseSelectAtLeastOne'));
                            return;
                        }

                        if (onSelect) {
                            onSelect(selected);
                        }
                    }
                }
            );
        },

        /**
         * Generate AI suggestions with loading indicator
         * @param {Function} apiCall - API method to call
         * @param {Function} onSuccess - Success callback
         * @param {Function} onError - Error callback (optional)
         */
        generateSuggestions: function (apiCall, onSuccess, onError, section) {
            if (typeof RiskAI !== 'undefined' && RiskAI.show) {
                RiskAI.show(app.localize('ZakiIsThinking'), app.localize('GeneratingSuggestions'), section || 'causes');
            } else {
                RiskVC.Utils.showLoading(app.localize('GeneratingSuggestions'));
            }

            apiCall()
                .done(function (result) {
                    if (typeof RiskAI !== 'undefined' && RiskAI.hide) {
                        RiskAI.hide();
                    } else {
                        RiskVC.Utils.hideLoading();
                    }
                    if (onSuccess) {
                        onSuccess(result);
                    }
                })
                .fail(function (error) {
                    if (typeof RiskAI !== 'undefined' && RiskAI.hide) {
                        RiskAI.hide();
                    } else {
                        RiskVC.Utils.hideLoading();
                    }
                    var errorMsg = error.message || app.localize('AIRequestFailed');
                    RiskVC.Utils.showError(errorMsg);

                    if (onError) {
                        onError(error);
                    }
                });
        }
    };

    /**
     * Repeater Helper Functions (for jQuery Repeater)
     */
    RiskVC.RepeaterHelper = {
        /**
         * Initialize jQuery Repeater
         * @param {string} selector - jQuery selector for repeater container
         * @param {Object} options - Repeater options
         */
        initialize: function (selector, options) {
            var defaults = {
                show: function () {
                    $(this).slideDown();
                },
                hide: function (deleteElement) {
                    if (confirm(app.localize('ConfirmDelete'))) {
                        $(this).slideUp(deleteElement);
                    }
                },
                isFirstItemUndeletable: true
            };

            var settings = $.extend({}, defaults, options);
            $(selector).repeater(settings);
        },

        /**
         * Get repeater data as array
         * @param {string} selector - jQuery selector for repeater container
         * @returns {Array} Array of repeater items
         */
        getData: function (selector) {
            return $(selector).repeaterVal();
        },

        /**
         * Set repeater data
         * @param {string} selector - jQuery selector for repeater container
         * @param {Array} data - Array of items to set
         */
        setData: function (selector, data) {
            $(selector).setList(data);
        },

        /**
         * Add new item to repeater
         * @param {string} selector - jQuery selector for repeater container
         */
        addItem: function (selector) {
            $(selector).find('[data-repeater-create]').click();
        },

        /**
         * Clear all repeater items
         * @param {string} selector - jQuery selector for repeater container
         */
        clearAll: function (selector) {
            $(selector).setList([]);
        }
    };

    /**
     * Console logging helper (for debugging)
     */
    RiskVC.Debug = {
        enabled: false, // Set to true for debugging

        log: function (message, data) {
            if (this.enabled) {
                console.log('[RiskVC] ' + message, data || '');
            }
        },

        error: function (message, error) {
            if (this.enabled) {
                console.error('[RiskVC] ' + message, error || '');
            }
        },

        warn: function (message, data) {
            if (this.enabled) {
                console.warn('[RiskVC] ' + message, data || '');
            }
        }
    };

    // Log initialization
    RiskVC.Debug.log('RiskVC.Core.js loaded successfully');

})();
