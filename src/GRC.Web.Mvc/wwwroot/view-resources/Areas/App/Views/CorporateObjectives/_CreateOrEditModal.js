(function ($) {
    app.modals.CreateOrEditCorporateObjectivesModal = function () {

        var _corporateObjectivesService = abp.services.app.corporateObjectives;
        var _modalManager;
        var _$corporateObjectiveInformationForm = null;

        debugger;



        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$corporateObjectiveInformationForm = _modalManager.getModal().find('form[name=CorporateObjectiveInformationsForm]');
            _$corporateObjectiveInformationForm.validate();
            modal.find('#kt_repeater_1').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },

                show: function () {
                    $(this).slideDown();
                },

                hide: function (deleteElement) {
                    if (confirm('Are you sure you want to delete this element?')) {
                        $(this).slideUp(deleteElement);
                    }
                }
            });

        };



        this.save = function () {
           

                        if (!_$corporateObjectiveInformationForm.valid()) {
                            return;
                        }
                      
                        objective = [];
                        var corporateObjective = _$corporateObjectiveInformationForm.serializeFormToObject();
                        for (i in corporateObjective.Repeated0) {
                            var json = {};
                            json["Id"] = corporateObjective.Repeated0[i].id == "" ? null : corporateObjective.Repeated0[i].id || '';
                            json["Objective"] = corporateObjective.Repeated0[i].objective || '';
                            objective.push(json);
                        }

                        corporateObjective = objective,

                            _modalManager.setBusy(true);
                        _corporateObjectivesService.createOrEdit(
                            corporateObjective
                        ).done(function () {
                            abp.notify.info(app.localize('SavedSuccessfully'));
                            _modalManager.close();
                            abp.event.trigger('app.createOrEditCorporateObjectiveModalSaved');
                        }).always(function () {
                            _modalManager.setBusy(false);
                        });
                   
                
            
        };
    };
})(jQuery);