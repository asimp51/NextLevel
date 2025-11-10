ï»¿(function ($) {
    app.modals.ViewObjectiveModal = function () {

        var _objectivesService = abp.services.app.objectives;

        var _modalManager;
        var _$objectiveInformationForm = null;



        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$objectiveInformationForm = _modalManager.getModal().find('form[name=ObjectiveInformationsForm]');
            _$objectiveInformationForm.validate();



        }

        $('a[data-toggle="pill"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            debugger;
            if (target == "#tab_forms_widget_3") {
                $("#status").val(this.id)
                $("#Status1").val(this.id)


            }
            else if (target == "#tab_forms_widget_2") {
                $("#status").val(this.id)
                $("#Status1").val(this.id)



            }
            // else if (target == "#tab_forms_widget_1") {

            //     $("#riskType").val(this.id)
            //     $(".RiskLoading").show()
            //     _AddProjectModal.open({ Title: app.localize("ProjectRisk") + " - " + app.localize("OperationalRiskDescription") });

            //     abp.event.trigger('app.UpdateActivity', { id: 0 });

            // }


        });


      

        this.save = function () {
            if (!_$objectiveInformationForm.valid()) {
                return;
            }
            debugger;
            var dataR = $("#id").val();
            var objective = _$objectiveInformationForm.serializeFormToObject();
            _modalManager.setBusy(true);
            _objectivesService.updateStatus(
                objective
            ).done(function () {
                _modalManager.close();
                abp.notify.info(app.localize('SavedSuccessfully'));
               $("#Ob" + dataR).find("td:first").trigger("click");

            }).always(function () {
                _modalManager.close();
            });
           
        };
    };
})(jQuery);