(function () {
    $(function () {
        var _objectivesService = abp.services.app.objectives;

        var _$objectiveInformationForm = $('form[name=ObjectiveInformationsForm]');
        _$objectiveInformationForm.validate();

        var _actionPlansService = abp.services.app.actionPlans;

        var _$actionPlanInformationForm = $('form[name=ActionPlanInformationsForm]');
        _$actionPlanInformationForm.validate();

        var _followUpsService = abp.services.app.followUps;

        var _$followUpInformationForm = $('form[name=FollowUpInformationsForm]');
        _$followUpInformationForm.validate();

        CKEDITOR.replace('description', {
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


        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'DD/MM/YYYY'
        });

        $('.repeater').repeater({
            initEmpty: false,



            show: function () {
                $('.date-picker').datetimepicker({
                    locale: abp.localization.currentLanguage.name,
                    format: 'DD/MM/YYYY'
                });

                $(".selectpicker").selectpicker();
                $(".Prog").ionRangeSlider({
                    min: 0,
                    max: 100,
                    // from: 550
                    grid: true,
                    prefix: "%"
                });

                $(this).slideDown();
            },

            hide: function (deleteElement) {
                if (confirm('Are you sure you want to delete this element?')) {
                    $(this).slideUp(deleteElement);
                }
            }
        });


        $(".Prog").ionRangeSlider({
            min: 0,
            max: 100,
            // from: 550
            grid: true,
            prefix: "%"
        });

        //$('.button-voice').on('click', function (e) {
        //    e.preventDefault();
        //    //  startVoiceRecognition();
        //    startButton();
        //});
        //var start_button = document.getElementById("start_button");
        //var start_img = document.getElementById("start_img");
        //var info = document.getElementById("info");
        //var create_email = false;
        //var final_transcript = '';
        //var recognizing = false;
        //var ignore_onend;
        //var start_timestamp;
        //if (!('webkitSpeechRecognition' in window)) {
        //    upgrade();
        //} else {
        //    start_button.style.display = 'inline-block';
        //    var recognition = new webkitSpeechRecognition();
        //    recognition.continuous = true;
        //    recognition.interimResults = true;

        //    recognition.onstart = function () {
        //        recognizing = true;
        //        showInfo('info_speak_now');
        //        start_img.src = '/common/images/mic-animate.gif';
        //    };

        //    recognition.onerror = function (event) {
        //        if (event.error == 'no-speech') {
        //            start_img.src = '/common/images/mic.gif';
        //            showInfo('info_no_speech');
        //            ignore_onend = true;
        //        }
        //        if (event.error == 'audio-capture') {
        //            start_img.src = '/common/images/mic.gif';
        //            showInfo('info_no_microphone');
        //            ignore_onend = true;
        //        }
        //        if (event.error == 'not-allowed') {
        //            if (event.timeStamp - start_timestamp < 100) {
        //                showInfo('info_blocked');
        //            } else {
        //                showInfo('info_denied');
        //            }
        //            ignore_onend = true;
        //        }
        //    };

        //    recognition.onend = function () {
        //        recognizing = false;
        //        if (ignore_onend) {
        //            return;
        //        }
        //        start_img.src = '/common/images/mic.gif';
        //        if (!final_transcript) {
        //            showInfo('info_start');
        //            return;
        //        }
        //        showInfo('');
        //        if (window.getSelection) {
        //            window.getSelection().removeAllRanges();
        //            var range = document.createRange();
        //            range.selectNode(document.getElementById('InternalAuditActivity_Description'));
        //            window.getSelection().addRange(range);
        //        }
        //        if (create_email) {
        //            create_email = false;
        //            createEmail();
        //        }
        //    };

        //    recognition.onresult = function (event) {
        //        var interim_transcript = '';
        //        if (typeof (event.results) == 'undefined') {
        //            recognition.onend = null;
        //            recognition.stop();
        //            upgrade();
        //            return;
        //        }
        //        for (var i = event.resultIndex; i < event.results.length; ++i) {
        //            if (event.results[i].isFinal) {
        //                final_transcript += event.results[i][0].transcript;
        //            } else {
        //                interim_transcript += event.results[i][0].transcript;
        //            }
        //        }
        //        //   final_transcript = capitalize(final_transcript);
        //        //  final_span.innerHTML = linebreak(final_transcript);
        //        // interim_span.innerHTML = linebreak(interim_transcript);
        //        $("#description").val(capitalize(final_transcript));
        //        $("#description").val(linebreak(final_transcript));

        //        // if (final_transcript || interim_transcript) {
        //        showButtons('inline-block');
        //        //}
        //    };
        //}

        //function upgrade() {
        //    start_button.style.visibility = 'hidden';
        //    showInfo('info_upgrade');
        //}

        //function startButton(event) {
        //    if (recognizing) {
        //        recognition.stop();
        //        return;
        //    }
        //    final_transcript = '';
        //    recognition.lang = abp.localization.currentLanguage.name;
        //    recognition.start();
        //    ignore_onend = false;
        //    //final_span.innerHTML = '';
        //    //interim_span.innerHTML = '';
        //    start_img.src = '/common/images/mic-slash.gif';
        //    showInfo('info_allow');
        //    showButtons('none');
        //    start_timestamp = event.timeStamp;
        //}

        //var two_line = /\n\n/g;
        //var one_line = /\n/g;
        //function linebreak(s) {
        //    return s.replace(two_line, '<p></p>').replace(one_line, '<br>');
        //}

        //var first_char = /\S/;
        //function capitalize(s) {
        //    return s.replace(first_char, function (m) { return m.toUpperCase(); });
        //}

        ////function createEmail() {
        ////    var n = final_transcript.indexOf('\n');
        ////    if (n < 0 || n >= 80) {
        ////        n = 40 + final_transcript.substring(40).indexOf(' ');
        ////    }
        ////    var subject = encodeURI(final_transcript.substring(0, n));
        ////    var body = encodeURI(final_transcript.substring(n + 1));
        ////    window.location.href = 'mailto:?subject=' + subject + '&body=' + body;
        ////}

        ////function copyButton() {
        ////    if (recognizing) {
        ////        recognizing = false;
        ////        recognition.stop();
        ////    }
        ////    copy_button.style.display = 'none';
        ////    copy_info.style.display = 'inline-block';
        ////    showInfo('');
        ////}

        ////function emailButton() {
        ////    if (recognizing) {
        ////        create_email = true;
        ////        recognizing = false;
        ////        recognition.stop();
        ////    } else {
        ////        createEmail();
        ////    }
        ////    email_button.style.display = 'none';
        ////    email_info.style.display = 'inline-block';
        ////    showInfo('');
        ////}


        //function showInfo(s) {
        //    if (s) {
        //        for (var child = info.firstChild; child; child = child.nextSibling) {
        //            if (child.style) {
        //                child.style.display = child.id == s ? 'inline' : 'none';
        //            }
        //        }
        //        info.style.visibility = 'visible';
        //    } else {
        //        info.style.visibility = 'hidden';
        //    }
        //}

        //var current_style;
        //function showButtons(style) {
        //    if (style == current_style) {
        //        return;
        //    }
        //    current_style = style;
        //    //copy_button.style.display = style;
        //    //email_button.style.display = style;
        //    //copy_info.style.display = 'none';
        //    //email_info.style.display = 'none';
        //}

        function save(successCallback) {
            if (!_$objectiveInformationForm.valid()) {
                return;
            }
            debugger;
            $("#description").val(CKEDITOR.instances.description.getData())
            var objective = _$objectiveInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _objectivesService.createOrEdit(
                objective
            ).done(function (data) {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditObjectiveModalSaved');
                $("#objectiveId").val(data);
                $(".card").show();
                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$objectiveInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                // window.location = "/App/Objectives";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });


        function savePlan() {
            if (!_$actionPlanInformationForm.valid()) {
                return;
            }
            ActionPlans = [];
            var actionPlan = _$actionPlanInformationForm.serializeFormToObject();
            debugger;
            for (i in actionPlan.Repeated) {
                var json = {};
                if (actionPlan.Repeated[i].planId != "") {
                    json["Id"] = actionPlan.Repeated[i].planId || '';

                }
                json["PlanDescription"] = actionPlan.Repeated[i].planDescription || '';
                json["TargetDate"] = actionPlan.Repeated[i].targetDate || '';
                json["RequiredResource"] = actionPlan.Repeated[i].requiredResource || '';
                json["EvaluationMethod"] = actionPlan.Repeated[i].evaluationMethod || '';
                ActionPlans.push(json);

                SelectedMember = [];

                for (j in actionPlan.Repeated[i].responsibility) {
                    //var json1 = {};
                    //json1["responsibility"] = actionPlan.Repeated[i].responsibility[j] || '';
                    SelectedMember.push(actionPlan.Repeated[i].responsibility[j]);
                    ActionPlans[i].Responsibility = SelectedMember;
                }
            }
            actionPlan.ActionPlans = ActionPlans;
            actionPlan.ObjectiveId = $("#objectiveId").val(),
                abp.ui.setBusy();
            _actionPlansService.createOrEdit(
                actionPlan
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditActionPlanModalSaved');


            }).always(function () {
                abp.ui.clearBusy();
            });
        }



        $('#saveBtnPlan').click(function () {
            savePlan()
        });


        function saveFollowup() {
            if (!_$followUpInformationForm.valid()) {
                return;
            }
            FollowUps = [];
            var followUp = _$followUpInformationForm.serializeFormToObject();
            debugger;
            for (i in followUp.Repeated1) {
                var json = {};
                if (followUp.Repeated1[i].followUpId != "") {
                    json["Id"] = followUp.Repeated1[i].followUpId || '';

                }
                json["Comments"] = followUp.Repeated1[i].comments || '';
                json["File"] = followUp.Repeated1[i].file || '';
                json["NextFollowUpDate"] = followUp.Repeated1[i].nextFollowUpDate || '';
                json["Progress"] = followUp.Repeated1[i].progress || '';
                json["CommentedBy"] = followUp.Repeated1[i].commentedBy || '';

                FollowUps.push(json);


            }
            followUp.FollowUps = FollowUps;
            followUp.ObjectiveId = $("#objectiveId").val(),

                abp.ui.setBusy();
            _followUpsService.createOrEdit(
                followUp
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditFollowUpModalSaved');


            }).always(function () {
                abp.ui.clearBusy();
            });
        }

        function clearForm() {
            _$followUpInformationForm[0].reset();
        }

        $('#saveBtnFollowup').click(function () {
            saveFollowup()

        });
        //window.setTimeout(function () {
        //    $.jsPanel({
        //        headerTitle: "Objective Hints",
        //        //    position: { top: 770, left: 15 },
        //        theme: "rebeccapurple",
        //        content: "<h3>Lorem ipsum dolor ...</h3><p>... sit amet, consetetur sadipscing elitr, sed diam nonumy eirmod tempor invidunt ut labore et dolore magna aliquyam erat, sed diam voluptua. At vero eos et accusam et justo duo dolores et ea rebum. Stet clita kasd gubergren, no sea takimata sanctus est Lorem ipsum dolor sit amet. Lorem ipsum dolor sit amet, consetetur sadipscing elitr, sed diam ...</p>",
        //        callback: function () {
        //            this.content.css("padding", "15px")
        //        }
        //    });
        //}, 1000);

    });
})();