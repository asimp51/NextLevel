(function () {
    $(function () {
        var _managementReviewsService = abp.services.app.managementReviews;

        var _$managementReviewInformationForm = $('form[name=ManagementReviewInformationsForm]');
        _$managementReviewInformationForm.validate();



        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'DD/MM/YYYY'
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
                if (confirm('Are you sure you want to delete this element?')) {
                    $(this).slideUp(deleteElement);
                }
            }
        });

        $("#MeetingType").on("change", function () {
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
            
            var id = this.value;
            _createOrEditModal.open({ id: id });

        });



        function save(successCallback) {
            if (!_$managementReviewInformationForm.valid()) {
                return;
            }

            var managementReview = _$managementReviewInformationForm.serializeFormToObject();
            var Participant = [];// $('#MemberedAuditCriteria').find('option').map(function () { return this.value }).get().join(", ");

            $("#Participant :selected").each(function () {
                Participant.push(this.value);
            });

            managementReview.Participant = Participant,
                Agenda = [];
            for (i in managementReview.Repeated) {
                var json = {};
                json["Agenda"] = managementReview.Repeated[i].MeetingAgenda || '';
                Agenda.push(json);
            }

            managementReview.Agenda = Agenda,
                managementReview.Department = $("#Department").val(),
                managementReview.MeetingType = $("#MeetingType").val(),

                abp.ui.setBusy();
            _managementReviewsService.createOrEdit(
                managementReview
            ).done(function (data) {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditManagementReviewModalSaved');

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