(function () {
    $(function () {
        var _internalAuditPlansService = abp.services.app.internalAuditPlans;

        var _$internalAuditPlanInformationForm = $('form[name=InternalAuditPlanInformationsForm]');
        _$internalAuditPlanInformationForm.validate();

        var _createModal = new app.ModalManager({
            viewUrl: abp.appPath + "App/InternalAuditActivities/GetAuditPlanActivityModel",
            scriptUrl: abp.appPath + "view-resources/Areas/App/Views/InternalAuditPlans/_GetAuditPlanActivityModel.js",
            modalClass: "CreateOrEditAuditActivityModal"
        });

        $('.add').click(function (e) {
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
                _createModal.open({ id: $("a[name='" + id + "[addplan]']").attr("data-id"), auditPlanid: $("#InternalAuditPlan_Id").val() });
                $("#hfInternalAuditPlanActivity_DayDate").val("")

                $("#hfInternalAuditPlanActivity_DayDate").val($("input[name='" + id + "[InternalAuditPlanActivity_DayDate]']").val())
                abp.ui.clearBusy();
            }

        });


        var arrows;
        if (KTUtil.isRTL()) {
            arrows = {
                leftArrow: '<i class="la la-angle-right"></i>',
                rightArrow: '<i class="la la-angle-left"></i>'
            }
        } else {
            arrows = {
                leftArrow: '<i class="la la-angle-left"></i>',
                rightArrow: '<i class="la la-angle-right"></i>'
            }
        }
        // inline picker
        //$('#kt_datepicker_6').datepicker({
        //    rtl: KTUtil.isRTL(),
        //    // weekStart: "MM / YYYY",
        //    todayHighlight: true,
        //    templates: arrows
        //});

        //$('#InternalAuditPlan_StartDate,#InternalAuditPlan_EndDate,#InternalAuditPlanActivity_DayDate').datepicker({
        //    rtl: KTUtil.isRTL(),
        //    //todayBtn: "linked",
        //    //clearBtn: true,
        //    //     todayHighlight: true,
        //    templates: arrows
        //});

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


        $("#MemberedAuditCriteria,#MemberedOrganizationUnits,#MemberedAuditTeam,#MemberedAuditor").selectpicker()

        //$("#MemberedAuditCriteria,#MemberedOrganizationUnits").easySelect({
        //    buttons: true,
        //    search: true,
        //    placeholder: 'Select Please',
        //    //   placeholderColor: '#524781',
        //    //   selectColor: '#524781',
        //    //    itemTitle: 'Countrys selected',
        //    showEachItem: true,
        //    //  width: '80%',
        //})

        // Dual Listbox
        //var listBoxes = $(".dual-listbox");

        //listBoxes.each(function () {
        //    var $this = $(this);
        //    // get titles
        //    var availableTitle = ($this.attr("data-available-title") != null) ? $this.attr("data-available-title") : "Available options";
        //    var selectedTitle = ($this.attr("data-selected-title") != null) ? $this.attr("data-selected-title") : "Selected options";

        //    // get button labels
        //    var addLabel = ($this.attr("data-add") != null) ? $this.attr("data-add") : "Add";
        //    var removeLabel = ($this.attr("data-remove") != null) ? $this.attr("data-remove") : "Remove";
        //    var addAllLabel = ($this.attr("data-add-all") != null) ? $this.attr("data-add-all") : "Add All";
        //    var removeAllLabel = ($this.attr("data-remove-all") != null) ? $this.attr("data-remove-all") : "Remove All";

        //    // get options
        //    //var options = [];
        //    //$this.children("option").each(function () {
        //    //    var value = $(this).val();
        //    //    var label = $(this).text();
        //    //    options.push({
        //    //        text: label,
        //    //        value: value
        //    //    });
        //    //});

        //    // get search option
        //    var search = "false"; //($this.attr("data-search") != null) ? $this.attr("data-search") : "";

        //    // init dual listbox
        //    var dualListBox = new DualListbox($this.get(0), {
        //        addEvent: function (value) {
        //            console.log(value);
        //        },
        //        removeEvent: function (value) {
        //            console.log(value);
        //        },
        //        availableTitle: availableTitle,
        //        selectedTitle: selectedTitle,
        //        addButtonText: addLabel,
        //        removeButtonText: removeLabel,
        //        addAllButtonText: addAllLabel,
        //        removeAllButtonText: removeAllLabel,
        //        //  options: options,
        //    });

        //    if (search == "false") {
        //        dualListBox.search.classList.add("dual-listbox__search--hidden");
        //    }
        //});

        function save(successCallback) {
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
            internalAuditPlan.InternalAuditPlan_StartDate = $("#InternalAuditPlan_StartDate").val(),
                internalAuditPlan.InternalAuditPlan_EndDate = $("#InternalAuditPlan_EndDate").val(),
                internalAuditPlan.MemberedAuditor = MemberedAuditor,
                internalAuditPlan.MemberedAuditTeam = MemberedAuditTeam,

                abp.ui.setBusy();
            _internalAuditPlansService.createOrEdit(
                internalAuditPlan
            ).done(function (data) {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditInternalAuditPlanModalSaved');
                $("#InternalAuditPlan_Id").val(data);
                $("#kt_repeater_1").show();
                $("#activityHead").show();
                $("#notificationBtn").show();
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

        $('#saveBtn').click(function () {
            save(function () {
                //  window.location = "/App/InternalAuditPlans";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });
        function GetQuestionPartial(Qid, auditCheckId) {
            debugger;
            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditPlans/AddEditQuestion",
                dataType: "html",
                //contentType: "application/json; charset=utf-8",
                data: {
                    "id": Qid,//id == 0 ? $("#id").val() : id,
                    "AuditcheckId": auditCheckId //== 0 ? $("#typeId").val() : auditTypeId
                },
                success: function (data) {
                    abp.ui.clearBusy();
                    $("#Qpartial").html("");
                    $("#Qpartial").html(data);


                }
            });
        }

        $(document).ready(function (e) {
            GetQuestionPartial($("#QuestionId").val(), $("#AuditcheckId").val())
        });

    });
})();