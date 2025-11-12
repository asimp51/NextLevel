ï»¿(function () {
    $(function () {
        var _equipmentsService = abp.services.app.equipments;

        var _$equipmentInformationForm = $('form[name=EquipmentInformationsForm]');
        _$equipmentInformationForm.validate();

		
   
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
      
	    

        function save(successCallback) {
            if (!_$equipmentInformationForm.valid()) {
                return;
            }

            var equipment = _$equipmentInformationForm.serializeFormToObject();
			
			 abp.ui.setBusy();
			 _equipmentsService.createOrEdit(
				equipment
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               abp.event.trigger('app.createOrEditEquipmentModalSaved');
               
               if(typeof(successCallback)==='function'){
                    successCallback();
               }
			 }).always(function () {
			    abp.ui.clearBusy();
			});
        };
        
        function clearForm(){
            _$equipmentInformationForm[0].reset();
        }
        
        $('#saveBtn').click(function(){
            save(function(){
                window.location="/App/Equipments";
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