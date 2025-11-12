ï»¿(function () {
    $(function () {
        var _projectGoalsService = abp.services.app.projectGoals;

        var _$projectGoalInformationForm = $('form[name=ProjectGoalInformationsForm]');
        _$projectGoalInformationForm.validate();

		        var _ProjectGoalimprovementProjectLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectGoals/ImprovementProjectLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectGoals/_ProjectGoalImprovementProjectLookupTableModal.js',
            modalClass: 'ImprovementProjectLookupTableModal'
        });        var _ProjectGoalgoalLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectGoals/GoalLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectGoals/_ProjectGoalGoalLookupTableModal.js',
            modalClass: 'GoalLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenImprovementProjectLookupTableButton').click(function () {

            var projectGoal = _$projectGoalInformationForm.serializeFormToObject();

            _ProjectGoalimprovementProjectLookupTableModal.open({ id: projectGoal.improvementProjectId, displayName: projectGoal.improvementProjectTitle }, function (data) {
                _$projectGoalInformationForm.find('input[name=improvementProjectTitle]').val(data.displayName); 
                _$projectGoalInformationForm.find('input[name=improvementProjectId]').val(data.id); 
            });
        });
		
		$('#ClearImprovementProjectTitleButton').click(function () {
                _$projectGoalInformationForm.find('input[name=improvementProjectTitle]').val(''); 
                _$projectGoalInformationForm.find('input[name=improvementProjectId]').val(''); 
        });
		
        $('#OpenGoalLookupTableButton').click(function () {

            var projectGoal = _$projectGoalInformationForm.serializeFormToObject();

            _ProjectGoalgoalLookupTableModal.open({ id: projectGoal.goalId, displayName: projectGoal.goalName }, function (data) {
                _$projectGoalInformationForm.find('input[name=goalName]').val(data.displayName); 
                _$projectGoalInformationForm.find('input[name=goalId]').val(data.id); 
            });
        });
		
		$('#ClearGoalNameButton').click(function () {
                _$projectGoalInformationForm.find('input[name=goalName]').val(''); 
                _$projectGoalInformationForm.find('input[name=goalId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$projectGoalInformationForm.valid()) {
                return;
            }
            if ($('#ProjectGoal_ImprovementProjectId').prop('required') && $('#ProjectGoal_ImprovementProjectId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ImprovementProject')));
                return;
            }
            if ($('#ProjectGoal_GoalId').prop('required') && $('#ProjectGoal_GoalId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Goal')));
                return;
            }

            var projectGoal = _$projectGoalInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _projectGoalsService.createOrEdit(
				projectGoal
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditProjectGoalModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$projectGoalInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ProjectGoals";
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