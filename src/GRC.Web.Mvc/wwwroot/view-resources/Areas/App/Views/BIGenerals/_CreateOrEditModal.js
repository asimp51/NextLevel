(function ($) {
    app.modals.CreateOrEditBIGeneralModal = function () {

        var _biGeneralsService = abp.services.app.biGenerals;

        var _modalManager;
        var _$biGeneralInformationForm = null;

		        var _BIGeneraluserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIGenerals/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIGenerals/_BIGeneralUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _BIGeneralbiProcessLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIGenerals/BIProcessLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIGenerals/_BIGeneralBIProcessLookupTableModal.js',
            modalClass: 'BIProcessLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$biGeneralInformationForm = _modalManager.getModal().find('form[name=BIGeneralInformationsForm]');
            _$biGeneralInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var biGeneral = _$biGeneralInformationForm.serializeFormToObject();

            _BIGeneraluserLookupTableModal.open({ id: biGeneral.processOwner, displayName: biGeneral.userName }, function (data) {
                _$biGeneralInformationForm.find('input[name=userName]').val(data.displayName); 
                _$biGeneralInformationForm.find('input[name=processOwner]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$biGeneralInformationForm.find('input[name=userName]').val(''); 
                _$biGeneralInformationForm.find('input[name=processOwner]').val(''); 
        });
		
        $('#OpenBIProcessLookupTableButton').click(function () {

            var biGeneral = _$biGeneralInformationForm.serializeFormToObject();

            _BIGeneralbiProcessLookupTableModal.open({ id: biGeneral.biProcessId, displayName: biGeneral.biProcessTitle }, function (data) {
                _$biGeneralInformationForm.find('input[name=biProcessTitle]').val(data.displayName); 
                _$biGeneralInformationForm.find('input[name=biProcessId]').val(data.id); 
            });
        });
		
		$('#ClearBIProcessTitleButton').click(function () {
                _$biGeneralInformationForm.find('input[name=biProcessTitle]').val(''); 
                _$biGeneralInformationForm.find('input[name=biProcessId]').val(''); 
        });
		


        this.save = function () {
            if (!_$biGeneralInformationForm.valid()) {
                return;
            }
            if ($('#BIGeneral_ProcessOwner').prop('required') && $('#BIGeneral_ProcessOwner').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#BIGeneral_BIProcessId').prop('required') && $('#BIGeneral_BIProcessId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BIProcess')));
                return;
            }

            

            var biGeneral = _$biGeneralInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _biGeneralsService.createOrEdit(
				biGeneral
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBIGeneralModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);