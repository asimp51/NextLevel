(function ($) {
    app.modals.CreateOrEditInspectionModal = function () {

        var _inspectionsService = abp.services.app.inspections;

        var _modalManager;
        var _$inspectionInformationForm = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();

            // Initialize flatpickr for datetime field
            flatpickr(modal.find('#Inspection_Date')[0], {
                enableTime: true,
                dateFormat: 'd-m-Y H:i',
                time_24hr: true,
                allowInput: true
            });

            _$inspectionInformationForm = _modalManager.getModal().find('form[name=InspectionInformationsForm]');
            _$inspectionInformationForm.validate();

            // Initialize Select2 dropdowns
            $("#organizationUnitId, #inspectionTypeId, #inspectionLocationId").select2();

            // Initialize Select2 with tagging for InternalUser
            $("#Inspection_InternalUser").select2({
                tags: true,
                tokenSeparators: [','],
                createTag: function (params) {
                    var term = params.term;
                    var $element = $(this.$element); // Get the current Select2 element
                    var elementId = $element.attr('id'); // Get the ID of the Select2 element
                    // Check if the term contains an '@' symbol
                    if (term.indexOf('@') !== -1) {
                        // Remove the '@' symbol from the term
                        var cleanTerm = term.replace('@', '');

                        // Get the select2 element's ID
                        // Check if the term already exists in the options of the current select2 element
                        var exists = false;
                        $("#" + elementId + " option").each(function () {
                            if ($.trim($(this).text()) === cleanTerm) {
                                exists = true; return false; // Exit the loop
                            }
                        }); // Return null if the term already exists to avoid duplication
                        if (exists) { return null; }
                        // Return the cleaned term as the new tag
                        return {
                            id: cleanTerm,
                            text: cleanTerm
                        };
                    }

                    // Return null to disable tag creation if '@' is not present
                    return null;
                }
            });

            // Add pre-selected tags to Select2
            if (typeof preselectedInternalUsers !== 'undefined' && preselectedInternalUsers != null) {
                preselectedInternalUsers.forEach(function (tag) {
                    var option = new Option(tag, tag, true, true);
                    $('#Inspection_InternalUser').append(option).trigger('change');
                });
            }

            // Remove duplicates on select
            $("#Inspection_InternalUser").on("select2:select", function (e) {
                removeDuplicates(this);
            });
        };

        function removeDuplicates(selectElement) {
            var selectedOptions = []; $(selectElement).find('option').each(function () {
                var optionText = $.trim($(this).text()).toLowerCase(); if (selectedOptions.indexOf(optionText) > -1) {
                    $(this).remove(); // Remove the duplicate option
                } else {
                    selectedOptions.push(optionText); // Add to the list of selected options
                }
            });
        }

        this.save = function () {
            if (!_$inspectionInformationForm.valid()) {
                return;
            }

            var inspection = _$inspectionInformationForm.serializeFormToObject();

            // Get selected InternalUsers as comma-separated string
            var selectedInternalUsers = $('#Inspection_InternalUser').select2('data');
            if (selectedInternalUsers && selectedInternalUsers.length > 0) {
                inspection.internalUser = selectedInternalUsers.map(function (item) {
                    return item.text;
                }).join(',');
            } else {
                inspection.internalUser = '';
            }

            _modalManager.setBusy(true);
            _inspectionsService.createOrEdit(
                inspection
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditInspectionModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };


    };
})(jQuery);
