ï»¿(function () {
    $(function () {
        var _externalIssuesService = abp.services.app.externalIssues;

        var _$externalIssueInformationForm = $('form[name=ExternalIssueInformationsForm]');
        _$externalIssueInformationForm.validate();

		        var _ExternalIssueissueCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ExternalIssues/IssueCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ExternalIssues/_ExternalIssueIssueCategoryLookupTableModal.js',
            modalClass: 'IssueCategoryLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenIssueCategoryLookupTableButton').click(function () {

            var externalIssue = _$externalIssueInformationForm.serializeFormToObject();

            _ExternalIssueissueCategoryLookupTableModal.open({ id: externalIssue.issueCategoryId, displayName: externalIssue.issueCategoryIssueCategoryName }, function (data) {
                _$externalIssueInformationForm.find('input[name=issueCategoryIssueCategoryName]').val(data.displayName); 
                _$externalIssueInformationForm.find('input[name=issueCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearIssueCategoryIssueCategoryNameButton').click(function () {
                _$externalIssueInformationForm.find('input[name=issueCategoryIssueCategoryName]').val(''); 
                _$externalIssueInformationForm.find('input[name=issueCategoryId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$externalIssueInformationForm.valid()) {
                return;
            }
            if ($('#ExternalIssue_IssueCategoryId').prop('required') && $('#ExternalIssue_IssueCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IssueCategory')));
                return;
            }

            var externalIssue = _$externalIssueInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _externalIssuesService.createOrEdit(
				externalIssue
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditExternalIssueModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$externalIssueInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ExternalIssues";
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