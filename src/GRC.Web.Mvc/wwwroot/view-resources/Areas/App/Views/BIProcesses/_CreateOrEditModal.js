(function ($) {
    app.modals.CreateOrEditBIProcessModal = function () {

        var _biProcessesService = abp.services.app.biProcesses;

        var _modalManager;
        var _$biProcessInformationForm = null;

		        var _BIProcessbiDepartmentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIProcesses/BIDepartmentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIProcesses/_BIProcessBIDepartmentLookupTableModal.js',
            modalClass: 'BIDepartmentLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$biProcessInformationForm = _modalManager.getModal().find('form[name=BIProcessInformationsForm]');
            _$biProcessInformationForm.validate();
        };

		          $('#OpenBIDepartmentLookupTableButton').click(function () {

            var biProcess = _$biProcessInformationForm.serializeFormToObject();

            _BIProcessbiDepartmentLookupTableModal.open({ id: biProcess.biDepartmentId, displayName: biProcess.biDepartmentDepartment }, function (data) {
                _$biProcessInformationForm.find('input[name=biDepartmentDepartment]').val(data.displayName); 
                _$biProcessInformationForm.find('input[name=biDepartmentId]').val(data.id); 
            });
        });
		
		$('#ClearBIDepartmentDepartmentButton').click(function () {
                _$biProcessInformationForm.find('input[name=biDepartmentDepartment]').val(''); 
                _$biProcessInformationForm.find('input[name=biDepartmentId]').val(''); 
        });
		


        this.save = function () {
            if (!_$biProcessInformationForm.valid()) {
                return;
            }
            if ($('#BIProcess_BIDepartmentId').prop('required') && $('#BIProcess_BIDepartmentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BIDepartment')));
                return;
            }

            

            var biProcess = _$biProcessInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _biProcessesService.createOrEdit(
				biProcess
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBIProcessModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);