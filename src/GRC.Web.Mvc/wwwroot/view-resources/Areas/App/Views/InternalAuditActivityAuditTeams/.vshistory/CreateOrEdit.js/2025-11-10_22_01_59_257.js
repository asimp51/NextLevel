ï»¿(function () {
    $(function () {
        var _internalAuditActivityAuditTeamsService = abp.services.app.internalAuditActivityAuditTeams;

        var _$internalAuditActivityAuditTeamInformationForm = $('form[name=InternalAuditActivityAuditTeamInformationsForm]');
        _$internalAuditActivityAuditTeamInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$internalAuditActivityAuditTeamInformationForm.valid()) {
                return;
            }

            var internalAuditActivityAuditTeam = _$internalAuditActivityAuditTeamInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _internalAuditActivityAuditTeamsService.createOrEdit(
				internalAuditActivityAuditTeam
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditInternalAuditActivityAuditTeamModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$internalAuditActivityAuditTeamInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/InternalAuditActivityAuditTeams";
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