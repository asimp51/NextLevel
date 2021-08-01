(function () {
    $(function () {
        var _objectivesService = abp.services.app.objectives;

        var _$objectiveInformationForm = $('form[name=ObjectiveInformationsForm]');
        _$objectiveInformationForm.validate();
        $(document).on("click", '#addTeam', function () {
            _createOrEditModal.open();
        });
        var _ObjectiveobjectiveLevelLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/ObjectiveLevelLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveObjectiveLevelLookupTableModal.js',
            modalClass: 'ObjectiveLevelLookupTableModal'
        }); var _ObjectiveorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        }); var _ObjectiveuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        }); var _ObjectivetblTeamLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Objectives/TblTeamLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Objectives/_ObjectiveTblTeamLookupTableModal.js',
            modalClass: 'TblTeamLookupTableModal'
        });

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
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



        $('#OpenObjectiveLevelLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectiveobjectiveLevelLookupTableModal.open({ id: objective.objectiveLevelId, displayName: objective.objectiveLevelLevelName }, function (data) {
                _$objectiveInformationForm.find('input[name=objectiveLevelLevelName]').val(data.displayName);
                _$objectiveInformationForm.find('input[name=objectiveLevelId]').val(data.id);
            });
        });

        $('#ClearObjectiveLevelLevelNameButton').click(function () {
            _$objectiveInformationForm.find('input[name=objectiveLevelLevelName]').val('');
            _$objectiveInformationForm.find('input[name=objectiveLevelId]').val('');
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectiveorganizationUnitLookupTableModal.open({ id: objective.organizationUnitId, displayName: objective.organizationUnitDisplayName }, function (data) {
                _$objectiveInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$objectiveInformationForm.find('input[name=organizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$objectiveInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$objectiveInformationForm.find('input[name=organizationUnitId]').val('');
        });

        $('#OpenUserLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectiveuserLookupTableModal.open({ id: objective.userId, displayName: objective.userName }, function (data) {
                _$objectiveInformationForm.find('input[name=userName]').val(data.displayName);
                _$objectiveInformationForm.find('input[name=userId]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$objectiveInformationForm.find('input[name=userName]').val('');
            _$objectiveInformationForm.find('input[name=userId]').val('');
        });

        $('#OpenTblTeamLookupTableButton').click(function () {

            var objective = _$objectiveInformationForm.serializeFormToObject();

            _ObjectivetblTeamLookupTableModal.open({ id: objective.teamId, displayName: objective.tblTeamTeamName }, function (data) {
                _$objectiveInformationForm.find('input[name=tblTeamTeamName]').val(data.displayName);
                _$objectiveInformationForm.find('input[name=teamId]').val(data.id);
            });
        });
        function formatState(state) {
            debugger;
            if (!state.id) {
                return state.text;
            }
            var profileId = (state.element.title == "" ? null : state.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
            );
            return $state;

        }
        function formatState1(state) {
            debugger;
            if (!state.id) {
                return state.text;
            }
            var profileId = (state.element.title == "" ? null : state.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;
            var $state = $(
                '<span><img class="profile-image-sm rounded-circle" /> <span></span></span>'
            );

            // Use .text() instead of HTML string concatenation to avoid script injection issues
            $state.find("span").text(state.text);
            $state.find("img").attr("src", profilePicture);

            return $state;
        }
        $("#userId").select2({
            templateResult: formatState,
            templateSelection: formatState1

        });
        $("#organizationUnitId").select2().on('select2:open', () => {


            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })
        $("#userId").select2().on('select2:open', () => {


            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })
        $("#teamId").select2().on('select2:open', () => {

            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a id="addTeam" style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add Team</a>');
        })

        $('#ClearTblTeamTeamNameButton').click(function () {
            _$objectiveInformationForm.find('input[name=tblTeamTeamName]').val('');
            _$objectiveInformationForm.find('input[name=teamId]').val('');
        });


        $('#bootstrap-wizard-1').bootstrapWizard({
            'tabClass': 'form-wizard',
            'onNext': function (tab, navigation, index) {
                var $valid = $("#wizard-1").valid();
                debugger;
                if (!$valid) {
                    //$validator.focusInvalid();
                    return false;
                } else {
                    $('#bootstrap-wizard-1').find('.form-wizard').children('li').eq(index - 1).addClass(
                        'complete');
                    $('#bootstrap-wizard-1').find('.form-wizard').children('li').eq(index - 1).find('.step')
                        .html('<i class="fal fa-check"></i>');
                }
            },
            'onTabClick': function (tab, navigation, index) {
                // Disable the posibility to click on tabs
                return false;
            },

            onTabShow: function (tab, navigation, index) {
                var $total = navigation.find('li').length;
                var $current = index + 1;
                var $percent = ($current / $total) * 100;
                $('#bootstrap-wizard-1 .progress-bar').css({ width: $percent + '%' });
                var wizard = navigation.closest('#bootstrap-wizard-1');

                // If it's the last tab then hide the last button and show the finish instead
                if ($current >= $total) {
                    $(wizard).find('.btn-next').hide();
                    $(wizard).find('.btn-finish').show();
                    $("#description").val(CKEDITOR.instances.description.getData())
                    var objective = _$objectiveInformationForm.serializeFormToObject();
                    objective.DepartmentName = $("#organizationUnitId option:selected").html(),
                        objective.ResposibleName = $("#userId option:selected").html(),
                        objective.TeamName = $("#teamId option:selected").html(),

                        objective.agendaTask = getAllTasks(objective.Repeated);
                    debugger;

                    $.ajax({
                        type: "POST",
                        url: abp.appPath + 'App/Objectives/GetReport',
                        dataType: "html",
                        //   contentType: "application/json; charset=utf-8",
                        //     async: false,
                        data: { obj: objective },
                        success: function (data) {
                            debugger;
                            $("#AllTasks").html("");
                            $("#AllTasks").html(data);
                            //  $("#form2")[0].reset();
                        },
                        error: function (data) {


                        }
                    });


                } else {
                    $(wizard).find('.btn-next').show();
                    $(wizard).find('.btn-finish').hide();
                }
            }
        });


        // switch style change
        $('input[name="isTeam"]').change(function () {
            $this = $(this);

            if ($this.attr('value') === "1") {
                $("#Department").show();
                $("#User").show();
                $("#Team").hide();
            } else if ($this.attr('value') === "2") {
                $("#Department").hide();
                $("#User").hide();
                $("#Team").show();
            }

        });

        $('input[name="isQuarterly"]').change(function () {
            //alert($(this).val())
            $this = $(this);

            if ($this.attr('value') === "2") {
                $("#From").show();
                $("#To").show();
                $("#Period").hide();
            } else if ($this.attr('value') === "1") {
                $("#From").hide();
                $("#To").hide();
                $("#Period").show();
            }

        });

        function getAllTasks(objective) {
            var Tasks = [];
            debugger;
            $.each(objective, function (i, val) {

                val.AssignedToName = $("select[name='Repeated[" + i + "][assignedTo]'] option:selected").html();
                val.Score = $("select[name='Repeated[" + i + "][resultType]'] option:selected").html();

                //NewPurchaseItemExist = {
                //    "ResultType": $("#resultType" + i).val(),//_Data.variantcode,
                //    "ResultTypeName": $("#resultTypeName" + i).val(),//_Data.variantcode,
                //    "StartValue": $("#startValue" + i).val(),//_Data.variantcode,
                //    "TargetValue": $("#targetValue" + i).val(),//_Data.variantcode,
                //    "AssignedTo": $("#AssignedTo" + i).val(),//_Data.variantcode,

                //};

                debugger;
                console.log(val);
                Tasks.push(val);
            });

            return Tasks;
        }



        function save(successCallback) {
            if (!_$objectiveInformationForm.valid()) {
                return;
            }
            if ($('#Objective_ObjectiveLevelId').prop('required') && $('#Objective_ObjectiveLevelId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('ObjectiveLevel')));
                return;
            }
            if ($('#Objective_OrganizationUnitId').prop('required') && $('#Objective_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#Objective_UserId').prop('required') && $('#Objective_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#Objective_TeamId').prop('required') && $('#Objective_TeamId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('TblTeam')));
                return;
            }
            debugger;
            $("#description").val(CKEDITOR.instances.description.getData())

            var objective = _$objectiveInformationForm.serializeFormToObject();
            objective.agendaTask = getAllTasks(objective.Repeated);

            abp.ui.setBusy();
            _objectivesService.createOrEdit(
                objective
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditObjectiveModalSaved');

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
                window.location = "/App/Objectives";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });



        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblTeams/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeams/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamModal'
        });

    });
})();
$(document).ready(function () {
    $('.nav-tabs > li a[title]').tooltip();

    //Wizard
    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {

        var target = $(e.target);

        if (target.parent().hasClass('disabled')) {
            return false;
        }
    });

    $(".next-step").click(function (e) {

        var active = $('.wizard .nav-tabs li.active');
        active.next().removeClass('disabled');
        nextTab(active);

    });
    $(".prev-step").click(function (e) {

        var active = $('.wizard .nav-tabs li.active');
        prevTab(active);

    });
});

function nextTab(elem) {
    $(elem).next().find('a[data-toggle="tab"]').click();
}
function prevTab(elem) {
    $(elem).prev().find('a[data-toggle="tab"]').click();
}


$('.nav-tabs').on('click', 'li', function () {
    $('.nav-tabs li.active').removeClass('active');
    $(this).addClass('active');
});


