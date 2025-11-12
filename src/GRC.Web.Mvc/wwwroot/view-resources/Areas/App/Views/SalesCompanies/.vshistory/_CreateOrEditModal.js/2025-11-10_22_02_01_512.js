ï»¿(function ($) {
    app.modals.CreateOrEditSalesCompanyModal = function () {

        var _salesCompaniesService = abp.services.app.salesCompanies;

        var _modalManager;
        var _$salesCompanyInformationForm = null;

		        var _SalesCompanysalesAreaLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesCompanies/SalesAreaLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesCompanies/_SalesCompanySalesAreaLookupTableModal.js',
            modalClass: 'SalesAreaLookupTableModal'
        });        var _SalesCompanysalesCompanyTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesCompanies/SalesCompanyTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesCompanies/_SalesCompanySalesCompanyTypeLookupTableModal.js',
            modalClass: 'SalesCompanyTypeLookupTableModal'
        });
		
        var _this = this;

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            modal.find('#salesAreaId').select2({
                placeholder: "Select salesArea",
                allowClear: true,
                width: 'resolve'
            });
            modal.find('#salesCompanyTypeId').select2({
                placeholder: "Select sales CompanyType",
                allowClear: true,
                width: 'resolve'
            });
            modal.find('#SalesCompany_InterestLevel').select2({
                placeholder: "Select interest level",
                allowClear: true,
                width: 'resolve'
            });
            _$salesCompanyInformationForm = _modalManager.getModal().find('form[name=SalesCompanyInformationsForm]');
            _$salesCompanyInformationForm.validate();
            $('#SaveSalesCompanyButton').click(function () {
                debugger
                _this.save();

            });
        };

		          $('#OpenSalesAreaLookupTableButton').click(function () {

            var salesCompany = _$salesCompanyInformationForm.serializeFormToObject();

            _SalesCompanysalesAreaLookupTableModal.open({ id: salesCompany.salesAreaId, displayName: salesCompany.salesAreaName }, function (data) {
                _$salesCompanyInformationForm.find('input[name=salesAreaName]').val(data.displayName); 
                _$salesCompanyInformationForm.find('input[name=salesAreaId]').val(data.id); 
            });
        });
		
		$('#ClearSalesAreaNameButton').click(function () {
                _$salesCompanyInformationForm.find('input[name=salesAreaName]').val(''); 
                _$salesCompanyInformationForm.find('input[name=salesAreaId]').val(''); 
        });
		
        $('#OpenSalesCompanyTypeLookupTableButton').click(function () {

            var salesCompany = _$salesCompanyInformationForm.serializeFormToObject();

            _SalesCompanysalesCompanyTypeLookupTableModal.open({ id: salesCompany.salesCompanyTypeId, displayName: salesCompany.salesCompanyTypeName }, function (data) {
                _$salesCompanyInformationForm.find('input[name=salesCompanyTypeName]').val(data.displayName); 
                _$salesCompanyInformationForm.find('input[name=salesCompanyTypeId]').val(data.id); 
            });
        });
		
		$('#ClearSalesCompanyTypeNameButton').click(function () {
                _$salesCompanyInformationForm.find('input[name=salesCompanyTypeName]').val(''); 
                _$salesCompanyInformationForm.find('input[name=salesCompanyTypeId]').val(''); 
        });
		


        this.save = function () {
            if (!_$salesCompanyInformationForm.valid()) {
                return;
            }
            if ($('#SalesCompany_SalesAreaId').prop('required') && $('#SalesCompany_SalesAreaId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesArea')));
                return;
            }
            if ($('#SalesCompany_SalesCompanyTypeId').prop('required') && $('#SalesCompany_SalesCompanyTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesCompanyType')));
                return;
            }

            

            var salesCompany = _$salesCompanyInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _salesCompaniesService.createOrEdit(
				salesCompany
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesCompanyModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);