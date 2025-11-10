ï»¿(function () {
    $(function () {
        var _objectiveResponsibilitiesService = abp.services.app.objectiveResponsibilities;

        var _$objectiveResponsibilityInformationForm = $('form[name=ObjectiveResponsibilityInformationsForm]');
        _$objectiveResponsibilityInformationForm.validate();

		        var _ObjectiveResponsibilityobjectiveLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ObjectiveResponsibilities/ObjectiveLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ObjectiveResponsibilities/_ObjectiveResponsibilityObjectiveLookupTableModal.js',
            modalClass: 'ObjectiveLookupTableModal'
        });        var _ObjectiveResponsibilityuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ObjectiveResponsibilities/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ObjectiveResponsibilities/_ObjectiveResponsibilityUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenObjectiveLookupTableButton').click(function () {

            var objectiveResponsibility = _$objectiveResponsibilityInformationForm.serializeFormToObject();

            _ObjectiveResponsibilityobjectiveLookupTableModal.open({ id: objectiveResponsibility.objectiveId, displayName: objectiveResponsibility.objectiveDescription }, function (data) {
                _$objectiveResponsibilityInformationForm.find('input[name=objectiveDescription]').val(data.displayName); 
                _$objectiveResponsibilityInformationForm.find('input[name=objectiveId]').val(data.id); 
            });
        });
		
		$('#ClearObjectiveDescriptionButton').click(function () {
                _$objectiveResponsibilityInformationForm.find('input[name=objectiveDescription]').val(''); 
                _$objectiveResponsibilityInformationForm.find('input[name=objectiveId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var objectiveResponsibility = _$objectiveResponsibilityInformationForm.serializeFormToObject();

            _ObjectiveResponsibilityuserLookupTableModal.open({ id: objectiveResponsibility.userId, displayName: objectiveResponsibility.userName }, function (data) {
                _$objectiveResponsibilityInformationForm.find('input[name=userName]').val(data.displayName); 
                _$objectiveResponsibilityInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$objectiveResponsibilityInformationForm.find('input[name=userName]').val(''); 
                _$objectiveResponsibilityInformationForm.find('input[name=userId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$objectiveResponsibilityInformationForm.valid()) {
                return;
            }
            if ($('#ObjectiveResponsibility_ObjectiveId').prop('required') && $('#ObjectiveResponsibility_ObjectiveId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Objective')));
                return;
            }
            if ($('#ObjectiveResponsibility_UserId').prop('required') && $('#ObjectiveResponsibility_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }

            var objectiveResponsibility = _$objectiveResponsibilityInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _objectiveResponsibilitiesService.createOrEdit(
				objectiveResponsibility
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditObjectiveResponsibilityModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$objectiveResponsibilityInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/ObjectiveResponsibilities";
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