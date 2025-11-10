ï»¿(function ($) {
    app.modals.CreateOrEditSuggestedChangeModal = function () {

        var _suggestedChangesService = abp.services.app.suggestedChanges;

        var _modalManager;
        var _$suggestedChangeInformationForm = null;

		        var _SuggestedChangeincidentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SuggestedChanges/IncidentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SuggestedChanges/_SuggestedChangeIncidentLookupTableModal.js',
            modalClass: 'IncidentLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$suggestedChangeInformationForm = _modalManager.getModal().find('form[name=SuggestedChangeInformationsForm]');
            _$suggestedChangeInformationForm.validate();
        };

		          $('#OpenIncidentLookupTableButton').click(function () {

            var suggestedChange = _$suggestedChangeInformationForm.serializeFormToObject();

            _SuggestedChangeincidentLookupTableModal.open({ id: suggestedChange.incidentId, displayName: suggestedChange.incidentIncidentName }, function (data) {
                _$suggestedChangeInformationForm.find('input[name=incidentIncidentName]').val(data.displayName); 
                _$suggestedChangeInformationForm.find('input[name=incidentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentIncidentNameButton').click(function () {
                _$suggestedChangeInformationForm.find('input[name=incidentIncidentName]').val(''); 
                _$suggestedChangeInformationForm.find('input[name=incidentId]').val(''); 
        });
		


        this.save = function () {
            if (!_$suggestedChangeInformationForm.valid()) {
                return;
            }
            if ($('#SuggestedChange_IncidentId').prop('required') && $('#SuggestedChange_IncidentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Incident')));
                return;
            }

            var suggestedChange = _$suggestedChangeInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _suggestedChangesService.createOrEdit(
				suggestedChange
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSuggestedChangeModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);