(function ($) {
    app.modals.CreateOrEditInspectionModal = function () {

        var _inspectionsService = abp.services.app.inspections;

        var _modalManager;
        var _$inspectionInformationForm = null;

		        var _InspectionorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Inspections/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Inspections/_InspectionOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$inspectionInformationForm = _modalManager.getModal().find('form[name=InspectionInformationsForm]');
            _$inspectionInformationForm.validate();
        };

		          $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var inspection = _$inspectionInformationForm.serializeFormToObject();

            _InspectionorganizationUnitLookupTableModal.open({ id: inspection.organizationUnitId, displayName: inspection.organizationUnitDisplayName }, function (data) {
                _$inspectionInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$inspectionInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$inspectionInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$inspectionInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		


        this.save = function () {
            if (!_$inspectionInformationForm.valid()) {
                return;
            }
            if ($('#Inspection_OrganizationUnitId').prop('required') && $('#Inspection_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }

            

            var inspection = _$inspectionInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _inspectionsService.createOrEdit(
				inspection
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInspectionModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);