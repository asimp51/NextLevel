(function () {
    $(function () {
        var _documentManagementsService = abp.services.app.documentManagements;

        var _$documentManagementInformationForm = $('form[name=DocumentManagementInformationsForm]');
        _$documentManagementInformationForm.validate();



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('input[name="radios15_1"]').change(function () {
            if ($(this).val() == '1') {
                debugger;
                $("#freestyle").show();
                $("#template").hide();
                $("#fileExplorer").hide();
            }
            else if ($(this).val() == '2') {
                $("#freestyle").hide();
                $("#template").show();
                $("#fileExplorer").hide();

            }
            else {
                $("#freestyle").hide();
                $("#template").hide();
                $("#fileExplorer").show();
            }
        });

        DecoupledEditor
            .create(document.querySelector('.document-editor__editable'))
            .then(editor => {
                const toolbarContainer = document.querySelector('.document-editor__toolbar');

                toolbarContainer.appendChild(editor.ui.view.toolbar.element);
            })
            .catch(error => {
                console.error(error);
            });

        function save(successCallback) {
            if (!_$documentManagementInformationForm.valid()) {
                return;
            }

            var documentManagement = _$documentManagementInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _documentManagementsService.createOrEdit(
                documentManagement
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditDocumentManagementModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$documentManagementInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/DocumentManagements";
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