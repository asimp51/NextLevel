ï»¿(function ($) {
    app.modals.CreateOrEditSkillSetRoleModal = function () {

        var _skillSetRolesService = abp.services.app.skillSetRoles;

        var _modalManager;
        var _$skillSetRoleInformationForm = null;

		        var _SkillSetRoleskillSetLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSetRoles/SkillSetLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetRoles/_SkillSetRoleSkillSetLookupTableModal.js',
            modalClass: 'SkillSetLookupTableModal'
        });        var _SkillSetRoleroleLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSetRoles/RoleLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetRoles/_SkillSetRoleRoleLookupTableModal.js',
            modalClass: 'RoleLookupTableModal'
        });        var _SkillSetRoleltDesignationLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSetRoles/LTDesignationLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetRoles/_SkillSetRoleLTDesignationLookupTableModal.js',
            modalClass: 'LTDesignationLookupTableModal'
        });        var _SkillSetRoleuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSetRoles/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetRoles/_SkillSetRoleUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$skillSetRoleInformationForm = _modalManager.getModal().find('form[name=SkillSetRoleInformationsForm]');
            _$skillSetRoleInformationForm.validate();
        };

		          $('#OpenSkillSetLookupTableButton').click(function () {

            var skillSetRole = _$skillSetRoleInformationForm.serializeFormToObject();

            _SkillSetRoleskillSetLookupTableModal.open({ id: skillSetRole.skillSetId, displayName: skillSetRole.skillSetTitle }, function (data) {
                _$skillSetRoleInformationForm.find('input[name=skillSetTitle]').val(data.displayName); 
                _$skillSetRoleInformationForm.find('input[name=skillSetId]').val(data.id); 
            });
        });
		
		$('#ClearSkillSetTitleButton').click(function () {
                _$skillSetRoleInformationForm.find('input[name=skillSetTitle]').val(''); 
                _$skillSetRoleInformationForm.find('input[name=skillSetId]').val(''); 
        });
		
        $('#OpenRoleLookupTableButton').click(function () {

            var skillSetRole = _$skillSetRoleInformationForm.serializeFormToObject();

            _SkillSetRoleroleLookupTableModal.open({ id: skillSetRole.roleId, displayName: skillSetRole.roleName }, function (data) {
                _$skillSetRoleInformationForm.find('input[name=roleName]').val(data.displayName); 
                _$skillSetRoleInformationForm.find('input[name=roleId]').val(data.id); 
            });
        });
		
		$('#ClearRoleNameButton').click(function () {
                _$skillSetRoleInformationForm.find('input[name=roleName]').val(''); 
                _$skillSetRoleInformationForm.find('input[name=roleId]').val(''); 
        });
		
        $('#OpenLTDesignationLookupTableButton').click(function () {

            var skillSetRole = _$skillSetRoleInformationForm.serializeFormToObject();

            _SkillSetRoleltDesignationLookupTableModal.open({ id: skillSetRole.ltDesignationId, displayName: skillSetRole.ltDesignationDesignationTitle }, function (data) {
                _$skillSetRoleInformationForm.find('input[name=ltDesignationDesignationTitle]').val(data.displayName); 
                _$skillSetRoleInformationForm.find('input[name=ltDesignationId]').val(data.id); 
            });
        });
		
		$('#ClearLTDesignationDesignationTitleButton').click(function () {
                _$skillSetRoleInformationForm.find('input[name=ltDesignationDesignationTitle]').val(''); 
                _$skillSetRoleInformationForm.find('input[name=ltDesignationId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var skillSetRole = _$skillSetRoleInformationForm.serializeFormToObject();

            _SkillSetRoleuserLookupTableModal.open({ id: skillSetRole.userId, displayName: skillSetRole.userName }, function (data) {
                _$skillSetRoleInformationForm.find('input[name=userName]').val(data.displayName); 
                _$skillSetRoleInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$skillSetRoleInformationForm.find('input[name=userName]').val(''); 
                _$skillSetRoleInformationForm.find('input[name=userId]').val(''); 
        });
		


        this.save = function () {
            if (!_$skillSetRoleInformationForm.valid()) {
                return;
            }
            if ($('#SkillSetRole_SkillSetId').prop('required') && $('#SkillSetRole_SkillSetId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SkillSet')));
                return;
            }
            if ($('#SkillSetRole_RoleId').prop('required') && $('#SkillSetRole_RoleId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Role')));
                return;
            }
            if ($('#SkillSetRole_LTDesignationId').prop('required') && $('#SkillSetRole_LTDesignationId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('LTDesignation')));
                return;
            }
            if ($('#SkillSetRole_UserId').prop('required') && $('#SkillSetRole_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            

            var skillSetRole = _$skillSetRoleInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _skillSetRolesService.createOrEdit(
				skillSetRole
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSkillSetRoleModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);