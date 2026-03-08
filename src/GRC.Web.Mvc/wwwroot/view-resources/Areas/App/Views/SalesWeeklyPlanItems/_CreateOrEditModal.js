(function ($) {
    app.modals.CreateOrEditSalesWeeklyPlanItemModal = function () {

        var _salesWeeklyPlanItemsService = abp.services.app.salesWeeklyPlanItems;

        var _modalManager;
        var _$salesWeeklyPlanItemInformationForm = null;

		        var _SalesWeeklyPlanItemsalesVisitLookupTableModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesWeeklyPlanItems/SalesVisitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesWeeklyPlanItems/_SalesWeeklyPlanItemSalesVisitLookupTableModal.js',
            modalClass: 'SalesVisitLookupTableModal'
        });        var _SalesWeeklyPlanItemsalesWeeklyPlanLookupTableModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesWeeklyPlanItems/SalesWeeklyPlanLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesWeeklyPlanItems/_SalesWeeklyPlanItemSalesWeeklyPlanLookupTableModal.js',
            modalClass: 'SalesWeeklyPlanLookupTableModal'
        });        var _SalesWeeklyPlanItemsalesCompanyLookupTableModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesWeeklyPlanItems/SalesCompanyLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesWeeklyPlanItems/_SalesWeeklyPlanItemSalesCompanyLookupTableModal.js',
            modalClass: 'SalesCompanyLookupTableModal'
        });
		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').each(function () {
                flatpickr(this, {
                    dateFormat: 'Y-m-d',
                    locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
                });
            });

            _$salesWeeklyPlanItemInformationForm = _modalManager.getModal().find('form[name=SalesWeeklyPlanItemInformationsForm]');
            _$salesWeeklyPlanItemInformationForm.validate();
        };

		          $('#OpenSalesVisitLookupTableButton').click(function () {

            var salesWeeklyPlanItem = _$salesWeeklyPlanItemInformationForm.serializeFormToObject();

            _SalesWeeklyPlanItemsalesVisitLookupTableModal.open({ id: salesWeeklyPlanItem.salesVisitId, displayName: salesWeeklyPlanItem.salesVisitNotes }, function (data) {
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesVisitNotes]').val(data.displayName); 
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesVisitId]').val(data.id); 
            });
        });
		
		$('#ClearSalesVisitNotesButton').click(function () {
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesVisitNotes]').val(''); 
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesVisitId]').val(''); 
        });
		
        $('#OpenSalesWeeklyPlanLookupTableButton').click(function () {

            var salesWeeklyPlanItem = _$salesWeeklyPlanItemInformationForm.serializeFormToObject();

            _SalesWeeklyPlanItemsalesWeeklyPlanLookupTableModal.open({ id: salesWeeklyPlanItem.salesWeeklyPlanId, displayName: salesWeeklyPlanItem.salesWeeklyPlanNotes }, function (data) {
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesWeeklyPlanNotes]').val(data.displayName); 
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesWeeklyPlanId]').val(data.id); 
            });
        });
		
		$('#ClearSalesWeeklyPlanNotesButton').click(function () {
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesWeeklyPlanNotes]').val(''); 
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesWeeklyPlanId]').val(''); 
        });
		
        $('#OpenSalesCompanyLookupTableButton').click(function () {

            var salesWeeklyPlanItem = _$salesWeeklyPlanItemInformationForm.serializeFormToObject();

            _SalesWeeklyPlanItemsalesCompanyLookupTableModal.open({ id: salesWeeklyPlanItem.salesCompanyId, displayName: salesWeeklyPlanItem.salesCompanyName }, function (data) {
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesCompanyName]').val(data.displayName); 
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesCompanyId]').val(data.id); 
            });
        });
		
		$('#ClearSalesCompanyNameButton').click(function () {
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesCompanyName]').val(''); 
                _$salesWeeklyPlanItemInformationForm.find('input[name=salesCompanyId]').val(''); 
        });
		


        this.save = function () {
            if (!_$salesWeeklyPlanItemInformationForm.valid()) {
                return;
            }
            if ($('#SalesWeeklyPlanItem_SalesVisitId').prop('required') && $('#SalesWeeklyPlanItem_SalesVisitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesVisit')));
                return;
            }
            if ($('#SalesWeeklyPlanItem_SalesWeeklyPlanId').prop('required') && $('#SalesWeeklyPlanItem_SalesWeeklyPlanId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesWeeklyPlan')));
                return;
            }
            if ($('#SalesWeeklyPlanItem_SalesCompanyId').prop('required') && $('#SalesWeeklyPlanItem_SalesCompanyId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesCompany')));
                return;
            }

            

            var salesWeeklyPlanItem = _$salesWeeklyPlanItemInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _salesWeeklyPlanItemsService.createOrEdit(
				salesWeeklyPlanItem
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesWeeklyPlanItemModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);