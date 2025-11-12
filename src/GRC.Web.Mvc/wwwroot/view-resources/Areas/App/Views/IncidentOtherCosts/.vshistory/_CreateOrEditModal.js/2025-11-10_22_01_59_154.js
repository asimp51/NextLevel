ï»¿(function ($) {
    app.modals.CreateOrEditIncidentOtherCostModal = function () {

        var _incidentOtherCostsService = abp.services.app.incidentOtherCosts;

        var _modalManager;
        var _$incidentOtherCostInformationForm = null;

		        var _IncidentOtherCostincidentCostHeadLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentOtherCosts/IncidentCostHeadLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentOtherCosts/_IncidentOtherCostIncidentCostHeadLookupTableModal.js',
            modalClass: 'IncidentCostHeadLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentOtherCostInformationForm = _modalManager.getModal().find('form[name=IncidentOtherCostInformationsForm]');
            _$incidentOtherCostInformationForm.validate();
        };

		          $('#OpenIncidentCostHeadLookupTableButton').click(function () {

            var incidentOtherCost = _$incidentOtherCostInformationForm.serializeFormToObject();

            _IncidentOtherCostincidentCostHeadLookupTableModal.open({ id: incidentOtherCost.incidentCostHeadId, displayName: incidentOtherCost.incidentCostHeadHeadName }, function (data) {
                _$incidentOtherCostInformationForm.find('input[name=incidentCostHeadHeadName]').val(data.displayName); 
                _$incidentOtherCostInformationForm.find('input[name=incidentCostHeadId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentCostHeadHeadNameButton').click(function () {
                _$incidentOtherCostInformationForm.find('input[name=incidentCostHeadHeadName]').val(''); 
                _$incidentOtherCostInformationForm.find('input[name=incidentCostHeadId]').val(''); 
        });
		


        this.save = function () {
            if (!_$incidentOtherCostInformationForm.valid()) {
                return;
            }
            if ($('#IncidentOtherCost_IncidentCostHeadId').prop('required') && $('#IncidentOtherCost_IncidentCostHeadId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentCostHead')));
                return;
            }

            var incidentOtherCost = _$incidentOtherCostInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentOtherCostsService.createOrEdit(
				incidentOtherCost
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentOtherCostModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);