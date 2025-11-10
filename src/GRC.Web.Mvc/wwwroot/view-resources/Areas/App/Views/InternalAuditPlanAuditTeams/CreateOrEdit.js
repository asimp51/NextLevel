ï»¿(function () {
    $(function () {
        var _internalAuditPlanAuditTeamsService = abp.services.app.internalAuditPlanAuditTeams;

        var _$internalAuditPlanAuditTeamInformationForm = $('form[name=InternalAuditPlanAuditTeamInformationsForm]');
        _$internalAuditPlanAuditTeamInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$internalAuditPlanAuditTeamInformationForm.valid()) {
                return;
            }

            var internalAuditPlanAuditTeam = _$internalAuditPlanAuditTeamInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _internalAuditPlanAuditTeamsService.createOrEdit(
				internalAuditPlanAuditTeam
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditInternalAuditPlanAuditTeamModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$internalAuditPlanAuditTeamInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/InternalAuditPlanAuditTeams";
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