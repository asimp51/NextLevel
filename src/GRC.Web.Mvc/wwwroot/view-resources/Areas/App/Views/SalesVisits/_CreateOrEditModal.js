(function ($) {
    app.modals.CreateOrEditSalesVisitModal = function () {

        var _salesVisitsService = abp.services.app.salesVisits;

        var _modalManager;
        var _$salesVisitInformationForm = null;

		        var _SalesVisituserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesVisits/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisits/_SalesVisitUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });        var _SalesVisitsalesCompanyLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SalesVisits/SalesCompanyLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesVisits/_SalesVisitSalesCompanyLookupTableModal.js',
            modalClass: 'SalesCompanyLookupTableModal'
        });

       /* var _this = this;*/

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            $('#areaId').select2({
                placeholder: 'Select Area',
                allowClear: true,
                width: 'resolve',
            });
            modal.find('#salesCompanyId').select2({
                placeholder: "Select Company",
                allowClear: true,
                width: 'resolve'
            });
            modal.find('#SalesVisit_VisitType').select2({
                placeholder: "Select VisitType",
                allowClear: true,
                width: 'resolve'
            });
            modal.find('#saleserviceId').select2({
                placeholder: "Select Services",
                allowClear: true,
                width: 'resolve',
                multiple: true
            });

            // Pre-select services in edit mode
            var selectedIdsJson = modal.find('#SelectedServiceIdsJson').val();
            if (selectedIdsJson) {
                try {
                    var selectedIds = JSON.parse(selectedIdsJson);
                    if (selectedIds && selectedIds.length > 0) {
                        var strIds = selectedIds.map(function(id) { return id.toString(); });
                        modal.find('#saleserviceId').val(strIds).trigger('change');
                    }
                } catch (e) { }
            }

            modal.find('#SalesVisit_Outcome').select2({
                placeholder: "Select Outcome",
                allowClear: true,
                width: 'resolve'
            });
            _$salesVisitInformationForm = _modalManager.getModal().find('form[name=SalesVisitInformationsForm]');
            _$salesVisitInformationForm.validate();
        };

		          $('#OpenUserLookupTableButton').click(function () {

            var salesVisit = _$salesVisitInformationForm.serializeFormToObject();

            _SalesVisituserLookupTableModal.open({ id: salesVisit.userId, displayName: salesVisit.userName }, function (data) {
                _$salesVisitInformationForm.find('input[name=userName]').val(data.displayName);
                _$salesVisitInformationForm.find('input[name=userId]').val(data.id);
            });
        });

		$('#ClearUserNameButton').click(function () {
                _$salesVisitInformationForm.find('input[name=userName]').val('');
                _$salesVisitInformationForm.find('input[name=userId]').val('');
        });

        $('#OpenSalesCompanyLookupTableButton').click(function () {

            var salesVisit = _$salesVisitInformationForm.serializeFormToObject();

            _SalesVisitsalesCompanyLookupTableModal.open({ id: salesVisit.salesCompanyId, displayName: salesVisit.salesCompanyName }, function (data) {
                _$salesVisitInformationForm.find('input[name=salesCompanyName]').val(data.displayName);
                _$salesVisitInformationForm.find('input[name=salesCompanyId]').val(data.id);
            });
        });

		$('#ClearSalesCompanyNameButton').click(function () {
                _$salesVisitInformationForm.find('input[name=salesCompanyName]').val('');
                _$salesVisitInformationForm.find('input[name=salesCompanyId]').val('');
        });



        this.save = function () {

            if (!_$salesVisitInformationForm.valid()) {
                return;
            }
            if ($('#SalesVisit_UserId').prop('required') && $('#SalesVisit_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#SalesVisit_SalesCompanyId').prop('required') && $('#SalesVisit_SalesCompanyId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('SalesCompany')));
                return;
            }

            var salesVisit = _$salesVisitInformationForm.serializeFormToObject();

            // Combine date + time into VisitDate
            var dateVal = $('#SalesVisit_VisitDate').val();
            var timeVal = $('#SalesVisit_VisitTime').val();
            if (dateVal && timeVal) {
                var parsedDate = moment(dateVal, 'L');
                if (parsedDate.isValid()) {
                    var timeParts = timeVal.split(':');
                    parsedDate.hours(parseInt(timeParts[0]));
                    parsedDate.minutes(parseInt(timeParts[1]));
                    salesVisit.visitDate = parsedDate.format('YYYY-MM-DDTHH:mm:ss');
                }
            }

            // Collect multi-select service IDs
            var selectedServiceIds = $('#saleserviceId').val();
            salesVisit.serviceIds = selectedServiceIds ? selectedServiceIds.map(function(id) { return parseInt(id); }) : [];


			 _modalManager.setBusy(true);
			 _salesVisitsService.createOrEdit(
				salesVisit
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditSalesVisitModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };


    };
})(jQuery);
