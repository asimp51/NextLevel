(function () {
    $(function () {
        var _managementReviewsService = abp.services.app.managementReviews;
        var _managementReviewAgendasService = abp.services.app.managementReviewAgendas;

        var _$managementReviewInformationForm = $('form[name=ManagementReviewInformationsForm]');
        _$managementReviewInformationForm.validate();



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'DD/MM/YYYY hh:mm'
        });

        $(".selectpicker").selectpicker();

        $('#kt_repeater_1').repeater({
            initEmpty: false,

            defaultValues: {
                'text-input': 'foo'
            },

            show: function () {
                $(this).slideDown();
            },

            hide: function (deleteElement) {
                debugger;
                var params = [this];
                var id = $(this).find("a")[1].id;

                abp.message.confirm(
                    '',
                    app.localize('AreYouSure'),
                    function (isConfirmed) {
                        if (isConfirmed) {
                            debugger
                            _managementReviewAgendasService.delete({
                                id: id
                            }).done(function () {
                                $(this).slideUp(deleteElement);
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                            });
                        }
                    }
                );

            }
        });

        $("#MeetingTypeId").on("change", function () {
            debugger;
            var id = this.value;
            $.ajax({
                url: abp.appPath + "App/ManagementReviews/GetAgenda",
                type: 'POST',
                datatype: 'html',
                data: { id: id },
                success: function (data) {
                    $("#ManagementAgenda").html("");
                    $("#ManagementAgenda").html(data);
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


                }

            });

        });


        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AgendaMinutes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AgendaMinutes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAgendaMinuteModal'
        });


        $(".addNote").on("click", function () {
            debugger;
            var id = this.id;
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

            if (search == "false") {
                dualListBox.search.classList.add("dual-listbox__search--hidden");
            }


        });

        function save(successCallback) {
            if (!_$managementReviewInformationForm.valid()) {
                return;
            }
            debugger;
            var managementReview = _$managementReviewInformationForm.serializeFormToObject();
            var Participant = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            $("#Participant :selected").each(function () {
                Participant.push(this.value);
            });

            managementReview.Participant = Participant,
                Agenda = [];
            for (i in managementReview.Repeated) {
                var json = {};
                json["Id"] = managementReview.Repeated[i].AgendaId || '';
                json["Agenda"] = managementReview.Repeated[i].MeetingAgenda || '';
                Agenda.push(json);
            }

            managementReview.Agenda = Agenda,
                //managementReview.Department = $("#Department").val(),
                //managementReview.MeetingType = $("#MeetingType").val(),

                abp.ui.setBusy();
            _managementReviewsService.createOrEdit(
                managementReview
            ).done(function (data) {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditManagementReviewModalSaved');
                $("#Notification").show();
                if (typeof (successCallback) === 'function') {
                    debugger;
                    successCallback(data);
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };

        function clearForm() {
            _$managementReviewInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function (data) {
                debugger;

                window.location = "/App/ManagementReviews/CreateOrEdit?id=" + data;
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