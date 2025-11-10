ï»¿(function () {
    $(function () {
        var _ermAssessmentsService = abp.services.app.ermAssessments;

        var _$ermAssessmentInformationForm = $('form[name=ERMAssessmentInformationsForm]');
        _$ermAssessmentInformationForm.validate();

		        var _ERMAssessmentorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ERMAssessments/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ERMAssessments/_ERMAssessmentOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
   		
        

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var ermAssessment = _$ermAssessmentInformationForm.serializeFormToObject();

            _ERMAssessmentorganizationUnitLookupTableModal.open({ id: ermAssessment.organizationUnitId, displayName: ermAssessment.organizationUnitDisplayName }, function (data) {
                _$ermAssessmentInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$ermAssessmentInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$ermAssessmentInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$ermAssessmentInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$ermAssessmentInformationForm.valid()) {
                return;
            }
            if ($('#ERMAssessment_OrganizationUnitId').prop('required') && $('#ERMAssessment_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }

            

            var ermAssessment = _$ermAssessmentInformationForm.serializeFormToObject();
            
			
			
			 abp.ui.setBusy();
			 _ermAssessmentsService.createOrEdit(
				ermAssessment
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditERMAssessmentModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$ermAssessmentInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ERMAssessments";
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