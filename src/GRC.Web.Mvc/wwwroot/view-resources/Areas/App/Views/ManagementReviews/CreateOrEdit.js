(function () {
    $(function () {
        var _managementReviewsService = abp.services.app.managementReviews;
        var _managementReviewAgendasService = abp.services.app.managementReviewAgendas;
        var _meetingAttendeesService = abp.services.app.meetingAttendees;
        var _managementReviewParticipantsService = abp.services.app.managementReviewParticipants;

        var _$managementReviewInformationForm = $('form[name=ManagementReviewInformationsForm]');
        _$managementReviewInformationForm.validate();

        //$(".date-picker").flatpickr({
        //    enableTime: true,
        //    dateFormat: "m/d/Y H:i",
        //});
        $('.date-picker').daterangepicker({
            "showDropdowns": true,
            "showWeekNumbers": true,
            timePicker: true,
            // "timePicker24Hour": true,
            "autoApply": true,
            //    startDate: $("#ManagementReview_StartTime").val(),
            //     endDate: $("#ManagementReview_EndTime").val(),
            locale: {
                format: 'DD/MM/YYYY hh:mm a'
            },
            ranges: {
                'Today': [moment().local(), moment().local()],

            },


            "alwaysShowCalendars": true,
            "applyButtonClasses": "btn-default shadow-0",
            "cancelClass": "btn-success shadow-0"
        }, function (start, end, label) {
            debugger;
            $("#ManagementReview_StartTime").val(start.format('DD/MM/YYYY hh:mm a'));
            $("#ManagementReview_EndTime").val(end.format('DD/MM/YYYY hh:mm a'));
            date1 = new Date(start);
            date2 = new Date(end);
            var milli_secs = date1.getTime() - date2.getTime();

            // Convert the milli seconds to Days 
            var days = milli_secs / (1000 * 3600 * 24);
            //document.getElementById("ans").innerHTML =
            $("#ManagmentReview_Duration").val((Math.round(Math.abs(days))));
            //var days = moment().diff(start, 'days');
            //alert(days)
            console.log('New date range selected: ' + start.format('YYYY-MM-DD') + ' to ' + end.format('YYYY-MM-DD') + ' (predefined range: ' + label + ')');
        });

        //$('.date-picker').datetimepicker({
        //    locale: abp.localization.currentLanguage.name,
        //    format: 'DD/MM/YYYY hh:mm a'
        //});
        //function formatState(item) {
        //    if (typeof item.children != 'undefined') {

        //        var s = $(item.element).find('option').length - $(item.element).find('option:selected').length;
        //        // My optgroup element
        //        var el = $('<span class="my_select2_optgroup' + (s ? '' : ' my_select2_optgroup_selected') + '">' + item.text + '</span>');

        //        // Click event
        //        el.click(function () {
        //            // Select all optgroup child if there aren't, else deselect all
        //            $('#Participant').find('optgroup[label="' + $(this).text() + '"] option').prop(
        //                'selected',
        //                $(item.element).find('option').length - $(item.element).find('option:selected').length
        //            );
        //            // Trigger change event + close dropdown
        //            $('#Participant').change();
        //            $('#Participant').select2('close');
        //        });

        //        // Hover events to properly manage display 
        //        el.mouseover(function () {
        //            $('li.select2-results__option--highlighted').removeClass('select2-results__option--highlighted');
        //        });
        //        el.hover(function () {
        //            el.addClass('my_select2_optgroup_hovered');
        //        }, function () {
        //            el.removeClass('my_select2_optgroup_hovered');
        //        });
        //        return el;
        //    }
        //    if (!item.id) {
        //        return item.text;
        //    }
        //    var profileId = (item.element.title == "" ? null : item.element.title)
        //    var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + item.id + "&profilePictureId=" + profileId;

        //    var $state = $(
        //        '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + item.text + '</span>'
        //    );
        //    return $state;

        //}


        //function formatState1(item) {
        //    if (typeof item.children != 'undefined') {

        //        var s = $(item.element).find('option').length - $(item.element).find('option:selected').length;
        //        // My optgroup element
        //        var el = $('<span class="my_select2_optgroup' + (s ? '' : ' my_select2_optgroup_selected') + '">' + item.text + '</span>');

        //        // Click event
        //        el.click(function () {
        //            // Select all optgroup child if there aren't, else deselect all
        //            $('#Invitess').find('optgroup[label="' + $(this).text() + '"] option').prop(
        //                'selected',
        //                $(item.element).find('option').length - $(item.element).find('option:selected').length
        //            );
        //            // Trigger change event + close dropdown
        //            $('#Invitess').change();
        //            $('#Invitess').select2('close');
        //        });

        //        // Hover events to properly manage display 
        //        el.mouseover(function () {
        //            $('li.select2-results__option--highlighted').removeClass('select2-results__option--highlighted');
        //        });
        //        el.hover(function () {
        //            el.addClass('my_select2_optgroup_hovered');
        //        }, function () {
        //            el.removeClass('my_select2_optgroup_hovered');
        //        });
        //        return el;
        //    }
        //    if (!item.id) {
        //        return item.text;
        //    }
        //    var profileId = (item.element.title == "" ? null : item.element.title)
        //    var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + item.id + "&profilePictureId=" + profileId;

        //    var $state = $(
        //        '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + item.text + '</span>'
        //    );
        //    return $state;

        //}


        $("#meetingTypeId").select2().on('select2:open', () => {


            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })

        $("#organizationUnitId").select2().on('select2:open', () => {


            //   $("#" + this.id + "_select2").find('.select2-results').append('<li class="active-result"><a class="btn btn-blue btn-xs addcriteria">Add New data</a></li>');
            $(".select2-results:not(:has(a))").append('<a style="float:right;margin-top: 4px;margin-bottom: 4px;" href="#" class="btn btn-sm btn-warning waves-effect waves-themed">Add New</a>');
        })

        //$("#Participant").select2({
        //    templateResult: formatState,
        //    templateSelection: formatState,
        //    placeholder: $("#IsEdit").val() == "true" ? app.localize('SelectAttendees') : app.localize('SelectInvitees')

        //});
        //$("#Invitess").select2({
        //    templateResult: formatState1,
        //    templateSelection: formatState1,
        //    placeholder: $("#IsEdit").val() == "true" ? app.localize('SelectAttendees') : app.localize('SelectInvitees')

        //});

        //$('#Participant').on('select2:select', function (e) {

        //    var data = e.params.data;
        //    if ($("#IsEdit").val() == "true") {
        //        json = {};
        //        json["ParticipantId"] = data.id;
        //        json["ManagementReviewId"] = $("#id").val();
        //        abp.ui.setBusy();
        //        _managementReviewParticipantsService.createOrEdit(
        //            json
        //        ).done(function () {
        //            abp.notify.info(app.localize('SavedSuccessfully'));
        //            // abp.event.trigger('app.createOrEditMeetingAttendeeModalSaved');

        //            //if (typeof (successCallback) === 'function') {
        //            //    successCallback();
        //            //}
        //        }).always(function () {
        //            abp.ui.clearBusy();
        //        });
        //    }

        //});

        function InvitessonNodeChecked(args) {
            if (args.action === 'uncheck') {
                args.data
                if ($("#IsEdit").val() == "true") {
                    _meetingAttendeesService.delete({
                        id: data.id
                    }).done(function () {
                        //  getMeetingAttendees(true);
                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                    });
                }
            }
            else if (args.action === 'check') {
                if ($("#IsEdit").val() == "true") {
                    json = {};
                    json["UserId"] = data.id;
                    json["ManagementReviewId"] = $("#id").val();
                    abp.ui.setBusy();
                    _meetingAttendeesService.createOrEdit(
                        json
                    ).done(function () {
                        abp.notify.info(app.localize('SavedSuccessfully'));
                        // abp.event.trigger('app.createOrEditMeetingAttendeeModalSaved');

                        //if (typeof (successCallback) === 'function') {
                        //    successCallback();
                        //}
                    }).always(function () {
                        abp.ui.clearBusy();
                    });
                }
            }
        }
        //$('#Invitess').on('select2:select', function (e) {

        //    var data = e.params.data;
        //    if ($("#IsEdit").val() == "true") {
        //        json = {};
        //        json["UserId"] = data.id;
        //        json["ManagementReviewId"] = $("#id").val();
        //        abp.ui.setBusy();
        //        _meetingAttendeesService.createOrEdit(
        //            json
        //        ).done(function () {
        //            abp.notify.info(app.localize('SavedSuccessfully'));
        //            // abp.event.trigger('app.createOrEditMeetingAttendeeModalSaved');

        //            //if (typeof (successCallback) === 'function') {
        //            //    successCallback();
        //            //}
        //        }).always(function () {
        //            abp.ui.clearBusy();
        //        });
        //    }

        //});
        //$('#Participant').on('select2-selecting', function (e) {
        //    debugger;
        //    var $select = $(this);
        //    if (e.val == undefined) {
        //        e.preventDefault();
        //        var childIds = $.map(e.choice.children, function (child) {
        //            return child.id;
        //        });
        //        $select.select2('val', $select.select2('val').concat(childIds));
        //        $select.select2('close');
        //    }
        //});

        function ParticipantonNodeChecked(args) {
            if (args.action === 'uncheck') {
                if ($("#IsEdit").val() == "true") {
                    _managementReviewParticipantsService.delete({
                        id: data.id
                    }).done(function () {
                        //  getMeetingAttendees(true);
                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                    });
                }
            }
            else if (args.action === 'check') {
                if ($("#IsEdit").val() == "true") {
                    json = {};
                    json["ParticipantId"] = data.id;
                    json["ManagementReviewId"] = $("#id").val();
                    abp.ui.setBusy();
                    _managementReviewParticipantsService.createOrEdit(
                        json
                    ).done(function () {
                        abp.notify.info(app.localize('SavedSuccessfully'));
                        // abp.event.trigger('app.createOrEditMeetingAttendeeModalSaved');

                        //if (typeof (successCallback) === 'function') {
                        //    successCallback();
                        //}
                    }).always(function () {
                        abp.ui.clearBusy();
                    });
                }
                //console.log('Node checked:', args.data);
            }
        }
        //$('#Participant').on('select2:unselect', function (e) {
        //    debugger
        //    var data = e.params.data;
        //    if ($("#IsEdit").val() == "true") {
        //        _managementReviewParticipantsService.delete({
        //            id: data.id
        //        }).done(function () {
        //            //  getMeetingAttendees(true);
        //            abp.notify.success(app.localize('SuccessfullyDeleted'));
        //        });
        //    }
        //});

        //$('#Invitess').on('select2:unselect', function (e) {
        //    debugger
        //    var data = e.params.data;
        //    if ($("#IsEdit").val() == "true") {
        //        _meetingAttendeesService.delete({
        //            id: data.id
        //        }).done(function () {
        //            //  getMeetingAttendees(true);
        //            abp.notify.success(app.localize('SuccessfullyDeleted'));
        //        });
        //    }
        //});

        //$(document).on('focusout', '.meetingAgenda', function (event) {
        //    debugger;
        //    event.stopImmediatePropagation();
        //    var param = $("#meetingTypeId").val();
        //    var id = $(this).parent().parent().parent().parent().parent().find("input[id='AgendaId'").val();
        //    //id = id.substring(13);
        //    var MRid = parseInt($("#id").val());
        //    abp.ui.setBusy();
        //    _managementReviewAgendasService.createOrEdit({
        //        id: id,
        //        managementReviewId: MRid ,
        //        meetingAgenda: this.value
        //    }).done(function () {
        //        debugger;
        //        abp.notify.info(app.localize('SavedSuccessfully'));
        //        abp.event.trigger('app.UpdateAgenda', { meetingtypeId: param, id: MRid});

        //       // abp.event.trigger('app.createOrEditManagementReviewAgendaModalSaved');
        //     //   $("div[id='ion']").show();
        //      //  $("a[class='addNote']").show();
        //     //   $("a")[1].style.visibility = "visible";

        //    }).always(function () {
        //        abp.ui.clearBusy();
        //    });
        //});

        abp.event.on('app.UpdateAgenda', function (data) {
            UpdateAgenda(data);
        });
        function UpdateAgenda(data) {
            debugger;
            abp.ui.setBusy();

            $.ajax({
                url: abp.appPath + "App/ManagementReviews/GetAgenda",
                type: 'POST',
                datatype: 'html',
                data: { meetingtypeId: $("#meetingTypeId").val(), id: $("#id").val(), isEdit: data.IsEdit, IsDraft: data.IsDraft },
                success: function (data) {
                    abp.ui.clearBusy();

                    $("#ManagementAgenda").html("");
                    $("#ManagementAgenda").html(data);
                    $('#kt_repeater_1').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                            debugger;
                            //  var id = $(this).find("a")[1].id;
                            $(this).find("a")[1].style.visibility = "hidden";
                            $(this).find("input[id='AgendaId'").attr("value", "0");

                            $(this).find("div[id='ion']").hide();
                            $(this).find(".is-valid").attr("id", "");
                            $(this).find(".is-valid").attr("value", "");
                            $(this).find(".is-valid").removeClass("is-valid");


                            var repeaterItems = $('span[id="increment"]').length;
                            $(this).find("span[id='increment'").text(repeaterItems);
                            var id = $(this).find("a")[1].id;
                            $(this).find("a[id='" + id + "'").attr('id', "0");

                            //  $(this).find("a[class='addNote'").val(0);

                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            debugger
                            var params = [this];
                            var id = $(this).find("a")[1].id;
                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;
                            var innettext = this.innerText;
                            abp.message.confirm(
                                '',
                                app.localize('AreYouSure'),
                                function (isConfirmed) {
                                    if (isConfirmed) {
                                        if (id == "0") {
                                            $(this).slideUp(deleteElement);

                                        }
                                        else {
                                            _managementReviewAgendasService.delete({
                                                id: id
                                            }).done(function () {
                                                $(this).slideUp(deleteElement);
                                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                                for (let i = 0; i < repeaterItems; i++) {
                                                    if ((parseInt(innettext) - 1) == i) {
                                                        //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else if ((parseInt(innettext) - 1) < i) {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                                    }
                                                    else {
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                        $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                                    }
                                                    // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                                }
                                            });
                                        }
                                    }
                                }
                            );

                        }
                    });


                }

            });

        };



        $('.js-easy-pie-chart').easyPieChart({
            barColor: '#ef1e25',
            trackColor: '#f9f9f9',
            scaleColor: '#dfe0e0',
            scaleLength: 5,
            lineCap: 'round',
            lineWidth: 3,
            trackWidth: undefined,
            size: 50,
            rotate: 0, // in degrees
            animate: {
                duration: 1000,
                enabled: true
            },
        });

        //$('input, textarea, select').focusout(function () {
        //    debugger;
        //    selectedInput = this;
        //}).blur(function () {
        //    selectedInput = null;
        //});



        $('#kt_repeater_1').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {
                debugger;
                //  var id = $(this).find("a")[1].id;
                $(this).find("a")[1].style.visibility = "hidden";
                $(this).find("input[id='AgendaId'").attr("value", "0");

                $(this).find("div[id='ion']").hide();
                $(this).find(".is-valid").attr("id", "");
                $(this).find(".is-valid").attr("value", "");
                $(this).find(".is-valid").removeClass("is-valid");


                var repeaterItems = $('span[id="increment"]').length;
                $(this).find("span[id='increment'").text(repeaterItems);
                var id = $(this).find("a")[1].id;
                $(this).find("a[id='" + id + "'").attr('id', "0");

                //  $(this).find("a[class='addNote'").val(0);

                $(this).slideDown();
            },

            hide: function (deleteElement) {
                debugger
                var params = [this];
                var id = $(this).find("a")[1].id;
                var repeaterItems = $(".repeat").find('span[id="increment"]').length;
                var innettext = this.innerText;
                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            if (id == "0") {
                                $(this).slideUp(deleteElement);

                            }
                            else {
                                _managementReviewAgendasService.delete({
                                    id: id
                                }).done(function () {
                                    $(this).slideUp(deleteElement);
                                    abp.notify.success(app.localize('SuccessfullyDeleted'));
                                    for (let i = 0; i < repeaterItems; i++) {
                                        if ((parseInt(innettext) - 1) == i) {
                                            //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        }
                                        else if ((parseInt(innettext) - 1) < i) {
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                        }
                                        else {
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                            $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                        }
                                        // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                    }
                                });
                            }
                        }
                    }
                );

            }
        });

        $("#meetingTypeId").on("change", function () {
            var id = this.value;
            abp.ui.setBusy();

            $.ajax({
                url: abp.appPath + "App/ManagementReviews/GetAgenda",
                type: 'POST',
                datatype: 'html',
                data: { meetingtypeId: id },
                success: function (data) {
                    abp.ui.clearBusy();

                    $("#ManagementAgenda").html("");
                    $("#ManagementAgenda").html(data);
                    $('#kt_repeater_1').repeater({
                        initEmpty: false,

                        defaultValues: {
                            'text-input': 'foo'
                        },

                        show: function () {
                            debugger;
                            $(this).find("a")[1].style.visibility = "hidden";
                            $(this).find("input[id='AgendaId'").attr("value", "0");

                            $(this).find("div[id='ion']").hide();
                            $(this).find(".is-valid").attr("id", "");
                            $(this).find(".is-valid").attr("value", "");
                            $(this).find(".is-valid").removeClass("is-valid");


                            var repeaterItems = $('span[id="increment"]').length;
                            $(this).find("span[id='increment'").text(repeaterItems);
                            var id = $(this).find("a")[1].id;
                            $(this).find("a[id='" + id + "'").attr('id', "0");

                            //  $(this).find("a[class='addNote'").val(0);

                            $(this).slideDown();
                        },

                        hide: function (deleteElement) {
                            //  if (confirm('Are you sure you want to delete this element?')) {
                            $(this).slideUp(deleteElement);
                            //   }
                            var repeaterItems = $(".repeat").find('span[id="increment"]').length;

                            for (let i = 0; i < repeaterItems; i++) {
                                if ((parseInt(this.innerText) - 1) == i) {
                                    //   $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                }
                                else if ((parseInt(this.innerText) - 1) < i) {
                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i);

                                }
                                else {
                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                                    $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text(i + 1);

                                }
                                // $(".repeat").find("span[name='Repeated[" + i + "][increment]'").text("");
                            }

                        }
                    });
                    $(".addNote").hide();
                    //$(".js-easy-pie-chart").hide();

                    //$('.js-easy-pie-chart').easyPieChart({
                    //    barColor: '#ef1e25',
                    //    trackColor: '#f9f9f9',
                    //    scaleColor: '#dfe0e0',
                    //    scaleLength: 5,
                    //    lineCap: 'round',
                    //    lineWidth: 3,
                    //    trackWidth: undefined,
                    //    size: 50,
                    //    rotate: 0, // in degrees
                    //    animate: {
                    //        duration: 1000,
                    //        enabled: true
                    //    },
                    //});
                }

            });

        });


        var _createOrEditModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviewAgendas/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviewAgendas/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditManagementReviewAgendasModal'
        });

        var _reportModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviews/GetReport',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ManagementReviews/ReportView.js',
            modalClass: 'CreateOrEditReportModal'
        });


        $(document).on("click", ".addNote", function () {
            var id = this.id;
            $("#agendaNoteId").val(id)
            $("#agendatitle").val($("#MeetingAgenda" + id).val())

            _createOrEditModal.open({ id: id });

        });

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
            var search = "true"; //($this.attr("data-search") != null) ? $this.attr("data-search") : "";

            // init dual listbox
            var dualListBox = new DualListbox($this.get(0), {
                addEvent: function (value) {
                    if ($("#IsEdit").val() == "true") {
                        json = {};
                        json["UserId"] = value;
                        json["ManagementReviewId"] = $("#id").val();
                        abp.ui.setBusy();
                        _meetingAttendeesService.createOrEdit(
                            json
                        ).done(function () {
                            abp.notify.info(app.localize('SavedSuccessfully'));
                            // abp.event.trigger('app.createOrEditMeetingAttendeeModalSaved');

                            //if (typeof (successCallback) === 'function') {
                            //    successCallback();
                            //}
                        }).always(function () {
                            abp.ui.clearBusy();
                        });
                    }
                    // console.log(value);

                },
                removeEvent: function (value) {
                    //  console.log(value);
                    _meetingAttendeesService.delete({
                        id: value
                    }).done(function () {
                        //  getMeetingAttendees(true);
                        abp.notify.success(app.localize('SuccessfullyDeleted'));
                    });
                },
                availableTitle: availableTitle,
                selectedTitle: selectedTitle,
                addButtonText: addLabel,
                removeButtonText: removeLabel,
                addAllButtonText: addAllLabel,
                removeAllButtonText: removeAllLabel,
                //  options: options,
            });

            if (search == "false") {
                dualListBox.search.classList.add("dual-listbox__search--hidden");
            }


        });

        function save(successCallback) {
            if (!_$managementReviewInformationForm.valid()) {
                return;
            }
            $('#meetingTypeId,#organizationUnitId').removeAttr('disabled');
            debugger;
            $('#templateMRM').val($('.templateMRM').html())
            var managementReview = _$managementReviewInformationForm.serializeFormToObject();
            //    var Participant = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            //$("#Participant :selected").each(function () {
            //    Participant.push(this.value);
            //});
            managementReview.TemplateMRM = $('.templateMRM').html();
            if ($("#IsMeeting").val() == "true") {
                var dropDownTreeInstance = ej.base.getComponent(document.getElementById('Invitess'), 'dropdowntree');

                var selectedIds = dropDownTreeInstance.value;
                var transformedValues = selectedIds.map(function (val) {
                    var parts = val.split('-');
                    return parts.length > 1 ? parts[1] : val;
                });
                managementReview.Invitess = transformedValues;
            }
            else {
                var dropDownTreeInstance = ej.base.getComponent(document.getElementById('Participant'), 'dropdowntree');

                var selectedIds = dropDownTreeInstance.value;
                var transformedValues = selectedIds.map(function (val) {
                    var parts = val.split('-');
                    return parts.length > 1 ? parts[1] : val;
                });
                managementReview.Participant = transformedValues;

            }
            Agenda = [];
            debugger
            for (i in managementReview.Repeated) {
                var json = {};
                json["Id"] = managementReview.Repeated[i].AgendaId || '0';
                json["MeetingAgenda"] = managementReview.Repeated[i].MeetingAgenda || '';
                json["Progress"] = managementReview.Repeated[i].Progress || 0;
                json["AssignTask"] = managementReview.Repeated[i].AssignTask || false;
                json["Notes"] = managementReview.Repeated[i].Notes || null;

                Agenda.push(json);
            }

            managementReview.Agenda = Agenda;
            managementReview.OrganizationUnitId = $("#organizationUnitId").val();

            //managementReview.MeetingType = $("#MeetingType").val(),

            abp.ui.setBusy();
            _managementReviewsService.createOrEdit(
                managementReview
            ).done(function (data) {
                abp.notify.info(app.localize('SavedSuccessfully'));
                $("#id").val(data);
                if ($("#IsEdit").val() == "false") {
                    abp.event.trigger('app.UpdateAgenda', { IsDraft: true });
                    $("#demo1").show();


                }
                else {
                    abp.event.trigger('app.UpdateAgenda', { IsEdit: true });

                }

                abp.event.trigger('app.createOrEditManagementReviewModalSaved');
                $(".addNote").show();

                if (typeof (successCallback) === 'function' && $("#IsCompleted").val() == "true") {
                    successCallback(data);
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$managementReviewInformationForm[0].reset();
        }
        var _ViewMinutesModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/ManagementReviews/GetMinutes',
            //  scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAgendaTaskModal'
        });

        $('#ViewMinutes').click(function () {
            window.open("/App/ManagementReviews/MeetingReport/" + $("#id").val(), '_blank');

            // _ViewMinutesModal.open({ id: $("#id").val(), isCreate: false });

        });
        //function UpdateMRMProgress(id) {
        //    $.ajax({
        //        type: "POST",
        //        url: abp.appPath + 'App/ManagementReviews/GetPercentage',
        //        dataType: "Json",
        //        //   contentType: "application/json; charset=utf-8",
        //        data: JSON.stringify({
        //            "id": id
        //        }),
        //        success: function (data) {
        //            debugger;

        //        },
        //        error: function (data) {

        //        },
        //    });
        //}
        //function UpdateAgendaProgress(id) {
        //    $.ajax({
        //        type: "POST",
        //        url: abp.appPath + 'App/ManagementReviews/UpdateAgenda',
        //        dataType: "Json",
        //        //   contentType: "application/json; charset=utf-8",
        //        data: JSON.stringify({
        //            "id": id
        //        }),
        //        success: function (data) {
        //            debugger;

        //        },
        //        error: function (data) {

        //        },
        //    });
        //}

        //abp.event.on('app.UpdateMRMProgress', function () {
        //    UpdateMRMProgress();
        //});
        ////abp.event.trigger('app.UpdateMRMProgress');

        ////abp.event.on('app.UpdateAgendaProgress', function () {
        ////    UpdateAgendaProgress();
        ////});
        //abp.event.trigger('app.UpdateAgendaProgress');

        //abp.event.on('app.ViewMinutes', function () {
        //    getMeetingMinutes();
        //});
        //abp.event.trigger('app.ViewMinutes');

        $('#saveBtn').click(function () {
            debugger;
            save(function (data) {
                window.location = "/App/ManagementReviews";

                //    window.location = "/App/ManagementReviews/CreateOrEdit?id=" + data;
            });
        });
        $(document).on("click", "#Notification", function () {
            debugger;
            abp.message.confirm(
                '',
                app.localize('Doyouwanttolockthemeetingminutes'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        $("#IsCompleted").val(true);
                        save(function (data) {
                            window.location = "/App/ManagementReviews";

                            //    window.location = "/App/ManagementReviews/CreateOrEdit?id=" + data;
                        });
                    }
                }
            );


        });

        function getAllTasks(objective) {
            var Tasks = [];
            $.each(objective, function (i, val) {
                //NewPurchaseItemExist = {
                //    "ResultType": $("#resultType" + i).val(),//_Data.variantcode,
                //    "ResultTypeName": $("#resultTypeName" + i).val(),//_Data.variantcode,
                //    "StartValue": $("#startValue" + i).val(),//_Data.variantcode,
                //    "TargetValue": $("#targetValue" + i).val(),//_Data.variantcode,
                //    "AssignedTo": $("#AssignedTo" + i).val(),//_Data.variantcode,

                //};


                console.log(val);
                Tasks.push(val);
            });

            return Tasks;
        }

        $("#reportBtn").on("click", function () {

            window.open("/App/ManagementReviews/MeetingNotificationReport/" + $("#id").val(), '_blank');

        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });

        $('.js-thead-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#ManagementReviewsTable thead').removeClassPrefix('bg-').addClass(theadColor);
        });

        $('.js-tbody-colors a').on('click', function () {
            var theadColor = $(this).attr("data-bg");
            console.log(theadColor);
            $('#ManagementReviewsTable').removeClassPrefix('bg-').addClass(theadColor);
        });

        const measure = $('select#measure')
        const ammount = $('input#num')
        const timer = $('#timer')
        const s = $(timer).find('.seconds')
        const m = $(timer).find('.minutes')
        const h = $(timer).find('.hours')

        var seconds = 0
        var minutes = 0
        var hours = 0

        var interval = null;

        var clockType = undefined;

        $('button#start-countdown').on('click', function () {
            if ($(ammount).val() != '' && $(ammount).val() > 0 && $(measure).val() != 0) {
                clockType = 'countdown'
                startClock()
            }
            else if ($(ammount).val() == '') {
                alert('Type in the Ammount')
            }
            else if ($(measure).val() == 0) {
                alert('Select the Unit')
            }
        })

        $('button#start-cronometer').on('click', function () {
            clockType = 'cronometer'
            if ($(ammount).val() != '' && $(measure).val() == 0) {
                alert('Select the Unit')
            } else if ($(ammount).val() > -1) {
                startClock()
            }
        })

        $('button#stop-timer').on('click', function () {
            pauseClock()
        })

        $('button#reset-timer').on('click', function () {
            restartClock()
        })

        $('button#resume-timer').on('click', function () {
            $('button#resume-timer').fadeOut(100)
            $('button#reset-timer').fadeOut(100)
            switch (clockType) {
                case 'countdown':
                    countdown()
                    break
                case 'cronometer':
                    cronometer()
                    break
                default:
                    break;
            }
        })

        function pad(d) {
            return (d < 10) ? '0' + d.toString() : d.toString()
        }

        function startClock() {
            hasStarted = false
            hasEnded = false

            seconds = 0
            minutes = 0
            hours = 0

            switch ($(measure).val()) {
                case 's':
                    if ($(ammount).val() > 3599) {
                        let hou = Math.floor($(ammount).val() / 3600)
                        hours = hou
                        let min = Math.floor(($(ammount).val() - (hou * 3600)) / 60)
                        minutes = min;
                        let sec = ($(ammount).val() - (hou * 3600)) - (min * 60)
                        seconds = sec
                    }
                    else if ($(ammount).val() > 59) {
                        let min = Math.floor($(ammount).val() / 60)
                        minutes = min
                        let sec = $(ammount).val() - (min * 60)
                        seconds = sec
                    }
                    else {
                        seconds = $(ammount).val()
                    }
                    break
                case 'm':
                    if ($(ammount).val() > 59) {
                        let hou = Math.floor($(ammount).val() / 60)
                        hours = hou
                        let min = $(ammount).val() - (hou * 60)
                        minutes = min
                    }
                    else {
                        minutes = $(ammount).val()
                    }
                    break
                case 'h':
                    hours = $(ammount).val()
                    break
                default:
                    break
            }

            if (seconds <= 10 && clockType == 'countdown' && minutes == 0 && hours == 0) {
                $(timer).find('span').addClass('red')
            }

            refreshClock()

            $('.input-wrapper').slideUp(350)
            setTimeout(function () {
                $('#timer').fadeIn(350)
                $('#stop-timer').fadeIn(350)

            }, 350)

            switch (clockType) {
                case 'countdown':
                    countdown()
                    break
                case 'cronometer':
                    cronometer()
                    break
                default:
                    break;
            }
        }

        function restartClock() {
            clear(interval)
            hasStarted = false
            hasEnded = false

            seconds = 0
            minutes = 0
            hours = 0

            $(s).text('00')
            $(m).text('00')
            $(h).text('00')

            $(timer).find('span').removeClass('red')

            $('#timer').fadeOut(350)
            $('#stop-timer').fadeOut(100)
            $('button#resume-timer').fadeOut(100)
            $('button#reset-timer').fadeOut(100)
            setTimeout(function () {
                $('.input-wrapper').slideDown(350)
            }, 350)
        }

        function pauseClock() {
            clear(interval)
            $('#resume-timer').fadeIn()
            $('#reset-timer').fadeIn()
        }

        var hasStarted = false
        var hasEnded = false
        if (hours == 0 && minutes == 0 && seconds == 0 && hasStarted == true) {
            hasEnded = true
        }

        function countdown() {
            hasStarted = true
            interval = setInterval(() => {
                if (hasEnded == false) {
                    if (seconds <= 11 && minutes == 0 && hours == 0) {
                        $(timer).find('span').addClass('red')
                    }

                    if (seconds == 0 && minutes == 0 || (hours > 0 && minutes == 0 && seconds == 0)) {
                        hours--
                        minutes = 59
                        seconds = 60
                        refreshClock()
                    }

                    if (seconds > 0) {
                        seconds--
                        refreshClock()
                    }
                    else if (seconds == 0) {
                        minutes--
                        seconds = 59
                        refreshClock()
                    }
                }
                else {
                    restartClock()
                }

            }, 1000)
        }

        function cronometer() {
            hasStarted = true
            interval = setInterval(() => {
                if (seconds < 59) {
                    seconds++
                    refreshClock()
                }
                else if (seconds == 59) {
                    minutes++
                    seconds = 0
                    refreshClock()
                }

                if (minutes == 60) {
                    hours++
                    minutes = 0
                    seconds = 0
                    refreshClock()
                }

            }, 1000)
        }

        function refreshClock() {
            $(s).text(pad(seconds))
            $(m).text(pad(minutes))
            if (hours < 0) {
                $(s).text('00')
                $(m).text('00')
                $(h).text('00')
            } else {
                $(h).text(pad(hours))
            }

            if (hours == 0 && minutes == 0 && seconds == 0 && hasStarted == true) {
                hasEnded = true
                alert('The Timer has Ended !')
            }
        }

        function clear(intervalID) {
            clearInterval(intervalID)
            console.log('cleared the interval called ' + intervalID)
        }
    });
})();