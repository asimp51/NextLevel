ï»¿(function () {
    $(function () {
        var _tenantService = abp.services.app.tenant;
        var _$tenantInformationForm = ('form[name=TenantInformationsForm]');
        _$tenantInformationForm.validate();


        

        function save(successCallback) {
            if (!_$tenantInformationForm.valid()) {
                return;
            }
            var tenant = _$tenantInformationForm.serializeFormToObject();


           
                abp.ui.setBusy();
            _tenantService.updatePolicy(
                tenant
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$checklistDetailInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
             //   window.location = "/App/ChecklistDetails";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });
    });
})();