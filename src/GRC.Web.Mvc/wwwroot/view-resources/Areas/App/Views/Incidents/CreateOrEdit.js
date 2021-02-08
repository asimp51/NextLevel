(function () {
    $(function () {
        var _incidentsService = abp.services.app.incidents;

        var _$incidentInformationForm = $('form[name=IncidentInformationsForm]');
        _$incidentInformationForm.validate();

        var _IncidentuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        }); var _IncidentincidentCategoryLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Incidents/IncidentCategoryLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Incidents/_IncidentIncidentCategoryLookupTableModal.js',
            modalClass: 'IncidentCategoryLookupTableModal'
        });

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('#OpenUserLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentuserLookupTableModal.open({ id: incident.assignee, displayName: incident.userName }, function (data) {
                _$incidentInformationForm.find('input[name=userName]').val(data.displayName);
                _$incidentInformationForm.find('input[name=assignee]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$incidentInformationForm.find('input[name=userName]').val('');
            _$incidentInformationForm.find('input[name=assignee]').val('');
        });

        $('#OpenIncidentCategoryLookupTableButton').click(function () {

            var incident = _$incidentInformationForm.serializeFormToObject();

            _IncidentincidentCategoryLookupTableModal.open({ id: incident.incidentCategoryId, displayName: incident.incidentCategoryCategoryName }, function (data) {
                _$incidentInformationForm.find('input[name=incidentCategoryCategoryName]').val(data.displayName);
                _$incidentInformationForm.find('input[name=incidentCategoryId]').val(data.id);
            });
        });

        $('#ClearIncidentCategoryCategoryNameButton').click(function () {
            _$incidentInformationForm.find('input[name=incidentCategoryCategoryName]').val('');
            _$incidentInformationForm.find('input[name=incidentCategoryId]').val('');
        });


        var editor = new Quill('#kt_forms_widget_2_editor', {
            modules: { toolbar: '#kt_forms_widget_2_editor' },
            theme: 'snow'
        });



        function save(successCallback) {
            if (!_$incidentInformationForm.valid()) {
                return;
            }
            if ($('#Incident_Assignee').prop('required') && $('#Incident_Assignee').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#Incident_IncidentCategoryId').prop('required') && $('#Incident_IncidentCategoryId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('IncidentCategory')));
                return;
            }

            var incident = _$incidentInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _incidentsService.createOrEdit(
                incident
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditIncidentModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$incidentInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/Incidents";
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