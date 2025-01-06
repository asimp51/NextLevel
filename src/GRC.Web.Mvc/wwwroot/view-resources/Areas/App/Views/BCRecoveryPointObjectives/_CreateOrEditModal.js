(function ($) {
    app.modals.CreateOrEditBCRecoveryPointObjectiveModal = function () {

        var _bcRecoveryPointObjectivesService = abp.services.app.bCRecoveryPointObjectives;

        var _modalManager;
        var _$bcRecoveryPointObjectiveInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcRecoveryPointObjectiveInformationForm = _modalManager.getModal().find('form[name=BCRecoveryPointObjectiveInformationsForm]');
            _$bcRecoveryPointObjectiveInformationForm.validate();


            $("#rpoNumber").select2({
               // tags: true,
              //  tokenSeparators: [','],
                //createTag: function (params) {
                //    var term = params.term;
                //    debugger;
                //    var $element = $(this.$element); // Get the current Select2 element 
                //    var elementId = $element.attr('id'); // Get the ID of the Select2 element
                //    // Check if the term contains an '@' symbol  
                //    if (term.indexOf('@') !== -1) {
                //        // Remove the '@' symbol from the term  
                //        var cleanTerm = term.replace('@', '');

                //        // Get the select2 element's ID 
                //        // Check if the term already exists in the options of the current select2 element
                //        var exists = false;
                //        $("#" + elementId + " option").each(function () {
                //            if ($.trim($(this).text()) === cleanTerm) {
                //                exists = true; return false; // Exit the loop
                //            }
                //        }); // Return null if the term already exists to avoid duplication 
                //        if (exists) { return null; }
                //        // Return the cleaned term as the new tag  
                //        return {
                //            id: cleanTerm,
                //            text: cleanTerm
                //        };
                //    }

                //    // Return null to disable tag creation if '@' is not present  
                //    return null;
                //}

            });
        };

		  

        this.save = function () {
            if (!_$bcRecoveryPointObjectiveInformationForm.valid()) {
                return;
            }

            

            var bcRecoveryPointObjective = _$bcRecoveryPointObjectiveInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _bcRecoveryPointObjectivesService.createOrEdit(
				bcRecoveryPointObjective
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCRecoveryPointObjectiveModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);