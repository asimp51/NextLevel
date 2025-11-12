ï»¿(function ($) {
    app.modals.CreateOrEditIncidendSubCostModal = function () {

        var _incidendSubCostsService = abp.services.app.incidendSubCosts;

        var _modalManager;
        var _$incidendSubCostInformationForm = null;

		        var _IncidendSubCostincidentCostHeadLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidendSubCosts/IncidentCostHeadLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidendSubCosts/_IncidendSubCostIncidentCostHeadLookupTableModal.js',
            modalClass: 'IncidentCostHeadLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidendSubCostInformationForm = _modalManager.getModal().find('form[name=IncidendSubCostInformationsForm]');
            _$incidendSubCostInformationForm.validate();
        };

		          $('#OpenIncidentCostHeadLookupTableButton').click(function () {

            var incidendSubCost = _$incidendSubCostInformationForm.serializeFormToObject();

            _IncidendSubCostincidentCostHeadLookupTableModal.open({ id: incidendSubCost.incidentCostHeadId, displayName: incidendSubCost.incidentCostHeadHeadName }, function (data) {
                _$incidendSubCostInformationForm.find('input[name=incidentCostHeadHeadName]').val(data.displayName); 
                _$incidendSubCostInformationForm.find('input[name=incidentCostHeadId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentCostHeadHeadNameButton').click(function () {
                _$incidendSubCostInformationForm.find('input[name=incidentCostHeadHeadName]').val(''); 
                _$incidendSubCostInformationForm.find('input[name=incidentCostHeadId]').val(''); 
        });
		


        this.save = function () {
            if (!_$incidendSubCostInformationForm.valid()) {
                return;
            }
            if ($('#IncidendSubCost_IncidentCostHeadId').prop('required') && $('#IncidendSubCost_IncidentCostHeadId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentCostHead')));
                return;
            }

            var incidendSubCost = _$incidendSubCostInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidendSubCostsService.createOrEdit(
				incidendSubCost
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidendSubCostModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);