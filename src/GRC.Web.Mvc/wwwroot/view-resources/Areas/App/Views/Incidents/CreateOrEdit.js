(function () {
    $(function () {
        var _incidentsService = abp.services.app.incidents;

        var _$incidentInformationForm = $('form[name=IncidentInformationsForm]');
        _$incidentInformationForm.validate();

		        var _IncidentuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _IncidentincidentCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentCategoryLookupTableModal.js',
            modalClass: 'IncidentCategoryLookupTableModal'
        });        var _IncidentincidentSubCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentSubCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentSubCategoryLookupTableModal.js',
            modalClass: 'IncidentSubCategoryLookupTableModal'
        });        var _IncidentincidentAnalysisLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentAnalysisLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentAnalysisLookupTableModal.js',
            modalClass: 'IncidentAnalysisLookupTableModal'
        });        var _IncidentincidentTreatmentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentTreatmentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentTreatmentLookupTableModal.js',
            modalClass: 'IncidentTreatmentLookupTableModal'
        });        var _IncidentorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });        var _IncidentincidentUnsafeConditionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentUnsafeConditionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentUnsafeConditionLookupTableModal.js',
            modalClass: 'IncidentUnsafeConditionLookupTableModal'
        });        var _IncidentincidentUnsafePeopleLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentUnsafePeopleLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentUnsafePeopleLookupTableModal.js',
            modalClass: 'IncidentUnsafePeopleLookupTableModal'
        });        var _IncidentincidentPreventionLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentPreventionLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentPreventionLookupTableModal.js',
            modalClass: 'IncidentPreventionLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenUserLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentuserLookupTableModal.open({ id: incident.assignee, displayName: incident.userName }, function (data) {
                _$incidentInformationForm.find('input[name=userName]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=assignee]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$incidentInformationForm.find('input[name=userName]').val(''); 
                _$incidentInformationForm.find('input[name=assignee]').val(''); 
        });
		
        $('#OpenIncidentCategoryLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentCategoryLookupTableModal.open({ id: incident.incidentCategoryId, displayName: incident.incidentCategoryCategoryName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentCategoryCategoryName]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=incidentCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentCategoryCategoryNameButton').click(function () {
                _$incidentInformationForm.find('input[name=incidentCategoryCategoryName]').val(''); 
                _$incidentInformationForm.find('input[name=incidentCategoryId]').val(''); 
        });
		
        $('#OpenIncidentSubCategoryLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentSubCategoryLookupTableModal.open({ id: incident.incidentSubCategoryId, displayName: incident.incidentSubCategoryName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentSubCategoryName]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=incidentSubCategoryId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentSubCategoryNameButton').click(function () {
                _$incidentInformationForm.find('input[name=incidentSubCategoryName]').val(''); 
                _$incidentInformationForm.find('input[name=incidentSubCategoryId]').val(''); 
        });
		
        $('#OpenUser2LookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentuserLookupTableModal.open({ id: incident.reportedById, displayName: incident.userName2 }, function (data) {
                _$incidentInformationForm.find('input[name=userName2]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=reportedById]').val(data.id); 
            });
        });
		
		$('#ClearUserName2Button').click(function () {
                _$incidentInformationForm.find('input[name=userName2]').val(''); 
                _$incidentInformationForm.find('input[name=reportedById]').val(''); 
        });
		
        $('#OpenUser3LookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentuserLookupTableModal.open({ id: incident.employeeId, displayName: incident.userName3 }, function (data) {
                _$incidentInformationForm.find('input[name=userName3]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=employeeId]').val(data.id); 
            });
        });
		
		$('#ClearUserName3Button').click(function () {
                _$incidentInformationForm.find('input[name=userName3]').val(''); 
                _$incidentInformationForm.find('input[name=employeeId]').val(''); 
        });
		
        $('#OpenIncidentAnalysisLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentAnalysisLookupTableModal.open({ id: incident.incidentAnalysisId, displayName: incident.incidentAnalysisName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentAnalysisName]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=incidentAnalysisId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentAnalysisNameButton').click(function () {
                _$incidentInformationForm.find('input[name=incidentAnalysisName]').val(''); 
                _$incidentInformationForm.find('input[name=incidentAnalysisId]').val(''); 
        });
		
        $('#OpenIncidentTreatmentLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentTreatmentLookupTableModal.open({ id: incident.incidentTreatmentId, displayName: incident.incidentTreatmentName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentTreatmentName]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=incidentTreatmentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentTreatmentNameButton').click(function () {
                _$incidentInformationForm.find('input[name=incidentTreatmentName]').val(''); 
                _$incidentInformationForm.find('input[name=incidentTreatmentId]').val(''); 
        });
		
        $('#OpenUser4LookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentuserLookupTableModal.open({ id: incident.assaultUserId, displayName: incident.userName4 }, function (data) {
                _$incidentInformationForm.find('input[name=userName4]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=assaultUserId]').val(data.id); 
            });
        });
		
		$('#ClearUserName4Button').click(function () {
                _$incidentInformationForm.find('input[name=userName4]').val(''); 
                _$incidentInformationForm.find('input[name=assaultUserId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentorganizationUnitLookupTableModal.open({ id: incident.assaultDepartmentId, displayName: incident.organizationUnitDisplayName }, function (data) {
                _$incidentInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=assaultDepartmentId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$incidentInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$incidentInformationForm.find('input[name=assaultDepartmentId]').val(''); 
        });
		
        $('#OpenIncidentUnsafeConditionLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentUnsafeConditionLookupTableModal.open({ id: incident.incidentUnsafeConditionId, displayName: incident.incidentUnsafeConditionName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentUnsafeConditionName]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=incidentUnsafeConditionId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentUnsafeConditionNameButton').click(function () {
                _$incidentInformationForm.find('input[name=incidentUnsafeConditionName]').val(''); 
                _$incidentInformationForm.find('input[name=incidentUnsafeConditionId]').val(''); 
        });
		
        $('#OpenIncidentUnsafePeopleLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentUnsafePeopleLookupTableModal.open({ id: incident.incidentUnsafePeopleId, displayName: incident.incidentUnsafePeopleName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentUnsafePeopleName]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=incidentUnsafePeopleId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentUnsafePeopleNameButton').click(function () {
                _$incidentInformationForm.find('input[name=incidentUnsafePeopleName]').val(''); 
                _$incidentInformationForm.find('input[name=incidentUnsafePeopleId]').val(''); 
        });
		
        $('#OpenIncidentPreventionLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentPreventionLookupTableModal.open({ id: incident.incidentPreventionId, displayName: incident.incidentPreventionName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentPreventionName]').val(data.displayName); 
                _$incidentInformationForm.find('input[name=incidentPreventionId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentPreventionNameButton').click(function () {
                _$incidentInformationForm.find('input[name=incidentPreventionName]').val(''); 
                _$incidentInformationForm.find('input[name=incidentPreventionId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentInformationForm.valid()) {
                return;
            }
            if ($('#Incident_Assignee').prop('required') && $('#Incident_Assignee').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#Incident_IncidentCategoryId').prop('required') && $('#Incident_IncidentCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentCategory')));
                return;
            }
            if ($('#Incident_IncidentSubCategoryId').prop('required') && $('#Incident_IncidentSubCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentSubCategory')));
                return;
            }
            if ($('#Incident_ReportedById').prop('required') && $('#Incident_ReportedById').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#Incident_EmployeeId').prop('required') && $('#Incident_EmployeeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#Incident_IncidentAnalysisId').prop('required') && $('#Incident_IncidentAnalysisId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentAnalysis')));
                return;
            }
            if ($('#Incident_IncidentTreatmentId').prop('required') && $('#Incident_IncidentTreatmentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentTreatment')));
                return;
            }
            if ($('#Incident_AssaultUserId').prop('required') && $('#Incident_AssaultUserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#Incident_AssaultDepartmentId').prop('required') && $('#Incident_AssaultDepartmentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#Incident_IncidentUnsafeConditionId').prop('required') && $('#Incident_IncidentUnsafeConditionId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentUnsafeCondition')));
                return;
            }
            if ($('#Incident_IncidentUnsafePeopleId').prop('required') && $('#Incident_IncidentUnsafePeopleId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentUnsafePeople')));
                return;
            }
            if ($('#Incident_IncidentPreventionId').prop('required') && $('#Incident_IncidentPreventionId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentPrevention')));
                return;
            }

            var incident = _$incidentInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentsService.createOrEdit(
				incident
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Incidents";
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