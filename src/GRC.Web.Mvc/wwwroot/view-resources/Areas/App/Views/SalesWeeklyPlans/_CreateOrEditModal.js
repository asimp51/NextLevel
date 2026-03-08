(function ($) {
    app.modals.CreateOrEditSalesWeeklyPlanModal = function () {

        var _salesWeeklyPlansService = abp.services.app.salesWeeklyPlans;

        var _modalManager;
        var _$salesWeeklyPlanInformationForm = null;

        var _SalesWeeklyPlanuserLookupTableModal = new app.XLModalManager({
            viewUrl: abp.appPath + 'App/SalesWeeklyPlans/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesWeeklyPlans/_SalesWeeklyPlanUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        });


        var _this = this;
        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').each(function () {
                flatpickr(this, {
                    dateFormat: 'Y-m-d',
                    locale: abp.localization.currentLanguage.name === 'ar' ? 'ar' : 'default'
                });
            });
            modal.find('#areaId').select2({
                placeholder: "Select Sale Area",
                allowClear: true,
                width: 'resolve'
            });
            modal.find('#companyTypeId').select2({
                placeholder: "Select Company Type",
                allowClear: true,
                width: 'resolve'
            });
            $('#SalesWeeklyPlan_NewVisitRatio').on('input', function () {
                $('#ratioValue').text($(this).val() + '%');
            });
            $('#ratioValue').text($('#SalesWeeklyPlan_NewVisitRatio').val() + '%');
            _$salesWeeklyPlanInformationForm = _modalManager.getModal().find('form[name=SalesWeeklyPlanInformationsForm]');
            _$salesWeeklyPlanInformationForm.validate();
            $('#SaveSalesPlanButton').click(function () {
                _this.save();

            });
        };

        $('#OpenUserLookupTableButton').click(function () {

            var salesWeeklyPlan = _$salesWeeklyPlanInformationForm.serializeFormToObject();

            _SalesWeeklyPlanuserLookupTableModal.open({ id: salesWeeklyPlan.userId, displayName: salesWeeklyPlan.userName }, function (data) {
                _$salesWeeklyPlanInformationForm.find('input[name=userName]').val(data.displayName);
                _$salesWeeklyPlanInformationForm.find('input[name=userId]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$salesWeeklyPlanInformationForm.find('input[name=userName]').val('');
            _$salesWeeklyPlanInformationForm.find('input[name=userId]').val('');
        });



        this.save = function () {
            if (!_$salesWeeklyPlanInformationForm.valid()) {
                return;
            }
            if ($('#SalesWeeklyPlan_UserId').prop('required') && $('#SalesWeeklyPlan_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }



            var salesWeeklyPlan = _$salesWeeklyPlanInformationForm.serializeFormToObject();




            _modalManager.setBusy(true);
            _salesWeeklyPlansService.createOrEdit(
                salesWeeklyPlan
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditSalesWeeklyPlanModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };


    };
})(jQuery);