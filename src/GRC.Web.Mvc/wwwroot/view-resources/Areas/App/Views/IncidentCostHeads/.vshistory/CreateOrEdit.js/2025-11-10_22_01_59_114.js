ï»¿(function () {
    $(function () {
        var _incidentCostHeadsService = abp.services.app.incidentCostHeads;

        var _$incidentCostHeadInformationForm = $('form[name=IncidentCostHeadInformationsForm]');
        _$incidentCostHeadInformationForm.validate();



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _createOrEditModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/IncidentEstimators/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentEstimators/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentEstimatorModal'
        });

        $('.addcost').click(function () {
            if ($("#IncidentEstimator_Description").val() != "") {
                _createOrEditModal.open({ Type: this.id, Description: $("#IncidentEstimator_Description").val() });
            }
            else {
                abp.notify.warn(app.localize('PleaseEnterTheDescription'));

            }
        });

        function save(successCallback) {
            if (!_$incidentCostHeadInformationForm.valid()) {
                return;
            }

            var incidentCostHead = _$incidentCostHeadInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _incidentCostHeadsService.createOrEdit(
                incidentCostHead
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditIncidentCostHeadModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$incidentCostHeadInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/IncidentCostHeads";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });
    });
})();