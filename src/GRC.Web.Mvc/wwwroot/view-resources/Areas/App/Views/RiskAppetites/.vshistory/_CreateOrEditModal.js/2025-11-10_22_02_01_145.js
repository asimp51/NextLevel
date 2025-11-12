ï»¿(function ($) {
    app.modals.CreateOrEditRiskAppetiteModal = function () {

        var _riskAppetitesService = abp.services.app.riskAppetites;

        var _modalManager;
        var _$riskAppetiteInformationForm = null;

		        var _RiskAppetiteriskTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskAppetites/RiskTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskAppetites/_RiskAppetiteRiskTypeLookupTableModal.js',
            modalClass: 'RiskTypeLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$riskAppetiteInformationForm = _modalManager.getModal().find('form[name=RiskAppetiteInformationsForm]');
            _$riskAppetiteInformationForm.validate();

             $(".js-range-slider").ionRangeSlider({
        min: 0,
        max: 100,
       from_fixed: true  
    });
    let my_range = $(".js-range-slider").data("ionRangeSlider");
        var $d3 = $(".js-range-slider");

     $('input[type=radio][name=selectedId]').change(function() {
        debugger;
        if(this.value==2)
        {

         my_range.update({
             
               from_fixed: false  
               

    });
    $("#RiskAppetite_Custom").val("")
    $("#RiskAppetite_Custom").attr('disabled', 'disabled')
    }
    else if(this.value==3)
    {

         $("#RiskAppetite_Custom").val("")
    $("#RiskAppetite_Custom").removeAttr('disabled')
     my_range.update({
         min: 0,
        max: 100,
        from:0,
               from_fixed: true  
               

    });
     $('#Quantitive').text( function(i,txt) {return txt.replace(/\d+/,0); });
    $("#RiskAppetite_Quantitative").val($('#Quantitive').text());
    }
    else
    {
         my_range.update({
         min: 0,
        max: 100,
        from:0,
               from_fixed: true  
               

    });
     $("#RiskAppetite_Custom").val("")
    $("#RiskAppetite_Custom").attr('disabled', 'disabled')
     $('#Quantitive').text( function(i,txt) {return txt.replace(/\d+/,0); });
    $("#RiskAppetite_Quantitative").val($('#Quantitive').text());
    }




});


 $d3.on("change", function () {
        var $inp = $(this);
        var from2 = $inp.data("from"); // reading input data-from attribute
    $('#Quantitive').text( function(i,txt) {return txt.replace(/\d+/,from2); });
    $("#RiskAppetite_Quantitative").val($('#Quantitive').text());
        console.log(from, from2); // FROM value
    });
		
        };
                $('#OpenRiskTypeLookupTableButton').click(function () {

            var riskAppetite = _$riskAppetiteInformationForm.serializeFormToObject();

            _RiskAppetiteriskTypeLookupTableModal.open({ id: riskAppetite.riskTypeId, displayName: riskAppetite.riskTypeTitle }, function (data) {
                _$riskAppetiteInformationForm.find('input[name=riskTypeTitle]').val(data.displayName); 
                _$riskAppetiteInformationForm.find('input[name=riskTypeId]').val(data.id); 
            });
        });
		
		$('#ClearRiskTypeTitleButton').click(function () {
                _$riskAppetiteInformationForm.find('input[name=riskTypeTitle]').val(''); 
                _$riskAppetiteInformationForm.find('input[name=riskTypeId]').val(''); 
        });
		


        this.save = function () {
            if (!_$riskAppetiteInformationForm.valid()) {
                return;
            }
          
            var riskAppetite = _$riskAppetiteInformationForm.serializeFormToObject();
            debugger
            var apptite= $("#RiskAppetite_RiskTypeId").val();
			 _modalManager.setBusy(true);
			 _riskAppetitesService.createOrEdit(
				riskAppetite
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditRiskAppetiteModalSaved', { id: apptite });
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);