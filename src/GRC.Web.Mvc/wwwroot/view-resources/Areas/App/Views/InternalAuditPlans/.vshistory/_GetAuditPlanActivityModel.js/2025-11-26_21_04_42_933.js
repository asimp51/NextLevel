(function ($) {
    debugger;
    app.modals.CreateOrEditAuditActivityModal = function () {

        var _modalManager;
        var _$internalAuditActivitiesTable = $('#InternalAuditActivitiesTable');

        var _internalAuditActivitiesService = abp.services.app.internalAuditActivities;

        var _$internalAuditActivityInformationForm = null
        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditActivities.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditActivities.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditActivities.Delete')
        };


        this.init = function (modalManager) {
            debugger;

            $(document).on("click", ".optiontime", function (e) {
                debugger;
                var id = this.id
                if (id == "1") {//if it is create page
                    $('textarea[name=description]').val("Lunch Break")
                }
                if (id == "2") {//if it is create page
                    $('textarea[name=description]').val("Opening Meeting")
                }
                if (id == "3") {//if it is create page
                    $('textarea[name=description]').val("Coffee Break")
                }
                if (id == "4") {//if it is create page
                    $('textarea[name=description]').val("Closing Meeting")
                }
                if (id == "5") {//if it is create page
                    $('textarea[name=description]').val("Auditor Meeting")
                }
                if (id == "6") {//if it is create page
                    $('textarea[name=description]').val("Auditor Private Time")
                }
                if (id == "7") {//if it is create page
                    $('textarea[name=description]').val("Facility Visit")
                }

            });
            _modalManager = modalManager;
            var modal = _modalManager.getModal();

            _$internalAuditActivityInformationForm = modal.find('form[name=InternalAuditActivityInformationsForm]');
            _$internalAuditActivityInformationForm.validate();
            //modal.find('.date-time-picker').datetimepicker({
            //    locale: abp.localization.currentLanguage.name,
            //    format: 'L'
            //});
            function formatState(state) {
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
            modal.find("#department").select2();
            
            modal.find("#MemberedActivityAuditTeam").select2({
                templateResult: formatState,
                templateSelection: formatState1

            });

            // Initialize Flatpickr time picker for Start and End Time (time only, no date)
            app.initFlatpickrTimeOnly(modal.find('#InternalAuditActivity_StartTime,#InternalAuditActivity_EndTime'), {
                timePicker: true,
                time_24hr: true,
                dateFormat: 'H:i',
                mode: 'single',
                allowInput: true,
                noCalendar: true  // Time picker only, no calendar
            });

            //$('.button-voice').on('click', function (e) {
            //    e.preventDefault();
            //  //  startVoiceRecognition();
            //    startButton();
            //});
            ///** SPEECH WEB API **/
            ////if (!('webkitSpeechRecognition' in window)) {
            ////    $('.button-voice').hide();
            ////} else {
            ////    $('.button-voice').fadeOut('slow/400/fast', function () {
            ////        $('.button-voice').fadeIn('slow/400/fast', function () {

            ////        });
            ////    });

            ////    const SpeechRecognition = webkitSpeechRecognition;
            ////    const SpeechGrammarList = webkitSpeechGrammarList;
            ////    const SpeechRecognitionEvent = webkitSpeechRecognitionEvent;
            ////    const recognition = new SpeechRecognition();
            ////    const speechRecognitionList = new SpeechGrammarList();

            ////    recognition.lang = abp.localization.currentLanguage.name; //(language == 'bh-en') ? 'en' : 'ar';
            ////    recognition.interimResults = true;
            ////    recognition.continuous = true; 
            ////    recognition.maxAlternatives = 1;
            ////    recognition.onresult = function (e) {
            ////        const result = e.results[e.results.length - 1][0].transcript;
            ////        updateResult(result);
            ////    }
            ////    recognition.onerror = function (e) {
            ////        //console.error(e);
            ////        updateErrorResult(e);
            ////    }

            ////    recognition.onend = function (e) {
            ////        //console.log('recognition end.');
            ////    }

            ////    var updateResult = function (result) {
            ////        $("#InternalAuditActivity_Description").val(result);
            ////   //     showSearchResults(result);
            ////    }
            ////    var updateErrorResult = function (result) {
            ////        //$(searchBoxSelector).val('Please Try again');
            ////    }

            ////    var startVoiceRecognition = function () {
            ////        recognition.start();
            ////    }
            ////}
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
            //     //   final_transcript = capitalize(final_transcript);
            //      //  final_span.innerHTML = linebreak(final_transcript);
            //       // interim_span.innerHTML = linebreak(interim_transcript);
            //        $("#InternalAuditActivity_Description").val(capitalize(final_transcript));
            //        $("#InternalAuditActivity_Description").val(linebreak(final_transcript));

            //       // if (final_transcript || interim_transcript) {
            //            showButtons('inline-block');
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

            modal.find("#MemberedAuditor,#MemberedAuditTeam").select2({
                templateResult: formatState,
                templateSelection: formatState1

            });
            //   modal.find("#MemberedActivityAuditor,#MemberedActivityAuditTeam").selectpicker()

            modal.find(".modal-title").append(" - " + $("#hfInternalAuditPlanActivity_DayDate").val())
            function editInternalAuditActivity(Id, planId) {
                debugger;
                _modalManager.setBusy(true);

                $.ajax({
                    url: abp.appPath + "App/InternalAuditActivities/GetAuditPlanActivityVC",
                    type: 'POST',
                    datatype: 'html',
                    data: { id: Id, auditPlanid: planId, aSId: $("#InternalAuditPlan_InternalAuditScheduleId").val() },
                    success: function (data) {
                        _modalManager.setBusy(false);

                        $("#addeditActivity").html("");
                        $("#addeditActivity").html(data);
                        _$internalAuditActivityInformationForm = modal.find('form[name=InternalAuditActivityInformationsForm]');
                        _$internalAuditActivityInformationForm.validate();
                        $("#MemberedActivityAuditTeam").select2({
                            templateResult: formatState,
                            templateSelection: formatState

                        });
                        $("#department").select2();

                        // Initialize Flatpickr time picker
                        app.initFlatpickrSingle($('#InternalAuditActivity_StartTime,#InternalAuditActivity_EndTime'), {
                            timePicker: true,
                            timePicker24Hour: true,
                            dateFormat: 'H:i',
                            mode: 'single',
                            allowInput: true,
                            noCalendar: true
                        });
                        _modalManager.getModal().animate({
                            'scrollTop': $(".anidiv").offset().top
                        }, 500);
                       // _modalManager.animate({ scrollTop: 0 }, 'slow');

                        //$('html, body').animate({
                        //    'scrollTop': $(".anidiv").offset().top
                        //}, 500);
                    }



                });
            }


            function save(successCallback) {
                //debugger;
                //if (!_$internalAuditActivityInformationForm.valid()) {
                //    return;
                //}
                debugger;
                //$('#Activity_InternalAuditScheduleId').val()
                var MemberedOrganizationUnit = [];// $('#MemberedOrganizationUnits').find('option').map(function () { return this.value }).get().join(", ");
                var MemberedActivityAuditTeam = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");
                var MemberedActivityAuditor = [];// $('#MemberedOrganizationUnits').find('option').map(function () { return this.value }).get().join(", ");

                $("#MemberedActivityAuditor :selected").each(function () {
                    MemberedActivityAuditor.push(this.value);
                });
                $("#department :selected").each(function () {
                    MemberedOrganizationUnit.push(this.value);
                });
                $("#MemberedActivityAuditTeam :selected").each(function () {
                    MemberedActivityAuditTeam.push(this.value);
                });
                debugger;
                var internalAuditActivity = _$internalAuditActivityInformationForm.serializeFormToObject();
                internalAuditActivity.InternalAuditPlanId = $("#internalAuditPlanIdFilter").val();
                internalAuditActivity.InternalAuditScheduleId = $('#InternalAuditPlan_InternalAuditScheduleId').val()
                var internalauditplan = $("#internalAuditPlanIdFilter").val();
                //    $("#InternalAuditActivity_Description").val(CKEDITOR.instances.InternalAuditActivity_Description.getData());
                internalAuditActivity.Description = $("#InternalAuditActivity_Description").val();

                internalAuditActivity.StartT = $("#InternalAuditActivity_StartTime").val();
                internalAuditActivity.isFinished = $("#isFinished").val();

                internalAuditActivity.EndT = $("#InternalAuditActivity_EndTime").val();
                internalAuditActivity.MemberedActivityAuditor = MemberedActivityAuditor;
                internalAuditActivity.MemberedActivityAuditTeam = MemberedActivityAuditTeam;
                internalAuditActivity.MemberedOrganizationUnit = MemberedOrganizationUnit;
                
                internalAuditActivity.DayDate = $("#hfInternalAuditPlanActivity_DayDate").val();

                _modalManager.setBusy(true);
                _internalAuditActivitiesService.createOrEdit(
                    internalAuditActivity
                ).done(function (data) {
                    abp.notify.success(app.localize('SavedSuccessfully'));
                    //  _modalManager.close();
                //   abp.event.trigger('app.createOrEditInternalAuditActivityModalSaved');
                //    abp.event.trigger('app.CheckSendNotified', { planId: internalauditplan });

                   // abp.event.trigger('app.PlanNotified');
                    if (typeof (successCallback) === 'function') {
                        debugger;
                        successCallback();
                    }
                }).always(function () {
                    _modalManager.setBusy(false);
                });
            }


            //abp.event.on('app.CheckSendNotified', function (pid) {

            //    abp.ui.setBusy();
            //    //   e.preventDefault()

            //    $.ajax({
            //        url: abp.appPath + "App/InternalAuditActivities/GetSendNotified",
            //        type: 'POST',
            //        datatype: 'html',
            //        data: { auditPlanid: pid.planId },
            //        success: function (data) {
            //            abp.ui.clearBusy();
            //            if (data.result) {
            //                debugger;
            //                $("#Planviewer").show();
            //            }
                      
            //        }
            //    });


            //});


            abp.event.on('app.UpdateActivity', function (pid) {

                abp.ui.setBusy();
                //   e.preventDefault()

                $.ajax({
                    url: abp.appPath + "App/InternalAuditActivities/GetAuditPlanActivityVC",
                    type: 'POST',
                    datatype: 'html',
                    data: { auditPlanid: pid.id, aSId: $("#InternalAuditPlan_InternalAuditScheduleId").val()},
                    success: function (data) {
                        abp.ui.clearBusy();

                        $("#addeditActivity").html("");
                        $("#addeditActivity").html(data);
                        _$internalAuditActivityInformationForm = modal.find('form[name=InternalAuditActivityInformationsForm]');
                        _$internalAuditActivityInformationForm.validate();
                        $("#MemberedActivityAuditTeam").select2({
                            templateResult: formatState,
                            templateSelection: formatState1

                        });
                        $("#department").select2();
                        debugger
                        // Initialize Flatpickr time picker
                        app.initFlatpickrTimeOnly(modal.find('#InternalAuditActivity_StartTime,#InternalAuditActivity_EndTime'), {
                            timePicker: true,
                            time_24hr: true,
                            dateFormat: 'H:i',
                            mode: 'single',
                            allowInput: true,
                            noCalendar: true  // Time picker only, no calendar
                        });
                        getInternalAuditActivities();

                    }
                });


            });

            $(document).on("click", "#saveBtnA", function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                if (!e) var e = window.event
                e.cancelBubble = true;
                if (e.stopPropagation) e.stopPropagation()
                $("#isFinished").val(false)
                save(function () {

                    var id = $('#id').val()
                    abp.event.trigger('app.UpdateActivity', { id: id, aSId: $("#InternalAuditPlan_InternalAuditScheduleId").val() });

                });
            });

            abp.event.on('app.Updateplan', function (data) {
                abp.ui.setBusy();
                //   e.preventDefault()

                $.ajax({
                    url: abp.appPath + "App/InternalAuditPlans/GetDays",
                    type: 'POST',
                    datatype: 'html',
                    data: { Startdate: data.Startdate, Enddate: data.Enddate, planId: data.planId },
                    success: function (result) {
                        debugger;
                        abp.ui.clearBusy();

                        $("#planActivities").html("");
                        $("#planActivities").html(result);

                        // Initialize Flatpickr for dynamically loaded date pickers (single date, not range)
                        app.initFlatpickrSingle('.date-picker', {
                            allowFutureDate: true,
                            dateFormat: 'd/m/Y'
                        });
                        if ($("#Planview").val() == "0") {
                            debugger;
                            $("#Planviewer").show()
                        }
                        //$('.add').click(function (e) {
                        //    if (!_$internalAuditPlanInformationForm.valid()) {
                        //        return;
                        //    }
                        //    debugger;
                        //    var id = this.id;

                        //    if ($("input[name='" + id + "InternalAuditPlanActivity_DayDate']").val() == "") {
                        //        ($("div[name='" + id + "invalid-feedback']")).show()
                        //        return false;
                        //    }
                        //    else {
                        //        ($("div[name='" + id + "invalid-feedback']")).hide()
                        //        _createModal.open({ id: null, auditPlanid: $("#id").val() });
                        //        $("#hfInternalAuditPlanActivity_DayDate").val("")
                        //        $("#hfInternalAuditPlanActivity_DayDate").val($("input[name='" + id + "InternalAuditPlanActivity_DayDate']").val())
                        //    }
                        //    //     _createModal.open({ id: null, auditPlanid: $("#id").val() });


                        //});

                    }
                    //   window.location = "/App/InternalAuditActivities";
                });


            });


            $(document).on("click", '#saveAndFinish', function (e) {
                e.stopImmediatePropagation();

                e.preventDefault();
                if (!e) var e = window.event
                e.cancelBubble = true;
                if (e.stopPropagation) e.stopPropagation()

                $('#isFinished').val(true);
                var id = $('#id').val()

                save(function () {
                    _modalManager.close();
                    debugger;

                    var startdate = $('#InternalAuditPlan_StartDate').val()
                    var enddate = $('#InternalAuditPlan_EndDate').val()
                    abp.event.trigger('app.Updateplan', { Startdate: startdate, Enddate: enddate, planId: id });

                });
            });


            $('#saveAndNewBtnA').click(function () {
                save(function () {
                  //  getInternalAuditActivities()
                    if (!$('input[name=id]').val()) {//if it is create page
                        clearForm();
                    }
                });
            });

            function clearForm() {
                _$internalAuditActivityInformationForm[0].reset();
            }

            //var getDateFilter = function (element) {
            //    if (element.data("DateTimePicker").date() == null) {
            //        return null;
            //    }
            //    return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
            //}
            //          var dataTable = _$internalAuditActivitiesTable.DataTable({
            //              paging: true,
            //              serverSide: true,
            //              processing: true,
            //              ajax: function (data, callback, settings) {
            //                  debugger
            //                  var filter = $('#InternalAuditActivitiesSearchForm').serializeFormToObject(true);
            //                  filter.maxResultCount = data.length;
            //                  filter.skipCount = data.start;

            //                  abp.ui.setBusy(_$internalAuditActivitiesTable);
            //                  _internalAuditActivitiesService.getAll(filter).done(function (result) {
            //                      callback({
            //                          recordsTotal: result.totalCount,
            //                          recordsFiltered: result.totalCount,
            //                          data: result.items
            //                      });
            //                  }).always(function () {
            //                      abp.ui.clearBusy(_$internalAuditActivitiesTable);
            //                  });

            //              },
            //              //listAction: {
            //              //    ajaxFunction: _internalAuditActivitiesService.getAll,
            //              //    inputFilter: function () {
            //              //        return {

            //              //            internalAuditPlanIdFilter: $('#ActivityInternalAuditPlanId').val()
            //              //            //        filter: $('#InternalAuditActivitiesTableFilter').val(),
            //              //            //        minStartTimeFilter: getDateFilter($('#MinStartTimeFilterId')),
            //              //            //        maxStartTimeFilter: getDateFilter($('#MaxStartTimeFilterId')),
            //              //            //        minEndTimeFilter: getDateFilter($('#MinEndTimeFilterId')),
            //              //            //        maxEndTimeFilter: getDateFilter($('#MaxEndTimeFilterId')),
            //              //            //        descriptionFilter: $('#DescriptionFilterId').val(),
            //              //            //        minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
            //              //            //        maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val()
            //              //        };
            //              //    }
            //              //},
            //              responsive: true,
            //              pageLength: 25,
            //              order: [[2, 'asc']],
            //              drawCallback: function (settings) {
            //                  var api = this.api();
            //                  var rows = api.rows({ page: 'current' }).nodes();
            //                  var last = null;

            //                  api.column(2, { page: 'current' }).data().each(function (group, i) {
            //                      if (last !== group) {

            //                          $(rows).eq(i).before(
            //                              '<tr class="group"><td colspan="5" style="BACKGROUND-COLOR:#9B784E;font-weight:700;color:#FFF;">' + moment(group).format('MMMM Do YYYY') + '</td></tr>'
            //                          );

            //                          last = group;
            //                      }
            //                  });
            //              },

            //              columnDefs: [


            //                  {
            //                      targets: 0,
            //                      data: "internalAuditActivity.startTime",
            //                      name: "startTime",
            //                      format: 'HH:mm A'
            //                      //render: function (startTime) {
            //                      //    debugger;
            //                      //    if (startTime) {
            //                      //        return moment(startTime).format('HH:mm');
            //                      //    }
            //                      //    return "";
            //                      //}

            //                  },
            //                  {
            //                      targets: 1,
            //                      data: "internalAuditActivity.endTime",
            //                      name: "endTime",
            //                      format: 'HH:mm A'
            //                      //render: function (endTime) {
            //                      //    if (endTime) {
            //                      //        return moment(endTime).format('hh:mm');
            //                      //    }
            //                      //    return "";
            //                      //}

            //                  },
            //                  {
            //                      targets: 2,
            //                      visible: false,
            //                      data: "internalAuditActivity.dayDate",
            //                      name: "dayDate",
            //                      render: function (dayDate) {
            //                          if (dayDate) {
            //                              return moment(dayDate).format('MMMM Do YYYY');
            //                          }
            //                          return "";
            //                      }
            //                  },
            //                  {
            //                      targets: 3,
            //                      data: "internalAuditActivity.description",
            //                      name: "description"
            //                  },
            //                  {
            //                      // width: 120, 
            //                      targets: 4,
            //                      data: "internalAuditActivity.id",
            //                      name: "id",
            //                      orderable: false,
            //                      render: function (data, type, full, meta) {
            //                          return '\
            //	<div class="dropdown action-button">\
            //                           <ul class="dropdown-menu" x-placement="bottom-start" style ="position: absolute; will-change: transform; top: 0px; left: 0px; transform: translate3d(-5px, 28px, 0px);" >\
            //                       <li display="'+ _permissions.edit + '"><a class="js-edit" data-template-id=' + full.internalAuditActivity.id + '>' + app.localize('Edit') + '</a></li>\
            //                         <li display="'+ _permissions.delete + '"><a class="js-delete" data-template-id=' + full.internalAuditActivity.id + '>' + app.localize('Delete') + '</a></li>\
            //                        </ul >\
            //                    <button class="btn btn-primary btn-sm dropdown-toggle btn-brand" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">\
            //                    <i class="fa fa-cog"></i> Actions <span class="caret"></span>\
            //                       </button></div >\
            //';
            //                      },
            //                      //rowAction: {
            //                      //    cssClass: 'btn btn-brand dropdown-toggle',
            //                      //    text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
            //                      //    items: [
            //                      //        {

            //                      //            text: app.localize('View'),
            //                      //            action: function (data) {
            //                      //                window.location = "/App/InternalAuditActivities/ViewInternalAuditActivity/" + data.record.internalAuditActivity.id;
            //                      //            }
            //                      //        },
            //                      //        {
            //                      //            text: app.localize('Edit'),
            //                      //            visible: function () {
            //                      //                return _permissions.edit;
            //                      //            },
            //                      //            action: function (data) {
            //                      //                window.location = "/App/InternalAuditActivities/CreateOrEdit/" + data.record.internalAuditActivity.id;
            //                      //            }
            //                      //        },
            //                      //        {
            //                      //            text: app.localize('Delete'),
            //                      //            visible: function () {
            //                      //                return _permissions.delete;
            //                      //            },
            //                      //            action: function (data) {
            //                      //                deleteInternalAuditActivity(data.record.internalAuditActivity);
            //                      //            }
            //                      //        }]
            //                      //}
            //                  },

            //              ],



            //          });

            var dataTable = _$internalAuditActivitiesTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                bFilter: false,

                listAction: {
                    ajaxFunction: _internalAuditActivitiesService.getAll,
                    inputFilter: function () {
                        return {

                            internalAuditPlanIdFilter: $('#internalAuditPlanIdFilter').val()
                            //        filter: $('#InternalAuditActivitiesTableFilter').val(),
                            //        minStartTimeFilter: getDateFilter($('#MinStartTimeFilterId')),
                            //        maxStartTimeFilter: getDateFilter($('#MaxStartTimeFilterId')),
                            //        minEndTimeFilter: getDateFilter($('#MinEndTimeFilterId')),
                            //        maxEndTimeFilter: getDateFilter($('#MaxEndTimeFilterId')),
                            //        descriptionFilter: $('#DescriptionFilterId').val(),
                            //        minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
                            //        maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val()
                        };
                    }
                },
               // responsive: true,
                pageLength: 25,
                order: [[2, 'asc'], [0, "asc"]],
                drawCallback: function (settings) {
                    var api = this.api();
                    var rows = api.rows({ page: 'current' }).nodes();
                    var last = null;

                    api.column(2, { page: 'current' }).data().each(function (group, i) {
                        if (last !== group) {

                            $(rows).eq(i).before(
                                '<tr class="group"><td colspan="6" style="font-weight:bold">' + moment(group).format('MMMM Do YYYY') + '</td></tr>'
                            );

                            last = group;
                        }
                    });
                },

                columnDefs: [


                    {
                        targets: 0,
                        data: "internalAuditActivity.startTime",
                        name: "startTime",
                      //  type: 'datetime',
                      //  format: 'h:mm A'
                        render: function (startTime) {
                            if (startTime) {
                                return startTime.substring(0, 5); // 04:30:00

                            }
                            return "";
                        }

                    },
                    {
                        targets: 1,
                        data: "internalAuditActivity.endTime",
                        name: "endTime",
                       // format: 'hh:mm'
                        render: function (endTime) {
                            if (endTime) {
                                return endTime.substring(0, 5); // 04:30:00
                            }
                            return "";
                        }

                    },
                    {
                        targets: 2,
                        data: "internalAuditActivity.dayDate",
                        name: "dayDate",
                        visible:false,
                        render: function (dayDate) {
                            if (dayDate) {
                                return moment(dayDate).format('MMMM Do YYYY');
                            }
                            return "";
                        }
                    },
                    {
                        targets: 3,
                        data: "internalAuditActivity.description",
                        name: "description"
                    },
                    {
                        targets: 4,
                        data: "auditors",
                        name: "auditors"
                    },
                    {
                        targets: 5,
                        data: "organizationUnit",
                        name: "auditee"
                    },
                    {
                        width: 40,
                        targets: -1,
                        data: null,
                        orderable: false,
                        autoWidth: false,
                        defaultContent: '',
                        render: function (data, type, full, meta) {
                            return `
                            <div class='d-flex demo'>
                            <a href='javascript:void(0);' class='btn btn-sm  btn-icon btn-inline-block mr-1 deletedata' data-id='${full.internalAuditActivity.id}'">
                                 <i class=\"fal fa-trash\"></i>
                             </a>
                            <a class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata'  data-id='${full.internalAuditActivity.id}' data-planid='${full.internalAuditActivity.internalAuditPlanId}'">
                                 <i class=\"fal fa-edit\"></i>
                            </a>
                      
                        </div>`;

                        },
                        //                  render: function (data, type, full, meta) {
                        //                      return '\
                        //	<div class="dropdown action-button">\
                        //                           <ul class="dropdown-menu" x-placement="bottom-start" style ="position: absolute; will-change: transform; top: 0px; left: 0px; transform: translate3d(-5px, 28px, 0px);" >\
                        //                       <li display="'+ _permissions.edit + '"><a  onclick="editInternalAuditActivity(' + full.internalAuditActivity.id, full.internalAuditActivity.internalAuditPlanId + ')">' + app.localize('Edit') + '</a></li>\
                        //                         <li display="'+ _permissions.delete + '"><a onclick="deleteInternalAuditActivity(' + full.internalAuditActivity + ')">' + app.localize('Delete') + '</a></li>\
                        //                        </ul >\
                        //                    <button class="btn btn-primary btn-sm dropdown-toggle btn-brand" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">\
                        //                    <i class="fa fa-cog"></i> Actions <span class="caret"></span>\
                        //                       </button></div >\
                        //';
                        //                  },
                    //    rowAction: {
                    //        cssClass: 'btn btn-brand dropdown-toggle',
                    //        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                    //        items: [
                    //            //{

                    //            //    text: app.localize('View'),
                    //            //    action: function (data) {
                    //            //        window.location = "/App/InternalAuditActivities/ViewInternalAuditActivity/" + data.record.internalAuditActivity.id;
                    //            //    }
                    //            //},
                    //            {
                    //                text: app.localize('Edit'),
                    //                visible: function () {
                    //                    return _permissions.edit;
                    //                },
                    //                action: function (data) {
                    //                    editInternalAuditActivity(data.record.internalAuditActivity.id, data.record.internalAuditActivity.internalAuditPlanId);
                    //                }
                    //            },
                    //            {
                    //                text: app.localize('Delete'),
                    //                visible: function () {
                    //                    return _permissions.delete;
                    //                },
                    //                action: function (data) {
                    //                    deleteInternalAuditActivity(data.record.internalAuditActivity);
                    //                }
                    //            }]
                    //    }
                    },

                ],



            });

            // Order by the grouping
            $('#InternalAuditActivitiesTable tbody').on('click', 'tr.group', function () {
                var currentOrder = table.order()[0];
                if (currentOrder[0] === groupColumn && currentOrder[1] === 'asc') {
                    table.order([groupColumn, 'desc']).draw();
                }
                else {
                    table.order([groupColumn, 'asc']).draw();
                }
            });
            function getInternalAuditActivities() {
                dataTable.ajax.reload();
            }

            $("#InternalAuditActivitiesTable").on("click", ".deletedata", function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                var button = $(this);
                var id = button.attr("data-id");
                deleteInternalAuditActivity(id);
            });
            $(document).on("click", ".editdata", function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
                debugger;

                var button = $(this);
                var id = button.attr("data-id");
                var planid = button.attr("data-planid");
                var department = button.attr("data-department");
                editInternalAuditActivity(id,planid,department);
            });
            function deleteInternalAuditActivity(Activity) {
                debugger;
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _internalAuditActivitiesService.delete({
                                id: Activity
                            }).done(function () {
                                getInternalAuditActivities(true);
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        }
                    }
                );
            }


            //     CKEDITOR.replace('InternalAuditActivity_Description', {
            //         /**
            //Configure CKWebSpeech default settings, if this line is not added 
            //by default starts with English-United States (en-us)
            //**/
            //         //ckwebspeech = {
            //         //    'culture': 'en-us',
            //         //    'commandvoice': 'okay', // trigger command listener
            //         //    'commands': [            // action list
            //         //        // {'[action]': '['text to trigger action']'}
            //         //        { 'newline': 'new line' },
            //         //        { 'newparagraph': 'new paragraph' },
            //         //        { 'undo': 'undo' },
            //         //        { 'redo': 'redo' }
            //         //    ]
            //         //}
            //     });

            $("#InternalAuditActivitiesTable").on("click", ".js-edit", function () {
                var button = $(this);
                var id = button.attr("data-template-id");
                _modalManager.close();
                _editModal.open({ id: id });
            });

            _$internalAuditActivitiesTable.resize();



        };


    };

})(jQuery);

var _editModal = new app.ModalManager({
    viewUrl: abp.appPath + "App/InternalAuditActivities/GetAuditPlanActivityModel",
    scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InternalAuditPlans/_GetAuditPlanActivityModel.js",
    modalClass: "CreateOrEditAuditActivityModal"
});


