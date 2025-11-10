ï»¿(function () {
    $(function () {
        var _incidentInjuriesService = abp.services.app.incidentInjuries;

        var _$incidentInjuryInformationForm = $('form[name=IncidentInjuryInformationsForm]');
        _$incidentInjuryInformationForm.validate();

		        var _IncidentInjuryuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuries/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjuries/_IncidentInjuryUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _IncidentInjuryorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuries/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjuries/_IncidentInjuryOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });        var _IncidentInjuryltDesignationLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuries/LTDesignationLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjuries/_IncidentInjuryLTDesignationLookupTableModal.js',
            modalClass: 'LTDesignationLookupTableModal'
        });        var _IncidentInjurybodyPartLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuries/BodyPartLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjuries/_IncidentInjuryBodyPartLookupTableModal.js',
            modalClass: 'BodyPartLookupTableModal'
        });        var _IncidentInjuryinjuryNatureLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuries/InjuryNatureLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjuries/_IncidentInjuryInjuryNatureLookupTableModal.js',
            modalClass: 'InjuryNatureLookupTableModal'
        });        var _IncidentInjuryincidentTreatmentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuries/IncidentTreatmentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjuries/_IncidentInjuryIncidentTreatmentLookupTableModal.js',
            modalClass: 'IncidentTreatmentLookupTableModal'
        });        var _IncidentInjuryinjuryClassificationLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuries/InjuryClassificationLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjuries/_IncidentInjuryInjuryClassificationLookupTableModal.js',
            modalClass: 'InjuryClassificationLookupTableModal'
        });        var _IncidentInjuryincidentLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentInjuries/IncidentLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentInjuries/_IncidentInjuryIncidentLookupTableModal.js',
            modalClass: 'IncidentLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenUserLookupTableButton').click(function () {

            var incidentInjury = _$incidentInjuryInformationForm.serializeFormToObject();

            _IncidentInjuryuserLookupTableModal.open({ id: incidentInjury.userId, displayName: incidentInjury.userName }, function (data) {
                _$incidentInjuryInformationForm.find('input[name=userName]').val(data.displayName); 
                _$incidentInjuryInformationForm.find('input[name=userId]').val(data.id); 
            });
        });
		
		$('#ClearUserNameButton').click(function () {
                _$incidentInjuryInformationForm.find('input[name=userName]').val(''); 
                _$incidentInjuryInformationForm.find('input[name=userId]').val(''); 
        });
		
        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var incidentInjury = _$incidentInjuryInformationForm.serializeFormToObject();

            _IncidentInjuryorganizationUnitLookupTableModal.open({ id: incidentInjury.organizationUnitId, displayName: incidentInjury.organizationUnitDisplayName }, function (data) {
                _$incidentInjuryInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName); 
                _$incidentInjuryInformationForm.find('input[name=organizationUnitId]').val(data.id); 
            });
        });
		
		$('#ClearOrganizationUnitDisplayNameButton').click(function () {
                _$incidentInjuryInformationForm.find('input[name=organizationUnitDisplayName]').val(''); 
                _$incidentInjuryInformationForm.find('input[name=organizationUnitId]').val(''); 
        });
		
        $('#OpenLTDesignationLookupTableButton').click(function () {

            var incidentInjury = _$incidentInjuryInformationForm.serializeFormToObject();

            _IncidentInjuryltDesignationLookupTableModal.open({ id: incidentInjury.ltDesignationId, displayName: incidentInjury.ltDesignationDesignationTitle }, function (data) {
                _$incidentInjuryInformationForm.find('input[name=ltDesignationDesignationTitle]').val(data.displayName); 
                _$incidentInjuryInformationForm.find('input[name=ltDesignationId]').val(data.id); 
            });
        });
		
		$('#ClearLTDesignationDesignationTitleButton').click(function () {
                _$incidentInjuryInformationForm.find('input[name=ltDesignationDesignationTitle]').val(''); 
                _$incidentInjuryInformationForm.find('input[name=ltDesignationId]').val(''); 
        });
		
        $('#OpenBodyPartLookupTableButton').click(function () {

            var incidentInjury = _$incidentInjuryInformationForm.serializeFormToObject();

            _IncidentInjurybodyPartLookupTableModal.open({ id: incidentInjury.bodyPartId, displayName: incidentInjury.bodyPartBodyName }, function (data) {
                _$incidentInjuryInformationForm.find('input[name=bodyPartBodyName]').val(data.displayName); 
                _$incidentInjuryInformationForm.find('input[name=bodyPartId]').val(data.id); 
            });
        });
		
		$('#ClearBodyPartBodyNameButton').click(function () {
                _$incidentInjuryInformationForm.find('input[name=bodyPartBodyName]').val(''); 
                _$incidentInjuryInformationForm.find('input[name=bodyPartId]').val(''); 
        });
		
        $('#OpenInjuryNatureLookupTableButton').click(function () {

            var incidentInjury = _$incidentInjuryInformationForm.serializeFormToObject();

            _IncidentInjuryinjuryNatureLookupTableModal.open({ id: incidentInjury.injuryNatureId, displayName: incidentInjury.injuryNatureInjuryNatureName }, function (data) {
                _$incidentInjuryInformationForm.find('input[name=injuryNatureInjuryNatureName]').val(data.displayName); 
                _$incidentInjuryInformationForm.find('input[name=injuryNatureId]').val(data.id); 
            });
        });
		
		$('#ClearInjuryNatureInjuryNatureNameButton').click(function () {
                _$incidentInjuryInformationForm.find('input[name=injuryNatureInjuryNatureName]').val(''); 
                _$incidentInjuryInformationForm.find('input[name=injuryNatureId]').val(''); 
        });
		
        $('#OpenIncidentTreatmentLookupTableButton').click(function () {

            var incidentInjury = _$incidentInjuryInformationForm.serializeFormToObject();

            _IncidentInjuryincidentTreatmentLookupTableModal.open({ id: incidentInjury.incidentTreatmentId, displayName: incidentInjury.incidentTreatmentName }, function (data) {
                _$incidentInjuryInformationForm.find('input[name=incidentTreatmentName]').val(data.displayName); 
                _$incidentInjuryInformationForm.find('input[name=incidentTreatmentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentTreatmentNameButton').click(function () {
                _$incidentInjuryInformationForm.find('input[name=incidentTreatmentName]').val(''); 
                _$incidentInjuryInformationForm.find('input[name=incidentTreatmentId]').val(''); 
        });
		
        $('#OpenInjuryClassificationLookupTableButton').click(function () {

            var incidentInjury = _$incidentInjuryInformationForm.serializeFormToObject();

            _IncidentInjuryinjuryClassificationLookupTableModal.open({ id: incidentInjury.injuryClassificationId, displayName: incidentInjury.injuryClassificationName }, function (data) {
                _$incidentInjuryInformationForm.find('input[name=injuryClassificationName]').val(data.displayName); 
                _$incidentInjuryInformationForm.find('input[name=injuryClassificationId]').val(data.id); 
            });
        });
		
		$('#ClearInjuryClassificationNameButton').click(function () {
                _$incidentInjuryInformationForm.find('input[name=injuryClassificationName]').val(''); 
                _$incidentInjuryInformationForm.find('input[name=injuryClassificationId]').val(''); 
        });
		
        $('#OpenIncidentLookupTableButton').click(function () {

            var incidentInjury = _$incidentInjuryInformationForm.serializeFormToObject();

            _IncidentInjuryincidentLookupTableModal.open({ id: incidentInjury.incidentId, displayName: incidentInjury.incidentIncidentName }, function (data) {
                _$incidentInjuryInformationForm.find('input[name=incidentIncidentName]').val(data.displayName); 
                _$incidentInjuryInformationForm.find('input[name=incidentId]').val(data.id); 
            });
        });
		
		$('#ClearIncidentIncidentNameButton').click(function () {
                _$incidentInjuryInformationForm.find('input[name=incidentIncidentName]').val(''); 
                _$incidentInjuryInformationForm.find('input[name=incidentId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$incidentInjuryInformationForm.valid()) {
                return;
            }
            if ($('#IncidentInjury_UserId').prop('required') && $('#IncidentInjury_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#IncidentInjury_OrganizationUnitId').prop('required') && $('#IncidentInjury_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#IncidentInjury_LTDesignationId').prop('required') && $('#IncidentInjury_LTDesignationId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('LTDesignation')));
                return;
            }
            if ($('#IncidentInjury_BodyPartId').prop('required') && $('#IncidentInjury_BodyPartId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('BodyPart')));
                return;
            }
            if ($('#IncidentInjury_InjuryNatureId').prop('required') && $('#IncidentInjury_InjuryNatureId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('InjuryNature')));
                return;
            }
            if ($('#IncidentInjury_IncidentTreatmentId').prop('required') && $('#IncidentInjury_IncidentTreatmentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentTreatment')));
                return;
            }
            if ($('#IncidentInjury_InjuryClassificationId').prop('required') && $('#IncidentInjury_InjuryClassificationId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('InjuryClassification')));
                return;
            }
            if ($('#IncidentInjury_IncidentId').prop('required') && $('#IncidentInjury_IncidentId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('Incident')));
                return;
            }

            var incidentInjury = _$incidentInjuryInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _incidentInjuriesService.createOrEdit(
				incidentInjury
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditIncidentInjuryModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$incidentInjuryInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/IncidentInjuries";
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