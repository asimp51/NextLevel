(function ($) {
    var _erGatewayService = abp.services.app.erGatewaies;
    var _riskTypeService = abp.services.app.riskTypes;
    var categoryIndex = 0;

    var EREscalationProtocol = {
        init: function () {
            debugger
            this.bindEvents();
            this.loadData();
        },

        bindEvents: function () {
            var self = this;

            // Add General Category
            $('#addGeneralCategory').on('click', function () {
                self.addGeneralCategory('', []);
            });

            // Save General Categories
            $('#saveGeneralCategories').on('click', function () {
                self.saveGeneralCategories();
            });

            // Save Category-Specific Triggers
            $('#saveCategorySpecific').on('click', function () {
                self.saveCategorySpecific();
            });

            // Delegated events for dynamic elements
            $(document).on('click', '.remove-category', function () {
                $(this).closest('.general-category-item').fadeOut(300, function () {
                    $(this).remove();
                });
            });

            $(document).on('click', '.add-trigger', function () {
                var container = $(this).closest('.general-category-item').find('.triggers-container');
                self.addTrigger(container, '');
            });

            $(document).on('click', '.remove-trigger', function () {
                $(this).closest('.trigger-item').fadeOut(300, function () {
                    $(this).remove();
                });
            });

            $(document).on('click', '.add-escalation-trigger', function () {
                var container = $(this).closest('.risk-type-item').find('.escalation-triggers-container');
                self.addEscalationTrigger(container, '');
            });

            $(document).on('click', '.remove-escalation-trigger', function () {
                $(this).closest('.escalation-trigger-item').fadeOut(300, function () {
                    $(this).remove();
                });
            });
        },

        loadData: function () {
            var self = this;
            var orgUnitId = $('#organizationUnitId').val();

            if (!orgUnitId) {
                abp.message.warn('Please select an organization first.');
                return;
            }

            abp.ui.setBusy();

            // Initialize templates first, then load data
            $.when(
                _erGatewayService.initializeTemplateIfNeeded(parseInt(orgUnitId)),
                _riskTypeService.initializeRiskTypeEscalationTemplates(parseInt(orgUnitId))
            ).done(function () {
                // Now load the data
                $.when(
                    _erGatewayService.getByOrganizationUnitId(parseInt(orgUnitId)),
                    _riskTypeService.getRiskTypesWithEscalationTriggers(parseInt(orgUnitId))
                ).done(function (erGatewaysResponse, riskTypesResponse) {
                    self.renderGeneralCategories(erGatewaysResponse);
                    self.renderCategorySpecific(riskTypesResponse);
                    abp.ui.clearBusy();
                }).fail(function (error) {
                    abp.ui.clearBusy();
                    abp.message.error('Error loading data: ' + error.message);
                });
            }).fail(function (error) {
                abp.ui.clearBusy();
                abp.message.error('Error initializing templates: ' + error.message);
            });
        },

        renderGeneralCategories: function (erGateways) {
            var self = this;
            $('#generalCategoriesContainer').empty();
            categoryIndex = 0;

            if (erGateways && erGateways.length > 0) {
                erGateways.forEach(function (gateway) {
                    var triggers = [];
                    try {
                        if (gateway.jsonQuestions) {
                            triggers = JSON.parse(gateway.jsonQuestions);
                        }
                    } catch (e) {
                        console.error('Error parsing JSON for category:', gateway.category, e);
                    }
                    self.addGeneralCategory(gateway.category, triggers);
                });
            } else {
                // Add empty category if none exist
                self.addGeneralCategory('', []);
            }
        },

        renderCategorySpecific: function (riskTypes) {
            var self = this;
            $('#categorySpecificContainer').empty();

            if (riskTypes && riskTypes.length > 0) {
                riskTypes.forEach(function (riskType) {
                    var triggers = [];
                    try {
                        if (riskType.jsonQuestions) {
                            triggers = JSON.parse(riskType.jsonQuestions);
                        }
                    } catch (e) {
                        console.error('Error parsing JSON for risk type:', riskType.title, e);
                    }
                    self.addRiskType(riskType.id, riskType.title, triggers);
                });
            }
        },

        addGeneralCategory: function (categoryName, triggers) {
            var template = $('#generalCategoryTemplate').html();
            template = template.replace(/\{\{INDEX\}\}/g, categoryIndex);
            template = template.replace(/\{\{CATEGORY_NAME\}\}/g, categoryName || '');

            var $category = $(template);
            $('#generalCategoriesContainer').append($category);

            var $triggersContainer = $category.find('.triggers-container');
            var self = this;

            if (triggers && triggers.length > 0) {
                triggers.forEach(function (trigger) {
                    self.addTrigger($triggersContainer, trigger);
                });
            } else {
                // Add one empty trigger
                self.addTrigger($triggersContainer, '');
            }

            categoryIndex++;
        },

        addTrigger: function ($container, triggerText) {
            var template = $('#triggerInputTemplate').html();
            template = template.replace(/\{\{TRIGGER_TEXT\}\}/g, triggerText || '');
            $container.append(template);
        },

        addRiskType: function (riskTypeId, riskTypeTitle, triggers) {
            var template = $('#riskTypeTemplate').html();
            template = template.replace(/\{\{RISKTYPE_ID\}\}/g, riskTypeId);
            template = template.replace(/\{\{RISKTYPE_TITLE\}\}/g, riskTypeTitle || '');

            var $riskType = $(template);
            $('#categorySpecificContainer').append($riskType);

            var $triggersContainer = $riskType.find('.escalation-triggers-container');
            var self = this;

            if (triggers && triggers.length > 0) {
                triggers.forEach(function (trigger) {
                    self.addEscalationTrigger($triggersContainer, trigger);
                });
            } else {
                // Add one empty trigger
                self.addEscalationTrigger($triggersContainer, '');
            }
        },

        addEscalationTrigger: function ($container, triggerText) {
            var template = $('#escalationTriggerInputTemplate').html();
            template = template.replace(/\{\{TRIGGER_TEXT\}\}/g, triggerText || '');
            $container.append(template);
        },

        saveGeneralCategories: function () {
            var self = this;
            var orgUnitId = $('#organizationUnitId').val();

            if (!orgUnitId) {
                abp.message.warn('Please select an organization first.');
                return;
            }

            var categories = [];
            var isValid = true;

            $('.general-category-item').each(function () {
                var $category = $(this);
                var categoryName = $category.find('.category-name').val().trim();
                var triggers = [];

                if (!categoryName) {
                    abp.message.warn('Please enter a category name for all categories.');
                    isValid = false;
                    return false; // break loop
                }

                $category.find('.trigger-input').each(function () {
                    var triggerText = $(this).val().trim();
                    if (triggerText) {
                        triggers.push(triggerText);
                    }
                });

                if (triggers.length === 0) {
                    abp.message.warn('Please add at least one trigger for category: ' + categoryName);
                    isValid = false;
                    return false; // break loop
                }

                categories.push({
                    category: categoryName,
                    jsonQuestions: JSON.stringify(triggers),
                    isPublish: false,
                    organizationUnitId: parseInt(orgUnitId)
                });
            });

            if (!isValid) {
                return;
            }

            var input = {
                organizationUnitId: parseInt(orgUnitId),
                erGateways: categories
            };

            abp.ui.setBusy();

            _erGatewayService.saveBulk(input)
                .done(function () {
                    abp.ui.clearBusy();
                    abp.notify.success('General categories saved successfully!');
                    self.loadData(); // Reload data
                })
                .fail(function (error) {
                    abp.ui.clearBusy();
                    abp.message.error('Error saving general categories: ' + error.message);
                });
        },

        saveCategorySpecific: function () {
            var self = this;
            var orgUnitId = $('#organizationUnitId').val();

            if (!orgUnitId) {
                abp.message.warn('Please select an organization first.');
                return;
            }

            var riskTypes = [];

            $('.risk-type-item').each(function () {
                var $riskType = $(this);
                var riskTypeId = parseInt($riskType.data('risktype-id'));
                var triggers = [];

                $riskType.find('.escalation-trigger-input').each(function () {
                    var triggerText = $(this).val().trim();
                    if (triggerText) {
                        triggers.push(triggerText);
                    }
                });

                riskTypes.push({
                    riskTypeId: riskTypeId,
                    jsonQuestions: JSON.stringify(triggers)
                });
            });

            var input = {
                organizationUnitId: parseInt(orgUnitId),
                riskTypes: riskTypes
            };

            abp.ui.setBusy();

            _riskTypeService.saveRiskTypeEscalationTriggersBulk(input)
                .done(function () {
                    abp.ui.clearBusy();
                    abp.notify.success('Category-specific triggers saved successfully!');
                })
                .fail(function (error) {
                    abp.ui.clearBusy();
                    abp.message.error('Error saving category-specific triggers: ' + error.message);
                });
        }
    };

    // Initialize on document ready
    $(function () {
        EREscalationProtocol.init();

        // Reload data when organization changes
        $('#organizationUnitId').on('change', function () {
            EREscalationProtocol.loadData();
        });
    });

})(jQuery);
