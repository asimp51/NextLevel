(function ($) {
    app.modals.CreateOrEditAgendaMinuteModal = function () {

        var _agendaMinutesService = abp.services.app.agendaMinutes;

        var _modalManager;
        var _$agendaMinuteInformationForm = null;



        this.init = function (modalManager) {
            _modalManager = modalManager;
            debugger;
            //$("[name='assignTask']").bootstrapSwitch();
            //$("input[name='assignTask']").on('switchChange.bootstrapSwitch', function (event, state) {
            //    if (state) {
            //        $("#kt_repeater_2").show();
            //    } else {
            //        $("#kt_repeater_2").hide();
            //    }
            //})
             $("input[name='assignTask']").on('change', function (event, state) {
                 if (event.target.checked) {
                    $("#kt_repeater_2").show();
                } else {
                    $("#kt_repeater_2").hide();
                }
            })
            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            $(".selectpicker").selectpicker()

            $('#kt_repeater_2').repeater({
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

            const Dashboard = Uppy.Dashboard;
           
            const Webcam = Uppy.Webcam;
            var options = {
                proudlyDisplayPoweredByUppy: false,
                target: "#drag-drop-area",
                inline: true,
                replaceTargetContent: true,
                showProgressDetails: true,
                note: 'No filetype restrictions.',
                height: 100,
                metaFields: [
                    { id: 'name', name: 'Name', placeholder: 'file name' },
                    { id: 'caption', name: 'Caption', placeholder: 'describe what the image is about' }
                ],
                browserBackButtonClose: true
            }

            var uppyDashboard = Uppy.Core({
                autoProceed: true,
                restrictions: {
                    maxFileSize: 5000000, // 5mb
                    maxNumberOfFiles: 1,
                    minNumberOfFiles: 1
                }
            });

            uppyDashboard.use(Dashboard, options);
            uppyDashboard.use(Webcam, { target: Dashboard });
        


            _$agendaMinuteInformationForm = _modalManager.getModal().find('form[name=AgendaMinuteInformationsForm]');
            _$agendaMinuteInformationForm.validate();
        };

        //$("input[name='assignTask']").on('switchChange.bootstrapSwitch', function (event, state) {
        //    if (state) {
        //        alert("hello")
        //    } else {
        //        alert("hello not")
        //    }
        //})
        this.save = function () {
            if (!_$agendaMinuteInformationForm.valid()) {
                return;
            }

            var agendaMinute = _$agendaMinuteInformationForm.serializeFormToObject();

            _modalManager.setBusy(true);
            _agendaMinutesService.createOrEdit(
                agendaMinute
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditAgendaMinuteModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        };
    };
})(jQuery);