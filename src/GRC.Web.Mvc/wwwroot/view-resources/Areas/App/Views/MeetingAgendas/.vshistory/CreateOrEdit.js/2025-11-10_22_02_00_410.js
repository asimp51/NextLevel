ï»¿(function () {
    $(function () {
        var _meetingAgendasService = abp.services.app.meetingAgendas;

        var _$meetingAgendaInformationForm = $('form[name=MeetingAgendaInformationsForm]');
        _$meetingAgendaInformationForm.validate();

        var _MeetingAgendaltMeetingTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/MeetingAgendas/LTMeetingTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/MeetingAgendas/_MeetingAgendaLTMeetingTypeLookupTableModal.js',
            modalClass: 'LTMeetingTypeLookupTableModal'
        });

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        $('#OpenLTMeetingTypeLookupTableButton').click(function () {

            var meetingAgenda = _$meetingAgendaInformationForm.serializeFormToObject();

            _MeetingAgendaltMeetingTypeLookupTableModal.open({ id: meetingAgenda.ltMeetingTypeId, displayName: meetingAgenda.ltMeetingTypeMeetingTypeName }, function (data) {
                _$meetingAgendaInformationForm.find('input[name=ltMeetingTypeMeetingTypeName]').val(data.displayName);
                _$meetingAgendaInformationForm.find('input[name=ltMeetingTypeId]').val(data.id);
            });
        });

        $('#ClearLTMeetingTypeMeetingTypeNameButton').click(function () {
            _$meetingAgendaInformationForm.find('input[name=ltMeetingTypeMeetingTypeName]').val('');
            _$meetingAgendaInformationForm.find('input[name=ltMeetingTypeId]').val('');
        });

        $('#kt_repeater_1').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {
                $(this).slideDown();
            },

            hide: function (deleteElement) {
                if (confirm('Are you sure you want to delete this element?')) {
                    $(this).slideUp(deleteElement);
                }
            }
        });

        function save(successCallback) {
            if (!_$meetingAgendaInformationForm.valid()) {
                return;
            }
            if ($('#ltMeetingTypeId').prop('required') && $('#ltMeetingTypeId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('LTMeetingType')));
                return;
            }
            Agenda = [];
            var meetingAgenda = _$meetingAgendaInformationForm.serializeFormToObject();
            meetingAgenda.LTMeetingTypeId = $("#ltMeetingTypeId").val();
            for (i in meetingAgenda.Repeated0) {
                var json = {};
                json["Id"] = meetingAgenda.Repeated0[i].id == "" ? null : meetingAgenda.Repeated0[i].id || '';
                json["MeetingAgenda"] = meetingAgenda.Repeated0[i].MeetingAgenda || '';
                json["LTMeetingTypeId"] = meetingAgenda.LTMeetingTypeId || '';
                Agenda.push(json);
            }

            meetingAgenda = Agenda,
                abp.ui.setBusy();
            _meetingAgendasService.createOrEdit(
                meetingAgenda
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditMeetingAgendaModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$meetingAgendaInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/MeetingAgendas";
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