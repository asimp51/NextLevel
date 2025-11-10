ï»¿(function () {
    $(function () {
        var _improvementProjectsService = abp.services.app.improvementProjects;

        var _$improvementProjectInformationForm = $('form[name=ImprovementProjectInformationsForm]');
        _$improvementProjectInformationForm.validate();

        var _ImprovementProjecttblTeamLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ImprovementProjects/TblTeamLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ImprovementProjects/_ImprovementProjectTblTeamLookupTableModal.js',
            modalClass: 'TblTeamLookupTableModal'
        }); var _ImprovementProjectuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ImprovementProjects/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ImprovementProjects/_ImprovementProjectUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        }); var _ImprovementProjectorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ImprovementProjects/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ImprovementProjects/_ImprovementProjectOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        }); var _ImprovementProjectprojectTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ImprovementProjects/ProjectTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ImprovementProjects/_ImprovementProjectProjectTypeLookupTableModal.js',
            modalClass: 'ProjectTypeLookupTableModal'
        }); var _ImprovementProjectprojectSubTypeLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ImprovementProjects/ProjectSubTypeLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ImprovementProjects/_ImprovementProjectProjectSubTypeLookupTableModal.js',
            modalClass: 'ProjectSubTypeLookupTableModal'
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

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
        $("#teamId").select2().on('select2:open', () => {

            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a id="addTeam" style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add Team</a>');
        })
        $(".select2-multiple").select2().on('select2:open', function (e) {
            // var data = e.params.data;

            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a id="' + this.id + '"style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })
        $(".select2-employee").select2({
            templateResult: formatState,
            templateSelection: formatState1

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



        var $validator = $("#my-wizard").validate({

            rules: {
                email: {
                    required: true,
                    email: "Your email address must be in the format of name@domain.com"
                },
                fname: {
                    required: true
                },
                lname: {
                    required: true
                },
                country: {
                    required: true
                },
                city: {
                    required: true
                },
                postal: {
                    required: true,
                    minlength: 4
                },
                wphone: {
                    required: true,
                    minlength: 10
                },
                hphone: {
                    required: true,
                    minlength: 10
                }
            },

            messages: {
                fname: "Please specify your First name",
                lname: "Please specify your Last name",
                email: {
                    required: "We need your email address to contact you",
                    email: "Your email address must be in the format of name@domain.com"
                }
            },

            highlight: function (element) {
                $(element).closest('.form-group').removeClass('has-success').addClass('has-error');
            },
            unhighlight: function (element) {
                $(element).closest('.form-group').removeClass('has-error').addClass('has-success');
            },
            errorElement: 'span',
            errorClass: 'help-block',
            errorPlacement: function (error, element) {
                if (element.parent('.input-group').length) {
                    error.insertAfter(element.parent());
                } else {
                    error.insertAfter(element);
                }
            }
        });



        // switch style change
        $('input[name="isTeam"]').change(function () {
            debugger;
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


        function getAllTasks(improvementProject) {
            var Budget = [];
            debugger;
            $.each(improvementProject, function (i, val) {
                //NewPurchaseItemExist = {
                //    "ResultType": $("#resultType" + i).val(),//_Data.variantcode,
                //    "ResultTypeName": $("#resultTypeName" + i).val(),//_Data.variantcode,
                //    "StartValue": $("#startValue" + i).val(),//_Data.variantcode,
                //    "TargetValue": $("#targetValue" + i).val(),//_Data.variantcode,
                //    "AssignedTo": $("#AssignedTo" + i).val(),//_Data.variantcode,

                //};


                console.log(val);
                Budget.push(val);
            });

            return Budget;
        }
        // Dual Listbox
        var listBoxes = $(".dual-listbox");

        listBoxes.each(function () {
            var $this = $(this);
            // get titles
            var availableTitle = ($this.attr("data-available-title") != null) ? $this.attr("data-available-title") : "Available options";
            var selectedTitle = ($this.attr("data-selected-title") != null) ? $this.attr("data-selected-title") : "Selected options";

            // get button labels
            var addLabel = ($this.attr("data-add") != null) ? $this.attr("data-add") : "Add";
            var removeLabel = ($this.attr("data-remove") != null) ? $this.attr("data-remove") : "Remove";
            var addAllLabel = ($this.attr("data-add-all") != null) ? $this.attr("data-add-all") : "Add All";
            var removeAllLabel = ($this.attr("data-remove-all") != null) ? $this.attr("data-remove-all") : "Remove All";

            // get options
            //var options = [];
            //$this.children("option").each(function () {
            //    var value = $(this).val();
            //    var label = $(this).text();
            //    options.push({
            //        text: label,
            //        value: value
            //    });
            //});

            // get search option
            var search = "false"; //($this.attr("data-search") != null) ? $this.attr("data-search") : "";

            // init dual listbox
            var dualListBox = new DualListbox($this.get(0), {
                addEvent: function (value) {
                    console.log(value);
                },
                removeEvent: function (value) {
                    console.log(value);
                },
                availableTitle: availableTitle,
                selectedTitle: selectedTitle,
                addButtonText: addLabel,
                removeButtonText: removeLabel,
                addAllButtonText: addAllLabel,
                removeAllButtonText: removeAllLabel,
                //  options: options,
            });
            debugger;
            if (search == "false") {
                dualListBox.search.classList.add("dual-listbox__search--hidden");
            }


        });


        $('#OpenTblTeamLookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjecttblTeamLookupTableModal.open({ id: improvementProject.teamId, displayName: improvementProject.tblTeamTeamName }, function (data) {
                _$improvementProjectInformationForm.find('input[name=tblTeamTeamName]').val(data.displayName);
                _$improvementProjectInformationForm.find('input[name=teamId]').val(data.id);
            });
        });

        $('#ClearTblTeamTeamNameButton').click(function () {
            _$improvementProjectInformationForm.find('input[name=tblTeamTeamName]').val('');
            _$improvementProjectInformationForm.find('input[name=teamId]').val('');
        });

        $('#OpenUserLookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjectuserLookupTableModal.open({ id: improvementProject.projectManagerId, displayName: improvementProject.userName }, function (data) {
                _$improvementProjectInformationForm.find('input[name=userName]').val(data.displayName);
                _$improvementProjectInformationForm.find('input[name=projectManagerId]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$improvementProjectInformationForm.find('input[name=userName]').val('');
            _$improvementProjectInformationForm.find('input[name=projectManagerId]').val('');
        });

        $('#OpenUser2LookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjectuserLookupTableModal.open({ id: improvementProject.projectApproverId, displayName: improvementProject.userName2 }, function (data) {
                _$improvementProjectInformationForm.find('input[name=userName2]').val(data.displayName);
                _$improvementProjectInformationForm.find('input[name=projectApproverId]').val(data.id);
            });
        });

        $('#ClearUserName2Button').click(function () {
            _$improvementProjectInformationForm.find('input[name=userName2]').val('');
            _$improvementProjectInformationForm.find('input[name=projectApproverId]').val('');
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjectorganizationUnitLookupTableModal.open({ id: improvementProject.departmentId, displayName: improvementProject.organizationUnitDisplayName }, function (data) {
                _$improvementProjectInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$improvementProjectInformationForm.find('input[name=departmentId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$improvementProjectInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$improvementProjectInformationForm.find('input[name=departmentId]').val('');
        });

        $('#OpenUser3LookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjectuserLookupTableModal.open({ id: improvementProject.responsibilityId, displayName: improvementProject.userName3 }, function (data) {
                _$improvementProjectInformationForm.find('input[name=userName3]').val(data.displayName);
                _$improvementProjectInformationForm.find('input[name=responsibilityId]').val(data.id);
            });
        });

        $('#ClearUserName3Button').click(function () {
            _$improvementProjectInformationForm.find('input[name=userName3]').val('');
            _$improvementProjectInformationForm.find('input[name=responsibilityId]').val('');
        });

        $('#OpenProjectTypeLookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjectprojectTypeLookupTableModal.open({ id: improvementProject.projectTypeId, displayName: improvementProject.projectTypeName }, function (data) {
                _$improvementProjectInformationForm.find('input[name=projectTypeName]').val(data.displayName);
                _$improvementProjectInformationForm.find('input[name=projectTypeId]').val(data.id);
            });
        });

        $('#ClearProjectTypeNameButton').click(function () {
            _$improvementProjectInformationForm.find('input[name=projectTypeName]').val('');
            _$improvementProjectInformationForm.find('input[name=projectTypeId]').val('');
        });

        $('#OpenProjectSubTypeLookupTableButton').click(function () {

            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();

            _ImprovementProjectprojectSubTypeLookupTableModal.open({ id: improvementProject.projectSubTypeId, displayName: improvementProject.projectSubTypeName }, function (data) {
                _$improvementProjectInformationForm.find('input[name=projectSubTypeName]').val(data.displayName);
                _$improvementProjectInformationForm.find('input[name=projectSubTypeId]').val(data.id);
            });
        });

        $('#ClearProjectSubTypeNameButton').click(function () {
            _$improvementProjectInformationForm.find('input[name=projectSubTypeName]').val('');
            _$improvementProjectInformationForm.find('input[name=projectSubTypeId]').val('');
        });



        function save(successCallback) {
            if (!_$improvementProjectInformationForm.valid()) {
                return;
            }
            //if ($('#ImprovementProject_TeamId').prop('required') && $('#ImprovementProject_TeamId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('TblTeam')));
            //    return;
            //}
            if ($('#ImprovementProject_ProjectManagerId').prop('required') && $('#ImprovementProject_ProjectManagerId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#ImprovementProject_ProjectApproverId').prop('required') && $('#ImprovementProject_ProjectApproverId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            //if ($('#ImprovementProject_DepartmentId').prop('required') && $('#ImprovementProject_DepartmentId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
            //    return;
            //}
            //if ($('#ImprovementProject_ResponsibilityId').prop('required') && $('#ImprovementProject_ResponsibilityId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
            //    return;
            //}
            //if ($('#ImprovementProject_ProjectTypeId').prop('required') && $('#ImprovementProject_ProjectTypeId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('ProjectType')));
            //    return;
            //}
            //if ($('#ImprovementProject_ProjectSubTypeId').prop('required') && $('#ImprovementProject_ProjectSubTypeId').val() == '') {
            //    abp.message.error(app.localize('{0}IsRequired', app.localize('ProjectSubType')));
            //    return;
            //}
            var ProjectResources = [];
            var ProjectGoal = [];
            var WeekDay = [];

            $("#description").val(CKEDITOR.instances.description.getData())
            $("#ProjectResources :selected").each(function () {
                ProjectResources.push(this.value);
            });
            $("#ProjectGoal :selected").each(function () {
                ProjectGoal.push(this.value);
            });
            $('[name="DayId"]').each(function (i, e) {
                if ($(e).is(':checked')) {
                    //  var comma = areaofinterest.length === 0 ? '' : ',';
                    WeekDay.push(e.value); //(comma + e.value);
                }
            });


            var improvementProject = _$improvementProjectInformationForm.serializeFormToObject();
            improvementProject.ProjectBudget = getAllTasks(improvementProject.Repeated);
            improvementProject.ProjectResources = getAllTasks(improvementProject.Repeated1),
                improvementProject.ProjectGoal = ProjectGoal,
                improvementProject.ProjectDay = WeekDay

            abp.ui.setBusy();
            _improvementProjectsService.createOrEdit(
                improvementProject
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditImprovementProjectModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        //$('#bootstrap-wizard-1').bootstrapWizard({
        //    'tabClass': 'form-wizard',
        //    'onNext': function (tab, navigation, index) {
        //        var $valid = $("#wizard-1").valid();
        //        debugger;
        //        if (!$valid) {
        //            $validator.focusInvalid();
        //            return false;
        //        } else {
        //            $('#bootstrap-wizard-1').find('.form-wizard').children('li').eq(index - 1).addClass(
        //                'complete');
        //            $('#bootstrap-wizard-1').find('.form-wizard').children('li').eq(index - 1).find('.step')
        //                .html('<i class="fa fa-check"></i>');
        //        }
        //    },
        //    'onTabClick': function (tab, navigation, index) {
        //        // Disable the posibility to click on tabs
        //        return false;
        //    },

        //    onTabShow: function (tab, navigation, index) {
        //        var $total = navigation.find('li').length;
        //        var $current = index + 1;
        //        var $percent = ($current / $total) * 100;
        //        $('#bootstrap-wizard-1 .progress-bar').css({ width: $percent + '%' });
        //        var wizard = navigation.closest('#bootstrap-wizard-1');

        //        // If it's the last tab then hide the last button and show the finish instead
        //        if ($current >= $total) {
        //            $(wizard).find('.btn-next').hide();
        //            $(wizard).find('.btn-finish').show();
        //        } else {
        //            $(wizard).find('.btn-next').show();
        //            $(wizard).find('.btn-finish').hide();
        //        }
        //    }
        //});

        $(document).on("click", '#addTeam', function () {
            _createOrEditModal.open();
        });

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblTeams/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TblTeams/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTblTeamModal'
        });
        function clearForm() {
            _$improvementProjectInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                window.location = "/App/ImprovementProjects";
            });
        });
        $(document).on("change", "#teamId", function () {
            //alert($(this).val())
            debugger;
            $this = this.value;

            var teamid = $("#TeamIdsave").val()
            $.ajax({
                url: abp.appPath + "App/ImprovementProjects/GetTeamPic",
                type: 'POST',
                datatype: 'html',
                data: { id: $this },
                success: function (data) {
                    $(".project-members").show();

                    $(".project-members").html("");
                    $(".project-members").html(data);
                }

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