ï»¿(function ($) {
    app.modals.CreateOrEditIncidentResponceModal = function () {

        var _incidentResponcesService = abp.services.app.incidentResponces;

        var _modalManager;
        var _$incidentResponceInformationForm = null;

		        var _IncidentResponceuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentResponces/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentResponces/_IncidentResponceUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _IncidentResponceincidentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentResponces/IncidentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentResponces/_IncidentResponceIncidentLookupTableModal.js',
            modalClass: 'IncidentLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$incidentResponceInformationForm = _modalManager.getModal().find('form[name=IncidentResponceInformationsForm]');
            _$incidentResponceInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var incidentResponce = _$incidentResponceInformationForm.serializeFormToObject();

            _IncidentResponceuserLookupTableModal.open({ id: incidentResponce.assignedToId, displayName: incidentResponce.userName }, function (data) {
                _$incidentResponceInformationForm.find('input[name=userName]').val(data.displayName); 
                _$incidentResponceInformationForm.find('input[name=assignedToId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$incidentResponceInformationForm.find('input[name=userName]').val(''); 
                _$incidentResponceInformationForm.find('input[name=assignedToId]').val(''); 
        });
		
        $('#OpenIncidentLookupTableButton').click(function () {

            var incidentResponce = _$incidentResponceInformationForm.serializeFormToObject();

            _IncidentResponceincidentLookupTableModal.open({ id: incidentResponce.incidentId, displayName: incidentResponce.incidentIncidentCode }, function (data) {
                _$incidentResponceInformationForm.find('input[name=incidentIncidentCode]').val(data.displayName); 
                _$incidentResponceInformationForm.find('input[name=incidentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentIncidentCodeButton').click(function () {
                _$incidentResponceInformationForm.find('input[name=incidentIncidentCode]').val(''); 
                _$incidentResponceInformationForm.find('input[name=incidentId]').val(''); 
        });
        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FiveWhies/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FiveWhies/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditFiveWhyModal'
        });
        $('input:radio[name="rca"]').on('change', function (e) {
            e.stopImmediatePropagation();
            var id = this.value;
            if (id == 1) {
                _createOrEditModal.open({ Type: id });
            }
          
        });

        this.save = function () {
            if (!_$incidentResponceInformationForm.valid()) {
                return;
            }
            if ($('#IncidentResponce_AssignedToId').prop('required') && $('#IncidentResponce_AssignedToId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#IncidentResponce_IncidentId').prop('required') && $('#IncidentResponce_IncidentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Incident')));
                return;
            }

            var incidentResponce = _$incidentResponceInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _incidentResponcesService.createOrEdit(
				incidentResponce
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditIncidentResponceModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);