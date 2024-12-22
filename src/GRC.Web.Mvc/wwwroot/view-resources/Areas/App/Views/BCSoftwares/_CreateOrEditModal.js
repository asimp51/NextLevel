(function ($) {
    app.modals.CreateOrEditBCSoftwareModal = function () {

        var _bcSoftwaresService = abp.services.app.bCSoftwares;

        var _modalManager;
        var _$bcSoftwareInformationForm = null;

		        var _BCSoftwarevendorLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCSoftwares/VendorLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCSoftwares/_BCSoftwareVendorLookupTableModal.js',
            modalClass: 'VendorLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcSoftwareInformationForm = _modalManager.getModal().find('form[name=BCSoftwareInformationsForm]');
            _$bcSoftwareInformationForm.validate();
        };

		          $('#OpenVendorLookupTableButton').click(function () {

            var bcSoftware = _$bcSoftwareInformationForm.serializeFormToObject();

            _BCSoftwarevendorLookupTableModal.open({ id: bcSoftware.vendorId, displayName: bcSoftware.vendorSupplierName }, function (data) {
                _$bcSoftwareInformationForm.find('input[name=vendorSupplierName]').val(data.displayName); 
                _$bcSoftwareInformationForm.find('input[name=vendorId]').val(data.id); 
            });
        });
		
		$('#ClearVendorSupplierNameButton').click(function () {
                _$bcSoftwareInformationForm.find('input[name=vendorSupplierName]').val(''); 
                _$bcSoftwareInformationForm.find('input[name=vendorId]').val(''); 
        });
		


        this.save = function () {
            if (!_$bcSoftwareInformationForm.valid()) {
                return;
            }
            if ($('#BCSoftware_VendorId').prop('required') && $('#BCSoftware_VendorId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Vendor')));
                return;
            }

            

            var bcSoftware = _$bcSoftwareInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _bcSoftwaresService.createOrEdit(
				bcSoftware
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCSoftwareModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);