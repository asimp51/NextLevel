ï»¿(function () {
    $(function () {
        var _projectAssigneesService = abp.services.app.projectAssignees;

        var _$projectAssigneeInformationForm = $('form[name=ProjectAssigneeInformationsForm]');
        _$projectAssigneeInformationForm.validate();

		        var _ProjectAssigneeprojectLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectAssignees/ProjectLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectAssignees/_ProjectAssigneeProjectLookupTableModal.js',
            modalClass: 'ProjectLookupTableModal'
        });        var _ProjectAssigneeuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectAssignees/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectAssignees/_ProjectAssigneeUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenProjectLookupTableButton').click(function () {

            var projectAssignee = _$projectAssigneeInformationForm.serializeFormToObject();

            _ProjectAssigneeprojectLookupTableModal.open({ id: projectAssignee.projectId, displayName: projectAssignee.projectName }, function (data) {
                _$projectAssigneeInformationForm.find('input[name=projectName]').val(data.displayName); 
                _$projectAssigneeInformationForm.find('input[name=projectId]').val(data.id); 
            });
        });
		
		$('#ClearProjectNameButton').click(function () {
                _$projectAssigneeInformationForm.find('input[name=projectName]').val(''); 
                _$projectAssigneeInformationForm.find('input[name=projectId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var projectAssignee = _$projectAssigneeInformationForm.serializeFormToObject();

            _ProjectAssigneeuserLookupTableModal.open({ id: projectAssignee.userId, displayName: projectAssignee.userName }, function (data) {
                _$projectAssigneeInformationForm.find('input[name=userName]').val(data.displayName); 
                _$projectAssigneeInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$projectAssigneeInformationForm.find('input[name=userName]').val(''); 
                _$projectAssigneeInformationForm.find('input[name=userId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$projectAssigneeInformationForm.valid()) {
                return;
            }
            if ($('#ProjectAssignee_ProjectId').prop('required') && $('#ProjectAssignee_ProjectId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Project')));
                return;
            }
            if ($('#ProjectAssignee_UserId').prop('required') && $('#ProjectAssignee_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var projectAssignee = _$projectAssigneeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _projectAssigneesService.createOrEdit(
				projectAssignee
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditProjectAssigneeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$projectAssigneeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ProjectAssignees";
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