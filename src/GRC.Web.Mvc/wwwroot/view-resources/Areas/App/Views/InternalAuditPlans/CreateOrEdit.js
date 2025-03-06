(function () {
    $(function () {
        var _internalAuditPlansService = abp.services.app.internalAuditPlans;

        var _$internalAuditPlanInformationForm = $('form[name=InternalAuditPlanInformationsForm]');
        var _internalAuditActivitiesService = abp.services.app.internalAuditActivities;

        _$internalAuditPlanInformationForm.validate();
        $.validator.setDefaults({
            ignore: ":hidden:not('textarea,select')" // validate all hidden select elements
        });
        debugger;
        if ($("#Planview").val() == "0") {
            debugger;
            $("#Planviewer").show()
        }

        _$internalAuditPlanInformationForm.validate({
            errorPlacement: function (error, element) {
                console.log("placement");
                if (element.is("select.form-control")) {
                    debugger
                    console.log("placement for chosen");
                    // placement for chosen
                    debugger;
                    element.next("span.select2-container").append(error);
                } else {
                    // standard placement
                    error.insertAfter(element);
                }
            }
        });
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L',
        });

        $(document).on("click", '.add', function (e) {
            if (!_$internalAuditPlanInformationForm.valid()) {
                return;
            }
            debugger;
            var id = this.id;

            if ($("input[name='" + id + "InternalAuditPlanActivity_DayDate']").val() == "") {
                ($("div[name='" + id + "invalid-feedback']")).show()
                return false;
            }
            else {
                ($("div[name='" + id + "invalid-feedback']")).hide()
                _createModal.open({ id: null, auditPlanid: $("#id").val(), aSId: $("#InternalAuditPlan_InternalAuditScheduleId").val() });
                $("#hfInternalAuditPlanActivity_DayDate").val("")
                $("#hfInternalAuditPlanActivity_DayDate").val($("input[name='" + id + "InternalAuditPlanActivity_DayDate']").val())
            }
            //     _createModal.open({ id: null, auditPlanid: $("#id").val() });


        });
        var _createModal = new app.RightModalManager({
            viewUrl: abp.appPath + "App/InternalAuditActivities/GetAuditPlanActivityModel",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InternalAuditPlans/_GetAuditPlanActivityModel.js",
            modalClass: "CreateOrEditAuditActivityModal"
        });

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
        $('input:radio[name="isPlanUpload"]').on('change', function (e) {
            var id = this.value;
            if (id == 1) {
                $("#planActivities").show();
                $("#planActivitiesUpload").hide();


            }
            else {
                $("#planActivities").hide();
                $("#planActivitiesUpload").show();

            }


        });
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


        $("#MemberedAuditor,#MemberedAuditTeam").select2({
            templateResult: formatState,
            templateSelection: formatState

        });

        //$('.add').click(function (e) {
        //    debugger;
        //    var name = $(this)[0].name;
        //    var id = name.substring(0, (name.length - 9));

        //    if ($("input[name='" + id + "[InternalAuditPlanActivity_DayDate]']").val() == "") {
        //        ($("div[name='" + id + "[invalid-feedback]']")).show()
        //        return false;
        //    }
        //    else {
        //        abp.ui.setBusy();



        //        ($("div[name='" + id + "[invalid-feedback]']")).hide()
        //        _createModal.open({ id: $("a[name='" + id + "[addplan]']").attr("data-id"), auditPlanid: $("#InternalAuditPlan_Id").val() });
        //        $("#hfInternalAuditPlanActivity_DayDate").val("")

        //        $("#hfInternalAuditPlanActivity_DayDate").val($("input[name='" + id + "[InternalAuditPlanActivity_DayDate]']").val())
        //        abp.ui.clearBusy();
        //    }

        //});





        $('#InternalAuditPlan_StartDate').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L',
            useCurrent: true
        });
        $('#InternalAuditPlan_EndDate').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L',
            useCurrent: true //Important! See issue #1075
        });
        $('#InternalAuditPlan_StartDate').on("dp.change", function (e) {
            $('#InternalAuditPlan_EndDate').data("DateTimePicker").minDate(e.date);
        });

        $('#InternalAuditPlan_EndDate').on("dp.change", function (e) {
            // $('#InternalAuditPlan_StartDate').data("DateTimePicker").maxDate(e.date);
        });
        $('#kt_repeater_1').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {
                debugger
                var params = [this];
                //  var preparams = params.prev();
                //for each input value check
                //jQuery($(this).parents("#kt_repeater_1").find("div[data-repeater-item]")).each(function (e) {
                //    alert($(this).prev().find("input").val());
                //});
                var repeaterItems = $('label[for="dayName"]').length;
                $(this).find('label').text("Day " + repeaterItems);
                $(this).find("a[id='addplan'").html("<i class='la la-plus'></i> Add Day " + repeaterItems + " Audit Activity");
                $(this).find("input[id='InternalAuditPlanActivity_DayDate']").datetimepicker({
                    locale: abp.localization.currentLanguage.name,
                    format: 'L'
                });
                $('.add').click(function () {
                    debugger;
                    var name = $(this)[0].name;
                    var id = name.substring(0, (name.length - 9));

                    if ($("input[name='" + id + "[InternalAuditPlanActivity_DayDate]']").val() == "") {
                        ($("div[name='" + id + "[invalid-feedback]']")).show()
                        return false;
                    }
                    else {
                        abp.ui.setBusy();
                        ($("div[name='" + id + "[invalid-feedback]']")).hide()
                        _createModal.open({ id: null, auditPlanid: $("#InternalAuditPlan_Id").val() });
                        $("#hfInternalAuditPlanActivity_DayDate").val("")
                        $("#hfInternalAuditPlanActivity_DayDate").val($("input[name='" + id + "[InternalAuditPlanActivity_DayDate]']").val())
                        abp.ui.clearBusy();
                    }

                });
                //$(this).find("label[for]").each(function (index, element) {
                //    debugger;
                //   // var currentRepeater = params[0];
                //    var originalFieldId = $(element).attr("name");
                //   // var newField = $("#" + originalFieldId).text("input[id='" + originalFieldId + "']");
                //    $("input[name='" + originalFieldId + "']").text("hello");
                //    //if ($(newField).length > 0) {
                //    //    var newFieldName = $(newField).attr('name');
                //    //    $(newField).attr('id', newFieldName);
                //    //    $(currentRepeater).find("label[for='" + originalFieldId + "']").attr('for', newFieldName);
                //    //}
                //}, params);	
                $(this).slideDown();
            },

            hide: function (deleteElement) {
                if (confirm('Are you sure you want to delete this element?')) {
                    $(this).slideUp(deleteElement);
                }
            }
        });


        //$("#MemberedAuditCriteria,#MemberedOrganizationUnits,#MemberedAuditTeam,#MemberedAuditor").selectpicker()
        var _ViewPlanModal = new app.RightModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditPlans/GetPlan',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_CreateOrEditModal.js',
            modalClass: 'GetPlanModal'
        });
        var _NotificationModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditPlans/SendNotification',
            // scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaTasks/_CreateOrEditModal.js',
            modalClass: 'NotificationModal'
        });

        $('#ViewPlan').click(function () {
            window.open("/App/InternalAuditPlans/AuditPlanReport/" + $("#id").val(), '_blank');

            //   _ViewPlanModal.open({ id: $("#id").val() });

        });
        $('#Notification').click(function () {
            $.ajax({
                url: abp.appPath + "App/InternalAuditPlans/SendNotification",
                type: 'POST',
                datatype: 'json',
                data: { id: $("#id").val() },
                success: function (data) {
                    abp.ui.clearBusy();

                    window.location = "/App/InternalAuditSchedules";

                }

            });
            //  _NotificationModal.open({ id: $("#id").val() });
        });

        function save() {
            if (!_$internalAuditPlanInformationForm.valid()) {
                return;
            }

            debugger;
            var MemberedAuditor = [];// $('#MemberedOrganizationUnits').find('option').map(function () { return this.value }).get().join(", ");
            var MemberedAuditTeam = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            $("#MemberedAuditor :selected").each(function () {
                MemberedAuditor.push(this.value);
            });
            $("#MemberedAuditTeam :selected").each(function () {
                MemberedAuditTeam.push(this.value);
            });
            var internalAuditPlan = _$internalAuditPlanInformationForm.serializeFormToObject();
            //internalAuditPlan.InternalAuditPlan_StartDate = $("#InternalAuditPlan_StartDate").val(),
            //    internalAuditPlan.InternalAuditPlan_EndDate = $("#InternalAuditPlan_EndDate").val(),
            //    internalAuditPlan.ManDays = $("#InternalAuditPlan_ManDays").val(),

            internalAuditPlan.MemberedAuditor = MemberedAuditor,
                internalAuditPlan.MemberedAuditTeam = MemberedAuditTeam,

                abp.ui.setBusy();
            _internalAuditPlansService.createOrEdit(
                internalAuditPlan
            ).done(function (data) {
                debugger;
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditInternalAuditPlanModalSaved');
                $("#id").val(data);
                //  $("#kt_repeater_1").show();
                //   $("#activityHead").show();
                //   $("#notificationBtn").show();
                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$internalAuditPlanInformationForm[0].reset();
        }

        $('#InternalAuditPlan_StartDate,#InternalAuditPlan_EndDate,#InternalAuditPlan_ManDays').focusout(function () {
            debugger
            var startdate = $('#InternalAuditPlan_StartDate').val()
            var enddate = $('#InternalAuditPlan_EndDate').val()
            var id = $('#id').val()
            if (id != 0) {
                abp.message.confirm(
                    '',
                    app.localize('AreYouSureToReplan'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            _internalAuditActivitiesService.deleteActivities({
                                id: id
                            }).done(function () {
                                abp.ui.setBusy();

                                $.ajax({
                                    url: abp.appPath + "App/InternalAuditPlans/GetDays",
                                    type: 'POST',
                                    datatype: 'html',
                                    data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
                                    success: function (data) {
                                        abp.ui.clearBusy();

                                        $("#planActivities").html("");
                                        $("#planActivities").html(data);
                                        $('.date-picker').datetimepicker({
                                            locale: abp.localization.currentLanguage.name,
                                            format: 'L',
                                        });
                                        save(function () {
                                            //  window.location = "/App/InternalAuditPlans";
                                        });
                                    }

                                });
                            });
                        }
                    }
                );

            }
            //else if (!_$internalAuditPlanInformationForm.valid()) {
            //    return;
            //}
            else {
                abp.ui.setBusy();

                $.ajax({
                    url: abp.appPath + "App/InternalAuditPlans/GetDays",
                    type: 'POST',
                    datatype: 'html',
                    data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
                    success: function (data) {
                        abp.ui.clearBusy();

                        $("#planActivities").html("");
                        $("#planActivities").html(data);
                        $('.date-picker').datetimepicker({
                            locale: abp.localization.currentLanguage.name,
                            format: 'L',
                        });
                        save(function () {
                            //  window.location = "/App/InternalAuditPlans";
                        });
                    }

                });

            }
            //var startdate = $('#InternalAuditPlan_StartDate').val()
            //var enddate = $('#InternalAuditPlan_EndDate').val()
            //var isEdit = $('#isEdit').val();
            //var days;
            //            if (startdate != "" && enddate != "" && isEdit !="true" ) {


            //                if (startdate != enddate) {
            //                    // end - start returns difference in milliseconds 
            //                    var diff = Date.parse(enddate) - Date.parse(startdate);

            //                    // get days
            //                    days = diff / (1000 * 3600 * 24);
            //                    days = days + 1;

            //                }
            //                else {
            //                    days = 1;
            //                }
            //                $("#TotalActivities").val(days);
            //                var data = "";
            //                for (let i = 1; i <= days; i++) {
            //                    data += `                               <div class="form-row" id="R${i}">
            //                                                                <div class="col-md-8 mb-3">
            //                                                                    <div class="form-group">
            //                                                                        <div class="input-group">
            //                                                                            <div class="input-group-prepend">
            //                                                                                <span  for="dayName" name="dayName" id="dayName" class="input-group-text color-primary-700 border-right-0 py-1 px-3">
            //                                                                                   Day ${i}
            //                                                                                </span>

            //                                                                            </div>
            //                                                                              <input type="text" class="form-control date-picker"  placeholder="Date" name="${i}InternalAuditPlanActivity_DayDate" id="InternalAuditPlanActivity_DayDate" value="">
            //            <div id="digits-error" style="display:none" name="${i}invalid-feedback" class="error invalid-feedback">This field is required.</div>

            //                                                                            <div class="input-group-append">
            //                                                                                <a class="btn btn-outline-default waves-effect waves-themed del" href="javascript:void(0);" id="${i}" rel="tooltip" title="" data-placement="bottom" data-original-title="Delete">
            //                                                                                    <strong><i class="fal fa-trash-alt"></i></strong>
            //                                                                                </a>
            //                                                                                <a class="btn btn-primary waves-effect waves-themed add" href="#" id="${i}">
            //                                                                                    <i class="fal fa-sticky-note"></i> Add Day ${i} Activity
            //                                                                                </a>


            //                                                                            </div>
            //                                                                         <div class="progress progress-lg ml-3 mt-2 width-sm rounded bg-warning-200">
            //                                                                        <div class="progress-bar" role="progressbar" style="width: 0%;" aria-valuenow="0" aria-valuemin="0" aria-valuemax="100">0%</div>
            //                                                                    </div>
            //                                                                        </div>
            //                                                                    </div>
            //                                                                </div>

            //                                                            </div>
            //`

            //                }
            //                $("#planActivities").html("")

            //                $("#planActivities").append(data)
            //                $('.date-picker').datetimepicker({
            //                    locale: abp.localization.currentLanguage.name,
            //                    format: 'L',
            //                });
            //                $('.del').click(function (e) {
            //                    var id = this.id;
            //                    debugger;
            //                    if (confirm('Are you sure you want to delete this element?')) {
            //                        $("#R" + id).hide();
            //                        //   $(this).slideUp(deleteElement);
            //                    }
            //                });
            //                $('.add').click(function (e) {
            //                    if (!_$internalAuditPlanInformationForm.valid()) {
            //                        return;
            //                    }
            //                    var id = this.id;
            //                    debugger;
            //                    $("#hfInternalAuditPlanActivity_DayDate").val($("input[name='" + id + "[InternalAuditPlanActivity_DayDate]']").val())

            //                    _createModal.open({ id: null, auditPlanid: $("#id").val() });


            //                });
            //            }
            //if (!_$internalAuditPlanInformationForm.valid()) {
            //    return;
            //}
            //save(function () {
            //    //  window.location = "/App/InternalAuditPlans";
            //});
        });
        $('#MemberedAuditor').change(function () {
            debugger
            var startdate = $('#InternalAuditPlan_StartDate').val()
            var enddate = $('#InternalAuditPlan_EndDate').val()
            if (!_$internalAuditPlanInformationForm.valid()) {
                return;
            }
            else {
                abp.ui.setBusy();

                $.ajax({
                    url: abp.appPath + "App/InternalAuditPlans/GetDays",
                    type: 'POST',
                    datatype: 'html',
                    data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
                    success: function (data) {
                        abp.ui.clearBusy();

                        $("#planActivities").html("");
                        $("#planActivities").html(data);
                        $('.date-picker').datetimepicker({
                            locale: abp.localization.currentLanguage.name,
                            format: 'L',
                        });
                        save(function () {
                            //  window.location = "/App/InternalAuditPlans";
                        });
                    }

                });

            }

        });
        $('#MemberedAuditTeam').change(function () {
            var startdate = $('#InternalAuditPlan_StartDate').val()
            var enddate = $('#InternalAuditPlan_EndDate').val()
            if (!_$internalAuditPlanInformationForm.valid()) {
                return;
            }
            save(function () {
                //  window.location = "/App/InternalAuditPlans";
            });
        });

        $('#saveBtn').click(function () {
            debugger;
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });
        $(document).on('click', '.sign-button', function () {
            $("#saveBtn").show();
            $("#signBtn").hide();

            abp.event.trigger('app.GetSignature', { Id: this.id });

        });

        abp.event.on('app.GetSignature', function (data) {
            GetSignature(data);
        });

        $(document).on('click', '.save-button', function () {

            abp.ui.setBusy();
            _internalAuditPlansService.sendAndNotify({
                id: $("#id").val(),
                TemplateMRM: $('.templateMRM').html()
            }).done(function () {
                debugger;
                abp.notify.success(app.localize('AuditplanNotified'));

            }).always(function () {
                abp.ui.clearBusy();
            });
        });
        function GetSignature(data) {
            debugger;
            var id = data.Id;
            abp.ui.setBusy();

            $.ajax({
                url: abp.appPath + "App/InternalAuditPlans/GetSignature",
                type: 'POST',
                datatype: 'html',
                data: { userId: $("#MemberedAuditor").val() },
                success: function (data) {
                    abp.ui.clearBusy();
                    debugger;

                    $("#sSig").html("");
                    $("#sSig").html(data);
                    $('#templateMRM').val($('.templateMRM').html())


                }

            });

        };



        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });

        $('.del').click(function (e) {
            e.preventDefault();
            var id = this.id
            deleteInternalAuditActivity(id)
        });

        function deleteInternalAuditActivity(internalAuditActivity) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditActivitiesService.delete({
                            id: internalAuditActivity
                        }).done(function () {
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                            $.ajax({
                                url: abp.appPath + "App/InternalAuditPlans/GetDays",
                                type: 'POST',
                                datatype: 'html',
                                data: { Startdate: startdate, Enddate: enddate, planId: $("#id").val() },
                                success: function (data) {
                                    abp.ui.clearBusy();

                                    $("#planActivities").html("");
                                    $("#planActivities").html(data);
                                    $('.date-picker').datetimepicker({
                                        locale: abp.localization.currentLanguage.name,
                                        format: 'L',
                                    });
                                    save(function () {
                                        //  window.location = "/App/InternalAuditPlans";
                                    });
                                }

                            });

                        });
                    }
                }
            );
        }

    });
})();