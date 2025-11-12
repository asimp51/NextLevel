ï»¿(function ($) {
    app.modals.CreateOrEditKPIEntryModal = function () {

        var _kpiEntriesService = abp.services.app.kpiEntries;

        var _modalManager;
        var _$kpiEntryInformationForm = null;

		        var _KPIEntrykpiLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KPIEntries/KPILookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KPIEntries/_KPIEntryKPILookupTableModal.js',
            modalClass: 'KPILookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$kpiEntryInformationForm = _modalManager.getModal().find('form[name=KPIEntryInformationsForm]');
            _$kpiEntryInformationForm.validate();
        };

		          $('#OpenKPILookupTableButton').click(function () {

            var kpiEntry = _$kpiEntryInformationForm.serializeFormToObject();

            _KPIEntrykpiLookupTableModal.open({ id: kpiEntry.kpiId, displayName: kpiEntry.kpiKPIName }, function (data) {
                _$kpiEntryInformationForm.find('input[name=kpiKPIName]').val(data.displayName); 
                _$kpiEntryInformationForm.find('input[name=kpiId]').val(data.id); 
            });
        });
		
		$('#ClearKPIKPINameButton').click(function () {
                _$kpiEntryInformationForm.find('input[name=kpiKPIName]').val(''); 
                _$kpiEntryInformationForm.find('input[name=kpiId]').val(''); 
        });
		


        this.save = function () {
            if (!_$kpiEntryInformationForm.valid()) {
                return;
            }
            if ($('#KPIEntry_KPIId').prop('required') && $('#KPIEntry_KPIId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('KPI')));
                return;
            }

            

            var kpiEntry = _$kpiEntryInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _kpiEntriesService.createOrEdit(
				kpiEntry
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditKPIEntryModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);