(function ($) {
    app.modals.CreateOrEditBIDepartmentModal = function () {

        var _biDepartmentsService = abp.services.app.biDepartments;

        var _modalManager;
        var _$biDepartmentInformationForm = null;

		        var _BIDepartmentbusinessImpactLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIDepartments/BusinessImpactLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIDepartments/_BIDepartmentBusinessImpactLookupTableModal.js',
            modalClass: 'BusinessImpactLookupTableModal'
        });        var _BIDepartmentorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIDepartments/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIDepartments/_BIDepartmentOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });        var _BIDepartmentuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BIDepartments/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BIDepartments/_BIDepartmentUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;
            modalId = _modalManager.getModalId();
            var modal = _modalManager.getModal();

            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$biDepartmentInformationForm = _modalManager.getModal().find('form[name=BIDepartmentInformationsForm]');
            _$biDepartmentInformationForm.validate();


            $('#' + modalId).on('shown.bs.modal', function () {
                $(document).off('focusin.modal');
            });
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
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var biDepartment = _$biDepartmentInformationForm.serializeFormToObject();

            _BIDepartmentorganizationUnitLookupTableModal.open({ id: biDepartment.organizationUnitId, displayName: biDepartment.organizationUnitDisplayName }, function (data) {
                _$biDepartmentInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$biDepartmentInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$biDepartmentInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$biDepartmentInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var biDepartment = _$biDepartmentInformationForm.serializeFormToObject();

            _BIDepartmentuserLookupTableModal.open({ id: biDepartment.primaryUserId, displayName: biDepartment.userName }, function (data) {
                _$biDepartmentInformationForm.find('input[name=userName]').val(data.displayName); 
                _$biDepartmentInformationForm.find('input[name=primaryUserId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$biDepartmentInformationForm.find('input[name=userName]').val(''); 
                _$biDepartmentInformationForm.find('input[name=primaryUserId]').val(''); 
        });
		
        $('#OpenUser2LookupTableButton').click(function () {

            var biDepartment = _$biDepartmentInformationForm.serializeFormToObject();

            _BIDepartmentuserLookupTableModal.open({ id: biDepartment.secondaryUserId, displayName: biDepartment.userName2 }, function (data) {
                _$biDepartmentInformationForm.find('input[name=userName2]').val(data.displayName); 
                _$biDepartmentInformationForm.find('input[name=secondaryUserId]').val(data.id); 
            });
        });
		
		$('#ClearUserName2Button').click(function () {
                _$biDepartmentInformationForm.find('input[name=userName2]').val(''); 
                _$biDepartmentInformationForm.find('input[name=secondaryUserId]').val(''); 
        });
		


        this.save = function () {
            if (!_$biDepartmentInformationForm.valid()) {
                return;
            }
            if ($('#BIDepartment_BusinessImpactId').prop('required') && $('#BIDepartment_BusinessImpactId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BusinessImpact')));
                return;
            }
            if ($('#BIDepartment_OrganizationUnitId').prop('required') && $('#BIDepartment_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#BIDepartment_PrimaryUserId').prop('required') && $('#BIDepartment_PrimaryUserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#BIDepartment_SecondaryUserId').prop('required') && $('#BIDepartment_SecondaryUserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            

            var biDepartment = _$biDepartmentInformationForm.serializeFormToObject();
            
            var dropDownTreeInstance = ej.base.getComponent(document.getElementById('primaryUserId'), 'dropdowntree');
            if (dropDownTreeInstance.value != null) {
                var selectedItem = dropDownTreeInstance.value[0].split("-");
                biDepartment.primaryUserId = selectedItem[1];//$("#riskOwner"+id).val();
            }
            var dropDownTreeInstance1 = ej.base.getComponent(document.getElementById('secondaryUserId'), 'dropdowntree');
            if (dropDownTreeInstance1.value != null) {
                var selectedItem = dropDownTreeInstance1.value[0].split("-");
                biDepartment.secondaryUserId = selectedItem[1];//$("#riskOwner"+id).val();
            }
			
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