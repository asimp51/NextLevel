ï»¿(function ($) {
    app.modals.CreateOrEditInternalAuditActivityDepartmentModal = function () {

        var _internalAuditActivityDepartmentsService = abp.services.app.internalAuditActivityDepartments;

        var _modalManager;
        var _$internalAuditActivityDepartmentInformationForm = null;

		        var _InternalAuditActivityDepartmentorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditActivityDepartments/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalAuditActivityDepartments/_InternalAuditActivityDepartmentOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });        var _InternalAuditActivityDepartmentinternalAuditActivityLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditActivityDepartments/InternalAuditActivityLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalAuditActivityDepartments/_InternalAuditActivityDepartmentInternalAuditActivityLookupTableModal.js',
            modalClass: 'InternalAuditActivityLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$internalAuditActivityDepartmentInformationForm = _modalManager.getModal().find('form[name=InternalAuditActivityDepartmentInformationsForm]');
            _$internalAuditActivityDepartmentInformationForm.validate();
        };

		          $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var internalAuditActivityDepartment = _$internalAuditActivityDepartmentInformationForm.serializeFormToObject();

            _InternalAuditActivityDepartmentorganizationUnitLookupTableModal.open({ id: internalAuditActivityDepartment.organizationUnitId, displayName: internalAuditActivityDepartment.organizationUnitDisplayName }, function (data) {
                _$internalAuditActivityDepartmentInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$internalAuditActivityDepartmentInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$internalAuditActivityDepartmentInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$internalAuditActivityDepartmentInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		
        $('#OpenInternalAuditActivityLookupTableButton').click(function () {

            var internalAuditActivityDepartment = _$internalAuditActivityDepartmentInformationForm.serializeFormToObject();

            _InternalAuditActivityDepartmentinternalAuditActivityLookupTableModal.open({ id: internalAuditActivityDepartment.internalAuditActivityId, displayName: internalAuditActivityDepartment.internalAuditActivityDescription }, function (data) {
                _$internalAuditActivityDepartmentInformationForm.find('input[name=internalAuditActivityDescription]').val(data.displayName); 
                _$internalAuditActivityDepartmentInformationForm.find('input[name=internalAuditActivityId]').val(data.id); 
            });
        });
		
		$('#ClearInternalAuditActivityDescriptionButton').click(function () {
                _$internalAuditActivityDepartmentInformationForm.find('input[name=internalAuditActivityDescription]').val(''); 
                _$internalAuditActivityDepartmentInformationForm.find('input[name=internalAuditActivityId]').val(''); 
        });
		


        this.save = function () {
            if (!_$internalAuditActivityDepartmentInformationForm.valid()) {
                return;
            }
            if ($('#InternalAuditActivityDepartment_OrganizationUnitId').prop('required') && $('#InternalAuditActivityDepartment_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#InternalAuditActivityDepartment_InternalAuditActivityId').prop('required') && $('#InternalAuditActivityDepartment_InternalAuditActivityId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('InternalAuditActivity')));
                return;
            }

            

            var internalAuditActivityDepartment = _$internalAuditActivityDepartmentInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _internalAuditActivityDepartmentsService.createOrEdit(
				internalAuditActivityDepartment
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInternalAuditActivityDepartmentModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);