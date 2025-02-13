(function () {
    $(function () {
        var _internalAuditSchedulesService = abp.services.app.internalAuditSchedules;

        var _$internalAuditScheduleInformationForm = $('form[name=InternalAuditScheduleInformationsForm]');
        _$internalAuditScheduleInformationForm.validate();


        GetAuditType(0, 1)


        // inline picker
        //$('#kt_datepicker_6').datepicker({
        //    rtl: KTUtil.isRTL(),
        //    // weekStart: "MM / YYYY",
        //    todayHighlight: true,
        //    templates: arrows
        //});
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L',
            inline: true,
        });
        // $('.date-picker').datepicker({
        //     rtl: KTUtil.isRTL(),
        //     //todayBtn: "linked",
        //     //clearBtn: true,
        ////     todayHighlight: true,
        //     templates: arrows
        // });
        $(document).on('change', '#organizationDepartmentId', function (e) {
            debugger

        });
        $(document).on('change', '#memberedAuditCriteriaId', function (e) {
            debugger

        });

        function save(successCallback) {
            debugger
            if (!_$internalAuditScheduleInformationForm.valid()) {
                return;
            }
            debugger;
            //var MemberedOrganizationUnits = [];// $('#MemberedOrganizationUnits').find('option').map(function () { return this.value }).get().join(", ");
            //var MemberedAuditCriteria = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            //$("#MemberedOrganizationUnits :selected").each(function () {
            //    MemberedOrganizationUnits.push(this.value);
            //});
            //$("#MemberedAuditCriteria :selected").each(function () {
            //    MemberedAuditCriteria.push(this.value);
            //});
            //             var items = $("select#boxvie option");

            //$.each(items, function (index, elem) {
            //    //this will log the value for each item inside the boxview2 list
            //    console.log(elem.val);
            //});
            var department = [];
            $("#organizationDepartmentId :selected").each(function () {

                department.push(this.value);
            });
            var auditCreteria = [];
            $("#memberedAuditCriteriaId :selected").each(function () {

                auditCreteria.push(this.value);
            });
            $("#InternalAuditSchedule_Date").val($("#InternalAuditSchedule_Date").data("DateTimePicker").date());

            var internalAuditSchedule = _$internalAuditScheduleInformationForm.serializeFormToObject();
            internalAuditSchedule.Date = $("#InternalAuditSchedule_Date").val(),
                internalAuditSchedule.Id = $("#InternalAuditSchedule_Id").val(),
                internalAuditSchedule.AuditTypeId = $("#InternalAuditSchedule_AuditTypeId").val(),
                internalAuditSchedule.MemberedOrganizationUnits = department,
                internalAuditSchedule.MemberedAuditCriteria = auditCreteria,
                // internalAuditSchedule.MemberedOrganizationUnits = MemberedOrganizationUnits,
                //   internalAuditSchedule.MemberedAuditCriteria = MemberedAuditCriteria,
                abp.ui.setBusy();
            _internalAuditSchedulesService.createOrEdit(
                internalAuditSchedule


            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditInternalAuditScheduleModalSaved');

                if (typeof (successCallback) === 'function') {
                    debugger;
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function GetAuditType(id, auditTypeId) {
            debugger;
            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + "App/InternalAuditSchedules/CreateOrEditByAudit",
                dataType: "html",
                //contentType: "application/json; charset=utf-8",
                data: {
                    "id": id == 0 ? $("#id").val() : id,
                    "auditTypeId": auditTypeId == 0 ? $("#typeId").val() : auditTypeId
                },
                success: function (data) {
                    abp.ui.clearBusy();
                    $("#InternalAuditScheduleInformationsForm").html("");
                    $("#InternalAuditScheduleInformationsForm").html(data);
                    $('.date-picker').datetimepicker({
                        locale: abp.localization.currentLanguage.name,
                        format: 'L',
                        inline: true,
                        sideBySide: true
                    });
                    $("#InternalAuditSchedule_Date").data("DateTimePicker").date($("#ISDate").val());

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

                        $('#saveBtn').click(function (e) {
                            debugger
                            e.stopImmediatePropagation()
                            save(function () {
                                window.location = "/App/InternalAuditSchedules";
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
                }
            });
        }

        function clearForm() {
            _$internalAuditScheduleInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            debugger
            save(function () {
                window.location = "/App/InternalAuditSchedules"
            });
        });

        $(document).on("click", ".auditType", function () {
            debugger;
            GetAuditType($("#recordId").val(), this.id)
        });

    });
})();