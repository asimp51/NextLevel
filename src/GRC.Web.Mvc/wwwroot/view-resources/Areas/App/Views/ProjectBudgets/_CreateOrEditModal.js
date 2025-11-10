ï»¿(function ($) {
    app.modals.CreateOrEditProjectBudgetModal = function () {

        var _projectBudgetsService = abp.services.app.projectBudgets;

        var _modalManager;
        var _$projectBudgetInformationForm = null;

		        var _ProjectBudgetimprovementProjectLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ProjectBudgets/ImprovementProjectLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectBudgets/_ProjectBudgetImprovementProjectLookupTableModal.js',
            modalClass: 'ImprovementProjectLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$projectBudgetInformationForm = _modalManager.getModal().find('form[name=ProjectBudgetInformationsForm]');
            _$projectBudgetInformationForm.validate();
        };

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
		


        this.save = function () {
            if (!_$projectBudgetInformationForm.valid()) {
                return;
            }
            if ($('#ProjectBudget_ImprovementProjectId').prop('required') && $('#ProjectBudget_ImprovementProjectId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ImprovementProject')));
                return;
            }

            var projectBudget = _$projectBudgetInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _projectBudgetsService.createOrEdit(
				projectBudget
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditProjectBudgetModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);