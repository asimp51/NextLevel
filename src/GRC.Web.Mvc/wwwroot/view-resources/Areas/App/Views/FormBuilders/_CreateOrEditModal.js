(function ($) {
    app.modals.CreateOrEditFormBuilderModal = function () {

        var _formBuildersService = abp.services.app.formBuilders;

        var _modalManager;
        var _$formBuilderInformationForm = null;

		        var _FormBuilderorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FormBuilders/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormBuilders/_FormBuilderOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$formBuilderInformationForm = _modalManager.getModal().find('form[name=FormBuilderInformationsForm]');
            _$formBuilderInformationForm.validate();
        };

		          $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var formBuilder = _$formBuilderInformationForm.serializeFormToObject();

            _FormBuilderorganizationUnitLookupTableModal.open({ id: formBuilder.organizationUnitId, displayName: formBuilder.organizationUnitDisplayName }, function (data) {
                _$formBuilderInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$formBuilderInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$formBuilderInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$formBuilderInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		


        this.save = function () {
            if (!_$formBuilderInformationForm.valid()) {
                return;
            }
            if ($('#FormBuilder_OrganizationUnitId').prop('required') && $('#FormBuilder_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }

            

            var formBuilder = _$formBuilderInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _formBuildersService.createOrEdit(
				formBuilder
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditFormBuilderModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);