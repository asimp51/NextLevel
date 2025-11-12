ï»¿(function () {
    $(function () {
        var _internalIssuesService = abp.services.app.internalIssues;

        var _$internalIssueInformationForm = $('form[name=InternalIssueInformationsForm]');
        _$internalIssueInformationForm.validate();

		        var _InternalIssueissueCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalIssues/IssueCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/InternalIssues/_InternalIssueIssueCategoryLookupTableModal.js',
            modalClass: 'IssueCategoryLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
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
		


        function save(successCallback) {
            if (!_$internalIssueInformationForm.valid()) {
                return;
            }
            if ($('#InternalIssue_IssueCategoryId').prop('required') && $('#InternalIssue_IssueCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IssueCategory')));
                return;
            }

            var internalIssue = _$internalIssueInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _internalIssuesService.createOrEdit(
				internalIssue
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditInternalIssueModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$internalIssueInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/InternalIssues";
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