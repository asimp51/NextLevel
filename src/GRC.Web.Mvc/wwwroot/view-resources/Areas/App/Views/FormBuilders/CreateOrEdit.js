(function () {
    $(function () {
        var _formBuildersService = abp.services.app.formBuilders;

        var _$formBuilderInformationForm = $('form[name=FormBuilderInformationsForm]');
        _$formBuilderInformationForm.validate();

        var _FormBuilderorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FormBuilders/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FormBuilders/_FormBuilderOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        });
        var formBuilder1 = $('#fb-editor').formBuilder();
        debugger
        formBuilder1.promise.then(formBuilder => {
            // after the builder loads, do you stuff here
            var formData = $("#FormBuilder_JsonData").val();

            formBuilder1.actions.setData(formData);
        });


        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var formBuilder = _$formBuilderInformationForm.serializeFormToObject();

            _FormBuilderorganizationUnitLookupTableModal.open({ id: formBuilder.organizationUnitId, displayName: formBuilder.organizationUnitDisplayName }, function (data) {
                _$formBuilderInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$formBuilderInformationForm.find('input[name=organizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$formBuilderInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$formBuilderInformationForm.find('input[name=organizationUnitId]').val('');
        });



        function save(successCallback) {
            debugger;
            if (!_$formBuilderInformationForm.valid()) {
                return;
            }
            if ($('#FormBuilder_OrganizationUnitId').prop('required') && $('#FormBuilder_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }



            var formBuilder = _$formBuilderInformationForm.serializeFormToObject();
            formBuilder.JsonData = formBuilder1.actions.getData('json', true)


            abp.ui.setBusy();
            _formBuildersService.createOrEdit(
                formBuilder
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditFormBuilderModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$formBuilderInformationForm[0].reset();
        }

        $(document).on("click", '.save-template', function () {
            save(function () {
                window.location = "/App/FormBuilders";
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
})(jQuery);