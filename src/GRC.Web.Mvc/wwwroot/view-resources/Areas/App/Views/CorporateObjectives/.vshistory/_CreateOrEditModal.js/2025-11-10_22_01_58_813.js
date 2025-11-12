ï»¿(function ($) {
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
                    var params = [this];
                    debugger
                    var id = "";
                    if ($(this).find("input").length != 0) {
                        id = $(this).find("input").val();
                    }
                    if (id != "") {
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    _corporateObjectivesService.delete({
                                        id: id
                                    }).done(function () {
                                        $(this).slideUp(deleteElement);
                                        abp.event.trigger('app.createOrEditCorporateObjectiveModalSaved');

                                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                                        //var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                                        //for (let i = 0; i < repeaterItems; i++) {
                                        //    if ((parseInt(this.innerText) - 1) == i) {
                                        //        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        //    }
                                        //    else if ((parseInt(this.innerText) - 1) < i) {
                                        //        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                        //        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                                        //    }
                                        //    else {
                                        //        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                                        //        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                                        //    }
                                        //    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                        //}
                                    });
                                }
                            }
                        );
                    }
                    else {
                        $(this).slideUp(deleteElement);
                        //var repeaterItems = $(".repeat").find('span[id="incrementH"]').length;

                        //for (let i = 0; i < repeaterItems; i++) {
                        //    if ((parseInt(this.innerText) - 1) == i) {
                        //        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                        //    }
                        //    else if ((parseInt(this.innerText) - 1) < i) {
                        //        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                        //        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i);

                        //    }
                        //    else {
                        //        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text("");
                        //        $(".repeat").find("span[name='Repeated[" + i + "][incrementH]'").text(i + 1);

                        //    }
                        //}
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