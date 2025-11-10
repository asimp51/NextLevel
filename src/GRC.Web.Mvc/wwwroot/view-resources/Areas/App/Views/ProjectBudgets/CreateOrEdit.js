ï»¿(function () {
    $(function () {
        var _projectBudgetsService = abp.services.app.projectBudgets;

        var _$projectBudgetInformationForm = $('form[name=ProjectBudgetInformationsForm]');
        _$projectBudgetInformationForm.validate();

		        var _ProjectBudgetimprovementProjectLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectBudgets/ImprovementProjectLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectBudgets/_ProjectBudgetImprovementProjectLookupTableModal.js',
            modalClass: 'ImprovementProjectLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenImprovementProjectLookupTableButton').click(function () {

            var projectBudget = _$projectBudgetInformationForm.serializeFormToObject();

            _ProjectBudgetimprovementProjectLookupTableModal.open({ id: projectBudget.improvementProjectId, displayName: projectBudget.improvementProjectTitle }, function (data) {
                _$projectBudgetInformationForm.find('input[name=improvementProjectTitle]').val(data.displayName); 
                _$projectBudgetInformationForm.find('input[name=improvementProjectId]').val(data.id); 
            });
        });
		
		$('#ClearImprovementProjectTitleButton').click(function () {
                _$projectBudgetInformationForm.find('input[name=improvementProjectTitle]').val(''); 
                _$projectBudgetInformationForm.find('input[name=improvementProjectId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$projectBudgetInformationForm.valid()) {
                return;
            }
            if ($('#ProjectBudget_ImprovementProjectId').prop('required') && $('#ProjectBudget_ImprovementProjectId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ImprovementProject')));
                return;
            }

            var projectBudget = _$projectBudgetInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _projectBudgetsService.createOrEdit(
				projectBudget
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditProjectBudgetModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$projectBudgetInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ProjectBudgets";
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