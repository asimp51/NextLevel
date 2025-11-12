ï»¿(function () {
    $(function () {
        var _incidentCommentsService = abp.services.app.incidentComments;

        var _$incidentCommentInformationForm = $('form[name=IncidentCommentInformationsForm]');
        _$incidentCommentInformationForm.validate();

		        var _IncidentCommentincidentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentComments/IncidentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentComments/_IncidentCommentIncidentLookupTableModal.js',
            modalClass: 'IncidentLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenIncidentLookupTableButton').click(function () {

            var incidentComment = _$incidentCommentInformationForm.serializeFormToObject();

            _IncidentCommentincidentLookupTableModal.open({ id: incidentComment.incidentId, displayName: incidentComment.incidentIncidentName }, function (data) {
                _$incidentCommentInformationForm.find('input[name=incidentIncidentName]').val(data.displayName); 
                _$incidentCommentInformationForm.find('input[name=incidentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentIncidentNameButton').click(function () {
                _$incidentCommentInformationForm.find('input[name=incidentIncidentName]').val(''); 
                _$incidentCommentInformationForm.find('input[name=incidentId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentCommentInformationForm.valid()) {
                return;
            }
            if ($('#IncidentComment_IncidentId').prop('required') && $('#IncidentComment_IncidentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Incident')));
                return;
            }

            var incidentComment = _$incidentCommentInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentCommentsService.createOrEdit(
				incidentComment
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentCommentModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentCommentInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentComments";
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