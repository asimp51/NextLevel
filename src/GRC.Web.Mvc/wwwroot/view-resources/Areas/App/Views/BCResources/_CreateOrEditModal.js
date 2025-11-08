(function ($) {
    app.modals.CreateOrEditBCResourceModal = function () {

        var _bcResourcesService = abp.services.app.bCResources;

        var _modalManager;
        var _$bcResourceInformationForm = null;

		
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            _$bcResourceInformationForm = _modalManager.getModal().find('form[name=BCResourceInformationsForm]');
            _$bcResourceInformationForm.validate();
            modal.find('.dropdown-multilevel a').on('click', function () {

                var theadColor = $(this).css("background-color");

                console.log(theadColor);

                $('#CIcon').css('color', theadColor);
                $('#Project_Color').val(theadColor);


            });
        };
        abp.event.on('app.closeIconModal', function () {
            _createOrEditModalI.close();
        });

        var _createOrEditModalI = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/BCResources/SelectIcon',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCResources/Icon.js',
            modalClass: 'SelectIcon'
        });
        $(document).on("click", ".geticon", function (e) {

            e.stopImmediatePropagation();
            _createOrEditModalI.open();

        });
		  

        this.save = function () {
            if (!_$bcResourceInformationForm.valid()) {
                return;
            }

            

            var bcResource = _$bcResourceInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _bCResourcesService.createOrEdit(
				bcResource
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditBCResourceModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);