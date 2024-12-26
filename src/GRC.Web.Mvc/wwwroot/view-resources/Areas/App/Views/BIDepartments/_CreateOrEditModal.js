(function ($) {
    app.modals.CreateOrEditBIDepartmentModal = function () {

        var _biDepartmentsService = abp.services.app.biDepartments;

        var _modalManager;
        var _$biDepartmentInformationForm = null;

		        var _BIDepartmentbusinessImpactLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIDepartments/BusinessImpactLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIDepartments/_BIDepartmentBusinessImpactLookupTableModal.js',
            modalClass: 'BusinessImpactLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$biDepartmentInformationForm = _modalManager.getModal().find('form[name=BIDepartmentInformationsForm]');
            _$biDepartmentInformationForm.validate();
        };

		          $('#OpenBusinessImpactLookupTableButton').click(function () {

            var biDepartment = _$biDepartmentInformationForm.serializeFormToObject();

            _BIDepartmentbusinessImpactLookupTableModal.open({ id: biDepartment.businessImpactId, displayName: biDepartment.businessImpactTitle }, function (data) {
                _$biDepartmentInformationForm.find('input[name=businessImpactTitle]').val(data.displayName); 
                _$biDepartmentInformationForm.find('input[name=businessImpactId]').val(data.id); 
            });
        });
		
		$('#ClearBusinessImpactTitleButton').click(function () {
                _$biDepartmentInformationForm.find('input[name=businessImpactTitle]').val(''); 
                _$biDepartmentInformationForm.find('input[name=businessImpactId]').val(''); 
        });
		


        this.save = function () {
            if (!_$biDepartmentInformationForm.valid()) {
                return;
            }
            if ($('#BIDepartment_BusinessImpactId').prop('required') && $('#BIDepartment_BusinessImpactId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BusinessImpact')));
                return;
            }

            

            var biDepartment = _$biDepartmentInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _biDepartmentsService.createOrEdit(
				biDepartment
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBIDepartmentModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);