ï»¿(function () {
    $(function () {
        var _meetingAttendeesService = abp.services.app.meetingAttendees;

        var _$meetingAttendeeInformationForm = $('form[name=MeetingAttendeeInformationsForm]');
        _$meetingAttendeeInformationForm.validate();

		        var _MeetingAttendeemanagementReviewLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/MeetingAttendees/ManagementReviewLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/MeetingAttendees/_MeetingAttendeeManagementReviewLookupTableModal.js',
            modalClass: 'ManagementReviewLookupTableModal'
        });        var _MeetingAttendeeuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/MeetingAttendees/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/MeetingAttendees/_MeetingAttendeeUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenManagementReviewLookupTableButton').click(function () {

            var meetingAttendee = _$meetingAttendeeInformationForm.serializeFormToObject();

            _MeetingAttendeemanagementReviewLookupTableModal.open({ id: meetingAttendee.managementReviewId, displayName: meetingAttendee.managementReviewMeetingLocation }, function (data) {
                _$meetingAttendeeInformationForm.find('input[name=managementReviewMeetingLocation]').val(data.displayName); 
                _$meetingAttendeeInformationForm.find('input[name=managementReviewId]').val(data.id); 
            });
        });
		
		$('#ClearManagementReviewMeetingLocationButton').click(function () {
                _$meetingAttendeeInformationForm.find('input[name=managementReviewMeetingLocation]').val(''); 
                _$meetingAttendeeInformationForm.find('input[name=managementReviewId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var meetingAttendee = _$meetingAttendeeInformationForm.serializeFormToObject();

            _MeetingAttendeeuserLookupTableModal.open({ id: meetingAttendee.userId, displayName: meetingAttendee.userName }, function (data) {
                _$meetingAttendeeInformationForm.find('input[name=userName]').val(data.displayName); 
                _$meetingAttendeeInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$meetingAttendeeInformationForm.find('input[name=userName]').val(''); 
                _$meetingAttendeeInformationForm.find('input[name=userId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$meetingAttendeeInformationForm.valid()) {
                return;
            }
            if ($('#MeetingAttendee_ManagementReviewId').prop('required') && $('#MeetingAttendee_ManagementReviewId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ManagementReview')));
                return;
            }
            if ($('#MeetingAttendee_UserId').prop('required') && $('#MeetingAttendee_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var meetingAttendee = _$meetingAttendeeInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _meetingAttendeesService.createOrEdit(
				meetingAttendee
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditMeetingAttendeeModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$meetingAttendeeInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/MeetingAttendees";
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