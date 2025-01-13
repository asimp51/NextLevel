(function ($) {
    app.modals.CreateOrEditBCDependencyModal = function () {

        var _bcDependenciesService = abp.services.app.bcDependencies;

        var _modalManager;
        var _$bcDependencyInformationForm = null;

		        var _BCDependencybiProcessLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCDependencies/BIProcessLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCDependencies/_BCDependencyBIProcessLookupTableModal.js',
            modalClass: 'BIProcessLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcDependencyInformationForm = _modalManager.getModal().find('form[name=BCDependencyInformationsForm]');
            _$bcDependencyInformationForm.validate();
        };

		          $('#OpenBIProcessLookupTableButton').click(function () {

            var bcDependency = _$bcDependencyInformationForm.serializeFormToObject();

            _BCDependencybiProcessLookupTableModal.open({ id: bcDependency.biProcessId, displayName: bcDependency.biProcessTitle }, function (data) {
                _$bcDependencyInformationForm.find('input[name=biProcessTitle]').val(data.displayName); 
                _$bcDependencyInformationForm.find('input[name=biProcessId]').val(data.id); 
            });
        });
		
		$('#ClearBIProcessTitleButton').click(function () {
                _$bcDependencyInformationForm.find('input[name=biProcessTitle]').val(''); 
                _$bcDependencyInformationForm.find('input[name=biProcessId]').val(''); 
        });
		


        this.save = function () {
            if (!_$bcDependencyInformationForm.valid()) {
                return;
            }
            if ($('#BCDependency_BIProcessId').prop('required') && $('#BCDependency_BIProcessId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BIProcess')));
                return;
            }

            

            var bcDependency = _$bcDependencyInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _bcDependenciesService.createOrEdit(
				bcDependency
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCDependencyModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);