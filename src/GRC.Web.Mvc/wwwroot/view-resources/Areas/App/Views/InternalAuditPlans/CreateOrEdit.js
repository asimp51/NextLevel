(function () {
    $(function () {
        var _internalAuditPlansService = abp.services.app.internalAuditPlans;

        var _$internalAuditPlanInformationForm = $('form[name=InternalAuditPlanInformationsForm]');
        _$internalAuditPlanInformationForm.validate();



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
                //jQuery('label[for]').each(function (e) {
                //    alert($(this).text());
                //});
                var repeaterItems = $('label[for]').length;
                $(this).find('label').text("Day " + repeaterItems);
                $(this).find("a[id='addplan'").html("<i class='la la-plus'></i> Add Day " + repeaterItems + " Audit Activity");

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


        $("#MemberedAuditCriteria,#MemberedOrganizationUnits,#MemberedAuditTeam,#MemberedAuditor").select2()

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

            var internalAuditPlan = _$internalAuditPlanInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _internalAuditPlansService.createOrEdit(
                internalAuditPlan
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditInternalAuditPlanModalSaved');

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
                window.location = "/App/InternalAuditPlans";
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