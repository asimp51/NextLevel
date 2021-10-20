(function () {
    $(function () {
        var _documentActivitiesService = abp.services.app.documentActivities;

        var _$documentActivityInformationForm = $('form[name=DocumentActivityInformationsForm]');
        _$documentActivityInformationForm.validate();

		        var _DocumentActivityltDesignationLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentActivities/LTDesignationLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentActivities/_DocumentActivityLTDesignationLookupTableModal.js',
            modalClass: 'LTDesignationLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenLTDesignationLookupTableButton').click(function () {

            var documentActivity = _$documentActivityInformationForm.serializeFormToObject();

            _DocumentActivityltDesignationLookupTableModal.open({ id: documentActivity.ltDesignationId, displayName: documentActivity.ltDesignationDesignationTitle }, function (data) {
                _$documentActivityInformationForm.find('input[name=ltDesignationDesignationTitle]').val(data.displayName); 
                _$documentActivityInformationForm.find('input[name=ltDesignationId]').val(data.id); 
            });
        });
		
		$('#ClearLTDesignationDesignationTitleButton').click(function () {
                _$documentActivityInformationForm.find('input[name=ltDesignationDesignationTitle]').val(''); 
                _$documentActivityInformationForm.find('input[name=ltDesignationId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$documentActivityInformationForm.valid()) {
                return;
            }
            if ($('#DocumentActivity_LTDesignationId').prop('required') && $('#DocumentActivity_LTDesignationId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('LTDesignation')));
                return;
            }

            var documentActivity = _$documentActivityInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _documentActivitiesService.createOrEdit(
				documentActivity
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditDocumentActivityModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$documentActivityInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/DocumentActivities";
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