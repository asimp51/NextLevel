(function () {
    $(function () {
        var _improvementProjectsService = abp.services.app.improvementProjects;

        var _$improvementProjectInformationForm = $('form[name=ImprovementProjectInformationsForm]');
        _$improvementProjectInformationForm.validate();

		        var _ImprovementProjecttblTeamLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ImprovementProjects/TblTeamLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ImprovementProjects/_ImprovementProjectTblTeamLookupTableModal.js',
            modalClass: 'TblTeamLookupTableModal'
        });        var _ImprovementProjectuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ImprovementProjects/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ImprovementProjects/_ImprovementProjectUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _ImprovementProjectorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ImprovementProjects/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ImprovementProjects/_ImprovementProjectOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenTblTeamLookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjecttblTeamLookupTableModal.open({ id: improvementProject.teamId, displayName: improvementProject.tblTeamTeamName }, function (data) {
                _$improvementProjectInformationForm.find('input[name=tblTeamTeamName]').val(data.displayName); 
                _$improvementProjectInformationForm.find('input[name=teamId]').val(data.id); 
            });
        });
		
		$('#ClearTblTeamTeamNameButton').click(function () {
                _$improvementProjectInformationForm.find('input[name=tblTeamTeamName]').val(''); 
                _$improvementProjectInformationForm.find('input[name=teamId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjectuserLookupTableModal.open({ id: improvementProject.projectManagerId, displayName: improvementProject.userName }, function (data) {
                _$improvementProjectInformationForm.find('input[name=userName]').val(data.displayName); 
                _$improvementProjectInformationForm.find('input[name=projectManagerId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$improvementProjectInformationForm.find('input[name=userName]').val(''); 
                _$improvementProjectInformationForm.find('input[name=projectManagerId]').val(''); 
        });
		
        $('#OpenUser2LookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjectuserLookupTableModal.open({ id: improvementProject.projectApproverId, displayName: improvementProject.userName2 }, function (data) {
                _$improvementProjectInformationForm.find('input[name=userName2]').val(data.displayName); 
                _$improvementProjectInformationForm.find('input[name=projectApproverId]').val(data.id); 
            });
        });
		
		$('#ClearUserName2Button').click(function () {
                _$improvementProjectInformationForm.find('input[name=userName2]').val(''); 
                _$improvementProjectInformationForm.find('input[name=projectApproverId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjectorganizationUnitLookupTableModal.open({ id: improvementProject.departmentId, displayName: improvementProject.organizationUnitDisplayName }, function (data) {
                _$improvementProjectInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$improvementProjectInformationForm.find('input[name=departmentId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$improvementProjectInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$improvementProjectInformationForm.find('input[name=departmentId]').val(''); 
        });
		
        $('#OpenUser3LookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjectuserLookupTableModal.open({ id: improvementProject.responsibilityId, displayName: improvementProject.userName3 }, function (data) {
                _$improvementProjectInformationForm.find('input[name=userName3]').val(data.displayName); 
                _$improvementProjectInformationForm.find('input[name=responsibilityId]').val(data.id); 
            });
        });
		
		$('#ClearUserName3Button').click(function () {
                _$improvementProjectInformationForm.find('input[name=userName3]').val(''); 
                _$improvementProjectInformationForm.find('input[name=responsibilityId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$improvementProjectInformationForm.valid()) {
                return;
            }
            if ($('#ImprovementProject_TeamId').prop('required') && $('#ImprovementProject_TeamId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblTeam')));
                return;
            }
            if ($('#ImprovementProject_ProjectManagerId').prop('required') && $('#ImprovementProject_ProjectManagerId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#ImprovementProject_ProjectApproverId').prop('required') && $('#ImprovementProject_ProjectApproverId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#ImprovementProject_DepartmentId').prop('required') && $('#ImprovementProject_DepartmentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#ImprovementProject_ResponsibilityId').prop('required') && $('#ImprovementProject_ResponsibilityId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _improvementProjectsService.createOrEdit(
				improvementProject
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditImprovementProjectModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$improvementProjectInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ImprovementProjects";
            });
        });
        
        $('#saveAndNewBtn').click(function(){
            save(function(){
                if (!$('input[name=id]').val()) {//if it is create page
                   clearForm();
                }
            });
        });
    });
})();