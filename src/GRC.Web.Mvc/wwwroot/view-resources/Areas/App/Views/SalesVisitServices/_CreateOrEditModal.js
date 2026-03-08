(function ($) {
    app.modals.CreateOrEditSalesVisitServiceModal = function () {

        var _salesVisitServicesService = abp.services.app.salesVisitServices;

        var _modalManager;
        var _$salesVisitServiceInformationForm = null;

		        var _SalesVisitServicesalesVisitLookupTableModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesVisitServices/SalesVisitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisitServices/_SalesVisitServiceSalesVisitLookupTableModal.js',
            modalClass: 'SalesVisitLookupTableModal'
        });        var _SalesVisitServicesalesServiceLookupTableModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesVisitServices/SalesServiceLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisitServices/_SalesVisitServiceSalesServiceLookupTableModal.js',
            modalClass: 'SalesServiceLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$salesVisitServiceInformationForm = _modalManager.getModal().find('form[name=SalesVisitServiceInformationsForm]');
            _$salesVisitServiceInformationForm.validate();
        };

		          $('#OpenSalesVisitLookupTableButton').click(function () {

            var salesVisitService = _$salesVisitServiceInformationForm.serializeFormToObject();

            _SalesVisitServicesalesVisitLookupTableModal.open({ id: salesVisitService.salesVisitId, displayName: salesVisitService.salesVisitNotes }, function (data) {
                _$salesVisitServiceInformationForm.find('input[name=salesVisitNotes]').val(data.displayName); 
                _$salesVisitServiceInformationForm.find('input[name=salesVisitId]').val(data.id); 
            });
        });
		
		$('#ClearSalesVisitNotesButton').click(function () {
                _$salesVisitServiceInformationForm.find('input[name=salesVisitNotes]').val(''); 
                _$salesVisitServiceInformationForm.find('input[name=salesVisitId]').val(''); 
        });
		
        $('#OpenSalesServiceLookupTableButton').click(function () {

            var salesVisitService = _$salesVisitServiceInformationForm.serializeFormToObject();

            _SalesVisitServicesalesServiceLookupTableModal.open({ id: salesVisitService.salesServiceId, displayName: salesVisitService.salesServiceName }, function (data) {
                _$salesVisitServiceInformationForm.find('input[name=salesServiceName]').val(data.displayName); 
                _$salesVisitServiceInformationForm.find('input[name=salesServiceId]').val(data.id); 
            });
        });
		
		$('#ClearSalesServiceNameButton').click(function () {
                _$salesVisitServiceInformationForm.find('input[name=salesServiceName]').val(''); 
                _$salesVisitServiceInformationForm.find('input[name=salesServiceId]').val(''); 
        });
		


        this.save = function () {
            if (!_$salesVisitServiceInformationForm.valid()) {
                return;
            }
            if ($('#SalesVisitService_SalesVisitId').prop('required') && $('#SalesVisitService_SalesVisitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesVisit')));
                return;
            }
            if ($('#SalesVisitService_SalesServiceId').prop('required') && $('#SalesVisitService_SalesServiceId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesService')));
                return;
            }

            

            var salesVisitService = _$salesVisitServiceInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _salesVisitServicesService.createOrEdit(
				salesVisitService
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesVisitServiceModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);