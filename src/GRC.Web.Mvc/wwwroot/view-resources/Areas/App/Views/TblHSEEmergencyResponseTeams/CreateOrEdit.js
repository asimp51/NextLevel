ï»¿(function () {
    $(function () {
        var _tblHSEEmergencyResponseTeamsService = abp.services.app.tblHSEEmergencyResponseTeams;

        var _$tblHSEEmergencyResponseTeamInformationForm = $('form[name=TblHSEEmergencyResponseTeamInformationsForm]');
        _$tblHSEEmergencyResponseTeamInformationForm.validate();

		        var _TblHSEEmergencyResponseTeamtblHSEEmergencyTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEmergencyResponseTeams/TblHSEEmergencyTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblHSEEmergencyResponseTeams/_TblHSEEmergencyResponseTeamTblHSEEmergencyTypeLookupTableModal.js',
            modalClass: 'TblHSEEmergencyTypeLookupTableModal'
        });
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	            $('#OpenTblHSEEmergencyTypeLookupTableButton').click(function () {

            var tblHSEEmergencyResponseTeam = _$tblHSEEmergencyResponseTeamInformationForm.serializeFormToObject();

            _TblHSEEmergencyResponseTeamtblHSEEmergencyTypeLookupTableModal.open({ id: tblHSEEmergencyResponseTeam.emergencyTypeId, displayName: tblHSEEmergencyResponseTeam.tblHSEEmergencyTypeEmergencyTypeName }, function (data) {
                _$tblHSEEmergencyResponseTeamInformationForm.find('input[name=tblHSEEmergencyTypeEmergencyTypeName]').val(data.displayName); 
                _$tblHSEEmergencyResponseTeamInformationForm.find('input[name=emergencyTypeId]').val(data.id); 
            });
        });
		
		$('#ClearTblHSEEmergencyTypeEmergencyTypeNameButton').click(function () {
                _$tblHSEEmergencyResponseTeamInformationForm.find('input[name=tblHSEEmergencyTypeEmergencyTypeName]').val(''); 
                _$tblHSEEmergencyResponseTeamInformationForm.find('input[name=emergencyTypeId]').val(''); 
        });
		


        function save(successCallback) {
            if (!_$tblHSEEmergencyResponseTeamInformationForm.valid()) {
                return;
            }
            if ($('#TblHSEEmergencyResponseTeam_EmergencyTypeId').prop('required') && $('#TblHSEEmergencyResponseTeam_EmergencyTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblHSEEmergencyType')));
                return;
            }

            var tblHSEEmergencyResponseTeam = _$tblHSEEmergencyResponseTeamInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _tblHSEEmergencyResponseTeamsService.createOrEdit(
				tblHSEEmergencyResponseTeam
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditTblHSEEmergencyResponseTeamModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$tblHSEEmergencyResponseTeamInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/TblHSEEmergencyResponseTeams";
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