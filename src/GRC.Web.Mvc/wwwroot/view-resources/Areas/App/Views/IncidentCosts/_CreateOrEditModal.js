ï»¿(function ($) {
    app.modals.CreateOrEditIncidentCostModal = function () {

        var _incidentCostsService = abp.services.app.incidentCosts;

        var _modalManager;
        var _$incidentCostInformationForm = null;

		        var _IncidentCostcountryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentCosts/CountryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentCosts/_IncidentCostCountryLookupTableModal.js',
            modalClass: 'CountryLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentCostInformationForm = _modalManager.getModal().find('form[name=IncidentCostInformationsForm]');
            _$incidentCostInformationForm.validate();
        };

		          $('#OpenCountryLookupTableButton').click(function () {

            var incidentCost = _$incidentCostInformationForm.serializeFormToObject();

            _IncidentCostcountryLookupTableModal.open({ id: incidentCost.countryId, displayName: incidentCost.countrycurrency_name }, function (data) {
                _$incidentCostInformationForm.find('input[name=countrycurrency_name]').val(data.displayName); 
                _$incidentCostInformationForm.find('input[name=countryId]').val(data.id); 
            });
        });
		
		$('#ClearCountrycurrency_nameButton').click(function () {
                _$incidentCostInformationForm.find('input[name=countrycurrency_name]').val(''); 
                _$incidentCostInformationForm.find('input[name=countryId]').val(''); 
        });
		


        this.save = function () {
            if (!_$incidentCostInformationForm.valid()) {
                return;
            }
            if ($('#IncidentCost_CountryId').prop('required') && $('#IncidentCost_CountryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Country')));
                return;
            }

            var incidentCost = _$incidentCostInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentCostsService.createOrEdit(
				incidentCost
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentCostModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);