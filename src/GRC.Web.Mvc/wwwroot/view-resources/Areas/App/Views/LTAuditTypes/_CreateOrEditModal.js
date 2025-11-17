(function ($) {
    app.modals.CreateOrEditLTAuditTypeModal = function () {

        var _ltAuditTypesService = abp.services.app.lTAuditTypes;

        var _modalManager;
        var _$ltAuditTypeInformationForm = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').daterangepicker({
                singleDatePicker: true,
                locale: abp.localization.currentCulture.name,
                format: 'L'
            });

            _$ltAuditTypeInformationForm = _modalManager.getModal().find('form[name=LTAuditTypeInformationsForm]');
            _$ltAuditTypeInformationForm.validate();

            // Language Switcher
            $('#languageSelector').on('change', function () {
                var selectedLanguage = $(this).val();

                // Hide all language fields
                $('.language-fields').hide();

                // Show selected language fields
                $('.language-fields[data-language="' + selectedLanguage + '"]').show();
            });
        };

        this.save = function () {
            if (!_$ltAuditTypeInformationForm.valid()) {
                return;
            }

            // Collect all translations
            var translations = [];
            $('.language-fields').each(function () {
                var $languageFields = $(this);
                var language = $languageFields.data('language');
                var auditTypeName = $languageFields.find('.audit-type-name').val();
                var description = $languageFields.find('.audit-type-description').val();

                // Only add translation if AuditTypeName is provided
                if (auditTypeName && auditTypeName.trim() !== '') {
                    translations.push({
                        Language: language,
                        AuditTypeName: auditTypeName,
                        Description: description
                    });
                }
            });
            debugger
            // Validate: At least the default language must have AuditTypeName
            var defaultLanguage = abp.localization.currentCulture.name;
            var hasDefaultTranslation = translations.some(function (t) {
                return t.Language === defaultLanguage && t.AuditTypeName;
            });

            if (!hasDefaultTranslation) {
                abp.message.warn(app.localize('PleaseProvideAuditTypeNameForDefaultLanguage'));
                return;
            }

            var ltAuditType = _$ltAuditTypeInformationForm.serializeFormToObject();
            ltAuditType.translations = translations;

            _modalManager.setBusy(true);

           // var saveMethod = ltAuditType.id ? _ltAuditTypesService.update : _ltAuditTypesService.create;

            _ltAuditTypesService.createOrUpdate(ltAuditType).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditLTAuditTypeModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);
