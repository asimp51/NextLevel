ï»¿(function ($) {
    app.modals.CreateOrEditFormFileModal = function () {

        var _formFilesService = abp.services.app.formFiles;

        var _modalManager;
        var _$formFileInformationForm = null;

		        var _FormFileformEntryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FormFiles/FormEntryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormFiles/_FormFileFormEntryLookupTableModal.js',
            modalClass: 'FormEntryLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$formFileInformationForm = _modalManager.getModal().find('form[name=FormFileInformationsForm]');
            _$formFileInformationForm.validate();
        };

		          $('#OpenFormEntryLookupTableButton').click(function () {

            var formFile = _$formFileInformationForm.serializeFormToObject();

            _FormFileformEntryLookupTableModal.open({ id: formFile.formEntryId, displayName: formFile.formEntryFormName }, function (data) {
                _$formFileInformationForm.find('input[name=formEntryFormName]').val(data.displayName); 
                _$formFileInformationForm.find('input[name=formEntryId]').val(data.id); 
            });
        });
		
		$('#ClearFormEntryFormNameButton').click(function () {
                _$formFileInformationForm.find('input[name=formEntryFormName]').val(''); 
                _$formFileInformationForm.find('input[name=formEntryId]').val(''); 
        });
		


        this.save = function () {
            if (!_$formFileInformationForm.valid()) {
                return;
            }
            if ($('#FormFile_FormEntryId').prop('required') && $('#FormFile_FormEntryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('FormEntry')));
                return;
            }

            

            var formFile = _$formFileInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _formFilesService.createOrEdit(
				formFile
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditFormFileModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);