(function ($) {
    app.modals.CreateOrEditBIVendorModal = function () {

        var _biVendorsService = abp.services.app.biVendors;

        var _modalManager;
        var _$biVendorInformationForm = null;

		        var _BIVendorbiProcessLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIVendors/BIProcessLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIVendors/_BIVendorBIProcessLookupTableModal.js',
            modalClass: 'BIProcessLookupTableModal'
        });        var _BIVendorvendorLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIVendors/VendorLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIVendors/_BIVendorVendorLookupTableModal.js',
            modalClass: 'VendorLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$biVendorInformationForm = _modalManager.getModal().find('form[name=BIVendorInformationsForm]');
            _$biVendorInformationForm.validate();
        };

		          $('#OpenBIProcessLookupTableButton').click(function () {

            var biVendor = _$biVendorInformationForm.serializeFormToObject();

            _BIVendorbiProcessLookupTableModal.open({ id: biVendor.biProcessId, displayName: biVendor.biProcessTitle }, function (data) {
                _$biVendorInformationForm.find('input[name=biProcessTitle]').val(data.displayName); 
                _$biVendorInformationForm.find('input[name=biProcessId]').val(data.id); 
            });
        });
		
		$('#ClearBIProcessTitleButton').click(function () {
                _$biVendorInformationForm.find('input[name=biProcessTitle]').val(''); 
                _$biVendorInformationForm.find('input[name=biProcessId]').val(''); 
        });
		
        $('#OpenVendorLookupTableButton').click(function () {

            var biVendor = _$biVendorInformationForm.serializeFormToObject();

            _BIVendorvendorLookupTableModal.open({ id: biVendor.vendorId, displayName: biVendor.vendorSupplierName }, function (data) {
                _$biVendorInformationForm.find('input[name=vendorSupplierName]').val(data.displayName); 
                _$biVendorInformationForm.find('input[name=vendorId]').val(data.id); 
            });
        });
		
		$('#ClearVendorSupplierNameButton').click(function () {
                _$biVendorInformationForm.find('input[name=vendorSupplierName]').val(''); 
                _$biVendorInformationForm.find('input[name=vendorId]').val(''); 
        });
		
        $('#OpenVendor2LookupTableButton').click(function () {

            var biVendor = _$biVendorInformationForm.serializeFormToObject();

            _BIVendorvendorLookupTableModal.open({ id: biVendor.backUpVendorId, displayName: biVendor.vendorSupplierName2 }, function (data) {
                _$biVendorInformationForm.find('input[name=vendorSupplierName2]').val(data.displayName); 
                _$biVendorInformationForm.find('input[name=backUpVendorId]').val(data.id); 
            });
        });
		
		$('#ClearVendorSupplierName2Button').click(function () {
                _$biVendorInformationForm.find('input[name=vendorSupplierName2]').val(''); 
                _$biVendorInformationForm.find('input[name=backUpVendorId]').val(''); 
        });
		


        this.save = function () {
            if (!_$biVendorInformationForm.valid()) {
                return;
            }
            if ($('#BIVendor_BIProcessId').prop('required') && $('#BIVendor_BIProcessId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BIProcess')));
                return;
            }
            if ($('#BIVendor_VendorId').prop('required') && $('#BIVendor_VendorId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Vendor')));
                return;
            }
            if ($('#BIVendor_BackUpVendorId').prop('required') && $('#BIVendor_BackUpVendorId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Vendor')));
                return;
            }

            

            var biVendor = _$biVendorInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _biVendorsService.createOrEdit(
				biVendor
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBIVendorModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);