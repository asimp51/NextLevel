ï»¿(function () {
    $(function () {
        var _documentActivitiesService = abp.services.app.documentActivities;

        var _$documentActivityInformationForm = $('form[name=DocumentActivityInformationsForm]');
        _$documentActivityInformationForm.validate();

		        var _DocumentActivitydocumentProcessLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentActivities/DocumentProcessLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentActivities/_DocumentActivityDocumentProcessLookupTableModal.js',
            modalClass: 'DocumentProcessLookupTableModal'
        });        var _DocumentActivityltDesignationLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DocumentActivities/LTDesignationLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DocumentActivities/_DocumentActivityLTDesignationLookupTableModal.js',
            modalClass: 'LTDesignationLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenDocumentProcessLookupTableButton').click(function () {

            var documentActivity = _$documentActivityInformationForm.serializeFormToObject();

            _DocumentActivitydocumentProcessLookupTableModal.open({ id: documentActivity.documentProcessId, displayName: documentActivity.documentProcessProcessName }, function (data) {
                _$documentActivityInformationForm.find('input[name=documentProcessProcessName]').val(data.displayName); 
                _$documentActivityInformationForm.find('input[name=documentProcessId]').val(data.id); 
            });
        });
		
		$('#ClearDocumentProcessProcessNameButton').click(function () {
                _$documentActivityInformationForm.find('input[name=documentProcessProcessName]').val(''); 
                _$documentActivityInformationForm.find('input[name=documentProcessId]').val(''); 
        });
		
        $('#OpenLTDesignationLookupTableButton').click(function () {

            var documentActivity = _$documentActivityInformationForm.serializeFormToObject();

            _DocumentActivityltDesignationLookupTableModal.open({ id: documentActivity.designationId, displayName: documentActivity.ltDesignationDesignationTitle }, function (data) {
                _$documentActivityInformationForm.find('input[name=ltDesignationDesignationTitle]').val(data.displayName); 
                _$documentActivityInformationForm.find('input[name=designationId]').val(data.id); 
            });
        });
		
		$('#ClearLTDesignationDesignationTitleButton').click(function () {
                _$documentActivityInformationForm.find('input[name=ltDesignationDesignationTitle]').val(''); 
                _$documentActivityInformationForm.find('input[name=designationId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$documentActivityInformationForm.valid()) {
                return;
            }
            if ($('#DocumentActivity_DocumentProcessId').prop('required') && $('#DocumentActivity_DocumentProcessId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('DocumentProcess')));
                return;
            }
            if ($('#DocumentActivity_DesignationId').prop('required') && $('#DocumentActivity_DesignationId').val() == '') {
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