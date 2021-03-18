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
            $(".selectpicker").selectpicker();

            $("input[name='assignTask']").on('change', function (event, state) {
                if (event.target.checked) {
                    $("#agendatask").show();
                } else {
                    $("#agendatask").hide();
                }
            })
            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            //  $(".selectpicker").selectpicker();
            CKEDITOR.replace('notes', {
                /**
       Configure CKWebSpeech default settings, if this line is not added 
       by default starts with English-United States (en-us)
       **/
                //ckwebspeech = {
                //    'culture': 'en-us',
                //    'commandvoice': 'okay', // trigger command listener
                //    'commands': [            // action list
                //        // {'[action]': '['text to trigger action']'}
                //        { 'newline': 'new line' },
                //        { 'newparagraph': 'new paragraph' },
                //        { 'undo': 'undo' },
                //        { 'redo': 'redo' }
                //    ]
                //}
            });
            //ClassicEditor
            //    .create(document.querySelector('#AgendaMinute_Notes'))
            //    .then(editor => {
            //        console.log(editor);
            //    })
            //    .catch(error => {
            //        console.error(error);
            //    });
            //ClassicEditor
            //    .create(document.querySelector('#AgendaMinute_Notes'))
            //    .then(editor => {
            //        const toolbarContainer = document.querySelector('.document-editor__toolbar');

            //        toolbarContainer.appendChild(editor.ui.view.toolbar.element);
            //    })
            //    .catch(error => {
            //        console.error(error);
            //    });
            $('#agendatask').repeater({
                initEmpty: false,

                show: function () {
                    $(this).find('.date-picker').datetimepicker({
                        locale: abp.localization.currentLanguage.name,
                        format: 'L'
                    });
                    $(".selectpicker").selectpicker();

                    //  $(this).find(".selectpicker").selectpicker('destroy');
                  //  $('.selectpicker').selectpicker('refresh');
                    $(this).slideDown();

                },

                hide: function (deleteElement) {
                    debugger;

                    var agendaMinuteid = $(this).find("a").attr("id")
                    abp.message.confirm(
                        '',
                        app.localize('AreYouSure'),
                        function (isConfirmed) {
                            if (isConfirmed) {
                                _agendaMinutesService.delete({
                                    id: agendaMinuteid
                                }).done(function () {
                                    $(this).slideUp(deleteElement);
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                });
                            }
                        }
                    );

                }
            });

            //const Dashboard = Uppy.Dashboard;

            //const Webcam = Uppy.Webcam;
            //var options = {
            //    proudlyDisplayPoweredByUppy: false,
            //    target: "#drag-drop-area",
            //    inline: true,
            //    replaceTargetContent: true,
            //    showProgressDetails: true,
            //    note: 'No filetype restrictions.',
            //    height: 100,
            //    metaFields: [
            //        { id: 'name', name: 'Name', placeholder: 'file name' },
            //        { id: 'caption', name: 'Caption', placeholder: 'describe what the image is about' }
            //    ],
            //    browserBackButtonClose: true
            //}

            //var uppyDashboard = Uppy.Core({
            //    autoProceed: true,
            //    restrictions: {
            //        maxFileSize: 5000000, // 5mb
            //        maxNumberOfFiles: 1,
            //        minNumberOfFiles: 1
            //    }
            //});

            //uppyDashboard.use(Dashboard, options);
            //uppyDashboard.use(Webcam, { target: Dashboard });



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

        //function deleteAgendaMinute(agendaMinuteid) {
        //    abp.message.confirm(
        //        '',
        //        app.localize('AreYouSure'),
        //        function (isConfirmed) {
        //            if (isConfirmed) {
        //                _agendaMinutesService.delete({
        //                    id: agendaMinuteid
        //                }).done(function () {
        //                    abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                });
        //            }
        //        }
        //    );
        //}

        this.save = function () {
            if (!_$agendaMinuteInformationForm.valid()) {
                return;
            }
            debugger;
            agendaActivity = [];
            $("#Notes").val(CKEDITOR.instances.Notes.getData())
            var agendaMinute = _$agendaMinuteInformationForm.serializeFormToObject();
            debugger;
            for (i in agendaMinute.Repeated) {
                var json = {};
                json["Id"] = agendaMinute.Repeated[i].id || '';
                json["TaskDetail"] = agendaMinute.Repeated[i].taskDetail || '';
                json["TargetDate"] = agendaMinute.Repeated[i].targetDate || '';
                json["AssignedTo"] = agendaMinute.Repeated[i].assignedTo || '';

                agendaActivity.push(json);
            }
            agendaMinute.agendaActivity = agendaActivity,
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

