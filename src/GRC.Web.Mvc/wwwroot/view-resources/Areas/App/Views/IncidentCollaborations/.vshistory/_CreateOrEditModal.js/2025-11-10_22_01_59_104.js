ï»¿(function ($) {
    app.modals.CreateOrEditIncidentCollaborationModal = function () {

        var _incidentCollaborationsService = abp.services.app.incidentCollaborations;

        var _modalManager;
        var _$incidentCollaborationInformationForm = null;

		        var _IncidentCollaborationincidentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentCollaborations/IncidentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentCollaborations/_IncidentCollaborationIncidentLookupTableModal.js',
            modalClass: 'IncidentLookupTableModal'
        });        var _IncidentCollaborationuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentCollaborations/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentCollaborations/_IncidentCollaborationUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentCollaborationInformationForm = _modalManager.getModal().find('form[name=IncidentCollaborationInformationsForm]');
            _$incidentCollaborationInformationForm.validate();
        };

		          $('#OpenIncidentLookupTableButton').click(function () {

            var incidentCollaboration = _$incidentCollaborationInformationForm.serializeFormToObject();

            _IncidentCollaborationincidentLookupTableModal.open({ id: incidentCollaboration.incidentId, displayName: incidentCollaboration.incidentIncidentName }, function (data) {
                _$incidentCollaborationInformationForm.find('input[name=incidentIncidentName]').val(data.displayName); 
                _$incidentCollaborationInformationForm.find('input[name=incidentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentIncidentNameButton').click(function () {
                _$incidentCollaborationInformationForm.find('input[name=incidentIncidentName]').val(''); 
                _$incidentCollaborationInformationForm.find('input[name=incidentId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var incidentCollaboration = _$incidentCollaborationInformationForm.serializeFormToObject();

            _IncidentCollaborationuserLookupTableModal.open({ id: incidentCollaboration.userId, displayName: incidentCollaboration.userName }, function (data) {
                _$incidentCollaborationInformationForm.find('input[name=userName]').val(data.displayName); 
                _$incidentCollaborationInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$incidentCollaborationInformationForm.find('input[name=userName]').val(''); 
                _$incidentCollaborationInformationForm.find('input[name=userId]').val(''); 
        });
		


        this.save = function () {
            if (!_$incidentCollaborationInformationForm.valid()) {
                return;
            }
            if ($('#IncidentCollaboration_IncidentId').prop('required') && $('#IncidentCollaboration_IncidentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Incident')));
                return;
            }
            if ($('#IncidentCollaboration_UserId').prop('required') && $('#IncidentCollaboration_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var incidentCollaboration = _$incidentCollaborationInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentCollaborationsService.createOrEdit(
				incidentCollaboration
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentCollaborationModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);