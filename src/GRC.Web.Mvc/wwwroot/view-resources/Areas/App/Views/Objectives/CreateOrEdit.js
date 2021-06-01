(function () {
    $(function () {
        var _objectivesService = abp.services.app.objectives;

        var _$objectiveInformationForm = $('form[name=ObjectiveInformationsForm]');
        _$objectiveInformationForm.validate();

		        var _ObjectiveobjectiveLevelLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/ObjectiveLevelLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveObjectiveLevelLookupTableModal.js',
            modalClass: 'ObjectiveLevelLookupTableModal'
        });        var _ObjectiveorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });        var _ObjectiveuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _ObjectiveltMonitoringFrequencyLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/LTMonitoringFrequencyLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveLTMonitoringFrequencyLookupTableModal.js',
            modalClass: 'LTMonitoringFrequencyLookupTableModal'
        });        var _ObjectiveltProcessLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/LTProcessLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveLTProcessLookupTableModal.js',
            modalClass: 'LTProcessLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenObjectiveLevelLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectiveobjectiveLevelLookupTableModal.open({ id: objective.objectiveLevelId, displayName: objective.objectiveLevelLevelName }, function (data) {
                _$objectiveInformationForm.find('input[name=objectiveLevelLevelName]').val(data.displayName); 
                _$objectiveInformationForm.find('input[name=objectiveLevelId]').val(data.id); 
            });
        });
		
		$('#ClearObjectiveLevelLevelNameButton').click(function () {
                _$objectiveInformationForm.find('input[name=objectiveLevelLevelName]').val(''); 
                _$objectiveInformationForm.find('input[name=objectiveLevelId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectiveorganizationUnitLookupTableModal.open({ id: objective.organizationUnitId, displayName: objective.organizationUnitDisplayName }, function (data) {
                _$objectiveInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$objectiveInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$objectiveInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$objectiveInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		
        $('#OpenUserLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectiveuserLookupTableModal.open({ id: objective.userId, displayName: objective.userName }, function (data) {
                _$objectiveInformationForm.find('input[name=userName]').val(data.displayName); 
                _$objectiveInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$objectiveInformationForm.find('input[name=userName]').val(''); 
                _$objectiveInformationForm.find('input[name=userId]').val(''); 
        });
		
        $('#OpenLTMonitoringFrequencyLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectiveltMonitoringFrequencyLookupTableModal.open({ id: objective.monitoringFrequencyId, displayName: objective.ltMonitoringFrequencyFrequencyName }, function (data) {
                _$objectiveInformationForm.find('input[name=ltMonitoringFrequencyFrequencyName]').val(data.displayName); 
                _$objectiveInformationForm.find('input[name=monitoringFrequencyId]').val(data.id); 
            });
        });
		
		$('#ClearLTMonitoringFrequencyFrequencyNameButton').click(function () {
                _$objectiveInformationForm.find('input[name=ltMonitoringFrequencyFrequencyName]').val(''); 
                _$objectiveInformationForm.find('input[name=monitoringFrequencyId]').val(''); 
        });
		
        $('#OpenLTProcessLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectiveltProcessLookupTableModal.open({ id: objective.processId, displayName: objective.ltProcessProcessName }, function (data) {
                _$objectiveInformationForm.find('input[name=ltProcessProcessName]').val(data.displayName); 
                _$objectiveInformationForm.find('input[name=processId]').val(data.id); 
            });
        });
		
		$('#ClearLTProcessProcessNameButton').click(function () {
                _$objectiveInformationForm.find('input[name=ltProcessProcessName]').val(''); 
                _$objectiveInformationForm.find('input[name=processId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$objectiveInformationForm.valid()) {
                return;
            }
            if ($('#Objective_ObjectiveLevelId').prop('required') && $('#Objective_ObjectiveLevelId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ObjectiveLevel')));
                return;
            }
            if ($('#Objective_OrganizationUnitId').prop('required') && $('#Objective_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#Objective_UserId').prop('required') && $('#Objective_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#Objective_MonitoringFrequencyId').prop('required') && $('#Objective_MonitoringFrequencyId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('LTMonitoringFrequency')));
                return;
            }
            if ($('#Objective_ProcessId').prop('required') && $('#Objective_ProcessId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('LTProcess')));
                return;
            }

            var objective = _$objectiveInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _objectivesService.createOrEdit(
				objective
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditObjectiveModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$objectiveInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Objectives";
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