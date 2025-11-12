ï»¿(function ($) {
    app.modals.CreateOrEditVendorModal = function () {

        var _vendorsService = abp.services.app.vendors;

        var _modalManager;
        var _$vendorInformationForm = null;
        var _vendorData = window.data || []; // Get data from global scope

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$vendorInformationForm = _modalManager.getModal().find('form[name=VendorInformationsForm]');
            _$vendorInformationForm.validate();
            
            // Initialize DevExpress dropdown trees
            initializeDropdownTrees(modal);
        };

        function initializeDropdownTrees(modal) {
            console.log('Initializing Vendor dropdown trees...');
            console.log('Available vendor data:', _vendorData);
            debugger;
            // Wait for DevExpress components to be fully rendered
            setTimeout(function() {
                try {
                    var primaryResourceDropdownInstance = ej.base.getComponent(modal.find('#Vendor_PrimaryResource')[0], 'dropdowntree');
                    var backupResourceDropdownInstance = ej.base.getComponent(modal.find('#Vendor_BackupResource')[0], 'dropdowntree');
                    
                    console.log('Primary resource dropdown instance:', primaryResourceDropdownInstance);
                    console.log('Backup resource dropdown instance:', backupResourceDropdownInstance);
                    
                    // Get vendor data from hidden field or form data
                    var vendorId = modal.find('input[name="id"]').val();
                    var primaryResourceValue = modal.find('#Vendor_PrimaryResource').attr('data-initial-value');
                    var backupResourceValue = modal.find('#Vendor_BackupResource').attr('data-initial-value');
                    
                    console.log('Edit mode data - VendorId:', vendorId);
                    console.log('Edit mode data - PrimaryResource value:', primaryResourceValue);
                    console.log('Edit mode data - BackupResource value:', backupResourceValue);
                    
                    // Set existing selected primary resources if in edit mode
                    if (vendorId && primaryResourceValue && primaryResourceValue.trim() !== '' && primaryResourceDropdownInstance) {
                        try {
                            var primaryResourceIds = primaryResourceValue.split(',').filter(function(id) { return id.trim() !== ''; });
                            console.log('Vendor - Saved primary resource UserIds:', primaryResourceIds);
                            
                            if (primaryResourceIds.length > 0) {
                                // Use the vendor data to transform UserIds to component IDs
                                var transformedPrimaryIds = [];
                                
                                console.log('Searching for matching items in vendor data...');
                                // Transform UserIds to component IDs (Id format) using _vendorData
                                _vendorData.forEach(function(item) {
                                    console.log('Checking item:', item);
                                    if (item.userId && primaryResourceIds.includes(item.userId.toString())) {
                                        console.log('Found match for UserId:', item.userId, 'Component Id:', item.id);
                                        transformedPrimaryIds.push(item.id);
                                    }
                                });
                                
                                console.log('Transformed primary IDs:', transformedPrimaryIds);
                                
                                if (transformedPrimaryIds.length > 0) {
                                    primaryResourceDropdownInstance.value = transformedPrimaryIds;
                                    primaryResourceDropdownInstance.dataBind();
                                    console.log('Vendor - Primary resources set successfully:', transformedPrimaryIds);
                                } else {
                                    console.log('No transformed IDs found for primary resources');
                                }
                            }
                        } catch (e) {
                            console.log('Error setting selected primary resources:', e);
                        }
                    }
                    
                    // Set existing selected backup resources if in edit mode
                    if (vendorId && backupResourceValue && backupResourceValue.trim() !== '' && backupResourceDropdownInstance) {
                        try {
                            var backupResourceIds = backupResourceValue.split(',').filter(function(id) { return id.trim() !== ''; });
                            console.log('Vendor - Saved backup resource UserIds:', backupResourceIds);
                            
                            if (backupResourceIds.length > 0) {
                                // Use the vendor data to transform UserIds to component IDs
                                var transformedBackupIds = [];
                                
                                console.log('Searching for matching items in vendor data for backup...');
                                // Transform UserIds to component IDs (Id format) using _vendorData
                                _vendorData.forEach(function(item) {
                                    if (item.userId && backupResourceIds.includes(item.userId.toString())) {
                                        console.log('Found match for backup UserId:', item.userId, 'Component Id:', item.id);
                                        transformedBackupIds.push(item.id);
                                    }
                                });
                                
                                console.log('Transformed backup IDs:', transformedBackupIds);
                                
                                if (transformedBackupIds.length > 0) {
                                    backupResourceDropdownInstance.value = transformedBackupIds;
                                    backupResourceDropdownInstance.dataBind();
                                    console.log('Vendor - Backup resources set successfully:', transformedBackupIds);
                                } else {
                                    console.log('No transformed IDs found for backup resources');
                                }
                            }
                        } catch (e) {
                            console.log('Error setting selected backup resources:', e);
                        }
                    }
                    
                } catch (error) {
                    console.log('Error during dropdown initialization:', error);
                    // Retry after another delay if failed
                    setTimeout(function() { initializeDropdownTrees(modal); }, 1000);
                }
            }, 500);
        }

		  

        this.save = function () {
            if (!_$vendorInformationForm.valid()) {
                return;
            }

            var vendor = _$vendorInformationForm.serializeFormToObject();
            
            // Handle PrimaryResource DevExpress dropdown tree
            var primaryResourceElement = document.getElementById('Vendor_PrimaryResource');
            if (primaryResourceElement) {
                var primaryResourceDropdownInstance = ej.base.getComponent(document.getElementById('Vendor_PrimaryResource'), 'dropdowntree');
                if (primaryResourceDropdownInstance && primaryResourceDropdownInstance.value != null) {
                    var selectedPrimaryIds = primaryResourceDropdownInstance.value;
                    var transformedPrimaryValues = selectedPrimaryIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : null;
                    }).filter(function (val) {
                        return val !== null;
                    });
                    vendor.primaryResource = transformedPrimaryValues.join(',');
                } else {
                    vendor.primaryResource = '';
                }
            }
            
            // Handle BackupResource DevExpress dropdown tree
            var backupResourceElement = document.getElementById('Vendor_BackupResource');
            if (backupResourceElement) {
                var backupResourceDropdownInstance = ej.base.getComponent(document.getElementById('Vendor_BackupResource'), 'dropdowntree');
                if (backupResourceDropdownInstance && backupResourceDropdownInstance.value != null) {
                    var selectedBackupIds = backupResourceDropdownInstance.value;
                    var transformedBackupValues = selectedBackupIds.map(function (val) {
                        var parts = val.split('-');
                        return parts.length > 1 ? parts[1] : null;
                    }).filter(function (val) {
                        return val !== null;
                    });
                    vendor.backupResource = transformedBackupValues.join(',');
                } else {
                    vendor.backupResource = '';
                }
            }
			
			 _modalManager.setBusy(true);
			 _vendorsService.createOrEdit(
				vendor
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditVendorModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);