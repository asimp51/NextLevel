ï»¿(function ($) {
    app.modals.CreateOrEditInternalIssueModal = function () {

        var _internalIssuesService = abp.services.app.internalIssues;

        var _modalManager;
        var _$internalIssueInformationForm = null;

		        var _InternalIssueissueCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalIssues/IssueCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalIssues/_InternalIssueIssueCategoryLookupTableModal.js',
            modalClass: 'IssueCategoryLookupTableModal'
        });

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$internalIssueInformationForm = _modalManager.getModal().find('form[name=InternalIssueInformationsForm]');
            _$internalIssueInformationForm.validate();
        };

		          $('#OpenIssueCategoryLookupTableButton').click(function () {

            var internalIssue = _$internalIssueInformationForm.serializeFormToObject();

            _InternalIssueissueCategoryLookupTableModal.open({ id: internalIssue.issueCategoryId, displayName: internalIssue.issueCategoryIssueCategoryName }, function (data) {
                _$internalIssueInformationForm.find('input[name=issueCategoryIssueCategoryName]').val(data.displayName); 
                _$internalIssueInformationForm.find('input[name=issueCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearIssueCategoryIssueCategoryNameButton').click(function () {
                _$internalIssueInformationForm.find('input[name=issueCategoryIssueCategoryName]').val(''); 
                _$internalIssueInformationForm.find('input[name=issueCategoryId]').val(''); 
        });
		


        this.save = function () {
            if (!_$internalIssueInformationForm.valid()) {
                return;
            }
            if ($('#InternalIssue_IssueCategoryId').prop('required') && $('#InternalIssue_IssueCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IssueCategory')));
                return;
            }

            var internalIssue = _$internalIssueInformationForm.serializeFormToObject();
			
			 _modalManager.setBusy(true);
			 _internalIssuesService.createOrEdit(
				internalIssue
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditInternalIssueModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
    };
})(jQuery);